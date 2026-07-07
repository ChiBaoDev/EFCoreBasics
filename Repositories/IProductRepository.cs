using EFCoreBasics.Models;

namespace EFCoreBasics.Repositories;

public interface IProductRepository
{
    Task AddAsync(Product product);

    Task<List<Product>> GetAllAsync();

    Task<List<Product>> GetPagedProductsAsync(string? search, int page, int pageSize, string? sortBy);

    Task<Product?> GetByIdAsync(int id);

    Task UpdateAsync(Product product);

    Task DeleteAsync(Product product);

    Task<List<Product>> GetProductsIncludeCategoryAsync();
}