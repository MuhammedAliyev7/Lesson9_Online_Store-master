using Lesson9_Online_Store_Domain.Entities.Concretes;

namespace Lesson9_Online_Store_DataAccess.Repositories.Abstracts;

public interface ITagRepository : IGenericRepository<Tag>
{
    Task<bool> ExistsByNameAsync(string name, int? excludeId = null);
}
