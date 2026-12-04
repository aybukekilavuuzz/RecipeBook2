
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

            _dataFolder = Path.Combine(_basePath, "Data");
            _imageFolder = Path.Combine(_dataFolder, "Images");

            Directory.CreateDirectory(_dataFolder);
            Directory.CreateDirectory(_imageFolder);
        }

        // Fotoğrafı uygulamanın ortak Images klasörüne kaydeder.
        public string SaveImage(string sourcePath)
        {
            if (string.IsNullOrWhiteSpace(sourcePath) ||
                !File.Exists(sourcePath))
            {
                throw new FileNotFoundException(
                    "Kaydedilecek fotoğraf bulunamadı.",
                    sourcePath);
            }

            string fullSource = Path.GetFullPath(sourcePath);
            string fullImageFolder = Path.GetFullPath(_imageFolder);

            // Fotoğraf zaten hedef klasördeyse tekrar kopyalama.
            if (string.Equals(
                Path.GetDirectoryName(fullSource),
                fullImageFolder,
                StringComparison.OrdinalIgnoreCase))
            {
                return Path.Combine(
                    "Data",
                    "Images",
                    Path.GetFileName(fullSource));
            }

            string extension = Path.GetExtension(sourcePath);
            string fileName = Guid.NewGuid().ToString("N") + extension;

            string destinationPath = Path.Combine(
                _imageFolder,
                fileName);

            File.Copy(fullSource, destinationPath, false);

            return Path.Combine(
                "Data",
                "Images",
                fileName);
        }

        // JSON içerisinde bulunan fotoğraf yolunu gerçek dosya yoluna çevirir.
        public string GetAbsolutePath(string? imagePath)
        {
            if (string.IsNullOrWhiteSpace(imagePath))
                return string.Empty;

            string normalized = imagePath
                .Replace('\\', Path.DirectorySeparatorChar)
                .Replace('/', Path.DirectorySeparatorChar);

            // Önce tam dosya yolunu kontrol et.
            if (Path.IsPathRooted(normalized))
            {
                if (File.Exists(normalized))
                    return normalized;
            }
            else
            {
                string directPath = Path.GetFullPath(
                    Path.Combine(_basePath, normalized));

                if (File.Exists(directPath))
                    return directPath;
            }

            // Eski JSON yolları için dosya adını kullan.
            string fileName = Path.GetFileName(normalized);

            if (string.IsNullOrWhiteSpace(fileName))
                return string.Empty;

            // Yeni standart konum.
            string newPath = Path.Combine(_imageFolder, fileName);

            if (File.Exists(newPath))
                return newPath;

            // Eski Images klasörü.
            string oldPath = Path.Combine(
                _basePath,
                "Images",
                fileName);

            if (File.Exists(oldPath))
                return oldPath;

            // Eski Data klasörü veya proje konumundan gelebilecek dosyalar.
            string oldDataPath = Path.Combine(
                _basePath,
                "Data",
                fileName);

            if (File.Exists(oldDataPath))
                return oldDataPath;

            return string.Empty;
        }

        // Eski fotoğraf yollarını yeni standart konuma taşır.
        public string MigrateImage(string? imagePath)
        {
            if (string.IsNullOrWhiteSpace(imagePath))
                return string.Empty;

            string resolvedPath = GetAbsolutePath(imagePath);

            // Dosya bulunamadıysa eski yolu silme veya değiştirme.
            if (string.IsNullOrWhiteSpace(resolvedPath))
                return imagePath;

            string fullResolved = Path.GetFullPath(resolvedPath);
            string fullImageFolder = Path.GetFullPath(_imageFolder);

            // Zaten doğru klasördeyse yalnızca yolunu standartlaştır.
            if (string.Equals(
                Path.GetDirectoryName(fullResolved),
                fullImageFolder,
                StringComparison.OrdinalIgnoreCase))
            {
                return Path.Combine(
                    "Data",
                    "Images",
                    Path.GetFileName(fullResolved));
            }

            // Eski klasördeyse yeni klasöre kopyala.
            return SaveImage(fullResolved);
        }
    }
}
