using FluentValidation;
using Lesson9_Online_Store_DataAccess.Repositories.Abstracts;
using Lesson9_Online_Store_MVC.Models;

namespace Lesson9_Online_Store_MVC.Validations;

public class ProductCreateVmValidator : AbstractValidator<ProductCreateVm>
{
    private readonly IProductRepository _productRepository;

    public ProductCreateVmValidator(IProductRepository productRepository)
    {
        _productRepository = productRepository;

        RuleFor(x => x.CategoryId)
            .GreaterThan(0).WithMessage("Category seçilməlidir");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Product adı boş ola bilməz")
            .MaximumLength(150).WithMessage("Product adı maksimum 150 simvol ola bilər");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description boş ola bilməz")
            .MaximumLength(500).WithMessage("Description maksimum 500 simvol ola bilər");

        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("Qiymət 0-dan böyük olmalıdır");

        RuleFor(x => x.ProductCount)
            .GreaterThanOrEqualTo(0).WithMessage("Miqdar mənfi ola bilməz");

        RuleFor(x => x)
            .MustAsync(BeUniqueProductName)
            .WithMessage("Bu product adı artıq mövcuddur");

        RuleFor(x => x.ImageFile)
            .Must(file => file == null || file.Length <= 2 * 1024 * 1024)
            .WithMessage("Şəkil maksimum 2MB ola bilər");
    }

    private async Task<bool> BeUniqueProductName(ProductCreateVm vm, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(vm.Name))
            return true;

        var exists = await _productRepository.ExistsByNameAsync(vm.Name);
        return !exists;
    }
}
