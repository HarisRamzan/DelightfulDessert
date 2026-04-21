namespace DelightfulDessert.Application.Common.Interfaces;

public interface IFileStorageService
{
    Task<string> UploadFileAsync(Stream fileStream, string fileName, string folder);
    Task<bool> DeleteFileAsync(string fileUrl);
    Task<List<string>> UploadMultipleFilesAsync(List<(Stream stream, string fileName)> files, string folder);
}
