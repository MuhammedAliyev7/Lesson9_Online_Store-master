using FluentValidation;
using Lesson9_Online_Store_DataAccess.Repositories.Abstracts;
using Lesson9_Online_Store_Domain.Entities.Concretes;

namespace Lesson9_Online_Store_DataAccess.Validations.TagValidation;

public class TagValidator : AbstractValidator<Tag>
{
    private readonly ITagRepository _tagRepository;

    public TagValidator(ITagRepository tagRepository)
    {
        _tagRepository = tagRepository;

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Tag adı boş ola bilməz")
            .MaximumLength(100).WithMessage("Tag adı maksimum 100 simvol ola bilər");

        RuleFor(x => x)
            .MustAsync(BeUniqueTagName)
            .WithMessage("Bu tag artıq mövcuddur");
    }

    private async Task<bool> BeUniqueTagName(Tag tag, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(tag.Name))
            return true;

        var exists = await _tagRepository.ExistsByNameAsync(tag.Name, tag.Id == 0 ? null : tag.Id);
        return !exists;
    }
}
