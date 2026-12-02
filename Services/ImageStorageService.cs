
using System;
using System.IO;

namespace RecipeBookApp.Services
{
    public class ImageStorageService
    {
        private readonly string _basePath;
        private readonly string _imageFolder;

        public ImageStorageService()
        {
            _basePath = AppContext.BaseDirectory;
            _imageFolder = Path.Combine(_basePath, "Images");

            Directory.CreateDirectory(_imageFolder);
        }

        public string SaveImage(string sourcePath)
        {
            if (!File.Exists(sourcePath))
                throw new FileNotFoundException("Fotoğraf bulunamadı.", sourcePath);

            string extension = Path.GetExtension(sourcePath);
            string fileName = Guid.NewGuid().ToString() + extension;
            string destinationPath = Path.Combine(_imageFolder, fileName);

            File.Copy(sourcePath, destinationPath, true);

            return Path.Combine("Images", fileName);
        }

        public string GetAbsolutePath(string? imagePath)
        {
            if (string.IsNullOrWhiteSpace(imagePath))
                return string.Empty;

            if (Path.IsPathRooted(imagePath))
                return imagePath;

            return Path.Combine(_basePath, imagePath);
        }

        public string MigrateImage(string? imagePath)
        {
            if (string.IsNullOrWhiteSpace(imagePath))
                return string.Empty;

            if (!Path.IsPathRooted(imagePath))
                return imagePath;

            if (!File.Exists(imagePath))
                return imagePath;

            return SaveImage(imagePath);
        }
    }
}
