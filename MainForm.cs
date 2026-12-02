
using System;
using System.Drawing;
using System.Windows.Forms;
using RecipeBookApp.Utilities;
using RecipeBookApp.Interfaces;
using RecipeBookApp.Services;
using RecipeBookApp.Controls;

namespace RecipeBookApp
{
    public partial class MainForm : Form
    {
        private readonly IRecipeService _recipeService;

        private Panel _sidebar;
        private Panel _mainContent;
        private Panel _headerPanel;
        private Label _titleLabel;
        private FlowLayoutPanel _sidebarMenu;
        private Button _activeButton;

        public MainForm()
        {
            _recipeService = new RecipeService();

            InitializeComponent();
            SetupUI();

            ShowDashboard();
        }

        private void SetupUI()
        {
            Text = "RecipeBook — Kişisel Tarif Defterim";
            Size = new Size(1200, 800);
            MinimumSize = new Size(1000, 650);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = ThemeColors.Background;
            Font = new Font("Segoe UI", 10F);

            CreateMainContent();
            CreateSidebar();
        }

        private void CreateMainContent()
        {
            _mainContent = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = ThemeColors.Background,
                Padding = new Padding(25, 12, 25, 20)
            };

            _headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 65,
                BackColor = ThemeColors.Background
            };

            _titleLabel = new Label
            {
                Text = "Ana Sayfa",
                Font = new Font("Segoe UI Semibold", 21F),
                ForeColor = ThemeColors.TextPrimary,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };

            _headerPanel.Controls.Add(_titleLabel);
            _mainContent.Controls.Add(_headerPanel);

            Controls.Add(_mainContent);
        }

        private void CreateSidebar()
        {
            _sidebar = new Panel
            {
                Width = 250,
                Dock = DockStyle.Left,
                BackColor = ThemeColors.Sidebar
            };

            Panel logoPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 115,
                BackColor = ThemeColors.Sidebar
            };

            Label logoLabel = new Label
            {
                Text = "RecipeBook",
                Font = new Font("Segoe UI Semibold", 23F),
                ForeColor = ThemeColors.Accent,
                Dock = DockStyle.Top,
                Height = 75,
                TextAlign = ContentAlignment.BottomCenter
            };

            Label logoSubtitle = new Label
            {
                Text = "KİŞİSEL TARİF DEFTERİN",
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = ThemeColors.TextSecondary,
                Dock = DockStyle.Top,
                Height = 25,
                TextAlign = ContentAlignment.MiddleCenter
            };

            logoPanel.Controls.Add(logoSubtitle);
            logoPanel.Controls.Add(logoLabel);

            _sidebarMenu = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                BackColor = ThemeColors.Sidebar,
                Padding = new Padding(10, 18, 10, 10)
            };

            Button dashboardButton = AddSidebarButton(
                "⌂     Ana Sayfa", ShowDashboard);

            AddSidebarButton("▦     Kategoriler", ShowCategories);
            AddSidebarButton("♡     Favorilerim", ShowFavorites);
            AddSidebarButton("⌕     Tarif Ara", ShowSearch);
            AddSidebarButton("+     Yeni Tarif Ekle", ShowAddRecipe);

            Label footerLabel = new Label
            {
                Text = "Lezzetli anılar burada başlar.",
                Font = new Font("Segoe UI", 8.5F, FontStyle.Italic),
                ForeColor = ThemeColors.TextSecondary,
                Dock = DockStyle.Bottom,
                Height = 45,
                TextAlign = ContentAlignment.MiddleCenter
            };

            _sidebar.Controls.Add(_sidebarMenu);
            _sidebar.Controls.Add(footerLabel);
            _sidebar.Controls.Add(logoPanel);

            Controls.Add(_sidebar);

            SetActiveButton(dashboardButton);
        }

        private Button AddSidebarButton(string text, Action onClick)
        {
            Button btn = new Button
            {
                Text = text,
                Width = 210,
                Height = 48,
                Margin = new Padding(0, 5, 0, 5),
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(16, 0, 5, 0),
                BackColor = ThemeColors.Sidebar,
                ForeColor = ThemeColors.TextPrimary,
                Font = new Font("Segoe UI", 10F),
                Cursor = Cursors.Hand
            };

            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = ThemeColors.Hover;

            btn.Click += (s, e) =>
            {
                SetActiveButton(btn);
                onClick();
            };

            _sidebarMenu.Controls.Add(btn);

            return btn;
        }

        private void SetActiveButton(Button button)
        {
            if (_activeButton != null)
            {
                _activeButton.BackColor = ThemeColors.Sidebar;
                _activeButton.ForeColor = ThemeColors.TextPrimary;
                _activeButton.Font = new Font("Segoe UI", 10F);
            }

            _activeButton = button;

            _activeButton.BackColor = ThemeColors.Accent;
            _activeButton.ForeColor = Color.White;
            _activeButton.Font = new Font("Segoe UI Semibold", 10F);
        }

        public void SetContent(string title, UserControl control)
        {
            _titleLabel.Text = title;

            _mainContent.SuspendLayout();

            _mainContent.Controls.Clear();

            control.Dock = DockStyle.Fill;

            _mainContent.Controls.Add(control);
            _mainContent.Controls.Add(_headerPanel);

            _headerPanel.Dock = DockStyle.Top;
            _headerPanel.Height = 65;

            _mainContent.ResumeLayout(true);
        }

        private void ShowDashboard()
        {
            SetContent("Ana Sayfa",
                new DashboardControl(_recipeService, this));
        }

        private void ShowCategories()
        {
            SetContent("Kategoriler",
                new CategoriesControl(_recipeService, this));
        }

        private void ShowFavorites()
        {
            SetContent("Favorilerim",
                new RecipeListControl(_recipeService, this, "Favorilerim"));
        }

        private void ShowSearch()
        {
            SetContent("Tarif Ara",
                new SearchControl(_recipeService, this));
        }

        private void ShowAddRecipe()
        {
            SetContent("Yeni Tarif Ekle",
                new RecipeEditControl(_recipeService, this, null));
        }

        public void NavigateToCategory(
            Models.CategoryType category, string categoryName)
        {
            SetContent(categoryName,
                new RecipeListControl(_recipeService, this, category));
        }

        public void NavigateToRecipe(Guid recipeId)
        {
            var recipe = _recipeService.GetRecipeById(recipeId);

            if (recipe != null)
            {
                SetContent(recipe.Name,
                    new RecipeDetailControl(_recipeService, this, recipeId));
            }
        }

        public void NavigateToEditRecipe(Guid recipeId)
        {
            SetContent("Tarifi Düzenle",
                new RecipeEditControl(_recipeService, this, recipeId));
        }
    }
}
