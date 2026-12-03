
using System;
using System.IO;

namespace RecipeBookApp.Services
{
    public class ImageStorageService
    {
        private readonly string _basePath;
        private readonly string _dataFolder;
        private readonly string _imageFolder;

        public ImageStorageService()
        {
            _basePath = AppContext.BaseDirectory;

            _dataFolder = Path.Combine(
                _basePath,
                "Data"
            );

            _imageFolder = Path.Combine(
                _dataFolder,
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

            string extension = Path.GetExtension(sourcePath);

            string fileName =
                Guid.NewGuid().ToString() + extension;

            string destinationPath = Path.Combine(
                _imageFolder,
                fileName
            );

            File.Copy(sourcePath, destinationPath, true);

            return Path.Combine("Data", "Images", fileName);
        }

        public string GetAbsolutePath(string? imagePath)
        {
            if (string.IsNullOrWhiteSpace(imagePath))
                return string.Empty;

            if (Path.IsPathRooted(imagePath))
            {
                return File.Exists(imagePath)
                    ? imagePath
                    : string.Empty;
            }

            string normalizedPath = imagePath.Replace(
                '\\',
                Path.DirectorySeparatorChar
            ).Replace(
                '/',
                Path.DirectorySeparatorChar
            );

            string fullPath = Path.GetFullPath(
                Path.Combine(_basePath, normalizedPath)
            );

            string imagesRoot = Path.GetFullPath(_imageFolder)
                + Path.DirectorySeparatorChar;

            // Eski Images\dosya.jpg yollarını da destekle.
            if (!File.Exists(fullPath) &&
                normalizedPath.StartsWith(
                    "Images" + Path.DirectorySeparatorChar,
                    StringComparison.OrdinalIgnoreCase))
            {
                string fileName = Path.GetFileName(normalizedPath);

                fullPath = Path.Combine(
                    _imageFolder,
                    fileName
                );
            }

            fullPath = Path.GetFullPath(fullPath);

            if (!fullPath.StartsWith(
                imagesRoot,
                StringComparison.OrdinalIgnoreCase))
            {
                return string.Empty;
            }

            return File.Exists(fullPath)
                ? fullPath
                : string.Empty;
        }

        public string MigrateImage(string? imagePath)
        {
            if (string.IsNullOrWhiteSpace(imagePath))
                return string.Empty;

            // Eski mutlak dosya yollarını yeni klasöre taşı.
            if (Path.IsPathRooted(imagePath))
            {
                if (!File.Exists(imagePath))
                    return imagePath;

                return SaveImage(imagePath);
            }

            string normalizedPath = imagePath.Replace(
                '\\',
                Path.DirectorySeparatorChar
            ).Replace(
                '/',
                Path.DirectorySeparatorChar
            );

            // Yeni konumda zaten varsa değiştirme.
            string currentPath = Path.Combine(
                _basePath,
                normalizedPath
            );

            if (File.Exists(currentPath) &&
                normalizedPath.StartsWith(
                    "Data" + Path.DirectorySeparatorChar +
                    "Images" + Path.DirectorySeparatorChar,
                    StringComparison.OrdinalIgnoreCase))
            {
                return normalizedPath;
            }

            // Eski Images\dosya.jpg kayıtlarını dönüştür.
            if (normalizedPath.StartsWith(
                "Images" + Path.DirectorySeparatorChar,
                StringComparison.OrdinalIgnoreCase))
            {
                string fileName = Path.GetFileName(normalizedPath);

                string newPath = Path.Combine(
                    _imageFolder,
                    fileName
                );

                if (File.Exists(newPath))
                {
                    return Path.Combine(
                        "Data",
                        "Images",
                        fileName
                    );
                }
            }

            return normalizedPath;
        }
    }
}
