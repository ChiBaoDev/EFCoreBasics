using Microsoft.EntityFrameworkCore;
using EFCoreBasics.Models;

namespace EFCoreBasics.Data;

public class AppDbContext : DbContext
{
    public DbSet<Student> Students { get; set; }

    public DbSet<Product> Products => Set<Product>();

    public DbSet<Category> Categories => Set<Category>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseNpgsql(
            "Host=localhost;Port=5432;Database=EFCoreBasicsDb;Username=postgres;Password=123456");
    }
}