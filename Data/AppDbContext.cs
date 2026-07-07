using Microsoft.EntityFrameworkCore;
using EFCoreBasics.Models;

namespace EFCoreBasics.Data;

public class AppDbContext : DbContext
{
    public DbSet<Student> Students { get; set; }

    public DbSet<Product> Products { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseNpgsql(
            "Host=localhost;Port=5432;Database=EFCoreBasicsDb;Username=postgres;Password=123456");
    }
}