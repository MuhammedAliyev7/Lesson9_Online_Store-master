using Lesson9_Online_Store_Domain.Entities.Abstracts;

namespace Lesson9_Online_Store_Domain.Entities.Concretes;

public class ProductTag : BaseEntity
{
    public int ProductId { get; set; }
    public int TagId { get; set; }

    public virtual Product? Product { get; set; }
    public virtual Tag? Tag { get; set; }
}
