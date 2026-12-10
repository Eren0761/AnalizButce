using System.ComponentModel.DataAnnotations;
namespace AnalizButce.ViewModels
{
    public class LoginViewModels
    {
        [Required(ErrorMessage = "E-Posta alanı boş bırakılamaz.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
        public string Email { get; set; } = string.Empty;
        [Required(ErrorMessage = "Şifre alanı boş bırakılamaz.")]
        public string Password { get; set; } = string.Empty;
    }
}
