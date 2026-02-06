using FluentValidation;
using Lesson9_Online_Store_DataAccess.Repositories.Abstracts;
using Lesson9_Online_Store_Domain.Entities.Concretes;

namespace Lesson9_Online_Store_DataAccess.Validations.CategoryValidation;

public class CategoryValidator : AbstractValidator<Category>
{
    private readonly ICategoryRepository _categoryRepository;

    public CategoryValidator(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Category adı boş ola bilməz")
            .MaximumLength(100).WithMessage("Category adı maksimum 100 simvol ola bilər");

        RuleFor(x => x)
            .MustAsync(BeUniqueCategoryName)
            .WithMessage("Bu category artıq mövcuddur");
    }

    private async Task<bool> BeUniqueCategoryName(Category category, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(category.Name))
            return true;

        var exists = await _categoryRepository.ExistsByNameAsync(category.Name, category.Id == 0 ? null : category.Id);
        return !exists;
    }
}
