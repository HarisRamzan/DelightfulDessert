using DelightfulDessert.Application.Common.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace DelightfulDessert.Infrastructure.Services;

public class FileStorageService : IFileStorageService
{
    private readonly IWebHostEnvironment _environment;
    private readonly string _uploadFolder;

    public FileStorageService(IWebHostEnvironment environment)
    {
        _environment = environment;
        _uploadFolder = Path.Combine(_environment.WebRootPath, "uploads");

        if (!Directory.Exists(_uploadFolder))
        {
            Directory.CreateDirectory(_uploadFolder);
        }
    }

    public async Task<string> UploadFileAsync(Stream fileStream, string fileName, string folder)
    {
        try
        {
            var folderPath = Path.Combine(_uploadFolder, folder);
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            var uniqueFileName = $"{Guid.NewGuid()}_{fileName}";
            var filePath = Path.Combine(folderPath, uniqueFileName);

            using (var fileStreamWriter = new FileStream(filePath, FileMode.Create))
            {
                await fileStream.CopyToAsync(fileStreamWriter);
            }

            return $"/uploads/{folder}/{uniqueFileName}";
        }
        catch (Exception ex)
        {
            throw new Exception($"File upload failed: {ex.Message}");
        }
    }

    public Task<bool> DeleteFileAsync(string fileUrl)
    {
        try
        {
            if (string.IsNullOrEmpty(fileUrl))
                return Task.FromResult(false);

            var filePath = Path.Combine(_environment.WebRootPath, fileUrl.TrimStart('/'));

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
                return Task.FromResult(true);
            }

            return Task.FromResult(false);
        }
        catch
        {
            return Task.FromResult(false);
        }
    }

    public async Task<List<string>> UploadMultipleFilesAsync(List<(Stream stream, string fileName)> files, string folder)
    {
        var uploadedFiles = new List<string>();

        foreach (var file in files)
        {
            var fileUrl = await UploadFileAsync(file.stream, file.fileName, folder);
            uploadedFiles.Add(fileUrl);
        }

        return uploadedFiles;
    }
}
