namespace Inventory_Management_System.Models
{
    public class Alert
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string SKU { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string SupplierName { get; set; } = string.Empty;
        public int CurrentStock { get; set; }
        public int MinimumStock { get; set; }
        public AlertType AlertType { get; set; }
        public AlertSeverity Severity { get; set; }
        public string Message { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public string? StockStatus { get; internal set; }
    }

    public enum AlertType
    {
        LowStock,
        OutOfStock,
        Overstocked,
        NoSupplier
    }

    public enum AlertSeverity
    {
        Info,
        Warning,
        Critical
    }
}