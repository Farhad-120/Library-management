namespace Library_management.Services
{
    using Library_management.Interfaces;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Hosting;
    using System.IO;
    using System.Threading.Tasks;
    using System;
    using System.Linq;

    public class FileService : IFileService
    {
        private readonly IWebHostEnvironment _env;

        public FileService(IWebHostEnvironment env)
        {
            _env = env;
        }

        public async Task<string> SaveFileAsync(IFormFile file, string[] allowedExtensions)
        {
            if (file == null) return null!;

            // wwwroot/Uploads ফোল্ডারের পাথ নির্ধারণ
            var contentPath = _env.WebRootPath;
            var path = Path.Combine(contentPath, "Uploads");

            // ফোল্ডার না থাকলে তৈরি করা
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }

            // ফাইল এক্সটেনশন চেক করা (যেমন: .jpg, .png)
            var ext = Path.GetExtension(file.FileName).ToLower();
            if (!allowedExtensions.Contains(ext))
            {
                throw new Exception($"Only {string.Join(",", allowedExtensions)} extensions are allowed!");
            }

            // ফাইলের একটি ইউনিক নাম তৈরি করা (যাতে একই নামের ফাইল ওভাররাইট না হয়)
            var fileName = $"{Guid.NewGuid()}{ext}";
            var fileNameWithPath = Path.Combine(path, fileName);

            // ফাইলটি সেভ করা
            using var stream = new FileStream(fileNameWithPath, FileMode.Create);
            await file.CopyToAsync(stream);

            return fileName; // ডাটাবেসে সেভ করার জন্য ফাইলের নাম রিটার্ন করবে
        }

        public void DeleteFile(string fileName)
        {
            if (string.IsNullOrEmpty(fileName)) return;

            var path = Path.Combine(_env.WebRootPath, "Uploads", fileName);
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }
}