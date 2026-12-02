using System;
using System.Collections.Generic;
using RecipeBookApp.Models;

namespace RecipeBookApp.Interfaces
{
    public interface IRecipeService
    {
        IEnumerable<Recipe> GetAllRecipes();
        Recipe GetRecipeById(Guid id);
        IEnumerable<Recipe> GetRecipesByCategory(CategoryType category);
        IEnumerable<Recipe> GetFavoriteRecipes();
        IEnumerable<Recipe> SearchRecipes(string query);

        IEnumerable<Recipe> GetRecipesByDifficulty(DifficultyLevel difficulty);
        IEnumerable<Recipe> GetRecipesByMaxTime(int maxMinutes);

        void AddRecipe(Recipe recipe);
        void UpdateRecipe(Recipe recipe);
        void DeleteRecipe(Guid id);
        void ToggleFavorite(Guid id);

        int GetTotalRecipeCount();
        int GetFavoriteCount();
    }
}