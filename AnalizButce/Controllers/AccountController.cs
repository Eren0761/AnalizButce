using AnalizButce.Data;
using AnalizButce.Helpers;
using AnalizButce.Models;
using AnalizButce.ViewModels;
using DocumentFormat.OpenXml.Drawing.Charts;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlTypes;
using System.Security.Claims;
using System.Text.Json;

namespace AnalizButce.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;
        public AccountController(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(RegisterViewModels model)
        {
            ModelState.Remove("ProfileImage");
            ModelState.Remove("ProfileImagePath");

            if (ModelState.IsValid)
            {
                if (!model.IsKvkkAccepted)
                {
                    ModelState.AddModelError("IsKvkkAccepted", "Kayıt olabilmek için KVKK metnini onaylamalısınız.");
                    return View(model);
                }
                bool isUserExist = _context.Users.Any(u => u.Email == model.Email);
                if (isUserExist)
                {
                    ModelState.AddModelError("Email", "Bu e-posta adresi kullanılıyor.");
                    return View(model);
                }
                if (model.ProfileImage != null && model.ProfileImage.Length > 0)
                {
                    if (!FileHelper.IsValidImage(model.ProfileImage, out string imgError))
                    {
                        ModelState.AddModelError("ProfileImage", imgError);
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
                    model.ProfileImagePath = "/uploads/profiles/" + uniqueFileName;
                }

                model.ProfileImage = null;

                Random rnd = new Random();
                string verificationCode = rnd.Next(100000, 999999).ToString();
                string senderEmail = _configuration["EmailSettings:SenderEmail"] ?? "";
                string senderPassword = _configuration["EmailSettings:SenderPassword"] ?? "";
                bool isEmailSent = EmailHelper.SendVerificationCode(model.Email, verificationCode, senderEmail, senderPassword);
                if (isEmailSent)
                {
                    TempData["VerificationCode"] = verificationCode;
                    TempData["PendingUser"] = JsonSerializer.Serialize(model);
                    return RedirectToAction("VerifyCode", "Account");
                }
                else
                {
                    ModelState.AddModelError("", "Doğrulama e-postası gönderilirken bir hata oluştu. Lütfen mail adresinizi kontrol edip tekrar deneyin.");
                    return View(model);
                }
            }
            return View(model);
        }
        [HttpGet]
        public IActionResult VerifyCode()
        {
            if (TempData["PendingUser"] == null)
            {
                return RedirectToAction("Register");
            }
            TempData.Keep("VerificationCode");
            TempData.Keep("PendingUser");
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult VerifyCode(string code)
        {
            string? savedCode = TempData["VerificationCode"]?.ToString();
            string? pendingUserJson = TempData["PendingUser"]?.ToString();
            if(savedCode == null || pendingUserJson == null)
            {
                TempData["ErrorMessage"] = "Oturum süresi doldu. Lütfen tekrar kayıt olun.";
                return RedirectToAction("Register");
            }
            if(code == savedCode)
            {
                var model = JsonSerializer.Deserialize<RegisterViewModels>(pendingUserJson);
                var userIpAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Bilinmiyor";

                User newUser = new User
                {
                    Name = model.Name,
                    Surname = model.Surname,
                    Email = model.Email,
                    Password = PasswordHelper.HashPassword(model.Password),
                    ProfileImagePath = model.ProfileImagePath,
                    BirthDate = model.BirthDate,
                    Gender = model.Gender,
                    MaritalStatus = model.MaritalStatus,
                    Region = model.Region,
                    Role = "User",
                    CreatedTime = DateTime.Now,
                    ProcessTime = DateTime.Now,
                    IsActive = true,
                    IpAddress = userIpAddress,
                    IsKvkkAccepted = model.IsKvkkAccepted
                };
                _context.Users.Add(newUser);
                _context.SaveChanges();
                TempData.Remove("VerificationCode");
                TempData.Remove("PendingUser");
                TempData["SuccessMessage"] = "Kayıt işlemi başarıyla tamamlandı! Giriş yapabilirsiniz.";
                return RedirectToAction("Login", "Account");
            }
            else
            {
                TempData.Keep("VerificationCode");
                TempData.Keep("PendingUser");
                ModelState.AddModelError("", "Girdiğiniz doğrulama kodu hatalı.");
                return View();
            }
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult>  Login(LoginViewModels model)
        {
            if (ModelState.IsValid)
            {
                string hashedPassword = PasswordHelper.HashPassword(model.Password);
                var user = _context.Users.FirstOrDefault(u => u.Email == model.Email && u.Password == hashedPassword);
                if (user != null)
                {
                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                        new Claim(ClaimTypes.Name, user.Name),
                        new Claim(ClaimTypes.Email, user.Email),
                        new Claim(ClaimTypes.Role, user.Role)
                    };
                    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    var principal = new ClaimsPrincipal(identity);
                    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
                    if(!string.IsNullOrEmpty(user.PendingEmail))
                    {
                        Random rnd = new Random();
                        string verificationCode = rnd.Next(100000, 999999).ToString();
                        string senderEmail = _configuration["EmailSettings:SenderEmail"] ?? "";
                        string senderPassword = _configuration["EmailSettings:SenderPassword"] ?? "";
                        bool isEmailSent = EmailHelper.SendVerificationCode(user.PendingEmail, verificationCode, senderEmail, senderPassword, "PendingEmail");
                        if (isEmailSent)
                        {
                            TempData["PendingEmailVerificationCode"] = verificationCode;
                            TempData["PendingEmailAddress"] = user.PendingEmail;
                            return RedirectToAction("VerifyPendingEmail", "Account");
                        }
                    }

                    if (user.Role == "Admin")
                    {
                        return RedirectToAction("Index", "Admin");
                    }
                    else
                    {
                        return RedirectToAction("Index", "User");
                    }
                }
                else
                {
                    ModelState.AddModelError("", "E-posta veya şifre hatalı.");
                }
            }
            return View(model);
        }
        [HttpGet]
        public async Task<IActionResult>Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            TempData.Clear();
            return RedirectToAction("Login", "Account");
        }
        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ForgotPassword(ForgotPasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = _context.Users.FirstOrDefault(u => u.Email == model.Email && u.BirthDate.Date == model.BirthDate.Value.Date);

                if (user != null)
                {
                    string hashedNewPassword = PasswordHelper.HashPassword(model.NewPassword);

                    if (user.Password == hashedNewPassword)
                    {
                        ModelState.AddModelError("NewPassword", "Yeni şifreniz eski şifrenizle aynı olamaz. Lütfen farklı bir şifre belirleyin.");
                        return View(model);
                    }
                    Random rnd = new Random();
                    string verificationCode = rnd.Next(100000, 999999).ToString();
                    string senderEmail = _configuration["EmailSettings:SenderEmail"] ?? "";
                    string senderPassword = _configuration["EmailSettings:SenderPassword"] ?? "";
                    bool isEmailSent = EmailHelper.SendVerificationCode(model.Email, verificationCode, senderEmail, senderPassword, "ForgotPassword");
                    if (isEmailSent)
                    {
                        TempData["ResetVerificationCode"] = verificationCode;
                        TempData["PendingResetUserEmail"] = model.Email;
                        TempData["PendingNewPassword"] = hashedNewPassword;
                        return RedirectToAction("VerifyForgotPasswordCode", "Account");
                    }
                    else
                    {
                        ModelState.AddModelError("", "Doğrulama e-postası gönderilirken bir hata oluştu.");
                        return View(model);
                    }
                }
                else
                {
                    ModelState.AddModelError("", "Girdiğiniz e-posta adresi veya doğum tarihi sistemdeki kayıtlarla eşleşmiyor.");
                }
            }
            return View(model);
        }
        [HttpGet]
        public IActionResult VerifyForgotPasswordCode()
        {
            if (TempData["PendingResetUserEmail"] == null)
            {
                return RedirectToAction("ForgotPassword");
            }
            TempData.Keep("ResetVerificationCode");
            TempData.Keep("PendingResetUserEmail");
            TempData.Keep("PendingNewPassword");
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult VerifyForgotPasswordCode(string code)
        {
            string? savedCode = TempData["ResetVerificationCode"]?.ToString();
            string? userEmail = TempData["PendingResetUserEmail"]?.ToString();
            string? newPassword = TempData["PendingNewPassword"]?.ToString();
            if(savedCode == null || userEmail == null || newPassword == null)
            {
                TempData["ErrorMessage"] = "Oturum süresi doldu. Lütfen tekrar şifre sıfırlama talebinde bulunun.";
                return RedirectToAction("ForgotPassword");
            }
            if(code == savedCode)
            {
                var user = _context.Users.FirstOrDefault(u => u.Email == userEmail);
                if(user != null)
                {
                    user.Password = newPassword;
                    _context.SaveChanges();
                    TempData.Remove("ResetVerificationCode");
                    TempData.Remove("PendingResetUserEmail");
                    TempData.Remove("PendingNewPassword");
                    TempData["SuccessMessage"] = "Şifreniz başarıyla değiştirildi! Yeni şifrenizle giriş yapabilirsiniz.";
                    return RedirectToAction("Login", "Account");
                }
                return RedirectToAction("ForgotPassword");
            }
            else
            {
                TempData.Keep("ResetVerificationCode");
                TempData.Keep("PendingResetUserEmail");
                TempData.Keep("PendingNewPassword");
                ModelState.AddModelError("", "Girdiğiniz doğrulama kodu hatalı.");
                return View();
            }
        }
        [HttpGet]
        public IActionResult VerifyPendingEmail()
        {
            if (TempData["PendingEmailAddress"] == null)
            {
                return RedirectToAction("Index", "User");
            }
            TempData.Keep("PendingEmailVerificationCode");
            TempData.Keep("PendingEmailAddress");
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult VerifyPendingEmail(string code)
        {
            string? savedCode = TempData["PendingEmailVerificationCode"]?.ToString();
            string? pendingEmail = TempData["PendingEmailAddress"]?.ToString();
            if(savedCode == null || pendingEmail == null)
            {
                TempData["ErrorMessage"] = "Oturum süresi doldu. Lütfen tekrar giriş yapın.";
                return RedirectToAction("Login");
            }
            if(code == savedCode)
            {
                var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (userIdString != null)
                {
                    int userId = int.Parse(userIdString);
                    var user = _context.Users.Find(userId);
                    if(user != null)
                    {
                        user.Email = pendingEmail;
                        user.PendingEmail = null;
                        _context.SaveChanges();
                        TempData.Remove("PendingEmailVerificationCode");
                        TempData.Remove("PendingEmailAddress");
                        TempData["SuccessMessage"] = "E-posta adresiniz başarıyla güncellendi.";
                        return RedirectToAction("Index", user.Role == "Admin" ? "Admin" : "User");
                    }
                }
                return RedirectToAction("Login");
            }
            TempData.Keep("PendingEmailVerificationCode");
            TempData.Keep("PendingEmailAddress");
            ModelState.AddModelError("", "Girdiğiniz doğrulama kodu hatalı.");
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CancelPendingEmail()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if(userIdString != null)
            {
                int userId = int.Parse(userIdString);
                var user = _context.Users.Find(userId);
                if(user != null)
                {
                    user.PendingEmail = null;
                    _context.SaveChanges();
                    TempData["SuccessMessage"] = "E-posta güncelleme işlemi iptal edildi. Eski e-postanızla devam ediyorsunuz.";
                }
            }
            return RedirectToAction("Index", "User");
        }
    }
}
