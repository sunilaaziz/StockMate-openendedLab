namespace StockMateAPI.Models
{
    public enum UserRole { Admin, Staff }

    // User inherits from Person — demonstrates Inheritance + Polymorphism
    public class User : Person
    {
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public UserRole Role { get; set; } = UserRole.Staff;
        public bool IsActive { get; set; } = true;

        // Polymorphic override of abstract method
        public override string GetRole() => Role.ToString();

        public bool IsAdmin() => Role == UserRole.Admin;
    }
}
