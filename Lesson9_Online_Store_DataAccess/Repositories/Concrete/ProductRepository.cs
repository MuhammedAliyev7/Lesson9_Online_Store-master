using Lesson9_Online_Store_DataAccess.Contexts;
using Lesson9_Online_Store_DataAccess.Repositories.Abstracts;
using Lesson9_Online_Store_Domain.Entities.Concretes;
using Microsoft.EntityFrameworkCore;

namespace Lesson9_Online_Store_DataAccess.Repositories.Concrete;

public class ProductRepository : GenericRepository<Product>, IProductRepository
{
    public ProductRepository(AppDbContext appDbContext) : base(appDbContext)
    {
    }

    public async Task<List<Product>> GetAllWithCategoryAsync()
    {
        return await _context.Products
            .Include(x => x.Category)
            .Include(x => x.ProductTags!)
                .ThenInclude(x => x.Tag)
            .ToListAsync();
    }

    public async Task<Product?> GetByIdWithCategoryAsync(int id)
    {
        return await _context.Products
            .Include(x => x.Category)
            .Include(x => x.ProductTags!)
                .ThenInclude(x => x.Tag)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<List<Product>> GetPagedWithCategoryAsync(int page, int pageSize)
    {
        if (page <= 0) page = 1;
        if (pageSize <= 0) pageSize = 10;

        return await _context.Products
            .Include(x => x.Category)
            .Include(x => x.ProductTags!)
                .ThenInclude(x => x.Tag)
            .OrderByDescending(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<int> CountWithCategoryAsync()
    {
        return await _context.Products.CountAsync();
    }


    public async Task AddWithTagsAsync(Product product, IEnumerable<int> tagIds)
    {
        product.ProductTags = tagIds?.Distinct().Select(id => new ProductTag { TagId = id }).ToList();
        await _context.Products.AddAsync(product);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateWithTagsAsync(Product product, IEnumerable<int> tagIds)
    {
        var existing = await _context.Products
            .Include(x => x.ProductTags!)
            .FirstOrDefaultAsync(x => x.Id == product.Id);

        if (existing is null)
            return;

        existing.CategoryId = product.CategoryId;
        existing.Name = product.Name;
        existing.Description = product.Description;
        existing.Price = product.Price;
        existing.ProductCount = product.ProductCount;
        existing.ImageUrl = product.ImageUrl ?? existing.ImageUrl;
        existing.UpdateAt = DateTime.Now;

        // Replace tags
        var oldTags = existing.ProductTags?.ToList() ?? new List<ProductTag>();
        if (oldTags.Count > 0)
            _context.ProductTags.RemoveRange(oldTags);

        existing.ProductTags = tagIds?.Distinct().Select(id => new ProductTag { TagId = id }).ToList();

        await _context.SaveChangesAsync();
    }

    public async Task<bool> ExistsByNameAsync(string name, int? excludeId = null)
    {
        var query = _context.Products.AsQueryable();

        if (excludeId.HasValue)
            query = query.Where(x => x.Id != excludeId.Value);

        return await query.AnyAsync(x => x.Name != null && x.Name.ToLower() == name.ToLower());
    }
}
