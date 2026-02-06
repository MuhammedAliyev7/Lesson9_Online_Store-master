using Microsoft.AspNetCore.Http;

namespace Lesson9_Online_Store_MVC.Models;

public class ProductCreateVm
{
    public int CategoryId { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public double Price { get; set; }
    public int ProductCount { get; set; }
    public IFormFile? ImageFile { get; set; }
    public List<int> TagIds { get; set; } = new();
}
