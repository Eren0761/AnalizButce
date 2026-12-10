namespace AnalizButce.Models
{
    public class Category : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public bool IsIncome {  get; set; }
        public ICollection<Expense> Expenses { get; set; } = new List<Expense>();
    }
}
