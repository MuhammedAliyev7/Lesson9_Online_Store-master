using Lesson9_Online_Store_Business.Services.Abstracts;
using Lesson9_Online_Store_Domain.Entities.Concretes;
using Microsoft.AspNetCore.Mvc;

namespace Lesson9_Online_Store_MVC.Controllers;

public class CategoryController : Controller
{
    private readonly ICategoryService _categoryService;

    public CategoryController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllCategory(int page = 1, int pageSize = 10)
        => View(await _categoryService.GetPagedAsync(page, pageSize));

    [HttpGet]
    public IActionResult AddCategory() => View();

    [HttpPost]
    public async Task<IActionResult> AddCategory(Category category)
    {
        if (!ModelState.IsValid)
            return View(category);

        await _categoryService.AddAsync(category);
        return RedirectToAction(nameof(GetAllCategory));
    }

    [HttpGet]
    public async Task<IActionResult> UpdateCategory(int id)
    {
        var category = await _categoryService.GetByIdAsync(id);
        if (category is null)
            return RedirectToAction(nameof(GetAllCategory));

        return View(category);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateCategory(Category category)
    {
        if (!ModelState.IsValid)
            return View(category);

        await _categoryService.UpdateAsync(category);
        return RedirectToAction(nameof(GetAllCategory));
    }

    [HttpGet]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        await _categoryService.DeleteAsync(id);
        return RedirectToAction(nameof(GetAllCategory));
    }
}
