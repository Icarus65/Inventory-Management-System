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
    internal class ProductManager
    {
        private readonly InventoryDbContext _context;

        public ProductManager(InventoryDbContext context)
        {
            _context = context;
        }

        // Get all products with related data
        public async Task<List<Product>> GetAllProductsAsync()
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .OrderBy(p => p.Name)
                .ToListAsync();
        }

        // Get all products (synchronous)
        public List<Product> GetAllProducts()
        {
            return _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .OrderBy(p => p.Name)
                .ToList();
        }

        // Get product by ID
        public async Task<Product?> GetProductByIdAsync(int id)
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Include(p => p.StockMovements)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        // Get product by ID (synchronous)
        public Product? GetProductById(int id)
        {
            return _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Include(p => p.StockMovements)
                .FirstOrDefault(p => p.Id == id);
        }

        // Get product by SKU
        public async Task<Product?> GetProductBySKUAsync(string sku)
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .FirstOrDefaultAsync(p => p.SKU == sku);
        }

        // Get product by SKU (synchronous)
        public Product? GetProductBySKU(string sku)
        {
            return _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .FirstOrDefault(p => p.SKU == sku);
        }

        // Add new product
        public async Task<bool> AddProductAsync(Product product)
        {
            try
            {
                // Check if SKU already exists
                var exists = await _context.Products.AnyAsync(p => p.SKU == product.SKU);
                if (exists)
                {
                    return false; // SKU already exists
                }

                product.CreatedAt = DateTime.Now;
                product.UpdatedAt = product.CreatedAt;
                _context.Products.Add(product);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        // Add new product (synchronous)
        public bool AddProduct(Product product)
        {
            try
            {
                // Check if SKU already exists
                var exists = _context.Products.Any(p => p.SKU == product.SKU);
                if (exists)
                {
                    return false; // SKU already exists
                }

                product.CreatedAt = DateTime.Now;
                product.UpdatedAt = product.CreatedAt;
                _context.Products.Add(product);
                _context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        // Update product
        public async Task<bool> UpdateProductAsync(Product product)
        {
            try
            {
                // Check if another product has the same SKU
                var exists = await _context.Products
                    .AnyAsync(p => p.SKU == product.SKU && p.Id != product.Id);

                if (exists)
                {
                    return false; // Another product with this SKU already exists
                }

                product.UpdatedAt = DateTime.Now;
                _context.Products.Update(product);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        // Update product (synchronous)
        public bool UpdateProduct(Product product)
        {
            try
            {
                // Check if another product has the same SKU
                var exists = _context.Products
                    .Any(p => p.SKU == product.SKU && p.Id != product.Id);

                if (exists)
                {
                    return false; // Another product with this SKU already exists
                }

                product.UpdatedAt = DateTime.Now;
                _context.Products.Update(product);
                _context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        // Delete product
        public async Task<bool> DeleteProductAsync(int id)
        {
            try
            {
                var product = await _context.Products.FindAsync(id);
                if (product == null)
                {
                    return false;
                }

                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        // Delete product (synchronous)
        public bool DeleteProduct(int id)
        {
            try
            {
                var product = _context.Products.Find(id);
                if (product == null)
                {
                    return false;
                }

                _context.Products.Remove(product);
                _context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        // Search products
        public async Task<List<Product>> SearchProductsAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return await GetAllProductsAsync();
            }

            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Where(p => p.Name.Contains(searchTerm) || 
                           p.SKU.Contains(searchTerm) ||
                           p.Description.Contains(searchTerm))
                .OrderBy(p => p.Name)
                .ToListAsync();
        }

        // Search products (synchronous)
        public List<Product> SearchProducts(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return GetAllProducts();
            }

            return _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Where(p => p.Name.Contains(searchTerm) || 
                           p.SKU.Contains(searchTerm) ||
                           p.Description.Contains(searchTerm))
                .OrderBy(p => p.Name)
                .ToList();
        }

        // Get products by category
        public async Task<List<Product>> GetProductsByCategoryAsync(int categoryId)
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Where(p => p.CategoryId == categoryId)
                .OrderBy(p => p.Name)
                .ToListAsync();
        }

        // Get products by category (synchronous)
        public List<Product> GetProductsByCategory(int categoryId)
        {
            return _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Where(p => p.CategoryId == categoryId)
                .OrderBy(p => p.Name)
                .ToList();
        }

        // Get products by supplier
        public async Task<List<Product>> GetProductsBySupplierAsync(int supplierId)
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Where(p => p.SupplierId == supplierId)
                .OrderBy(p => p.Name)
                .ToListAsync();
        }

        // Get products by supplier (synchronous)
        public List<Product> GetProductsBySupplier(int supplierId)
        {
            return _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Where(p => p.SupplierId == supplierId)
                .OrderBy(p => p.Name)
                .ToList();
        }

        // Get low stock products
        public async Task<List<Product>> GetLowStockProductsAsync()
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Where(p => p.CurrentStock <= p.MinimumStock)
                .OrderBy(p => p.CurrentStock)
                .ToListAsync();
        }

        // Get low stock products (synchronous)
        public List<Product> GetLowStockProducts()
        {
            return _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Where(p => p.CurrentStock <= p.MinimumStock)
                .OrderBy(p => p.CurrentStock)
                .ToList();
        }

        // Get out of stock products
        public async Task<List<Product>> GetOutOfStockProductsAsync()
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Where(p => p.CurrentStock == 0)
                .OrderBy(p => p.Name)
                .ToListAsync();
        }

        // Get out of stock products (synchronous)
        public List<Product> GetOutOfStockProducts()
        {
            return _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Where(p => p.CurrentStock == 0)
                .OrderBy(p => p.Name)
                .ToList();
        }

        // Update stock quantity
        public async Task<bool> UpdateStockAsync(int productId, int quantity)
        {
            try
            {
                var product = await _context.Products.FindAsync(productId);
                if (product == null)
                {
                    return false;
                }

                product.CurrentStock += quantity;
                product.UpdatedAt = DateTime.Now;
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        // Update stock quantity (synchronous)
        public bool UpdateStock(int productId, int quantity)
        {
            try
            {
                var product = _context.Products.Find(productId);
                if (product == null)
                {
                    return false;
                }

                product.CurrentStock += quantity;
                product.UpdatedAt = DateTime.Now;
                _context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        // Set stock quantity
        public async Task<bool> SetStockAsync(int productId, int quantity)
        {
            try
            {
                var product = await _context.Products.FindAsync(productId);
                if (product == null)
                {
                    return false;
                }

                product.CurrentStock = quantity;
                product.UpdatedAt = DateTime.Now;
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        // Set stock quantity (synchronous)
        public bool SetStock(int productId, int quantity)
        {
            try
            {
                var product = _context.Products.Find(productId);
                if (product == null)
                {
                    return false;
                }

                product.CurrentStock = quantity;
                product.UpdatedAt = DateTime.Now;
                _context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        // Get total product count
        public async Task<int> GetProductCountAsync()
        {
            return await _context.Products.CountAsync();
        }

        // Get total product count (synchronous)
        public int GetProductCount()
        {
            return _context.Products.Count();
        }

        // Get total stock value
        public async Task<decimal> GetTotalStockValueAsync()
        {
            return await _context.Products
                .SumAsync(p => p.CurrentStock * p.Price);
        }

        // Get total stock value (synchronous)
        public decimal GetTotalStockValue()
        {
            return _context.Products
                .Sum(p => p.CurrentStock * p.Price);
        }

        // Check if product exists
        public async Task<bool> ProductExistsAsync(int id)
        {
            return await _context.Products.AnyAsync(p => p.Id == id);
        }

        // Check if product exists (synchronous)
        public bool ProductExists(int id)
        {
            return _context.Products.Any(p => p.Id == id);
        }

        // Check if SKU exists
        public async Task<bool> SKUExistsAsync(string sku)
        {
            return await _context.Products.AnyAsync(p => p.SKU == sku);
        }

        // Check if SKU exists (synchronous)
        public bool SKUExists(string sku)
        {
            return _context.Products.Any(p => p.SKU == sku);
        }

        // Get products with stock movements
        public async Task<List<Product>> GetProductsWithMovementsAsync()
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Include(p => p.StockMovements)
                .OrderBy(p => p.Name)
                .ToListAsync();
        }

        // Get products with stock movements (synchronous)
        public List<Product> GetProductsWithMovements()
        {
            return _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Include(p => p.StockMovements)
                .OrderBy(p => p.Name)
                .ToList();
        }

        // Get products by price range
        public async Task<List<Product>> GetProductsByPriceRangeAsync(decimal minPrice, decimal maxPrice)
        {
            return await _context.Products
                .Include(p => p.Category)   
                .Include(p => p.Supplier)
                .Where(p => p.Price >= minPrice && p.Price <= maxPrice)
                .OrderBy(p => p.Price)
                .ToListAsync();
        }

        // Get products by price range (synchronous)
        public List<Product> GetProductsByPriceRange(decimal minPrice, decimal maxPrice)
        {
            return _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Where(p => p.Price >= minPrice && p.Price <= maxPrice)
                .OrderBy(p => p.Price)
                .ToList();
        }

        // Get recently added products
        public async Task<List<Product>> GetRecentlyAddedProductsAsync(int count = 10)
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .OrderByDescending(p => p.CreatedAt)
                .Take(count)
                .ToListAsync();
        }

        // Get recently added products (synchronous)
        public List<Product> GetRecentlyAddedProducts(int count = 10)
        {
            return _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .OrderByDescending(p => p.CreatedAt)
                .Take(count)
                .ToList();
        }

        // Get recently updated products
        public async Task<List<Product>> GetRecentlyUpdatedProductsAsync(int count = 10)
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Where(p => p.UpdatedAt != null)
                .OrderByDescending(p => p.UpdatedAt)
                .Take(count)
                .ToListAsync();
        }

        // Get recently updated products (synchronous)
        public List<Product> GetRecentlyUpdatedProducts(int count = 10)
        {
            return _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Where(p => p.UpdatedAt != null)
                .OrderByDescending(p => p.UpdatedAt)
                .Take(count)
                .ToList();
        }
    }
}
