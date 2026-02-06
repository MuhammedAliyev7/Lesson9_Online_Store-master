using Lesson9_Online_Store_Business.Services.Abstracts;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace Lesson9_Online_Store_Business.Services.Concretes;

public class FileService : IFileService
{
    private readonly IWebHostEnvironment _env;

    public FileService(IWebHostEnvironment env)
    {
        _env = env;
    }

    public async Task<string?> SaveImageAsync(IFormFile? file, string folderName = "uploads")
    {
        if (file is null || file.Length == 0)
            return null;

        var webRoot = _env.WebRootPath;
        if (string.IsNullOrWhiteSpace(webRoot))
            return null;

        var uploadsDir = Path.Combine(webRoot, folderName);
        Directory.CreateDirectory(uploadsDir);

        var ext = Path.GetExtension(file.FileName);
        var safeExt = string.IsNullOrWhiteSpace(ext) ? ".jpg" : ext;
        var fileName = $"{Guid.NewGuid():N}{safeExt}";
        var fullPath = Path.Combine(uploadsDir, fileName);

        using var fs = new FileStream(fullPath, FileMode.Create);
        await file.CopyToAsync(fs);

        return $"/{folderName}/{fileName}";
    }

    public void DeleteFileIfExists(string? relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
            return;

        // relativePath like /uploads/xxx.jpg
        var cleaned = relativePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
        var full = Path.Combine(_env.WebRootPath, cleaned);

        if (File.Exists(full))
            File.Delete(full);
    }
}
