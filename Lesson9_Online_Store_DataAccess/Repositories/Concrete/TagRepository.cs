using Lesson9_Online_Store_DataAccess.Contexts;
using Lesson9_Online_Store_DataAccess.Repositories.Abstracts;
using Lesson9_Online_Store_Domain.Entities.Concretes;
using Microsoft.EntityFrameworkCore;

namespace Lesson9_Online_Store_DataAccess.Repositories.Concrete;

public class TagRepository : GenericRepository<Tag>, ITagRepository
{
    public TagRepository(AppDbContext appDbContext) : base(appDbContext) { }

    public async Task<bool> ExistsByNameAsync(string name, int? excludeId = null)
    {
        var query = _context.Tags.AsQueryable();

        if (excludeId.HasValue)
            query = query.Where(x => x.Id != excludeId.Value);

        return await query.AnyAsync(x => x.Name != null && x.Name.ToLower() == name.ToLower());
    }
}
