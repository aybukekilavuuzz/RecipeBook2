
using System;
using System.Collections.Generic;
using System.Linq;
using RecipeBookApp.Interfaces;
using RecipeBookApp.Models;
using RecipeBookApp.Data;

namespace RecipeBookApp.Services
{
    public class RecipeService : IRecipeService
    {
        private readonly JsonDataService _jsonDataService;
        private List<Recipe> _recipes;

        public RecipeService()
        {
            _jsonDataService = new JsonDataService();
            _recipes = _jsonDataService.LoadRecipes();

            if (_recipes.Count == 0)
            {
                _recipes = InitialData.GetSeedRecipes();
                _jsonDataService.SaveRecipes(_recipes);
            }
        }

        public IEnumerable<Recipe> GetAllRecipes() =>
            _recipes.OrderByDescending(r => r.CreatedAt);

        public Recipe GetRecipeById(Guid id) =>
            _recipes.FirstOrDefault(r => r.Id == id);

        public IEnumerable<Recipe> GetRecipesByCategory(CategoryType category) =>
            _recipes.Where(r => r.Category == category)
                    .OrderBy(r => r.Name);

        public IEnumerable<Recipe> GetFavoriteRecipes() =>
            _recipes.Where(r => r.IsFavorite)
                    .OrderBy(r => r.Name);

        public IEnumerable<Recipe> GetRecipesByDifficulty(DifficultyLevel difficulty) =>
            _recipes.Where(r => r.Difficulty == difficulty)
                    .OrderBy(r => r.Name);

        public IEnumerable<Recipe> GetRecipesByMaxTime(int maxMinutes) =>
            _recipes.Where(r => r.PrepTimeMinutes + r.CookTimeMinutes <= maxMinutes)
                    .OrderBy(r => r.PrepTimeMinutes + r.CookTimeMinutes);

        public IEnumerable<Recipe> SearchRecipes(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return GetAllRecipes();

            return _recipes.Where(r =>
                r.Name.Contains(query, StringComparison.CurrentCultureIgnoreCase) ||
                r.Description.Contains(query, StringComparison.CurrentCultureIgnoreCase) ||
                r.DisplayCategory.Contains(query, StringComparison.CurrentCultureIgnoreCase) ||
                r.Ingredients.Any(i =>
                    i.Contains(query, StringComparison.CurrentCultureIgnoreCase))
            ).OrderBy(r => r.Name);
        }

        public void AddRecipe(Recipe recipe)
        {
            if (recipe == null)
                throw new ArgumentNullException(nameof(recipe));

            _recipes.Add(recipe);
            _jsonDataService.SaveRecipes(_recipes);
        }

        public void UpdateRecipe(Recipe recipe)
        {
            if (recipe == null)
                throw new ArgumentNullException(nameof(recipe));

            var existing = GetRecipeById(recipe.Id);

            if (existing != null)
            {
                recipe.UpdatedAt = DateTime.Now;
                int index = _recipes.IndexOf(existing);
                _recipes[index] = recipe;
                _jsonDataService.SaveRecipes(_recipes);
            }
        }

        public void DeleteRecipe(Guid id)
        {
            var recipe = GetRecipeById(id);

            if (recipe != null)
            {
                _recipes.Remove(recipe);
                _jsonDataService.SaveRecipes(_recipes);
            }
        }

        public void ToggleFavorite(Guid id)
        {
            var recipe = GetRecipeById(id);

            if (recipe != null)
            {
                recipe.IsFavorite = !recipe.IsFavorite;
                recipe.UpdatedAt = DateTime.Now;
                _jsonDataService.SaveRecipes(_recipes);
            }
        }

        public int GetTotalRecipeCount() => _recipes.Count;

        public int GetFavoriteCount() =>
            _recipes.Count(r => r.IsFavorite);
    }
}
