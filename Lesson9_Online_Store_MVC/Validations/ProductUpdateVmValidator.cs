using FluentValidation;
using Lesson9_Online_Store_DataAccess.Repositories.Abstracts;
using Lesson9_Online_Store_MVC.Models;

namespace Lesson9_Online_Store_MVC.Validations;

public class ProductUpdateVmValidator : AbstractValidator<ProductUpdateVm>
{
    private readonly IProductRepository _productRepository;

    public ProductUpdateVmValidator(IProductRepository productRepository)
    {
        _productRepository = productRepository;

        Include(new ProductCreateVmValidator(productRepository));

        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Id düzgün deyil");

        RuleFor(x => x)
            .MustAsync(BeUniqueProductName)
            .WithMessage("Bu product adı artıq mövcuddur");
    }

    private async Task<bool> BeUniqueProductName(ProductUpdateVm vm, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(vm.Name))
            return true;

        var exists = await _productRepository.ExistsByNameAsync(vm.Name, vm.Id);
        return !exists;
    }
}
