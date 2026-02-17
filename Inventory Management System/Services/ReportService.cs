using Inventory_Management_System.Data;
using Inventory_Management_System.Models;
using Microsoft.EntityFrameworkCore;

namespace Inventory_Management_System.Services
{
    internal class ReportService
    {
        private readonly InventoryDbContext _context;

        public ReportService(InventoryDbContext context)
        {
            _context = context;
        }

        public async Task<InventoryReport> GenerateInventorySummaryReportAsync()
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .ToListAsync();

            return new InventoryReport
            {
                TotalProducts = products.Count,
                TotalCategories = await _context.Categories.CountAsync(),
                TotalSuppliers = await _context.Suppliers.CountAsync(),
                TotalStockValue = products.Sum(p => p.CurrentStock * p.Price),
                LowStockProducts = products.Count(p => p.CurrentStock > 0 && p.CurrentStock <= p.MinimumStock),
                OutOfStockProducts = products.Count(p => p.CurrentStock == 0),
                TotalStockQuantity = products.Sum(p => p.CurrentStock),
                GeneratedAt = DateTime.Now
            };
        }

        public async Task<List<ProductStockReport>> GenerateLowStockReportAsync()
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Where(p => p.CurrentStock > 0 && p.CurrentStock <= p.MinimumStock)
                .ToListAsync();

            return products.Select(p => new ProductStockReport
            {
                ProductId = p.Id,
                SKU = p.SKU,
                ProductName = p.Name,
                CategoryName = p.Category?.Name ?? "N/A",
                SupplierName = p.Supplier?.Name ?? "No Supplier",
                CurrentStock = p.CurrentStock,
                MinimumStock = p.MinimumStock,
                Price = p.Price,
                StockValue = p.CurrentStock * p.Price,
                StockStatus = "Low Stock",
                ReorderQuantity = Math.Max(0, (p.MinimumStock * 2) - p.CurrentStock)
            }).OrderBy(p => p.CurrentStock).ToList();
        }

        public async Task<SalesReport> GenerateSalesReportAsync(DateTime? startDate = null, DateTime? endDate = null)
        {
            var query = _context.StockMovements
                .Where(sm => sm.Type == MovementType.Sale);

            if (startDate.HasValue)
                query = query.Where(sm => sm.MovementDate >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(sm => sm.MovementDate <= endDate.Value);

            var sales = await query.ToListAsync();

            return new SalesReport
            {
                StartDate = startDate,
                EndDate = endDate,
                TotalSales = sales.Count,
                TotalQuantitySold = sales.Sum(s => s.Quantity),
                TotalRevenue = sales.Where(s => s.UnitPrice.HasValue).Sum(s => s.Quantity * s.UnitPrice!.Value),
                AverageOrderValue = sales.Where(s => s.UnitPrice.HasValue).Any()
                    ? sales.Where(s => s.UnitPrice.HasValue).Average(s => s.Quantity * s.UnitPrice!.Value)
                    : 0,
                GeneratedAt = DateTime.Now
            };
        }

        public async Task<ProfitReport> GenerateProfitReportAsync(DateTime? startDate = null, DateTime? endDate = null)
        {
            var salesQuery = _context.StockMovements.Where(sm => sm.Type == MovementType.Sale);
            var purchaseQuery = _context.StockMovements.Where(sm => sm.Type == MovementType.Purchase);

            if (startDate.HasValue)
            {
                salesQuery = salesQuery.Where(sm => sm.MovementDate >= startDate.Value);
                purchaseQuery = purchaseQuery.Where(sm => sm.MovementDate >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                salesQuery = salesQuery.Where(sm => sm.MovementDate <= endDate.Value);
                purchaseQuery = purchaseQuery.Where(sm => sm.MovementDate <= endDate.Value);
            }

            var sales = await salesQuery.ToListAsync();
            var purchases = await purchaseQuery.ToListAsync();

            var totalRevenue = sales.Where(s => s.UnitPrice.HasValue).Sum(s => s.Quantity * s.UnitPrice!.Value);
            var totalCost = purchases.Where(p => p.UnitPrice.HasValue).Sum(p => p.Quantity * p.UnitPrice!.Value);
            var grossProfit = totalRevenue - totalCost;

            return new ProfitReport
            {
                StartDate = startDate,
                EndDate = endDate,
                TotalRevenue = totalRevenue,
                TotalCost = totalCost,
                GrossProfit = grossProfit,
                ProfitMarginPercentage = totalRevenue > 0 ? (grossProfit / totalRevenue) * 100 : 0,
                GeneratedAt = DateTime.Now
            };
        }
    }
}
