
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

            string dataFolder = Path.Combine(
                _basePath,
                "Data"
            );

            _imageFolder = Path.Combine(
                dataFolder,
                "Images"
            );

            Directory.CreateDirectory(_imageFolder);
        }

        public string SaveImage(string sourcePath)
        {
            if (!File.Exists(sourcePath))
                throw new FileNotFoundException(
                    "Fotoğraf bulunamadı.",
                    sourcePath
                );

            string fullSource = Path.GetFullPath(sourcePath);
            string fullImageFolder = Path.GetFullPath(_imageFolder);

            // Fotoğraf zaten hedef klasördeyse tekrar kopyalama.
            if (string.Equals(
                Path.GetDirectoryName(fullSource),
                fullImageFolder,
                StringComparison.OrdinalIgnoreCase))
            {
                return Path.Combine(
                    "Data", "Images",
                    Path.GetFileName(fullSource)
                );
            }

            string extension = Path.GetExtension(sourcePath);
            string fileName = Guid.NewGuid().ToString() + extension;

            string destinationPath = Path.Combine(
                _imageFolder,
                fileName
            );

            File.Copy(sourcePath, destinationPath, true);

            return Path.Combine(
                "Data", "Images", fileName
            );
        }

        public string GetAbsolutePath(string? imagePath)
        {
            if (string.IsNullOrWhiteSpace(imagePath))
                return string.Empty;

            // Önce kayıtlı yolun kendisini kontrol et.
            if (Path.IsPathRooted(imagePath))
            {
                if (File.Exists(imagePath))
                    return imagePath;
            }
            else
            {
                string normalized = imagePath.Replace(
                    '\\',
                    Path.DirectorySeparatorChar
                ).Replace(
                    '/',
                    Path.DirectorySeparatorChar
                );

                string directPath = Path.GetFullPath(
                    Path.Combine(_basePath, normalized)
                );

                if (File.Exists(directPath))
                    return directPath;
            }

            // Eski yol bulunamadıysa dosya adını ortak klasörde ara.
            string fileName = Path.GetFileName(imagePath);

            if (string.IsNullOrWhiteSpace(fileName))
                return string.Empty;

            string newPath = Path.Combine(
                _imageFolder,
                fileName
            );

            if (File.Exists(newPath))
                return newPath;

            // Eski uygulama konumundaki Images klasörünü de kontrol et.
            string oldPath = Path.Combine(
                _basePath,
                "Images",
                fileName
            );

            if (File.Exists(oldPath))
                return oldPath;

            return string.Empty;
        }

        public string MigrateImage(string? imagePath)
        {
            if (string.IsNullOrWhiteSpace(imagePath))
                return string.Empty;

            string resolvedPath = GetAbsolutePath(imagePath);

            if (string.IsNullOrEmpty(resolvedPath))
                return imagePath;

            string fullResolved = Path.GetFullPath(resolvedPath);
            string fullImageFolder = Path.GetFullPath(_imageFolder);

            if (string.Equals(
                Path.GetDirectoryName(fullResolved),
                fullImageFolder,
                StringComparison.OrdinalIgnoreCase))
            {
                return Path.Combine(
                    "Data",
                    "Images",
                    Path.GetFileName(fullResolved)
                );
            }

            return SaveImage(resolvedPath);
        }
    }
}
