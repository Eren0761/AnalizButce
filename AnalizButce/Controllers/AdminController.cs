using AnalizButce.Data;
using AnalizButce.Models;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace AnalizButce.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Index()
        {
            return View();
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Demographics()
        {
            var allUsers = _context.Users
                .Include(u => u.Expenses)
                .ThenInclude(e => e.Category)
                .ToList();
            return View(allUsers);
        }
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult HelpRequests(int page = 1)
        {
            var baseQuery = _context.HelpRequests.Include(h => h.User).OrderByDescending(h => h.IsResolved).ThenByDescending(h => h.Id);
            ViewBag.UnresolvedCount = baseQuery.Count(x => !x.IsResolved);
            int pageSize = 10;
            int totalItems = baseQuery.Count();
            int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            var requests = baseQuery.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            return View(requests);
        }
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult HelpDetail(int id)
        {
            var request = _context.HelpRequests
                .Include(h => h.User)
                .Include(h => h.Messages)
                .FirstOrDefault(h => h.Id == id);
            if (request == null) return NotFound();
            var unreadMessages = request.Messages.Where(m => !m.IsAdminReply && !m.IsRead).ToList();
            if(unreadMessages.Any())
            {
                foreach(var message in unreadMessages)
                {
                    message.IsRead = true;
                }
                _context.SaveChanges();
            }
            return View(request);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SendMessage(int requestId, string messageText, IFormFile? foto)
        {
            var adminIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(adminIdString)) return RedirectToAction("Login", "Account");
            int adminId = int.Parse(adminIdString);

            var request = _context.HelpRequests.FirstOrDefault(h => h.Id == requestId);
            if (request == null || request.IsResolved)
                return BadRequest("Bu sohbet bulunamadı veya kapatılmış.");

            var newMessage = new HelpMessage
            {
                HelpRequestId = requestId,
                UserId = adminId, 
                MessageText = messageText ?? "",
                IsAdminReply = true, 
                CreatedTime = DateTime.Now
            };

            if (foto != null && foto.Length > 0)
            {
                if (foto.Length > 2 * 1024 * 1024)
                {
                    TempData["ErrorMessage"] = "Yüklenen fotoğraf boyutu 2MB'ı geçemez!";
                    return RedirectToAction("HelpDetail", new { id = requestId });
                }

                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
                var extension = Path.GetExtension(foto.FileName).ToLowerInvariant();
                if (!allowedExtensions.Contains(extension))
                {
                    TempData["ErrorMessage"] = "Sadece .jpg, .jpeg veya .png yükleyebilirsiniz.";
                    return RedirectToAction("HelpDetail", new { id = requestId });
                }

                using (var stream = foto.OpenReadStream())
                {
                    byte[] header = new byte[4];
                    stream.Read(header, 0, 4);

                    bool isJpeg = header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF;
                    bool isPng = header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47;

                    if (!isJpeg && !isPng)
                    {
                        TempData["ErrorMessage"] = "Sahte dosya yükleme girişimi engellendi.";
                        return RedirectToAction("HelpDetail", new { id = requestId });
                    }
                }

                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img/tickets");
                if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                var uniqueFileName = Guid.NewGuid().ToString() + extension;
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    foto.CopyTo(fileStream);
                }
                newMessage.ImagePath = "/img/tickets/" + uniqueFileName;
            }

            _context.HelpMessages.Add(newMessage);
            _context.SaveChanges();

            return RedirectToAction("HelpDetail", new { id = requestId });
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ResolveRequest(int requestId)
        {
            var request = _context.HelpRequests.Find(requestId);
            if (request != null)
            {
                request.IsResolved = true;
                request.ResolvedAt = DateTime.Now;
                var adminIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var adminEmail = User.FindFirstValue(ClaimTypes.Name);
                _context.SystemLogs.Add(new SystemLog
                {
                    UserEmail = adminEmail,
                    Action = "Destek Talebi Kapatıldı",
                    Details = $"ID'si {requestId} olan destek talebi kapatıldı."
                });
                if(!string.IsNullOrEmpty(adminIdString))
                {
                    var systemMessage = new HelpMessage
                    {
                        HelpRequestId = requestId,
                        UserId = int.Parse(adminIdString),
                        MessageText = "📌 Sistem Mesajı: Bu destek talebi destek ekibi tarafından çözüldü olarak işaretlenmiş ve yeni mesajlara kapatılmıştır.",
                        IsAdminReply = true,
                        CreatedTime = DateTime.Now,
                        IsRead = false
                    };
                    _context.HelpMessages.Add(systemMessage);
                }
                _context.SaveChanges();
            }

            TempData["SuccessMessage"] = "Destek talebi başarıyla kapatıldı.";
            return RedirectToAction("HelpDetail", new { id = requestId });
        }
        [HttpGet]
        public IActionResult UserList(int page = 1)
        {
            var baseQuery = _context.Users.OrderByDescending(u => u.Id);

            int pageSize = 10;
            int totalItems = baseQuery.Count();
            int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            var users = baseQuery.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            var unresolvedUserIds = _context.HelpRequests.Where(h => !h.IsResolved).Select(h => h.UserId).ToList();

            ViewBag.UnresolvedUserIds = unresolvedUserIds;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;

            return View(users);
        }

        [HttpGet]
        public IActionResult EditUser(int id)
        {
            bool hasActiveRequest = _context.HelpRequests.Any(h => h.UserId == id && !h.IsResolved);

            if (!hasActiveRequest)
            {
                TempData["ErrorMessage"] = "Güvenlik Engeli: Bu kullanıcının aktif bir yardım talebi olmadığı için bilgileri düzenlenemez.";
                return RedirectToAction("UserList"); 
            }

            var user = _context.Users.Find(id);
            if (user == null) return NotFound();

            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditUser(User model)
        {
            var existingUser = _context.Users.Find(model.Id);
            if (existingUser == null) return NotFound();
            string emailPattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            if (!System.Text.RegularExpressions.Regex.IsMatch(model.Email, emailPattern))
            {
                TempData["ErrorMessage"] = "HATA: Lütfen geçerli bir e-posta uzantısı giriniz (örneğin: .com, .net vb.)!";
                return View(existingUser);
            }
            bool emailExists = _context.Users.Any(u => u.Email == model.Email && u.Id != model.Id);
            if (emailExists)
            {
                TempData["ErrorMessage"] = "HATA: Girdiğiniz e-posta adresi sistemde başka biri tarafından kullanılıyor!";
                return View(existingUser);
            }
            var oldEmail = existingUser.Email;
            if(existingUser.Email != model.Email)
            {
                existingUser.PendingEmail = model.Email;
                var adminEmail = User.FindFirstValue(ClaimTypes.Name);
                _context.SystemLogs.Add(new SystemLog
                {
                    UserEmail = adminEmail,
                    Action = "E-Posta Güncelleme Talebi",
                    Details = $"ID'si {model.Id} olan kullanıcının e-postası '{oldEmail}' adresinden '{model.Email}' adresine değiştirilmek üzere onaya gönderildi."
                });
            }
            _context.SaveChanges();
            return RedirectToAction("UserList");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteUser(int id)
        {
            var user = _context.Users.Find(id);
            if (user != null)
            {
                var userRequests = _context.HelpRequests.Where(h => h.UserId == id).ToList();
                if (userRequests.Any())
                {
                    _context.HelpRequests.RemoveRange(userRequests);
                }
                var adminEmail = User.FindFirstValue(ClaimTypes.Name);
                _context.SystemLogs.Add(new SystemLog
                {
                    UserEmail = adminEmail,
                    Action = "Kullanıcı Silindi",
                    Details = $"ID'si {id} olan '{user.Email}' e-postalı kullanıcı sistemden silindi."
                });
                _context.Users.Remove(user);
                _context.SaveChanges();

            }
            else
            {
                TempData["ErrorMessage"] = "Silinmek istenen kullanıcı bulunamadı.";
            }

            return RedirectToAction("UserList");
        }
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult SystemLogs(int page = 1)
        {
            var baseQuery = _context.SystemLogs.OrderByDescending(l => l.CreatedAt);
            int pageSize = 15;
            int totalItems = baseQuery.Count();
            int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            var logs = baseQuery.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            return View(logs);
        }
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult ExportUsersToExcel()
        {
            var users = _context.Users.OrderByDescending(u => u.Id).ToList();

            if (users.Count == 0)
            {
                TempData["ErrorMessage"] = "Dışa aktarılacak kullanıcı bulunamadı.";
                return RedirectToAction("UserList");
            }

            using (var workbook = new ClosedXML.Excel.XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Kullanıcı Listesi");

                var headerRow = worksheet.Row(1);
                headerRow.Style.Font.Bold = true;
                headerRow.Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.FromArgb(52, 58, 64);
                headerRow.Style.Font.FontColor = ClosedXML.Excel.XLColor.White;

                worksheet.Cell(1, 1).Value = "ID";
                worksheet.Cell(1, 2).Value = "Ad Soyad";
                worksheet.Cell(1, 3).Value = "E-Posta";
                worksheet.Cell(1, 4).Value = "Rol";
                worksheet.Cell(1, 5).Value = "Yaş";
                worksheet.Cell(1, 6).Value = "Cinsiyet";
                worksheet.Cell(1, 7).Value = "Bölge";
                worksheet.Cell(1, 8).Value = "Medeni Durum";
                worksheet.Cell(1, 9).Value = "Kayıt Tarihi";

                int row = 2;
                foreach (var user in users)
                {
                    worksheet.Cell(row, 1).Value = user.Id;
                    worksheet.Cell(row, 2).Value = $"{user.Name} {user.Surname}";
                    worksheet.Cell(row, 3).Value = user.Email;

                    worksheet.Cell(row, 4).Value = user.Role;
                    if (user.Role == "Admin")
                        worksheet.Cell(row, 4).Style.Font.FontColor = ClosedXML.Excel.XLColor.Red;

                    worksheet.Cell(row, 5).Value = user.Age;
                    worksheet.Cell(row, 6).Value = string.IsNullOrEmpty(user.Gender) ? "-" : user.Gender;
                    worksheet.Cell(row, 7).Value = string.IsNullOrEmpty(user.Region) ? "-" : user.Region;
                    worksheet.Cell(row, 8).Value = string.IsNullOrEmpty(user.MaritalStatus) ? "-" : user.MaritalStatus;
                    worksheet.Cell(row, 9).Value = user.CreatedTime.ToString("dd.MM.yyyy HH:mm");
                    row++;
                }

                worksheet.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();
                    string fileName = $"Kullanici_Listesi_{DateTime.Now:dd-MM-yyyy_HHmm}.xlsx";

                    var adminEmail = User.FindFirstValue(ClaimTypes.Name);
                    _context.SystemLogs.Add(new SystemLog
                    {
                        UserEmail = adminEmail,
                        Action = "Kullanıcı Listesi Dışa Aktarıldı",
                        Details = $"{users.Count} adet kullanıcı verisi Excel formatında indirildi."
                    });
                    _context.SaveChanges();

                    return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }
    }
}