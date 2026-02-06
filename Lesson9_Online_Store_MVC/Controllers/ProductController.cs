using Lesson9_Online_Store_Business.Services.Abstracts;
using Lesson9_Online_Store_Domain.Entities.Concretes;
using Lesson9_Online_Store_MVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Lesson9_Online_Store_MVC.Controllers;

public class ProductController : Controller
{
    private readonly IProductService _productService;
    private readonly ICategoryService _categoryService;
    private readonly ITagService _tagService;
    private readonly IFileService _fileService;

    public ProductController(
        IProductService productService,
        ICategoryService categoryService,
        ITagService tagService,
        IFileService fileService)
    {
        _productService = productService;
        _categoryService = categoryService;
        _tagService = tagService;
        _fileService = fileService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllProduct(int page = 1, int pageSize = 10)
        => View(await _productService.GetPagedWithCategoryAsync(page, pageSize));

    [HttpGet]
    public async Task<IActionResult> AddProduct()
    {
        await FillSelectListsAsync();
        return View(new ProductCreateVm());
    }

    [HttpPost]
    public async Task<IActionResult> AddProduct(ProductCreateVm vm)
    {
        await FillSelectListsAsync(selectedTagIds: vm.TagIds);

        if (!ModelState.IsValid)
            return View(vm);

        var imageUrl = await _fileService.SaveImageAsync(vm.ImageFile);

        var product = new Product
        {
            CategoryId = vm.CategoryId,
            Name = vm.Name,
            Description = vm.Description,
            Price = vm.Price,
            ProductCount = vm.ProductCount,
            ImageUrl = imageUrl
        };

        await _productService.AddWithTagsAsync(product, vm.TagIds);
        return RedirectToAction(nameof(GetAllProduct));
    }

    [HttpGet]
    public async Task<IActionResult> UpdateProduct(int id)
    {
        var product = await _productService.GetByIdWithCategoryAsync(id);
        if (product is null)
            return RedirectToAction(nameof(GetAllProduct));

        var selectedTagIds = product.ProductTags?.Select(x => x.TagId).ToList() ?? new List<int>();
        await FillSelectListsAsync(product.CategoryId, selectedTagIds);

        var vm = new ProductUpdateVm
        {
            Id = product.Id,
            CategoryId = product.CategoryId,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            ProductCount = product.ProductCount,
            ExistingImageUrl = product.ImageUrl,
            TagIds = selectedTagIds
        };

        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateProduct(ProductUpdateVm vm)
    {
        await FillSelectListsAsync(vm.CategoryId, vm.TagIds);

        if (!ModelState.IsValid)
            return View(vm);

        string? imageUrl = vm.ExistingImageUrl;

        if (vm.ImageFile is not null && vm.ImageFile.Length > 0)
        {
            // delete old
            _fileService.DeleteFileIfExists(vm.ExistingImageUrl);
            imageUrl = await _fileService.SaveImageAsync(vm.ImageFile);
        }

        var product = new Product
        {
            Id = vm.Id,
            CategoryId = vm.CategoryId,
            Name = vm.Name,
            Description = vm.Description,
            Price = vm.Price,
            ProductCount = vm.ProductCount,
            ImageUrl = imageUrl
        };

        await _productService.UpdateWithTagsAsync(product, vm.TagIds);
        return RedirectToAction(nameof(GetAllProduct));
    }

    [HttpGet]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        // Optional: delete image
        var product = await _productService.GetByIdAsync(id);
        if (product?.ImageUrl is not null)
            _fileService.DeleteFileIfExists(product.ImageUrl);

        await _productService.DeleteAsync(id);
        return RedirectToAction(nameof(GetAllProduct));
    }

    private async Task FillSelectListsAsync(int? selectedCategoryId = null, List<int>? selectedTagIds = null)
    {
        var categories = await _categoryService.GetAllAsync();
        ViewBag.CategorySelectList = new SelectList(categories, "Id", "Name", selectedCategoryId);

        var tags = await _tagService.GetAllAsync();
        ViewBag.TagMultiSelectList = new MultiSelectList(tags, "Id", "Name", selectedTagIds);
    }
}
