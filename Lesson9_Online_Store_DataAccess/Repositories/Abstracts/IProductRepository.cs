using Lesson9_Online_Store_Domain.Entities.Concretes;

namespace Lesson9_Online_Store_DataAccess.Repositories.Abstracts;

public interface IProductRepository : IGenericRepository<Product>
{
    Task<List<Product>> GetAllWithCategoryAsync();
    Task<Product?> GetByIdWithCategoryAsync(int id);
    Task<bool> ExistsByNameAsync(string name, int? excludeId = null);
    Task<List<Product>> GetPagedWithCategoryAsync(int page, int pageSize);
    Task<int> CountWithCategoryAsync();
    Task AddWithTagsAsync(Product product, IEnumerable<int> tagIds);
    Task UpdateWithTagsAsync(Product product, IEnumerable<int> tagIds);
}
