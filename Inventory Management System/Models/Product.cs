namespace Inventory_Management_System.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string SKU { get; set; }              // Unique product code
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int CurrentStock { get; set; }        // Current quantity in stock
        public int MinimumStock { get; set; }        // Reorder level
        public int CategoryId { get; set; }          // Foreign key
        public Category Category { get; set; }       // Navigation property
        public int? SupplierId { get; set; }         // Foreign key (nullable)
        public Supplier Supplier { get; set; }       // Navigation property
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // Navigation: movements related to this product
        public List<StockMovement> StockMovements { get; set; }
    }
}