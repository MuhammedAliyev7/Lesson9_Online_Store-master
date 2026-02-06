using Lesson9_Online_Store_Business.Models;
using Lesson9_Online_Store_Business.Services.Abstracts;
using Lesson9_Online_Store_DataAccess.Repositories.Abstracts;
using Lesson9_Online_Store_Domain.Entities.Concretes;

namespace Lesson9_Online_Store_Business.Services.Concretes;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;

    public CategoryService(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public Task AddAsync(Category category) => _categoryRepository.AddAsync(category);

    public Task DeleteAsync(int id) => _categoryRepository.DeleteAsnyc(id);

    public Task<List<Category>> GetAllAsync() => _categoryRepository.GetAllAsync();

    public async Task<PagedResult<Category>> GetPagedAsync(int page, int pageSize)
    {
        var items = await _categoryRepository.GetPagedAsync(page, pageSize);
        var total = await _categoryRepository.CountAsync();
        return new PagedResult<Category> { Items = items, Page = page, PageSize = pageSize, TotalCount = total };
    }

    public async Task<Category?> GetByIdAsync(int id)
    {
        return await _categoryRepository.GetByIdAsync(id);
    }

    public Task UpdateAsync(Category category) => _categoryRepository.UpdateAsync(category);

    public Task<int> CountAsync() => _categoryRepository.CountAsync();
}
