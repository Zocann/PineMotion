using Microsoft.EntityFrameworkCore;
using PinyaProject.Models;

namespace PinyaProject.Data;

public class PrimaryDbContext(DbContextOptions<PrimaryDbContext> options) : DbContext(options)
{
    public DbSet<Car> Cars { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<Car>().HasKey(car => car.Id);

        modelBuilder.Entity<Car>()
            .Property(car => car.Fuel)
            .HasConversion<string>();
        
        modelBuilder.Entity<Car>()
            .Property(car => car.Body)
            .HasConversion<string>();
        
        modelBuilder.Entity<Car>()
            .Property(car => car.Condition)
            .HasConversion<string>();
    }
}