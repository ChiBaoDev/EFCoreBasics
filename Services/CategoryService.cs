using EFCoreBasics.Models;
using EFCoreBasics.Repositories;

namespace EFCoreBasics.Services;


public class CategoryService
{
    private readonly ICategoryRepository _repository;


    public CategoryService(ICategoryRepository repository)
    {
        _repository = repository;
    }


    public Task<List<Category>> GetAllAsync()
    {
        return _repository.GetAllAsync();
    }


    public Task<Category?> GetByIdAsync(int id)
    {
        return _repository.GetByIdAsync(id);
    }


    public Task AddAsync(Category category)
    {
        return _repository.AddAsync(category);
    }


    public Task UpdateAsync(Category category)
    {
        return _repository.UpdateAsync(category);
    }


    public Task DeleteAsync(Category category)
    {
        return _repository.DeleteAsync(category);
    }
}