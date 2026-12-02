
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using RecipeBookApp.Interfaces;
using RecipeBookApp.Models;
using RecipeBookApp.Utilities;

namespace RecipeBookApp.Controls
{
    public class RecipeListControl : UserControl
    {
        private readonly IRecipeService _recipeService;
        private readonly MainForm _mainForm;
        private readonly CategoryType? _category;
        private readonly string _specialType;

        public RecipeListControl(
            IRecipeService recipeService,
            MainForm mainForm,
            CategoryType category)
        {
            _recipeService = recipeService;
            _mainForm = mainForm;
            _category = category;
            InitializeComponent();
        }

        public RecipeListControl(
            IRecipeService recipeService,
            MainForm mainForm,
            string specialType)
        {
            _recipeService = recipeService;
            _mainForm = mainForm;
            _specialType = specialType;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.AutoScroll = true;
            this.BackColor = ThemeColors.Background;

            FlowLayoutPanel flowPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(10, 20, 10, 20),
                AutoScroll = true,
                WrapContents = true,
                BackColor = ThemeColors.Background
            };

            IEnumerable<Recipe> recipes;

            if (_specialType == "Favorilerim")
            {
                recipes = _recipeService.GetFavoriteRecipes();
            }
            else if (_category.HasValue)
            {
                recipes = _recipeService.GetRecipesByCategory(_category.Value);
            }
            else
            {
                recipes = _recipeService.GetAllRecipes();
            }

            var recipeList = recipes.ToList();

            foreach (var recipe in recipeList)
            {
                flowPanel.Controls.Add(new RecipeCard(recipe, _mainForm));
            }

            if (!recipeList.Any())
            {
                Label emptyLabel = new Label
                {
                    Text = "Henüz tarif bulunamadı.",
                    Font = new Font("Segoe UI", 12F, FontStyle.Italic),
                    ForeColor = ThemeColors.TextSecondary,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Dock = DockStyle.Fill,
                    BackColor = ThemeColors.Background
                };

                this.Controls.Add(emptyLabel);
            }

            this.Controls.Add(flowPanel);
        }
    }
}
