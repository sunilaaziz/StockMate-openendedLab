using Microsoft.EntityFrameworkCore;
using StockMateAPI.Data;
using StockMateAPI.DTOs;
using StockMateAPI.Models;

namespace StockMateAPI.Services
{
    public interface IStockService
    {
        Task<StockTransactionDto> ProcessTransactionAsync(StockTransactionRequest request, int userId);
        Task<List<StockTransactionDto>> GetTransactionsAsync(int? productId = null, int? days = null);
        Task<DashboardStats> GetDashboardStatsAsync();
    }

    public class StockService : IStockService
    {
        private readonly AppDbContext _db;

        public StockService(AppDbContext db) => _db = db;

        public async Task<StockTransactionDto> ProcessTransactionAsync(StockTransactionRequest request, int userId)
        {
            var product = await _db.Products.FindAsync(request.ProductId)
                ?? throw new KeyNotFoundException($"Product {request.ProductId} not found");

            if (!Enum.TryParse<TransactionType>(request.Type, out var txType))
                throw new ArgumentException($"Invalid transaction type: {request.Type}");

            // Use factory + polymorphic Apply()
            var transaction = StockTransaction.Create(txType, request.ProductId, request.Quantity, userId, request.Note);
            product.StockQuantity = transaction.Apply(product.StockQuantity);
            product.MarkUpdated();

            _db.StockTransactions.Add(transaction);
            await _db.SaveChangesAsync();

            await _db.Entry(transaction).Reference(t => t.User).LoadAsync();
            await _db.Entry(transaction).Reference(t => t.Product).LoadAsync();

            return ToDto(transaction);
        }

        public async Task<List<StockTransactionDto>> GetTransactionsAsync(int? productId = null, int? days = null)
        {
            var query = _db.StockTransactions
                .Include(t => t.Product)
                .Include(t => t.User)
                .AsQueryable();

            if (productId.HasValue)
                query = query.Where(t => t.ProductId == productId.Value);

            if (days.HasValue)
            {
                var since = DateTime.UtcNow.AddDays(-days.Value);
                query = query.Where(t => t.TransactionDate >= since);
            }

            var list = await query.OrderByDescending(t => t.TransactionDate).Take(200).ToListAsync();
            return list.Select(ToDto).ToList();
        }

        public async Task<DashboardStats> GetDashboardStatsAsync()
        {
            var products = await _db.Products.Where(p => p.IsActive).ToListAsync();
            var today = DateTime.UtcNow.Date;

            return new DashboardStats
            {
                TotalProducts = products.Count,
                LowStockCount = products.Count(p => p.IsLowStock()),
                OutOfStockCount = products.Count(p => p.IsOutOfStock()),
                TotalSuppliers = await _db.Suppliers.CountAsync(s => s.IsActive),
                TotalInventoryValue = products.Sum(p => p.GetTotalValue()),
                TodayTransactions = await _db.StockTransactions.CountAsync(t => t.TransactionDate.Date == today)
            };
        }

        private static StockTransactionDto ToDto(StockTransaction t) => new()
        {
            Id = t.Id,
            ProductId = t.ProductId,
            ProductName = t.Product?.Name ?? "",
            Type = t.GetTypeLabel(),
            Quantity = t.Quantity,
            Note = t.Note,
            PerformedBy = t.User?.Name ?? "",
            TransactionDate = t.TransactionDate
        };
    }
}
