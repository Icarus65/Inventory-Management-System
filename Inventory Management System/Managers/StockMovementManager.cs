using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventory_Management_System.Data;
using Inventory_Management_System.Models;
using Microsoft.EntityFrameworkCore;

namespace Inventory_Management_System.Managers
{
    internal class StockMovementManager
    {
        private readonly InventoryDbContext _context;

        public StockMovementManager(InventoryDbContext context)
        {
            _context = context;
        }

        // Get all stock movements
        public async Task<List<StockMovement>> GetAllMovementsAsync()
        {
            return await _context.StockMovements
                .Include(sm => sm.Product)
                    .ThenInclude(p => p.Category)
                .OrderByDescending(sm => sm.MovementDate)
                .ToListAsync();
        }

        // Get all stock movements (synchronous)
        public List<StockMovement> GetAllMovements()
        {
            return _context.StockMovements
                .Include(sm => sm.Product)
                    .ThenInclude(p => p.Category)
                .OrderByDescending(sm => sm.MovementDate)
                .ToList();
        }

        // Get movement by ID
        public async Task<StockMovement?> GetMovementByIdAsync(int id)
        {
            return await _context.StockMovements
                .Include(sm => sm.Product)
                    .ThenInclude(p => p.Category)
                .FirstOrDefaultAsync(sm => sm.Id == id);
        }

        // Get movement by ID (synchronous)
        public StockMovement? GetMovementById(int id)
        {
            return _context.StockMovements
                .Include(sm => sm.Product)
                    .ThenInclude(p => p.Category)
                .FirstOrDefault(sm => sm.Id == id);
        }

        // Add stock movement and update product stock
        public async Task<bool> AddMovementAsync(StockMovement movement)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var product = await _context.Products.FindAsync(movement.ProductId);
                if (product == null)
                {
                    return false;
                }

                // Set movement date if not provided
                if (movement.MovementDate == default)
                {
                    movement.MovementDate = DateTime.Now;
                }

                // Calculate stock change based on movement type
                int stockChange = CalculateStockChange(movement.Type, movement.Quantity);

                // Check if we have enough stock for outgoing movements
                if (stockChange < 0 && product.CurrentStock + stockChange < 0)
                {
                    return false; // Insufficient stock
                }

                // Add the movement
                _context.StockMovements.Add(movement);

                // Update product stock
                product.CurrentStock += stockChange;
                product.UpdatedAt = DateTime.Now;

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                return false;
            }
        }

        // Add stock movement and update product stock (synchronous)
        public bool AddMovement(StockMovement movement)
        {
            using var transaction = _context.Database.BeginTransaction();
            try
            {
                var product = _context.Products.Find(movement.ProductId);
                if (product == null)
                {
                    return false;
                }

                // Set movement date if not provided
                if (movement.MovementDate == default)
                {
                    movement.MovementDate = DateTime.Now;
                }

                // Calculate stock change based on movement type
                int stockChange = CalculateStockChange(movement.Type, movement.Quantity);

                // Check if we have enough stock for outgoing movements
                if (stockChange < 0 && product.CurrentStock + stockChange < 0)
                {
                    return false; // Insufficient stock
                }

                // Add the movement
                _context.StockMovements.Add(movement);

                // Update product stock
                product.CurrentStock += stockChange;
                product.UpdatedAt = DateTime.Now;

                _context.SaveChanges();
                transaction.Commit();
                return true;
            }
            catch
            {
                transaction.Rollback();
                return false;
            }
        }

        // Record purchase (stock IN)
        public async Task<bool> RecordPurchaseAsync(int productId, int quantity, decimal? unitPrice, string notes, string user)
        {
            var movement = new StockMovement
            {
                ProductId = productId,
                Type = MovementType.Purchase,
                Quantity = Math.Abs(quantity),
                UnitPrice = unitPrice,
                MovementDate = DateTime.Now,
                Notes = notes ?? "Stock purchase",
                User = user
            };

            return await AddMovementAsync(movement);
        }

        // Record purchase (synchronous)
        public bool RecordPurchase(int productId, int quantity, decimal? unitPrice, string notes, string user)
        {
            var movement = new StockMovement
            {
                ProductId = productId,
                Type = MovementType.Purchase,
                Quantity = Math.Abs(quantity),
                UnitPrice = unitPrice,
                MovementDate = DateTime.Now,
                Notes = notes ?? "Stock purchase",
                User = user
            };

            return AddMovement(movement);
        }

        // Record sale (stock OUT)
        public async Task<bool> RecordSaleAsync(int productId, int quantity, decimal? unitPrice, string notes, string user)
        {
            var movement = new StockMovement
            {
                ProductId = productId,
                Type = MovementType.Sale,
                Quantity = Math.Abs(quantity),
                UnitPrice = unitPrice,
                MovementDate = DateTime.Now,
                Notes = notes ?? "Stock sale",
                User = user
            };

            return await AddMovementAsync(movement);
        }

        // Record sale (synchronous)
        public bool RecordSale(int productId, int quantity, decimal? unitPrice, string notes, string user)
        {
            var movement = new StockMovement
            {
                ProductId = productId,
                Type = MovementType.Sale,
                Quantity = Math.Abs(quantity),
                UnitPrice = unitPrice,
                MovementDate = DateTime.Now,
                Notes = notes ?? "Stock sale",
                User = user
            };

            return AddMovement(movement);
        }

        // Record return (stock IN from customer)
        public async Task<bool> RecordReturnAsync(int productId, int quantity, decimal? unitPrice, string notes, string user)
        {
            var movement = new StockMovement
            {
                ProductId = productId,
                Type = MovementType.Return,
                Quantity = Math.Abs(quantity),
                UnitPrice = unitPrice,
                MovementDate = DateTime.Now,
                Notes = notes ?? "Stock return",
                User = user
            };

            return await AddMovementAsync(movement);
        }

        // Record return (synchronous)
        public bool RecordReturn(int productId, int quantity, decimal? unitPrice, string notes, string user)
        {
            var movement = new StockMovement
            {
                ProductId = productId,
                Type = MovementType.Return,
                Quantity = Math.Abs(quantity),
                UnitPrice = unitPrice,
                MovementDate = DateTime.Now,
                Notes = notes ?? "Stock return",
                User = user
            };

            return AddMovement(movement);
        }

        // Record adjustment (manual stock correction)
        public async Task<bool> RecordAdjustmentAsync(int productId, int quantity, string notes, string user)
        {
            var movement = new StockMovement
            {
                ProductId = productId,
                Type = MovementType.Adjustment,
                Quantity = quantity, // Can be positive or negative
                UnitPrice = null,
                MovementDate = DateTime.Now,
                Notes = notes ?? "Stock adjustment",
                User = user
            };

            return await AddMovementAsync(movement);
        }

        // Record adjustment (synchronous)
        public bool RecordAdjustment(int productId, int quantity, string notes, string user)
        {
            var movement = new StockMovement
            {
                ProductId = productId,
                Type = MovementType.Adjustment,
                Quantity = quantity, // Can be positive or negative
                UnitPrice = null,
                MovementDate = DateTime.Now,
                Notes = notes ?? "Stock adjustment",
                User = user
            };

            return AddMovement(movement);
        }

        // Get movements by product
        public async Task<List<StockMovement>> GetMovementsByProductAsync(int productId)
        {
            return await _context.StockMovements
                .Include(sm => sm.Product)
                .Where(sm => sm.ProductId == productId)
                .OrderByDescending(sm => sm.MovementDate)
                .ToListAsync();
        }

        // Get movements by product (synchronous)
        public List<StockMovement> GetMovementsByProduct(int productId)
        {
            return _context.StockMovements
                .Include(sm => sm.Product)
                .Where(sm => sm.ProductId == productId)
                .OrderByDescending(sm => sm.MovementDate)
                .ToList();
        }

        // Get movements by type
        public async Task<List<StockMovement>> GetMovementsByTypeAsync(MovementType type)
        {
            return await _context.StockMovements
                .Include(sm => sm.Product)
                    .ThenInclude(p => p.Category)
                .Where(sm => sm.Type == type)
                .OrderByDescending(sm => sm.MovementDate)
                .ToListAsync();
        }

        // Get movements by type (synchronous)
        public List<StockMovement> GetMovementsByType(MovementType type)
        {
            return _context.StockMovements
                .Include(sm => sm.Product)
                    .ThenInclude(p => p.Category)
                .Where(sm => sm.Type == type)
                .OrderByDescending(sm => sm.MovementDate)
                .ToList();
        }

        // Get movements by date range
        public async Task<List<StockMovement>> GetMovementsByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _context.StockMovements
                .Include(sm => sm.Product)
                    .ThenInclude(p => p.Category)
                .Where(sm => sm.MovementDate >= startDate && sm.MovementDate <= endDate)
                .OrderByDescending(sm => sm.MovementDate)
                .ToListAsync();
        }

        // Get movements by date range (synchronous)
        public List<StockMovement> GetMovementsByDateRange(DateTime startDate, DateTime endDate)
        {
            return _context.StockMovements
                .Include(sm => sm.Product)
                    .ThenInclude(p => p.Category)
                .Where(sm => sm.MovementDate >= startDate && sm.MovementDate <= endDate)
                .OrderByDescending(sm => sm.MovementDate)
                .ToList();
        }

        // Get movements by user
        public async Task<List<StockMovement>> GetMovementsByUserAsync(string user)
        {
            return await _context.StockMovements
                .Include(sm => sm.Product)
                    .ThenInclude(p => p.Category)
                .Where(sm => sm.User == user)
                .OrderByDescending(sm => sm.MovementDate)
                .ToListAsync();
        }

        // Get movements by user (synchronous)
        public List<StockMovement> GetMovementsByUser(string user)
        {
            return _context.StockMovements
                .Include(sm => sm.Product)
                    .ThenInclude(p => p.Category)
                .Where(sm => sm.User == user)
                .OrderByDescending(sm => sm.MovementDate)
                .ToList();
        }

        // Get recent movements
        public async Task<List<StockMovement>> GetRecentMovementsAsync(int count = 20)
        {
            return await _context.StockMovements
                .Include(sm => sm.Product)
                    .ThenInclude(p => p.Category)
                .OrderByDescending(sm => sm.MovementDate)
                .Take(count)
                .ToListAsync();
        }

        // Get recent movements (synchronous)
        public List<StockMovement> GetRecentMovements(int count = 20)
        {
            return _context.StockMovements
                .Include(sm => sm.Product)
                    .ThenInclude(p => p.Category)
                .OrderByDescending(sm => sm.MovementDate)
                .Take(count)
                .ToList();
        }

        // Get today's movements
        public async Task<List<StockMovement>> GetTodaysMovementsAsync()
        {
            var today = DateTime.Today;
            var tomorrow = today.AddDays(1);

            return await _context.StockMovements
                .Include(sm => sm.Product)
                    .ThenInclude(p => p.Category)
                .Where(sm => sm.MovementDate >= today && sm.MovementDate < tomorrow)
                .OrderByDescending(sm => sm.MovementDate)
                .ToListAsync();
        }

        // Get today's movements (synchronous)
        public List<StockMovement> GetTodaysMovements()
        {
            var today = DateTime.Today;
            var tomorrow = today.AddDays(1);

            return _context.StockMovements
                .Include(sm => sm.Product)
                    .ThenInclude(p => p.Category)
                .Where(sm => sm.MovementDate >= today && sm.MovementDate < tomorrow)
                .OrderByDescending(sm => sm.MovementDate)
                .ToList();
        }

        // Get total movements count
        public async Task<int> GetMovementCountAsync()
        {
            return await _context.StockMovements.CountAsync();
        }

        // Get total movements count (synchronous)
        public int GetMovementCount()
        {
            return _context.StockMovements.Count();
        }

        // Get total value of purchases
        public async Task<decimal> GetTotalPurchaseValueAsync(DateTime? startDate = null, DateTime? endDate = null)
        {
            var query = _context.StockMovements
                .Where(sm => sm.Type == MovementType.Purchase && sm.UnitPrice.HasValue);

            if (startDate.HasValue)
                query = query.Where(sm => sm.MovementDate >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(sm => sm.MovementDate <= endDate.Value);

            return await query.SumAsync(sm => sm.Quantity * sm.UnitPrice!.Value);
        }

        // Get total value of purchases (synchronous)
        public decimal GetTotalPurchaseValue(DateTime? startDate = null, DateTime? endDate = null)
        {
            var query = _context.StockMovements
                .Where(sm => sm.Type == MovementType.Purchase && sm.UnitPrice.HasValue);

            if (startDate.HasValue)
                query = query.Where(sm => sm.MovementDate >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(sm => sm.MovementDate <= endDate.Value);

            return query.Sum(sm => sm.Quantity * sm.UnitPrice!.Value);
        }

        // Get total value of sales
        public async Task<decimal> GetTotalSalesValueAsync(DateTime? startDate = null, DateTime? endDate = null)
        {
            var query = _context.StockMovements
                .Where(sm => sm.Type == MovementType.Sale && sm.UnitPrice.HasValue);

            if (startDate.HasValue)
                query = query.Where(sm => sm.MovementDate >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(sm => sm.MovementDate <= endDate.Value);

            return await query.SumAsync(sm => sm.Quantity * sm.UnitPrice!.Value);
        }

        // Get total value of sales (synchronous)
        public decimal GetTotalSalesValue(DateTime? startDate = null, DateTime? endDate = null)
        {
            var query = _context.StockMovements
                .Where(sm => sm.Type == MovementType.Sale && sm.UnitPrice.HasValue);

            if (startDate.HasValue)
                query = query.Where(sm => sm.MovementDate >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(sm => sm.MovementDate <= endDate.Value);

            return query.Sum(sm => sm.Quantity * sm.UnitPrice!.Value);
        }

        // Delete movement (use with caution - should reverse stock changes)
        public async Task<bool> DeleteMovementAsync(int id)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var movement = await _context.StockMovements
                    .Include(sm => sm.Product)
                    .FirstOrDefaultAsync(sm => sm.Id == id);

                if (movement == null)
                {
                    return false;
                }

                // Reverse the stock change
                int stockChange = CalculateStockChange(movement.Type, movement.Quantity);
                movement.Product.CurrentStock -= stockChange;
                movement.Product.UpdatedAt = DateTime.Now;

                _context.StockMovements.Remove(movement);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                return false;
            }
        }

        // Delete movement (synchronous)
        public bool DeleteMovement(int id)
        {
            using var transaction = _context.Database.BeginTransaction();
            try
            {
                var movement = _context.StockMovements
                    .Include(sm => sm.Product)
                    .FirstOrDefault(sm => sm.Id == id);

                if (movement == null)
                {
                    return false;
                }

                // Reverse the stock change
                int stockChange = CalculateStockChange(movement.Type, movement.Quantity);
                movement.Product.CurrentStock -= stockChange;
                movement.Product.UpdatedAt = DateTime.Now;

                _context.StockMovements.Remove(movement);
                _context.SaveChanges();
                transaction.Commit();
                return true;
            }
            catch
            {
                transaction.Rollback();
                return false;
            }
        }

        // Helper method to calculate stock change based on movement type
        private static int CalculateStockChange(MovementType type, int quantity)
        {
            return type switch
            {
                MovementType.Purchase => Math.Abs(quantity),      // Stock IN
                MovementType.Return => Math.Abs(quantity),        // Stock IN
                MovementType.Sale => -Math.Abs(quantity),         // Stock OUT
                MovementType.Adjustment => quantity,              // Can be + or -
                _ => 0
            };
        }
    }
}
