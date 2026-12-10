using System;
using System.ComponentModel.DataAnnotations;

namespace AnalizButce.ViewModels
{
    public class ForgotPasswordViewModel
    {
        [Required(ErrorMessage = "E-Posta alanı zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Güvenlik doğrulaması için doğum tarihiniz gereklidir.")]
        [DataType(DataType.Date)]
        public DateTime? BirthDate { get; set; }

        [Required(ErrorMessage = "Yeni şifre alanı zorunludur.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).{8,}$", ErrorMessage = "Şifreniz en az 8 karakter olmalı; büyük harf, küçük harf, sayı ve özel karakter içermelidir.")]
        public string NewPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Yeni şifre tekrar alanı zorunludur.")]
        [Compare("NewPassword", ErrorMessage = "Şifreler birbiriyle uyuşmuyor.")]
        public string ConfirmNewPassword { get; set; } = string.Empty;
    }
}