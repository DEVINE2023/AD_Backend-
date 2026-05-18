using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public DbSet<Customer> Customers { get; set; } = null!;
    public DbSet<Vehicle> Vehicles { get; set; } = null!;
    public DbSet<ServiceHistory> ServiceHistories { get; set; } = null!; 

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Keep your existing relationship
        modelBuilder.Entity<Customer>()
            .HasMany(c => c.Vehicles)
            .WithOne(v => v.Customer)
            .HasForeignKey(v => v.CustomerId);

        // Add ServiceHistory → Vehicle relationship
        modelBuilder.Entity<ServiceHistory>()
            .HasOne(sh => sh.Vehicle)
            .WithMany(v => v.ServiceHistories)
            .HasForeignKey(sh => sh.VehicleId);

        // Optional: Seed sample data for InMemory DB testing
        // modelBuilder.Entity<Customer>().HasData(...);
    }
}