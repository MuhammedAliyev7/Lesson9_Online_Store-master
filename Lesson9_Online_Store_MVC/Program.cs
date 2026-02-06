using FluentValidation;
using FluentValidation.AspNetCore;
using Lesson9_Online_Store_Business.Services.Abstracts;
using Lesson9_Online_Store_Business.Services.Concretes;
using Lesson9_Online_Store_DataAccess.Contexts;
using Lesson9_Online_Store_DataAccess.Repositories.Abstracts;
using Lesson9_Online_Store_DataAccess.Repositories.Concrete;
using Lesson9_Online_Store_DataAccess.Validations.CategoryValidation;
using Lesson9_Online_Store_DataAccess.Validations.ProductValidation;
using Lesson9_Online_Store_DataAccess.Validations.TagValidation;
using Microsoft.EntityFrameworkCore;
using Lesson9_Online_Store_Domain.Entities.Concretes;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllersWithViews();


builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddFluentValidationClientsideAdapters();
builder.Services.AddValidatorsFromAssemblyContaining<ProductValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<CategoryValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<TagValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<Lesson9_Online_Store_MVC.Validations.ProductCreateVmValidator>();

builder.Services.AddDbContext<AppDbContext>(
    opt => opt.UseSqlServer(
        builder.Configuration.GetConnectionString("SqlServer")
        )
);


builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<ITagRepository, TagRepository>();


builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<ITagService, TagService>();
builder.Services.AddScoped<IFileService, FileService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();

var app = builder.Build();


using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();

    
    if (!db.Categories.Any())
    {
        db.Categories.AddRange(
            new Category { Name = "Phones" },
            new Category { Name = "Laptops" },
            new Category { Name = "Accessories" }
        );
        db.SaveChanges();
    }

   
    if (!db.Tags.Any())
    {
        db.Tags.AddRange(
            new Tag { Name = "New" },
            new Tag { Name = "Sale" },
            new Tag { Name = "Popular" },
            new Tag { Name = "Premium" }
        );
        db.SaveChanges();
    }
}



if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Admin}/{action=Dashboard}/{id?}");

app.Run();
