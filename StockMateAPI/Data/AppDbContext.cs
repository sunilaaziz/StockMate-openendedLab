using Microsoft.EntityFrameworkCore;
using StockMateAPI.Models;

namespace StockMateAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Supplier> Suppliers => Set<Supplier>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<StockTransaction> StockTransactions => Set<StockTransaction>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Product config
            modelBuilder.Entity<Product>(e =>
            {
                e.HasKey(p => p.Id);
                e.Property(p => p.Price).HasPrecision(18, 2);
                e.HasOne(p => p.Supplier)
                 .WithMany(s => s.Products)
                 .HasForeignKey(p => p.SupplierId)
                 .OnDelete(DeleteBehavior.SetNull);
                e.HasIndex(p => p.SKU).IsUnique();
            });

            // StockTransaction — using TPH (Table Per Hierarchy) for polymorphism
            modelBuilder.Entity<StockTransaction>(e =>
            {
                e.HasKey(t => t.Id);
                e.HasDiscriminator<string>("TransactionKind")
                 .HasValue<StockTransaction>("Base")
                 .HasValue<StockInTransaction>("StockIn")
                 .HasValue<StockOutTransaction>("StockOut")
                 .HasValue<AdjustmentTransaction>("Adjustment");
                e.HasOne(t => t.Product)
                 .WithMany(p => p.Transactions)
                 .HasForeignKey(t => t.ProductId)
                 .OnDelete(DeleteBehavior.Cascade);
                e.HasOne(t => t.User)
                 .WithMany()
                 .HasForeignKey(t => t.UserId)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // User config
            modelBuilder.Entity<User>(e =>
            {
                e.HasKey(u => u.Id);
                e.HasIndex(u => u.Username).IsUnique();
            });

            // Supplier config
            modelBuilder.Entity<Supplier>(e =>
            {
                e.HasKey(s => s.Id);
            });

            // Seed data
            modelBuilder.Entity<User>().HasData(new User
            {
                Id = 1,
                Name = "Admin User",
                Username = "admin",
                Email = "admin@stockmate.com",
                Phone = "0300-0000000",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                Role = UserRole.Admin,
                IsActive = true,
                CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            });
        }
    }
}
