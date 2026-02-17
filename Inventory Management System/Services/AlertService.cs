using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Inventory_Management_System.Data;
using Inventory_Management_System.Models;
using Microsoft.EntityFrameworkCore;

namespace Inventory_Management_System.Services
{
    internal class AlertService
    {
        private readonly InventoryDbContext _context;

        public AlertService(InventoryDbContext context)
        {
            _context = context;
        }

        // Get all active alerts
        public async Task<List<Alert>> GetAllAlertsAsync()
        {
            var alerts = new List<Alert>();

            alerts.AddRange(await GetLowStockAlertsAsync());
            alerts.AddRange(await GetOutOfStockAlertsAsync());
            alerts.AddRange(await GetOverstockedAlertsAsync());
            alerts.AddRange(await GetNoSupplierAlertsAsync());

            return alerts.OrderByDescending(a => a.Severity).ThenBy(a => a.ProductName).ToList();
        }

        // Get low stock alerts
        private async Task<List<Alert>> GetLowStockAlertsAsync()
        {
            var lowStockProducts = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Where(p => p.CurrentStock > 0 && p.CurrentStock <= p.MinimumStock)
                .ToListAsync();

            return lowStockProducts.Select(p => new Alert
            {
                ProductId = p.Id,
                ProductName = p.Name,
                SKU = p.SKU,
                CategoryName = p.Category?.Name ?? "N/A",
                SupplierName = p.Supplier?.Name ?? "No Supplier",
                CurrentStock = p.CurrentStock,
                MinimumStock = p.MinimumStock,
                AlertType = AlertType.LowStock,
                Severity = AlertSeverity.Warning,
                Message = $"Low stock: {p.Name} (SKU: {p.SKU}) - Current: {p.CurrentStock}, Minimum: {p.MinimumStock}",
                CreatedAt = DateTime.Now
            }).ToList();
        }

        // Get out of stock alerts
        private async Task<List<Alert>> GetOutOfStockAlertsAsync()
        {
            var outOfStockProducts = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Where(p => p.CurrentStock == 0)
                .ToListAsync();

            return outOfStockProducts.Select(p => new Alert
            {
                ProductId = p.Id,
                ProductName = p.Name,
                SKU = p.SKU,
                CategoryName = p.Category?.Name ?? "N/A",
                SupplierName = p.Supplier?.Name ?? "No Supplier",
                CurrentStock = p.CurrentStock,
                MinimumStock = p.MinimumStock,
                AlertType = AlertType.OutOfStock,
                Severity = AlertSeverity.Critical,
                Message = $"OUT OF STOCK: {p.Name} (SKU: {p.SKU}) - Immediate reorder required!",
                CreatedAt = DateTime.Now
            }).ToList();
        }

        // Get overstocked alerts
        private async Task<List<Alert>> GetOverstockedAlertsAsync()
        {
            var overstockedProducts = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Where(p => p.MinimumStock > 0 && p.CurrentStock >= p.MinimumStock * 3)
                .ToListAsync();

            return overstockedProducts.Select(p => new Alert
            {
                ProductId = p.Id,
                ProductName = p.Name,
                SKU = p.SKU,
                CategoryName = p.Category?.Name ?? "N/A",
                SupplierName = p.Supplier?.Name ?? "No Supplier",
                CurrentStock = p.CurrentStock,
                MinimumStock = p.MinimumStock,
                AlertType = AlertType.Overstocked,
                Severity = AlertSeverity.Info,
                Message = $"Overstocked: {p.Name} (SKU: {p.SKU}) - Current: {p.CurrentStock}, Minimum: {p.MinimumStock}",
                CreatedAt = DateTime.Now
            }).ToList();
        }

        // Get alerts for products without suppliers
        private async Task<List<Alert>> GetNoSupplierAlertsAsync()
        {
            var productsWithoutSupplier = await _context.Products
                .Include(p => p.Category)
                .Where(p => p.SupplierId == null && p.CurrentStock <= p.MinimumStock)
                .ToListAsync();

            return productsWithoutSupplier.Select(p => new Alert
            {
                ProductId = p.Id,
                ProductName = p.Name,
                SKU = p.SKU,
                CategoryName = p.Category?.Name ?? "N/A",
                SupplierName = "No Supplier",
                CurrentStock = p.CurrentStock,
                MinimumStock = p.MinimumStock,
                AlertType = AlertType.NoSupplier,
                Severity = AlertSeverity.Warning,
                Message = $"No supplier assigned: {p.Name} (SKU: {p.SKU}) - Cannot reorder!",
                CreatedAt = DateTime.Now
            }).ToList();
        }

        // Get alerts by severity
        public async Task<List<Alert>> GetAlertsBySeverityAsync(AlertSeverity severity)
        {
            var alerts = await GetAllAlertsAsync();
            return alerts.Where(a => a.Severity == severity).ToList();
        }

        // Get alert summary
        public async Task<AlertSummary> GetAlertSummaryAsync()
        {
            var allAlerts = await GetAllAlertsAsync();

            return new AlertSummary
            {
                TotalAlerts = allAlerts.Count,
                CriticalAlerts = allAlerts.Count(a => a.Severity == AlertSeverity.Critical),
                WarningAlerts = allAlerts.Count(a => a.Severity == AlertSeverity.Warning),
                InfoAlerts = allAlerts.Count(a => a.Severity == AlertSeverity.Info),
                OutOfStockCount = allAlerts.Count(a => a.AlertType == AlertType.OutOfStock),
                LowStockCount = allAlerts.Count(a => a.AlertType == AlertType.LowStock),
                OverstockedCount = allAlerts.Count(a => a.AlertType == AlertType.Overstocked),
                GeneratedAt = DateTime.Now
            };
        }

            // Get products needing reorder grouped by supplier
        public async Task<Dictionary<string, List<Product>>> GetReorderListBySupplierAsync()
        {
            var lowStockProducts = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Where(p => p.CurrentStock <= p.MinimumStock)
                .ToListAsync();

            return lowStockProducts
                .GroupBy(p => p.Supplier?.Name ?? "No Supplier")
                .ToDictionary(g => g.Key, g => g.ToList());
        }
    }
}
