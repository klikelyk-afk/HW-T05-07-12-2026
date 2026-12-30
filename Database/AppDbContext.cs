using ClientsCRM.Entities;
using Microsoft.EntityFrameworkCore;

namespace ClientsCRM.Database;

public class AppDbContext : DbContext
{
    public DbSet<Client> Clients => Set<Client>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=customers.db");
        // optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=customers;Username=postgres;Password=postgres");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Client>(e =>
        {
            e.ToTable("Customers");
            e.HasKey(c => c.Id);

            e.Property(c => c.FirstName).IsRequired().HasMaxLength(100);
            e.Property(c => c.LastName).IsRequired().HasMaxLength(100);
            e.Property(c => c.Email).IsRequired().HasMaxLength(200);
            e.Property(c => c.Phone).IsRequired().HasMaxLength(20);
            e.Property(c => c.Gender).IsRequired().HasMaxLength(10);
            e.Property(c => c.Country).IsRequired().HasMaxLength(100);
            e.Property(c => c.City).IsRequired().HasMaxLength(100);
            e.Property(c => c.Address).IsRequired().HasMaxLength(300);
            e.Property(c => c.Company).IsRequired().HasMaxLength(200);
            e.Property(c => c.LoyaltyTier).IsRequired().HasMaxLength(20);

            e.HasIndex(c => c.Phone).IsUnique();
        });
    }
}