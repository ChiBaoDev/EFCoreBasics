using EFCoreBasics.Models;

namespace EFCoreBasics.Repositories;

public interface IProductRepository
{
    Task AddAsync(Product product);

    Task<List<Product>> GetAllAsync();

    Task<Product?> GetByIdAsync(int id);

    Task UpdateAsync(Product product);

    Task DeleteAsync(Product product);
}