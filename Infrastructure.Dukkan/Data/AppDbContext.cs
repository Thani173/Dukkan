using Domain.Dukkan.Models.OrderModule;
using Domain.Dukkan.Models.PaymentModule;
using Domain.Dukkan.Models.ProductModule;
using Domain.Dukkan.Models.Users;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Dukkan.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Payment> Payments => Set<Payment>();

    protected override void OnModelCreating(ModelBuilder builder)
        => builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
}
