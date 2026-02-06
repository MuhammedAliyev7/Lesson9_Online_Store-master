using Microsoft.AspNetCore.Http;

namespace Lesson9_Online_Store_Business.Services.Abstracts;

public interface IFileService
{
    Task<string?> SaveImageAsync(IFormFile? file, string folderName = "uploads");
    void DeleteFileIfExists(string? relativePath);
}
