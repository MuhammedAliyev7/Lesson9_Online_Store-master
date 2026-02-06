using FluentValidation;
using Lesson9_Online_Store_DataAccess.Repositories.Abstracts;
using Lesson9_Online_Store_Domain.Entities.Concretes;

namespace Lesson9_Online_Store_DataAccess.Validations.ProductValidation;

public class ProductValidator : AbstractValidator<Product>
{
    private readonly IProductRepository _productRepository;

    public ProductValidator(IProductRepository productRepository)
    {
        _productRepository = productRepository;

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

        RuleFor(x => x.CategoryId)
            .GreaterThan(0).WithMessage("Category seçilməlidir");

        RuleFor(x => x)
            .MustAsync(BeUniqueProductName)
            .WithMessage("Bu product adı artıq mövcuddur");
    }

    private async Task<bool> BeUniqueProductName(Product product, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(product.Name))
            return true;

        var exists = await _productRepository.ExistsByNameAsync(product.Name, product.Id == 0 ? null : product.Id);
        return !exists;
    }
}
