namespace AnalizButce.Models
{
    public class UserProfileViewModel
    {
        public IFormFile? ProfileImage { get; set; }
        public string? ProfileImagePath { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public string Gender {  get; set; } = string.Empty;
        public string MaritalStatus { get; set; } = string.Empty;
        public string Region {  get; set; } = string.Empty;
        public int SalaryCycleDay { get; set; }
        public DateTime BirthDate { get; set; }
        public bool IsSoundEnabled { get; set; }
    }
}
