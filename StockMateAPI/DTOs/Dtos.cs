namespace StockMateAPI.DTOs
{
    // ── Auth ────────────────────────────────────────
    public record LoginRequest(string Username, string Password);
    public record LoginResponse(string Token, string Username, string Role, string Name);

    // ── Product ─────────────────────────────────────
    public class ProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string SKU { get; set; } = "";
        public string Category { get; set; } = "";
        public string Description { get; set; } = "";
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public int LowStockThreshold { get; set; }
        public bool IsLowStock { get; set; }
        public bool IsOutOfStock { get; set; }
        public decimal TotalValue { get; set; }
        public int? SupplierId { get; set; }
        public string? SupplierName { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateProductRequest
    {
        public string Name { get; set; } = "";
        public string SKU { get; set; } = "";
        public string Category { get; set; } = "";
        public string Description { get; set; } = "";
        public decimal Price { get; set; }
        public int InitialStock { get; set; }
        public int LowStockThreshold { get; set; } = 10;
        public int? SupplierId { get; set; }
    }

    public class UpdateProductRequest
    {
        public string Name { get; set; } = "";
        public string Category { get; set; } = "";
        public string Description { get; set; } = "";
        public decimal Price { get; set; }
        public int LowStockThreshold { get; set; }
        public int? SupplierId { get; set; }
    }

    // ── Supplier ─────────────────────────────────────
    public class SupplierDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string CompanyName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Address { get; set; } = "";
        public int ProductCount { get; set; }
    }

    public class CreateSupplierRequest
    {
        public string Name { get; set; } = "";
        public string CompanyName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Address { get; set; } = "";
    }

    // ── Stock Transaction ─────────────────────────────
    public class StockTransactionDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = "";
        public string Type { get; set; } = "";
        public int Quantity { get; set; }
        public string Note { get; set; } = "";
        public string PerformedBy { get; set; } = "";
        public DateTime TransactionDate { get; set; }
    }

    public class StockTransactionRequest
    {
        public int ProductId { get; set; }
        public string Type { get; set; } = "StockIn"; // StockIn | StockOut | Adjustment
        public int Quantity { get; set; }
        public string Note { get; set; } = "";
    }

    // ── Dashboard ─────────────────────────────────────
    public class DashboardStats
    {
        public int TotalProducts { get; set; }
        public int LowStockCount { get; set; }
        public int OutOfStockCount { get; set; }
        public int TotalSuppliers { get; set; }
        public decimal TotalInventoryValue { get; set; }
        public int TodayTransactions { get; set; }
    }
}
