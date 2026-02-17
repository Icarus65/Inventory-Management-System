using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Inventory_Management_System.Data;
using Inventory_Management_System.Models;
using Microsoft.EntityFrameworkCore;

namespace Inventory_Management_System.Managers
{
    internal class SupplierManager
    {
        private readonly InventoryDbContext _context;

        public SupplierManager(InventoryDbContext context)
        {
            _context = context;
        }

        // Get all suppliers
        public async Task<List<Supplier>> GetAllSuppliersAsync()
        {
            return await _context.Suppliers
                .Include(s => s.Products)
                .OrderBy(s => s.Name)
                .ToListAsync();
        }

        // Get supplier by ID
        public async Task<Supplier?> GetSupplierByIdAsync(int id)
        {
            return await _context.Suppliers
                .Include(s => s.Products)
                    .ThenInclude(p => p.Category)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        // Add new supplier
        public async Task<bool> AddSupplierAsync(Supplier supplier)
        {
            try
            {
                // Check if supplier name already exists
                var exists = await _context.Suppliers
                    .AnyAsync(s => s.Name.ToLower() == supplier.Name.ToLower());

                if (exists)
                {
                    return false; // Supplier name already exists
                }

                supplier.CreatedAt = DateTime.Now;
                _context.Suppliers.Add(supplier);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        // Update supplier
        public async Task<bool> UpdateSupplierAsync(Supplier supplier)
        {
            try
            {
                // Check if another supplier has the same name
                var exists = await _context.Suppliers
                    .AnyAsync(s => s.Name.ToLower() == supplier.Name.ToLower() && s.Id != supplier.Id);

                if (exists)
                {
                    return false; // Another supplier with this name already exists
                }

                _context.Suppliers.Update(supplier);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        // Delete supplier and unlink products
        public async Task<bool> DeleteSupplierAsync(int id)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var supplier = await _context.Suppliers
                    .Include(s => s.Products)
                    .FirstOrDefaultAsync(s => s.Id == id);

                if (supplier == null)
                {
                    return false;
                }

                // Unlink all products from this supplier
                if (supplier.Products != null)
                {
                    foreach (var product in supplier.Products)
                    {
                        product.SupplierId = null;
                    }
                }

                _context.Suppliers.Remove(supplier);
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

        // Search suppliers
        public async Task<List<Supplier>> SearchSuppliersAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return await GetAllSuppliersAsync();
            }

            return await _context.Suppliers
                .Include(s => s.Products)
                .Where(s => s.Name.Contains(searchTerm) ||
                           s.ContactPerson.Contains(searchTerm) ||
                           s.Email.Contains(searchTerm) ||
                           s.Phone.Contains(searchTerm))
                .OrderBy(s => s.Name)
                .ToListAsync();
        }
    }
}