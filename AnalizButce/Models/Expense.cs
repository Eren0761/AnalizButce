using System.ComponentModel.DataAnnotations.Schema;

namespace AnalizButce.Models
{
    public class Expense : BaseEntity
    {
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount {  get; set; }
        public string? Description { get; set; } = string.Empty;
        public DateTime Date { get; set; } = DateTime.Now;
        public int UserId {  get; set; }
        public User User { get; set; } = null!;
        public int CategoryId {  get; set; }
        public Category Category { get; set; } = null!;
    }
}
