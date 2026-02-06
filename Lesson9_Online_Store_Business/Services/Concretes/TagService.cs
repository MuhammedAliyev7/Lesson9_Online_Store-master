using Lesson9_Online_Store_Business.Models;
using Lesson9_Online_Store_Business.Services.Abstracts;
using Lesson9_Online_Store_DataAccess.Repositories.Abstracts;
using Lesson9_Online_Store_Domain.Entities.Concretes;

namespace Lesson9_Online_Store_Business.Services.Concretes;

public class TagService : ITagService
{
    private readonly ITagRepository _tagRepository;

    public TagService(ITagRepository tagRepository)
    {
        _tagRepository = tagRepository;
    }

    public Task<List<Tag>> GetAllAsync() => _tagRepository.GetAllAsync();

    public async Task<PagedResult<Tag>> GetPagedAsync(int page, int pageSize)
    {
        var items = await _tagRepository.GetPagedAsync(page, pageSize);
        var total = await _tagRepository.CountAsync();
        return new PagedResult<Tag> { Items = items, Page = page, PageSize = pageSize, TotalCount = total };
    }

    public async Task<Tag?> GetByIdAsync(int id)
    {
        return await _tagRepository.GetByIdAsync(id);
    }

    public Task AddAsync(Tag tag) => _tagRepository.AddAsync(tag);

    public Task UpdateAsync(Tag tag) => _tagRepository.UpdateAsync(tag);

    public Task DeleteAsync(int id) => _tagRepository.DeleteAsnyc(id);

    public Task<int> CountAsync() => _tagRepository.CountAsync();
}
