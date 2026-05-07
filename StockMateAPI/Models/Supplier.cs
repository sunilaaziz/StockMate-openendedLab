namespace StockMateAPI.Models
{
    // Supplier inherits from Person — demonstrates Inheritance + Polymorphism
    public class Supplier : Person
    {
        public string CompanyName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;

        // Navigation property
        public ICollection<Product> Products { get; set; } = new List<Product>();

        // Polymorphic override
        public override string GetRole() => "Supplier";

        public string GetDisplayName() => string.IsNullOrEmpty(CompanyName) ? Name : $"{Name} ({CompanyName})";
    }
}
