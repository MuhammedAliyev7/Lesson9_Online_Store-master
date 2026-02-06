using Lesson9_Online_Store_Business.Models;
using Lesson9_Online_Store_Domain.Entities.Concretes;

namespace Lesson9_Online_Store_Business.Services.Abstracts;

public interface ICategoryService
{
    Task<List<Category>> GetAllAsync();
    Task<PagedResult<Category>> GetPagedAsync(int page, int pageSize);
    Task<Category?> GetByIdAsync(int id);
    Task AddAsync(Category category);
    Task UpdateAsync(Category category);
    Task DeleteAsync(int id);
    Task<int> CountAsync();
}
