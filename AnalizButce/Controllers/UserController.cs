using AnalizButce.Data;
using AnalizButce.Models;
using AnalizButce.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using System.IO;
using System.Linq;

namespace AnalizButce.Controllers
{
    [Authorize]
    public class UserController : Controller
    {
        private readonly AppDbContext _context;

        public UserController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult HelpList(int page = 1)
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userIdString))
                return RedirectToAction("Login", "Account");

            int currentUserId = int.Parse(userIdString);
            var baseQuery = _context.HelpRequests.Where(h => h.UserId == currentUserId).OrderByDescending(h => h.Id);
            int pageSize = 10;
            int totalItems = baseQuery.Count();
            int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            var requests = baseQuery.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            return View(requests);
        }

        [HttpGet]
        public IActionResult CreateHelp()
        {
            if (string.IsNullOrEmpty(User.FindFirstValue(ClaimTypes.NameIdentifier)))
                return RedirectToAction("Login", "Account");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateHelp(HelpRequest model, IFormFile? foto)
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdString))
                return RedirectToAction("Login", "Account");

            int currentUserId = int.Parse(userIdString);

            ModelState.Remove("User");

            if (ModelState.IsValid)
            {
                model.UserId = currentUserId;
                model.CreatedTime = DateTime.Now;

                if (foto != null && foto.Length > 0)
                {
                    if (foto.Length > 2 * 1024 * 1024)
                    {
                        ModelState.AddModelError("", "Yüklenen fotoğraf boyutu 2MB'ı geçemez!");
                        return View(model);
                    }

                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
                    var extension = Path.GetExtension(foto.FileName).ToLowerInvariant();
                    if (!allowedExtensions.Contains(extension))
                    {
                        ModelState.AddModelError("", "Sadece .jpg, .jpeg veya .png formatında resim yükleyebilirsiniz.");
                        return View(model);
                    }
                    using (var stream = foto.OpenReadStream())
                    {
                        byte[] header = new byte[4];
                        stream.Read(header, 0, 4);

                        bool isJpeg = header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF;

                        bool isPng = header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47;

                        if (!isJpeg && !isPng)
                        {
                            ModelState.AddModelError("", "Dosya uzantısı resim yapılmış sahte bir dosya yükleyemezsiniz.");
                            return View(model);
                        }
                    }
                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img/tickets");

                    if (!Directory.Exists(uploadsFolder))
                        Directory.CreateDirectory(uploadsFolder);

                    var uniqueFileName = Guid.NewGuid().ToString() + extension;
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        foto.CopyTo(fileStream);
                    }

                    model.ImagePath = "/img/tickets/" + uniqueFileName;
                }

                _context.HelpRequests.Add(model);
                _context.SaveChanges();

                return RedirectToAction("HelpList");
            }

            return View(model);
        }
        [HttpGet]
        public IActionResult FinancialReport(string? filter, DateTime? startDate, DateTime? endDate, int page = 1)
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdString))
                return RedirectToAction("Login", "Account");

            int currentUserId = int.Parse(userIdString);
            var currentUser = _context.Users.FirstOrDefault(u => u.Id == currentUserId);
            int cycleDay = (currentUser != null && currentUser.SalaryCycleDay > 0) ? currentUser.SalaryCycleDay : 1;
            DateTime today = DateTime.Now;
            int targetYear = today.Year;
            int targetMonth = today.Month;
            if (today.Day < cycleDay)
            {
                var lastMonth = today.AddMonths(-1);
                targetYear = lastMonth.Year;
                targetMonth = lastMonth.Month;
            }
            int daysInTargetMonth = DateTime.DaysInMonth(targetYear, targetMonth);
            int actualCycleDay = cycleDay > daysInTargetMonth ? daysInTargetMonth : cycleDay;
            DateTime currentCycleStart = new DateTime(targetYear, targetMonth, actualCycleDay);
            DateTime queryStartDate = currentCycleStart;
            DateTime queryEndDate = DateTime.Now;
            string selectedFilter = filter ?? "thisMonth";
            if (selectedFilter == "custom" && startDate.HasValue && endDate.HasValue)
            {
                if (startDate.Value > endDate.Value)
                {
                    ViewBag.DateError = "Başlangıç tarihi, bitiş tarihinden sonra olamaz! Lütfen tarih aralığını kontrol ediniz.";
                    queryStartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                    queryEndDate = DateTime.Now;
                    selectedFilter = "thisMonth";
                }
                else
                {
                    queryStartDate = startDate.Value;
                    queryEndDate = endDate.Value.AddDays(1).AddTicks(-1);
                }
            }
            else
            {
                switch (selectedFilter)
                {
                    case "thisMonth":
                        queryStartDate = currentCycleStart;
                        break;
                    case "last3Months":
                        queryStartDate = currentCycleStart.AddMonths(-3);
                        break;
                    case "last6Months":
                        queryStartDate = currentCycleStart.AddMonths(-6);
                        break;
                    case "thisYear":
                        queryStartDate = new DateTime(DateTime.Now.Year, 1, 1);
                        break;
                }
                startDate = null;
                endDate = null;
            }
            var baseQuery = _context.Expenses
                .Include(t => t.Category)
                .Where(t => t.UserId == currentUserId && t.Date >= queryStartDate && t.Date <= queryEndDate)
                .OrderByDescending(t => t.Date);
            var allRecords = baseQuery.ToList();
            int pageSize = 10;
            int totalItems = allRecords.Count();
            int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            var pagedRecords = baseQuery
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalRecordsCount = totalItems;
            var viewModel = new ReportViewModel
            {
                Records = pagedRecords,
                TotalIncome = allRecords.Where(t => t.Category.IsIncome == true).Sum(t => t.Amount),
                TotalExpense = allRecords.Where(t => t.Category.IsIncome == false).Sum(t => t.Amount),
                NetBalance = allRecords.Where(t => t.Category.IsIncome == true).Sum(t => t.Amount) - allRecords.Where(t => t.Category.IsIncome == false).Sum(t => t.Amount),
                SelectedFilter = selectedFilter,
                StartDate = queryStartDate,
                EndDate = queryEndDate
            };
            var chartData = allRecords.Select(r => new
            {
                CategoryName = r.Category.Name,
                IsIncome = r.Category.IsIncome,
                Amount = r.Amount,
                Date = r.Date.ToString("dd MMM yyyy")
            }).ToList();
            ViewBag.ChartDataJson = System.Text.Json.JsonSerializer.Serialize(chartData);
            return View(viewModel);
        }
        [HttpGet]
        public IActionResult Profile()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdString))
            {
                return RedirectToAction("Login", "Account");
            }
            int currentUserId = int.Parse(userIdString);
            var currentUser = _context.Users.FirstOrDefault(u => u.Id == currentUserId);
            if (currentUser == null)
            {
                return NotFound();
            }
            var model = new UserProfileViewModel
            {
                Name = currentUser.Name,
                Surname = currentUser.Surname,
                Gender = currentUser.Gender,
                MaritalStatus = currentUser.MaritalStatus,
                Region = currentUser.Region,
                SalaryCycleDay = currentUser.SalaryCycleDay > 0 ? currentUser.SalaryCycleDay : 1,
                BirthDate = currentUser.BirthDate,
                ProfileImagePath = currentUser.ProfileImagePath,
                IsSoundEnabled = currentUser.IsSoundEnabled
            };
            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Profile(UserProfileViewModel model)
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdString))
            {
                return RedirectToAction("Login", "Account");
            }
            if (ModelState.IsValid)
            {
                if (model.SalaryCycleDay < 1 || model.SalaryCycleDay > 31)
                {
                    ViewBag.ErrorMessage = "Aylık veri döngü günleri ayların 1'i ile 31'i arasında olmalıdır.";
                    return View(model);
                }
                int currentUserId = int.Parse(userIdString);
                var currentUser = _context.Users.FirstOrDefault(u => u.Id == currentUserId);
                if (currentUser != null)
                {
                    if (model.ProfileImage != null && model.ProfileImage.Length > 0)
                    {
                        if (!FileHelper.IsValidImage(model.ProfileImage, out string imgError))
                        {
                            ViewBag.ErrorMessage = imgError;
                            return View(model);
                        }

                        var extension = Path.GetExtension(model.ProfileImage.FileName).ToLowerInvariant();
                        var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "profiles");
                        if (!Directory.Exists(uploadsFolder))
                            Directory.CreateDirectory(uploadsFolder);

                        var uniqueFileName = Guid.NewGuid().ToString() + extension;
                        var filePath = Path.Combine(uploadsFolder, uniqueFileName);
                        using (var fileStream = new FileStream(filePath, FileMode.Create))
                        {
                            model.ProfileImage.CopyTo(fileStream);
                        }
                        currentUser.ProfileImagePath = "/uploads/profiles/" + uniqueFileName;
                    }
                    currentUser.Name = model.Name;
                    currentUser.Surname = model.Surname;
                    currentUser.Gender = model.Gender;
                    currentUser.MaritalStatus = model.MaritalStatus;
                    currentUser.Region = model.Region;
                    currentUser.SalaryCycleDay = model.SalaryCycleDay;
                    currentUser.IsSoundEnabled = model.IsSoundEnabled;
                    _context.SaveChanges();
                    TempData["SuccessMessage"] = "Profil bilgileriniz başarıyla güncellendi.";
                    return RedirectToAction("Index");
                }
            }
            return View(model);
        }
        [HttpGet]
        public IActionResult HelpDetail(int id)
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdString)) return RedirectToAction("Login", "Account");
            int currentUserId = int.Parse(userIdString);
            var request = _context.HelpRequests
                .Include(h => h.Messages)
                .FirstOrDefault(h => h.Id == id && h.UserId == currentUserId);
            if (request == null) return NotFound();
            var unreadMessages = request.Messages.Where(m => m.IsAdminReply && !m.IsRead).ToList();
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
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SendMessage(int requestId, string messageText, IFormFile? foto)
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdString)) return RedirectToAction("Login", "Account");
            int currentUserId = int.Parse(userIdString);

            var request = _context.HelpRequests.FirstOrDefault(h => h.Id == requestId && h.UserId == currentUserId);
            if (request == null || request.IsResolved)
                return BadRequest("Bu sohbet bulunamadı veya mesajlaşmaya kapatılmış.");

            var newMessage = new HelpMessage
            {
                HelpRequestId = requestId,
                UserId = currentUserId,
                MessageText = messageText ?? "",
                IsAdminReply = false,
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
                    TempData["ErrorMessage"] = "Sadece .jpg, .jpeg veya .png formatında resim yükleyebilirsiniz.";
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
                        TempData["ErrorMessage"] = "Dosya uzantısı resim yapılmış sahte bir dosya yükleyemezsiniz.";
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
        [HttpGet]
        public IActionResult CheckNotifications()
        {
            if(User.Identity == null || !User.Identity.IsAuthenticated)
                return Json(new { count = 0, items = new List<object>() });
            bool isAdmin = User.IsInRole("Admin");
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdString))
                return Json(new { count = 0, items = new List<object>() });
            int uid = int.Parse(userIdString);
            var notifs = new List<Dictionary<string, string>>();
            if(isAdmin)
            {
                var newRequests = _context.HelpRequests.Include(r => r.User).Where(r => !r.IsResolved && !r.Messages.Any()).ToList();
                var unreadReplies = _context.HelpMessages.Include(m => m.HelpRequest).ThenInclude(r => r.User).Where(m => !m.IsAdminReply && !m.IsRead && !m.HelpRequest.IsResolved).ToList();
                foreach(var request in newRequests)
                {
                    notifs.Add(new Dictionary<string, string>
                    {
                        {"url", $"/Admin/HelpDetail/{request.Id}"},
                {"sender", request.User.Name + " " + request.User.Surname},
                {"icon", "<i class=\"bi bi-person-circle\"></i>"},
                {"title", request.Title},
                {"text", "🔔 Yeni Destek Talebi (Yanıt Bekliyor)"},
                {"time", request.CreatedTime.ToString("HH:mm")},
                {"rawTime", request.CreatedTime.ToString("o")}
                    });
                }
                foreach(var msg in unreadReplies)
                {
                    notifs.Add(new Dictionary<string, string>
                    {
                        {"url", $"/Admin/HelpDetail/{msg.HelpRequestId}"},
                        {"sender", msg.HelpRequest.User.Name + " " + msg.HelpRequest.User.Surname},
                        {"icon", "<i class=\"bi bi-person-circle\"></i>"},
                        {"title", msg.HelpRequest.Title},
                        {"text", msg.MessageText},
                        {"time", msg.CreatedTime.ToString("HH:mm")},
                        {"rawTime", msg.CreatedTime.ToString("o")}
                    });
                }
            }
            else
            {
                var unreadReplies = _context.HelpMessages.Include(m => m.HelpRequest).Where(m => m.HelpRequest.UserId == uid && m.IsAdminReply && !m.IsRead).ToList();
                foreach (var msg in unreadReplies)
                {
                    notifs.Add(new Dictionary<string, string>
                    {
                        { "url", $"/User/HelpDetail/{msg.HelpRequestId}"},
                        { "sender", "Destek Ekibi"},
                        { "icon", "<i class=\"bi bi-headset\"></i>"},
                        { "title", msg.HelpRequest.Title},
                        { "text", msg.MessageText},
                        { "time", msg.CreatedTime.ToString("HH:mm")},
                        { "rawTime", msg.CreatedTime.ToString("o")}

                     });
                }
            }
            var sortedItems = notifs.OrderByDescending(n => DateTime.Parse(n["rawTime"])).Take(5).ToList();
            return Json(new {count = notifs.Count, items = sortedItems});
        }
    }
}