
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using RecipeBookApp.Models;

namespace RecipeBookApp.Services
{
    public class JsonDataService
    {
        private readonly string _filePath;
        private readonly string _oldFilePath;
        private readonly ImageStorageService _imageStorageService;

        public JsonDataService()
        {
            string basePath = AppContext.BaseDirectory;

            string dataFolder = Path.Combine(basePath, "Data");

            Directory.CreateDirectory(dataFolder);

            _filePath = Path.Combine(
                dataFolder,
                "recipes.json");

            string appDataPath = Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData);

            _oldFilePath = Path.Combine(
                appDataPath,
                "RecipeBook",
                "recipes.json");

            _imageStorageService = new ImageStorageService();
        }

        public List<Recipe> LoadRecipes()
        {
            try
            {
                // Yeni konumda JSON yoksa eski konumdaki veriyi kurtar.
                if (!File.Exists(_filePath) &&
                    File.Exists(_oldFilePath))
                {
                    File.Copy(_oldFilePath, _filePath, false);
                }

                if (!File.Exists(_filePath))
                    return new List<Recipe>();

                string json = File.ReadAllText(_filePath);

                List<Recipe> recipes =
                    JsonSerializer.Deserialize<List<Recipe>>(json)
                    ?? new List<Recipe>();

                bool migrationNeeded = false;

                foreach (Recipe recipe in recipes)
                {
                    // Kapak fotoğrafı.
                    if (!string.IsNullOrWhiteSpace(
                        recipe.CoverImagePath))
                    {
                        string oldPath = recipe.CoverImagePath;

                        string newPath =
                            _imageStorageService.MigrateImage(oldPath);

                        if (newPath != oldPath)
                        {
                            recipe.CoverImagePath = newPath;
                            migrationNeeded = true;
                        }
                    }

                    // Adım fotoğrafları.
                    if (recipe.ImagePaths == null)
                    {
                        recipe.ImagePaths = new List<string>();
                        migrationNeeded = true;
                    }

                    for (int i = 0; i < recipe.ImagePaths.Count; i++)
                    {
                        string oldPath = recipe.ImagePaths[i];

                        string newPath =
                            _imageStorageService.MigrateImage(oldPath);

                        if (newPath != oldPath)
                        {
                            recipe.ImagePaths[i] = newPath;
                            migrationNeeded = true;
                        }
                    }
                }

                // Değişiklik varsa JSON dosyasını güncelle.
                if (migrationNeeded)
                {
                    SaveRecipes(recipes);
                }

                return recipes;
            }
            catch (Exception ex)
            {
                // Hata olduğunda boş liste döndürerek tarifleri
                // yanlışlıkla yok olmuş gibi göstermiyoruz.
                throw new InvalidDataException(
                    "Tarifler yüklenemedi. JSON dosyanızı ve fotoğraf klasörünüzü kontrol edin.",
                    ex);
            }
        }

        public void SaveRecipes(List<Recipe> recipes)
        {
            string json = JsonSerializer.Serialize(
                recipes,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            string tempPath = _filePath + ".tmp";

            try
            {
                File.WriteAllText(tempPath, json);

                // Önce geçici dosyaya yaz, ardından asıl dosyayı güncelle.
                if (File.Exists(_filePath))
                {
                    File.Move(tempPath, _filePath, true);
                }
                else
                {
                    File.Move(tempPath, _filePath);
                }
            }
            catch
            {
                if (File.Exists(tempPath))
                    File.Delete(tempPath);

                throw;
            }
        }
    }
}
