using Lesson9_Online_Store_Business.Models;
using Lesson9_Online_Store_Business.Services.Abstracts;
using Lesson9_Online_Store_DataAccess.Repositories.Abstracts;
using Lesson9_Online_Store_Domain.Entities.Concretes;

namespace Lesson9_Online_Store_Business.Services.Concretes;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;

    public ProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public Task AddAsync(Product product) => _productRepository.AddAsync(product);

    public Task AddWithTagsAsync(Product product, IEnumerable<int> tagIds) => _productRepository.AddWithTagsAsync(product, tagIds);

    public Task UpdateWithTagsAsync(Product product, IEnumerable<int> tagIds) => _productRepository.UpdateWithTagsAsync(product, tagIds);

    public Task DeleteAsync(int id) => _productRepository.DeleteAsnyc(id);

    public Task<List<Product>> GetAllAsync() => _productRepository.GetAllAsync();

    public Task<List<Product>> GetAllWithCategoryAsync() => _productRepository.GetAllWithCategoryAsync();

    public async Task<PagedResult<Product>> GetPagedWithCategoryAsync(int page, int pageSize)
    {
        var items = await _productRepository.GetPagedWithCategoryAsync(page, pageSize);
        var total = await _productRepository.CountWithCategoryAsync();
        return new PagedResult<Product> { Items = items, Page = page, PageSize = pageSize, TotalCount = total };
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _productRepository.GetByIdAsync(id);
    }

    public Task<Product?> GetByIdWithCategoryAsync(int id) => _productRepository.GetByIdWithCategoryAsync(id);

    public Task UpdateAsync(Product product) => _productRepository.UpdateAsync(product);

    public Task<int> CountAsync() => _productRepository.CountAsync();
}
