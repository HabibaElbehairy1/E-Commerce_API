using E_Commerce.Application.Interfaces;
using Microsoft.AspNetCore.Hosting;
using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.Infrastructure.Services
{
    public class ImageService : IImageService
    {
        private readonly IWebHostEnvironment _environment;

        private const long MaxFileSize = 5 * 1024 * 1024;

        private static readonly HashSet<string> AllowedExtensions =
            new(StringComparer.OrdinalIgnoreCase)
            {
                ".jpg",
                ".jpeg",
                ".png",
                ".webp"
            };

        public ImageService(IWebHostEnvironment environment)
        {
            _environment = environment;
        }


        public async Task<string> SaveImageAsync(Stream imageStream, string fileExtension, long fileLength, CancellationToken ct = default)
        {
            if (imageStream is null || !imageStream.CanRead)
                throw new ArgumentException("Invalid image stream.");

            if (fileLength <= 0 || fileLength > MaxFileSize)
                throw new ArgumentException("Image size must be between 1 byte and 5 MB.");

            var extension = fileExtension.ToLowerInvariant();

            if (!AllowedExtensions.Contains(extension))
                throw new ArgumentException("Unsupported image format.");

            var webRootPath = _environment.WebRootPath;

            if (string.IsNullOrWhiteSpace(webRootPath))
            {
                webRootPath = Path.Combine(
                    _environment.ContentRootPath,
                    "wwwroot");
            }

            var folderPath = Path.Combine(
                webRootPath,
                "images",
                "products");

            Directory.CreateDirectory(folderPath);

            var fileName = $"{Guid.NewGuid():N}{extension}";

            var filePath = Path.Combine(folderPath, fileName);

            await using var fileStream = new FileStream(
                filePath,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None,
                81920,
                useAsync: true);

            await imageStream.CopyToAsync(fileStream, ct);

            return $"/images/products/{fileName}";
        }

        public Task DeleteImageAsync(string imageUrl, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(imageUrl))
                return Task.CompletedTask;

            var fileName = Path.GetFileName(imageUrl);

            var webRootPath = _environment.WebRootPath;

            if (string.IsNullOrWhiteSpace(webRootPath))
            {
                webRootPath = Path.Combine(
                    _environment.ContentRootPath,
                    "wwwroot");
            }

            var filePath = Path.Combine(
                webRootPath,
                "images",
                "products",
                fileName);

            if (File.Exists(filePath))
                File.Delete(filePath);

            return Task.CompletedTask;
        }
    
    }
}
