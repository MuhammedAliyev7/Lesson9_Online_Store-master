namespace Lesson9_Online_Store_MVC.Models;

public class PaginationViewModel
{
    public int Page { get; set; }
    public int TotalPages { get; set; }
    public int PageSize { get; set; }
    public string Controller { get; set; } = "";
    public string Action { get; set; } = "";
}
