using EFCoreBasics.Models;
using EFCoreBasics.Repositories;

namespace EFCoreBasics.Services;

public class ProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task AddProductAsync(Product product)
    {
        await _repository.AddAsync(product);
    }

    public async Task<List<Product>> GetAllProductsAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<Product?> GetProductByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task UpdateProductAsync(Product product)
    {
        await _repository.UpdateAsync(product);
    }

    public async Task DeleteProductAsync(Product product)
    {
        await _repository.DeleteAsync(product);
    }
    public async Task<List<Product>> GetPagedProductsAsync(
        string? search,
        int page,
        int pageSize,
        string? sortBy)
    {
    return await _repository.GetPagedProductsAsync(
        search,
        page,
        pageSize,
        sortBy);
    }
    public async Task<List<Product>> GetProductsIncludeCategoryAsync()
    {
        return await _repository.GetProductsIncludeCategoryAsync();
    }
}