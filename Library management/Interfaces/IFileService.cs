namespace Library_management.Interfaces
{
    public interface IFileService
    {
        Task<string> SaveFileAsync(IFormFile file, string[] allowedExtensions);
        void DeleteFile(string fileName);
    }
}