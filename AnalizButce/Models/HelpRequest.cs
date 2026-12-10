namespace AnalizButce.Models
{
    public class HelpRequest : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int UserId { get; set; }
        public User User { get; set; } = null!;
        public bool IsResolved { get; set; } = false;
        public string? AdminResponse { get; set; }
        public DateTime? ResolvedAt { get; set; }
        public string? ImagePath { get; set; }
        public ICollection<HelpMessage> Messages { get; set; } = new List<HelpMessage>();
    }
}
