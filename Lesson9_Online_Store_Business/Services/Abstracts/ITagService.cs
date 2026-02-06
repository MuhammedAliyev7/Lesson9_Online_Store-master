using Lesson9_Online_Store_Business.Models;
using Lesson9_Online_Store_Domain.Entities.Concretes;

namespace Lesson9_Online_Store_Business.Services.Abstracts;

public interface ITagService
{
    Task<List<Tag>> GetAllAsync();
    Task<PagedResult<Tag>> GetPagedAsync(int page, int pageSize);
    Task<Tag?> GetByIdAsync(int id);
    Task AddAsync(Tag tag);
    Task UpdateAsync(Tag tag);
    Task DeleteAsync(int id);
    Task<int> CountAsync();
}
