using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace Application.Services.FileService
{
    public interface IFileService
    {
        Task<string> SaveFileAsync(IFormFile file, string folder);
        void DeleteFile(string? filePath);
    }
}
