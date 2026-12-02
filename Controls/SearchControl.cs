
using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using RecipeBookApp.Interfaces;
using RecipeBookApp.Models;
using RecipeBookApp.Utilities;

namespace RecipeBookApp.Controls
{
    public class SearchControl : UserControl
    {
        private readonly IRecipeService _recipeService;
        private readonly MainForm _mainForm;

        private TextBox _searchBox;
        private FlowLayoutPanel _resultsPanel;
        private ComboBox _categoryFilter;
        private ComboBox _difficultyFilter;
        private ComboBox _timeFilter;
        private Label _resultCountLabel;

        public SearchControl(IRecipeService recipeService, MainForm mainForm)
        {
            _recipeService = recipeService;
            _mainForm = mainForm;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.BackColor = ThemeColors.Background;

            Panel searchBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 115,
                BackColor = ThemeColors.Surface,
                Padding = new Padding(15)
            };

            _searchBox = new TextBox
            {
                Location = new Point(15, 12),
                Width = 500,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Font = new Font("Segoe UI", 11.5F),
                PlaceholderText = "Tarif adı veya malzeme ara...",
                BackColor = ThemeColors.SurfaceAlt,
                ForeColor = ThemeColors.TextPrimary,
                BorderStyle = BorderStyle.FixedSingle
            };

            FlowLayoutPanel filterPanel = new FlowLayoutPanel
            {
                Location = new Point(15, 55),
                Height = 40,
                Width = 750,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                AutoScroll = true,
                BackColor = ThemeColors.Surface
            };

            _categoryFilter = CreateFilterComboBox(190);
            _categoryFilter.Items.Add("Tüm kategoriler");

            foreach (CategoryType category in Enum.GetValues(typeof(CategoryType)))
            {
                _categoryFilter.Items.Add(GetCategoryName(category));
            }

            _categoryFilter.SelectedIndex = 0;

            _difficultyFilter = CreateFilterComboBox(140);
            _difficultyFilter.Items.AddRange(new object[]
            {
                "Tüm seviyeler",
                "Kolay",
                "Orta",
                "Zor"
            });

            _difficultyFilter.SelectedIndex = 0;

            _timeFilter = CreateFilterComboBox(150);
            _timeFilter.Items.AddRange(new object[]
            {
                "Tüm süreler",
                "0-30 dakika",
                "30-60 dakika",
                "60+ dakika"
            });

            _timeFilter.SelectedIndex = 0;

            _resultCountLabel = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 9F),
                ForeColor = ThemeColors.Secondary,
                Margin = new Padding(10, 8, 0, 0)
            };

            filterPanel.Controls.Add(_categoryFilter);
            filterPanel.Controls.Add(_difficultyFilter);
            filterPanel.Controls.Add(_timeFilter);
            filterPanel.Controls.Add(_resultCountLabel);

            searchBar.Controls.Add(_searchBox);
            searchBar.Controls.Add(filterPanel);

            _resultsPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(10, 20, 10, 10),
                AutoScroll = true,
                BackColor = ThemeColors.Background
            };

            this.Controls.Add(_resultsPanel);
            this.Controls.Add(searchBar);

            _searchBox.TextChanged += (s, e) => PerformSearch();
            _categoryFilter.SelectedIndexChanged += (s, e) => PerformSearch();
            _difficultyFilter.SelectedIndexChanged += (s, e) => PerformSearch();
            _timeFilter.SelectedIndexChanged += (s, e) => PerformSearch();

            PerformSearch();
        }

        private ComboBox CreateFilterComboBox(int width)
        {
            return new ComboBox
            {
                Width = width,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5F),
                BackColor = ThemeColors.SurfaceAlt,
                ForeColor = ThemeColors.TextPrimary,
                FlatStyle = FlatStyle.Flat
            };
        }

        private string GetCategoryName(CategoryType category)
        {
            return category switch
            {
                CategoryType.Corbalar => "Çorbalar",
                CategoryType.AnaYemekler => "Ana Yemekler",
                CategoryType.Kahvaltiliklar => "Kahvaltılıklar",
                CategoryType.AraOgunlerVeAtistirmaliklar => "Ara Öğünler",
                CategoryType.SalatalarVeMezeler => "Salatalar ve Mezeler",
                CategoryType.Icecekler => "İçecekler",
                CategoryType.Tatlilar => "Tatlılar",
                _ => "Genel"
            };
        }

        private void PerformSearch()
        {
            _resultsPanel.SuspendLayout();

            try
            {
                _resultsPanel.Controls.Clear();

                string query = _searchBox.Text?.Trim() ?? string.Empty;

                var results = _recipeService.SearchRecipes(query)
                    ?? Enumerable.Empty<Recipe>();

                if (_categoryFilter.SelectedIndex > 0)
                {
                    CategoryType category = Enum.GetValues(typeof(CategoryType))
                        .Cast<CategoryType>()
                        .ElementAt(_categoryFilter.SelectedIndex - 1);

                    results = results.Where(r => r.Category == category);
                }

                if (_difficultyFilter.SelectedIndex > 0)
                {
                    DifficultyLevel difficulty = (DifficultyLevel)
                        (_difficultyFilter.SelectedIndex - 1);

                    results = results.Where(r => r.Difficulty == difficulty);
                }

                switch (_timeFilter.SelectedIndex)
                {
                    case 1:
                        results = results.Where(r =>
                            r.PrepTimeMinutes + r.CookTimeMinutes <= 30);
                        break;

                    case 2:
                        results = results.Where(r =>
                            r.PrepTimeMinutes + r.CookTimeMinutes > 30 &&
                            r.PrepTimeMinutes + r.CookTimeMinutes <= 60);
                        break;

                    case 3:
                        results = results.Where(r =>
                            r.PrepTimeMinutes + r.CookTimeMinutes > 60);
                        break;
                }

                var recipeList = results.ToList();

                _resultCountLabel.Text = $"{recipeList.Count} tarif bulundu";

                if (recipeList.Count == 0)
                {
                    Label noResultLbl = new Label
                    {
                        Text = "Aradığınız kriterlere uygun tarif bulunamadı.",
                        Font = new Font("Segoe UI", 12F, FontStyle.Italic),
                        ForeColor = ThemeColors.TextSecondary,
                        AutoSize = true,
                        Margin = new Padding(10, 20, 0, 0)
                    };

                    _resultsPanel.Controls.Add(noResultLbl);
                }
                else
                {
                    foreach (var recipe in recipeList)
                    {
                        _resultsPanel.Controls.Add(
                            new RecipeCard(recipe, _mainForm));
                    }
                }
            }
            finally
            {
                _resultsPanel.ResumeLayout();
            }
        }
    }
}
