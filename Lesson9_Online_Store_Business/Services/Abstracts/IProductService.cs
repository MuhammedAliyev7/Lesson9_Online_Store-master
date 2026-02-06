using Lesson9_Online_Store_Business.Models;
using Lesson9_Online_Store_Domain.Entities.Concretes;

namespace Lesson9_Online_Store_Business.Services.Abstracts;

public interface IProductService
{
    Task<List<Product>> GetAllAsync();
    Task<List<Product>> GetAllWithCategoryAsync();
    Task<PagedResult<Product>> GetPagedWithCategoryAsync(int page, int pageSize);
    Task<Product?> GetByIdAsync(int id);
    Task<Product?> GetByIdWithCategoryAsync(int id);
    Task AddAsync(Product product);
    Task AddWithTagsAsync(Product product, IEnumerable<int> tagIds);
    Task UpdateWithTagsAsync(Product product, IEnumerable<int> tagIds);
    Task UpdateAsync(Product product);
    Task DeleteAsync(int id);
    Task<int> CountAsync();
}
