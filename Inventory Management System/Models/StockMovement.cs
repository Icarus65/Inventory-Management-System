using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventory_Management_System.Models
{
    public class StockMovement
    {
        public int Id { get; set; }
        public int ProductId { get; set; }           // Foreign key
        public Product Product { get; set; }         // Navigation property
        public MovementType Type { get; set; }       // Purchase/Sale/Return/Adjustment
        public int Quantity { get; set; }            // + for in, - for out
        public decimal? UnitPrice { get; set; }      // Price at time of movement (optional)
        public DateTime MovementDate { get; set; }
        public string Notes { get; set; }
        public string User { get; set; }             // Who made the change
    }

    public enum MovementType
    {
        Purchase,      // Stock IN from supplier
        Sale,          // Stock OUT to customer
        Return,        // Stock IN from customer
        Adjustment     // Manual correction
    }
}
