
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

            _filePath = Path.Combine(dataFolder, "recipes.json");

            string appDataPath = Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData);

            _oldFilePath = Path.Combine(
                appDataPath, "RecipeBook", "recipes.json");

            _imageStorageService = new ImageStorageService();
        }

        public List<Recipe> LoadRecipes()
        {
            try
            {
                // Yeni konumda veri yoksa eski dosyayı kullan.
                if (!File.Exists(_filePath) && File.Exists(_oldFilePath))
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
                    // Kapak fotoğrafının yolunu güncelle.
                    if (!string.IsNullOrWhiteSpace(recipe.CoverImagePath))
                    {
                        string newCoverPath =
                            _imageStorageService.MigrateImage(
                                recipe.CoverImagePath);

                        if (newCoverPath != recipe.CoverImagePath)
                        {
                            recipe.CoverImagePath = newCoverPath;
                            migrationNeeded = true;
                        }
                    }

                    // Tarif adımlarındaki fotoğrafları güncelle.
                    recipe.ImagePaths ??= new List<string>();

                    for (int i = 0; i < recipe.ImagePaths.Count; i++)
                    {
                        string oldImagePath = recipe.ImagePaths[i];

                        string newImagePath =
                            _imageStorageService.MigrateImage(oldImagePath);

                        if (newImagePath != oldImagePath)
                        {
                            recipe.ImagePaths[i] = newImagePath;
                            migrationNeeded = true;
                        }
                    }
                }

                // Değişiklik varsa yeni JSON dosyasına kaydet.
                if (migrationNeeded)
                {
                    SaveRecipes(recipes);
                }

                return recipes;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Veriler yüklenirken hata: " + ex.Message);
                return new List<Recipe>();
            }
        }

        public void SaveRecipes(List<Recipe> recipes)
        {
            try
            {
                string json = JsonSerializer.Serialize(
                    recipes,
                    new JsonSerializerOptions
                    {
                        WriteIndented = true
                    });

                File.WriteAllText(_filePath, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Veriler kaydedilirken hata: " + ex.Message);
            }
        }
    }
}
