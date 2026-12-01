using Microsoft.EntityFrameworkCore;
using OrderPortal.Api.Entities;

namespace OrderPortal.Api.Data;

public class OrderPortalDbContext(DbContextOptions<OrderPortalDbContext> options) : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<CustomerPrice> CustomerPrices => Set<CustomerPrice>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>()
            .HasIndex(p => p.Sku)
            .IsUnique();

        modelBuilder.Entity<CustomerPrice>(entity =>
        {
            entity.HasKey(cp => new { cp.CustomerId, cp.ProductId });
            entity.Property(cp => cp.Price).HasColumnType("decimal(18,2)");

            entity.HasOne<Customer>()
                .WithMany()
                .HasForeignKey(cp => cp.CustomerId);

            entity.HasOne<Product>()
                .WithMany()
                .HasForeignKey(cp => cp.ProductId);
        });

        modelBuilder.Entity<Customer>().HasData(
            new Customer { Id = 1, CompanyName = "Crescent Traders", BuyerName = "Buyer A" },
            new Customer { Id = 2, CompanyName = "Blue Harbor Mart", BuyerName = "Buyer B" },
            new Customer { Id = 3, CompanyName = "Northside Supplies", BuyerName = "Buyer C" });

        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Sku = "RICE-5KG", Name = "Basmati Rice", Unit = "5 kg bag" },
            new Product { Id = 2, Sku = "OIL-3L", Name = "Cooking Oil", Unit = "3 litre tin" },
            new Product { Id = 3, Sku = "SUGAR-1KG", Name = "White Sugar", Unit = "1 kg pack" },
            new Product { Id = 4, Sku = "TEA-950G", Name = "Black Tea", Unit = "950 g box" },
            new Product { Id = 5, Sku = "FLOUR-10KG", Name = "Wheat Flour", Unit = "10 kg bag" });

        modelBuilder.Entity<CustomerPrice>().HasData(
            new CustomerPrice { CustomerId = 1, ProductId = 1, Price = 2450m },
            new CustomerPrice { CustomerId = 1, ProductId = 2, Price = 1890m },
            new CustomerPrice { CustomerId = 1, ProductId = 3, Price = 165m },
            new CustomerPrice { CustomerId = 1, ProductId = 4, Price = 1320m },
            new CustomerPrice { CustomerId = 1, ProductId = 5, Price = 1150m },
            new CustomerPrice { CustomerId = 2, ProductId = 1, Price = 2390m },
            new CustomerPrice { CustomerId = 2, ProductId = 2, Price = 1850m },
            new CustomerPrice { CustomerId = 2, ProductId = 3, Price = 160m },
            new CustomerPrice { CustomerId = 2, ProductId = 4, Price = 1290m },
            new CustomerPrice { CustomerId = 2, ProductId = 5, Price = 1120m },
            new CustomerPrice { CustomerId = 3, ProductId = 1, Price = 2500m },
            new CustomerPrice { CustomerId = 3, ProductId = 2, Price = 1920m },
            new CustomerPrice { CustomerId = 3, ProductId = 3, Price = 170m },
            new CustomerPrice { CustomerId = 3, ProductId = 4, Price = 1350m },
            new CustomerPrice { CustomerId = 3, ProductId = 5, Price = 1180m });
    }
}
