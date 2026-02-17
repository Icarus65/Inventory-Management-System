namespace Inventory_Management_System.Models
{
    public class ProfitReport
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal TotalCost { get; set; }
        public decimal GrossProfit { get; set; }
        public decimal ProfitMarginPercentage { get; set; }
        public DateTime GeneratedAt { get; set; }
    }
}