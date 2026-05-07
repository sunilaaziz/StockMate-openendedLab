using Microsoft.EntityFrameworkCore;
using StockMateAPI.Data;
using StockMateAPI.DTOs;
using StockMateAPI.Models;

namespace StockMateAPI.Services
{
    public interface ISupplierService
    {
        Task<List<SupplierDto>> GetAllAsync();
        Task<SupplierDto?> GetByIdAsync(int id);
        Task<SupplierDto> CreateAsync(CreateSupplierRequest request);
        Task<SupplierDto?> UpdateAsync(int id, CreateSupplierRequest request);
        Task<bool> DeleteAsync(int id);
    }

    public class SupplierService : ISupplierService
    {
        private readonly AppDbContext _db;
        public SupplierService(AppDbContext db) => _db = db;

        public async Task<List<SupplierDto>> GetAllAsync()
        {
            return await _db.Suppliers
                .Where(s => s.IsActive)
                .Select(s => new SupplierDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    CompanyName = s.CompanyName,
                    Email = s.Email,
                    Phone = s.Phone,
                    Address = s.Address,
                    ProductCount = s.Products.Count(p => p.IsActive)
                })
                .OrderBy(s => s.Name)
                .ToListAsync();
        }

        public async Task<SupplierDto?> GetByIdAsync(int id)
        {
            var s = await _db.Suppliers.Include(s => s.Products).FirstOrDefaultAsync(s => s.Id == id && s.IsActive);
            if (s == null) return null;
            return new SupplierDto
            {
                Id = s.Id, Name = s.Name, CompanyName = s.CompanyName,
                Email = s.Email, Phone = s.Phone, Address = s.Address,
                ProductCount = s.Products.Count(p => p.IsActive)
            };
        }

        public async Task<SupplierDto> CreateAsync(CreateSupplierRequest request)
        {
            var supplier = new Supplier
            {
                Name = request.Name, CompanyName = request.CompanyName,
                Email = request.Email, Phone = request.Phone, Address = request.Address
            };
            _db.Suppliers.Add(supplier);
            await _db.SaveChangesAsync();
            return (await GetByIdAsync(supplier.Id))!;
        }

        public async Task<SupplierDto?> UpdateAsync(int id, CreateSupplierRequest request)
        {
            var supplier = await _db.Suppliers.FindAsync(id);
            if (supplier == null || !supplier.IsActive) return null;
            supplier.Name = request.Name; supplier.CompanyName = request.CompanyName;
            supplier.Email = request.Email; supplier.Phone = request.Phone;
            supplier.Address = request.Address; supplier.MarkUpdated();
            await _db.SaveChangesAsync();
            return await GetByIdAsync(id);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var supplier = await _db.Suppliers.FindAsync(id);
            if (supplier == null) return false;
            supplier.IsActive = false; supplier.MarkUpdated();
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
