using Lesson9_Online_Store_Business.Services.Abstracts;

namespace Lesson9_Online_Store_Business.Services.Concretes;

public class DashboardService : IDashboardService
{
    private readonly IProductService _productService;
    private readonly ICategoryService _categoryService;

    public DashboardService(IProductService productService, ICategoryService categoryService)
    {
        _productService = productService;
        _categoryService = categoryService;
    }

    public async Task<(int ProductCount, int CategoryCount)> GetCountsAsync()
    {
        var productCount = await _productService.CountAsync();
        var categoryCount = await _categoryService.CountAsync();

        return (productCount, categoryCount);
    }
}
