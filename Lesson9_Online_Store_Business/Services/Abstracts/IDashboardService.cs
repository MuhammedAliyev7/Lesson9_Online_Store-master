namespace Lesson9_Online_Store_Business.Services.Abstracts;

public interface IDashboardService
{
    Task<(int ProductCount, int CategoryCount)> GetCountsAsync();
}
