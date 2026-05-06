using EmployeeManagement.Models;

namespace EmployeeManagement.Services
{
    public interface IBlobService
    {
        Task<string> UploadProfileImageAsync(IFormFile file);
        Task<List<string>> UploadDocumentsAsync(List<IFormFile> files);
        Task<string> UploadFileAsync(IFormFile file, string containerName);
        Task DeleteFileAsync(string fileUrl);
    }
}
