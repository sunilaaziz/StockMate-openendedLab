using Microsoft.EntityFrameworkCore;
using StockMateAPI.Data;
using StockMateAPI.DTOs;
using StockMateAPI.Models;

namespace StockMateAPI.Services
{
    public interface IProductService
    {
        Task<List<ProductDto>> GetAllAsync(string? category = null, bool? lowStock = null);
        Task<ProductDto?> GetByIdAsync(int id);
        Task<ProductDto> CreateAsync(CreateProductRequest request);
        Task<ProductDto?> UpdateAsync(int id, UpdateProductRequest request);
        Task<bool> DeleteAsync(int id);
        Task<List<string>> GetCategoriesAsync();
    }

    public class ProductService : IProductService
    {
        private readonly AppDbContext _db;

        public ProductService(AppDbContext db) => _db = db;

        public async Task<List<ProductDto>> GetAllAsync(string? category = null, bool? lowStock = null)
        {
            var query = _db.Products
                .Include(p => p.Supplier)
                .Where(p => p.IsActive);

            if (!string.IsNullOrEmpty(category))
                query = query.Where(p => p.Category == category);

            var products = await query.OrderBy(p => p.Name).ToListAsync();

            var dtos = products.Select(ToDto).ToList();

            if (lowStock == true)
                dtos = dtos.Where(d => d.IsLowStock).ToList();

            return dtos;
        }

        public async Task<ProductDto?> GetByIdAsync(int id)
        {
            var p = await _db.Products.Include(p => p.Supplier).FirstOrDefaultAsync(p => p.Id == id && p.IsActive);
            return p == null ? null : ToDto(p);
        }

        public async Task<ProductDto> CreateAsync(CreateProductRequest request)
        {
            var product = new Product
            {
                Name = request.Name,
                SKU = request.SKU,
                Category = request.Category,
                Description = request.Description,
                Price = request.Price,
                StockQuantity = request.InitialStock,
                LowStockThreshold = request.LowStockThreshold,
                SupplierId = request.SupplierId
            };

            _db.Products.Add(product);
            await _db.SaveChangesAsync();

            await _db.Entry(product).Reference(p => p.Supplier).LoadAsync();
            return ToDto(product);
        }

        public async Task<ProductDto?> UpdateAsync(int id, UpdateProductRequest request)
        {
            var product = await _db.Products.FindAsync(id);
            if (product == null || !product.IsActive) return null;

            product.Name = request.Name;
            product.Category = request.Category;
            product.Description = request.Description;
            product.Price = request.Price;
            product.LowStockThreshold = request.LowStockThreshold;
            product.SupplierId = request.SupplierId;
            product.MarkUpdated();

            await _db.SaveChangesAsync();
            await _db.Entry(product).Reference(p => p.Supplier).LoadAsync();
            return ToDto(product);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var product = await _db.Products.FindAsync(id);
            if (product == null) return false;
            product.IsActive = false;
            product.MarkUpdated();
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<List<string>> GetCategoriesAsync() =>
            await _db.Products.Where(p => p.IsActive)
                               .Select(p => p.Category)
                               .Distinct()
                               .OrderBy(c => c)
                               .ToListAsync();

        private static ProductDto ToDto(Product p) => new()
        {
            Id = p.Id,
            Name = p.Name,
            SKU = p.SKU,
            Category = p.Category,
            Description = p.Description,
            Price = p.Price,
            StockQuantity = p.StockQuantity,
            LowStockThreshold = p.LowStockThreshold,
            IsLowStock = p.IsLowStock(),
            IsOutOfStock = p.IsOutOfStock(),
            TotalValue = p.GetTotalValue(),
            SupplierId = p.SupplierId,
            SupplierName = p.Supplier?.GetDisplayName(),
            CreatedAt = p.CreatedAt
        };
    }
}
