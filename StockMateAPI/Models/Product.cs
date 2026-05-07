namespace StockMateAPI.Models
{
    public class Product : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string SKU { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public int LowStockThreshold { get; set; } = 10;
        public int? SupplierId { get; set; }
        public bool IsActive { get; set; } = true;

        // Navigation properties
        public Supplier? Supplier { get; set; }
        public ICollection<StockTransaction> Transactions { get; set; } = new List<StockTransaction>();

        // Business logic — Encapsulation
        public bool IsLowStock() => StockQuantity <= LowStockThreshold;
        public bool IsOutOfStock() => StockQuantity <= 0;
        public decimal GetTotalValue() => Price * StockQuantity;
    }
}
