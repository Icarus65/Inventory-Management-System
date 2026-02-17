namespace Inventory_Management_System.Models
{
    public class InventoryReport
    {
        public int TotalProducts { get; set; }
        public int TotalCategories { get; set; }
        public int TotalSuppliers { get; set; }
        public decimal TotalStockValue { get; set; }
        public int LowStockProducts { get; set; }
        public int OutOfStockProducts { get; set; }
        public int TotalStockQuantity { get; set; }
        public DateTime GeneratedAt { get; set; }
    }
}