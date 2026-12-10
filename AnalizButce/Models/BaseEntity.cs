namespace AnalizButce.Models
{
    public abstract class BaseEntity
    {
        public int Id { get; set; }
        public string? IpAddress { get; set; }
        public DateTime ProcessTime { get; set; } = DateTime.Now;
        public DateTime CreatedTime {  get; set; }
        public DateTime? DeleteTime { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
