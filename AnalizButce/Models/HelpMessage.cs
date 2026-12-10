namespace AnalizButce.Models
{
    public class HelpMessage : BaseEntity
    {
        public int HelpRequestId { get; set; }
        public HelpRequest HelpRequest { get; set; } = null!;
        public int UserId { get; set; }
        public User User { get; set; } = null!;
        public string MessageText { get; set; } = string.Empty;
        public bool IsAdminReply { get; set; } = false;
        public string? ImagePath { get; set; }
        public bool IsRead { get; set; } = false;
    }
}
