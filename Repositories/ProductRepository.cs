using Microsoft.EntityFrameworkCore;
using EFCoreBasics.Data;
using EFCoreBasics.Models;

namespace EFCoreBasics.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _context;

    public ProductRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Product product)
    {
        await _context.Products.AddAsync(product);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Product>> GetAllAsync()
    {
        return await _context.Products.ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _context.Products.FindAsync(id);
    }

    public async Task UpdateAsync(Product product)
    {
        _context.Products.Update(product);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Product product)
    {
        _context.Products.Remove(product);
        await _context.SaveChangesAsync();
    }
    public async Task<List<Product>> GetPagedProductsAsync(
    string? search,
    int page,
    int pageSize,
    string? sortBy)
    {
        var query = _context.Products.AsQueryable();

        // Search
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(x =>
                x.Name.ToLower().Contains(search.ToLower()));
        }

        // Sort
        switch (sortBy?.Trim().ToLower())
        {
            case "price":
                query = query.OrderBy(x => x.Price);
                break;

            case "stock":
                query = query.OrderBy(x => x.Stock);
                break;

            default:
                query = query.OrderBy(x => x.Name);
                break;
        }

        // Pagination
        query = query
            .Skip((page - 1) * pageSize)
            .Take(pageSize);

        return await query.ToListAsync();
    }


    public async Task<List<Product>> GetProductsIncludeCategoryAsync()
    {
        return await _context.Products
            .Include(p => p.Category)
            .ToListAsync();
    }
}