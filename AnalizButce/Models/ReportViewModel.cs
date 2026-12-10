using System.Transactions;

namespace AnalizButce.Models
{
    public class ReportViewModel
    {
        public List<Expense> Records { get; set; }
        public decimal TotalIncome  { get; set; }
        public decimal TotalExpense { get; set; }
        public decimal NetBalance { get; set; }
        public string SelectedFilter  { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
