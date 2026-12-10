using System;
using System.ComponentModel.DataAnnotations;
namespace AnalizButce.ViewModels
{
    public class RegisterViewModels : IValidatableObject
    {
        public IFormFile? ProfileImage { get; set; }
        public string? ProfileImagePath { get; set; }
        [Required(ErrorMessage = "Ad alanı boş bırakılamaz.")]
        public string Name {  get; set; } = string.Empty;
        [Required(ErrorMessage = "Soyad alanı boş bırakılamaz.")]
        public string Surname {  get; set; } = string.Empty;
        [Required(ErrorMessage = "E-Posta alanı boş bırakılamaz.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
        [RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$", ErrorMessage = "Lütfen geçerli bir e-posta uzantısı (örneğin: @gmail.com, @hotmail.com) kullanın.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Doğum tarihi alanı boş bırakılamaz.")]
        [DataType(DataType.Date)]
        public DateTime BirthDate { get; set; }
        [Required(ErrorMessage = "Cinsiyet seçimi zorunludur.")]
        public string Gender { get; set; } = string.Empty;

        [Required(ErrorMessage = "Medeni durum seçimi zorunludur.")]
        public string MaritalStatus { get; set; } = string.Empty;

        [Required(ErrorMessage = "Bölge seçimi zorunludur.")]
        public string Region { get; set; } = string.Empty;
        [Required(ErrorMessage = "Şifre alanı boş bırakılamaz.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).{8,}$", ErrorMessage = "Şifreniz en az 8 karakter olmalı; en az bir büyük harf, en az bir küçük harf, en az bir rakam ve en az bir özel karater içermelidir.")]

        public string Password {  get; set; } = string.Empty;
        [Required(ErrorMessage = "Şifre tekrar alanı zorunludur.")]
        [Compare("Password", ErrorMessage = "Şifreler birbiriyle uyuşmuyor.")]
        public string ConfirmPassword {  get; set; } = string.Empty;
        public bool IsKvkkAccepted {  get; set; }
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            int age = DateTime.Now.Year - BirthDate.Year;
            if (DateTime.Now.DayOfYear < BirthDate.DayOfYear)
            {
                age--;
            }
            if (age < 15 || age>=80)
            {
                yield return new ValidationResult("Sisteme kayıt olabilmek için en az 15, en çok 80 yaşında olmalısınız.", new[] { nameof(BirthDate) });
            }
        }
    }
}
