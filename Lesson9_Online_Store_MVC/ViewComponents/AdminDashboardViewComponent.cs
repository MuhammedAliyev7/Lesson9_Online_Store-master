using Lesson9_Online_Store_Business.Services.Abstracts;
using Lesson9_Online_Store_MVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lesson9_Online_Store_MVC.ViewComponents;

public class AdminDashboardViewComponent : ViewComponent
{
    private readonly IDashboardService _dashboardService;

    public AdminDashboardViewComponent(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var counts = await _dashboardService.GetCountsAsync();

        var dashBoardGetAll = new List<DashBoardGetAll>()
        {
            new DashBoardGetAll(){Name = "Product", Count = counts.ProductCount},
            new DashBoardGetAll(){Name = "Category", Count = counts.CategoryCount},
        };

        return View(dashBoardGetAll);
    }
}
