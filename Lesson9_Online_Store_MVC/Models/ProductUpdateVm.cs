using Microsoft.AspNetCore.Http;

namespace Lesson9_Online_Store_MVC.Models;

public class ProductUpdateVm : ProductCreateVm
{
    public int Id { get; set; }
    public string? ExistingImageUrl { get; set; }
}
