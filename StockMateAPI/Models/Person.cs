namespace StockMateAPI.Models
{
    // Abstract Person class — demonstrates Inheritance hierarchy
    public abstract class Person : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;

        // Abstract method — Polymorphism
        public abstract string GetRole();

        public override string ToString() => $"{Name} ({GetRole()})";
    }
}
