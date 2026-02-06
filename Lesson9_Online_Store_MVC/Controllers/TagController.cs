using Lesson9_Online_Store_Business.Services.Abstracts;
using Lesson9_Online_Store_Domain.Entities.Concretes;
using Microsoft.AspNetCore.Mvc;

namespace Lesson9_Online_Store_MVC.Controllers;

public class TagController : Controller
{
    private readonly ITagService _tagService;

    public TagController(ITagService tagService)
    {
        _tagService = tagService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllTag(int page = 1, int pageSize = 10)
        => View(await _tagService.GetPagedAsync(page, pageSize));

    [HttpGet]
    public IActionResult AddTag() => View();

    [HttpPost]
    public async Task<IActionResult> AddTag(Tag tag)
    {
        if (!ModelState.IsValid)
            return View(tag);

        await _tagService.AddAsync(tag);
        return RedirectToAction(nameof(GetAllTag));
    }

    [HttpGet]
    public async Task<IActionResult> UpdateTag(int id)
    {
        var tag = await _tagService.GetByIdAsync(id);
        if (tag is null)
            return RedirectToAction(nameof(GetAllTag));

        return View(tag);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateTag(Tag tag)
    {
        if (!ModelState.IsValid)
            return View(tag);

        await _tagService.UpdateAsync(tag);
        return RedirectToAction(nameof(GetAllTag));
    }

    [HttpGet]
    public async Task<IActionResult> DeleteTag(int id)
    {
        await _tagService.DeleteAsync(id);
        return RedirectToAction(nameof(GetAllTag));
    }
}
