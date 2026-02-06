using Lesson9_Online_Store_Domain.Entities.Abstracts;

namespace Lesson9_Online_Store_Domain.Entities.Concretes;

public class Tag : BaseEntity
{
    public string? Name { get; set; }
    public virtual ICollection<ProductTag>? ProductTags { get; set; }
}
