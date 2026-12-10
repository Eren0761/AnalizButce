namespace AnalizButce.Models
{
    public class HomeStatsViewModel
    {
        public int TotalUsers { get; set; }
        public decimal TotalIncomeVolume { get; set; }
        public decimal TotalExpenseVolume { get; set; }
        public string ChartDataJson { get; set; } = string.Empty;
    }
}
