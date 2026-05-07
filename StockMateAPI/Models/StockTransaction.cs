namespace StockMateAPI.Models
{
    public enum TransactionType { StockIn, StockOut, Adjustment }

    // Base StockTransaction — demonstrates Polymorphism via subclasses
    public class StockTransaction : BaseEntity
    {
        public int ProductId { get; set; }
        public TransactionType Type { get; set; }
        public int Quantity { get; set; }
        public string Note { get; set; } = string.Empty;
        public int UserId { get; set; }
        public DateTime TransactionDate { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public Product? Product { get; set; }
        public User? User { get; set; }

        // Factory method — returns correct subtype
        public static StockTransaction Create(TransactionType type, int productId, int quantity, int userId, string note = "")
        {
            return type switch
            {
                TransactionType.StockIn  => new StockInTransaction  { ProductId = productId, Quantity = quantity, UserId = userId, Note = note, Type = type },
                TransactionType.StockOut => new StockOutTransaction { ProductId = productId, Quantity = quantity, UserId = userId, Note = note, Type = type },
                _                        => new AdjustmentTransaction { ProductId = productId, Quantity = quantity, UserId = userId, Note = note, Type = type },
            };
        }

        // Polymorphic method — overridden in subclasses
        public virtual int Apply(int currentStock) => currentStock;

        public string GetTypeLabel() => Type switch
        {
            TransactionType.StockIn  => "Stock In",
            TransactionType.StockOut => "Stock Out",
            _                        => "Adjustment"
        };
    }

    // Subclass 1: StockIn — adds stock
    public class StockInTransaction : StockTransaction
    {
        public override int Apply(int currentStock) => currentStock + Quantity;
    }

    // Subclass 2: StockOut — removes stock
    public class StockOutTransaction : StockTransaction
    {
        public override int Apply(int currentStock)
        {
            if (currentStock < Quantity)
                throw new InvalidOperationException($"Insufficient stock. Available: {currentStock}, Requested: {Quantity}");
            return currentStock - Quantity;
        }
    }

    // Subclass 3: Adjustment — sets stock to exact value
    public class AdjustmentTransaction : StockTransaction
    {
        public override int Apply(int currentStock) => Quantity; // Quantity = target stock level
    }
}
