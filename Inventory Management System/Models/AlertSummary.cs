namespace Inventory_Management_System.Models
{
    public class AlertSummary
    {
        public int TotalAlerts { get; set; }
        public int CriticalAlerts { get; set; }
        public int WarningAlerts { get; set; }
        public int InfoAlerts { get; set; }
        public int OutOfStockCount { get; set; }
        public int LowStockCount { get; set; }
        public int OverstockedCount { get; set; }
        public DateTime GeneratedAt { get; set; }
    }
}