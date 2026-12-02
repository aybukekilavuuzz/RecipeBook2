
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using RecipeBookApp.Interfaces;
using RecipeBookApp.Utilities;

namespace RecipeBookApp.Controls
{
    public class DashboardControl : UserControl
    {
        private readonly IRecipeService _recipeService;
        private readonly MainForm _mainForm;

        private FlowLayoutPanel _mainLayout;
        private Panel _welcomePanel;
        private FlowLayoutPanel _statsPanel;
        private FlowLayoutPanel _actionsPanel;
        private FlowLayoutPanel _recentRecipes;
        private Label _welcomeEmoji;

        public DashboardControl(IRecipeService recipeService, MainForm mainForm)
        {
            _recipeService = recipeService;
            _mainForm = mainForm;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.AutoScroll = true;
            this.BackColor = ThemeColors.Background;

            _mainLayout = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                Padding = new Padding(20, 20, 20, 30),
                BackColor = ThemeColors.Background
            };

            // WELCOME PANEL
            _welcomePanel = new Panel
            {
                Height = 190,
                Margin = new Padding(0, 0, 0, 22),
                BackColor = ThemeColors.Accent
            };

            _welcomePanel.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                using (LinearGradientBrush brush = new LinearGradientBrush(
                    _welcomePanel.ClientRectangle,
                    ThemeColors.Accent,
                    ThemeColors.Secondary,
                    LinearGradientMode.Horizontal))
                {
                    e.Graphics.FillRectangle(
                        brush, _welcomePanel.ClientRectangle);
                }

                using (SolidBrush decoration = new SolidBrush(
                    Color.FromArgb(35, 255, 255, 255)))
                {
                    e.Graphics.FillEllipse(
                        decoration,
                        _welcomePanel.Width - 190,
                        -65,
                        210,
                        210);

                    e.Graphics.FillEllipse(
                        decoration,
                        _welcomePanel.Width - 125,
                        110,
                        115,
                        115);

                    e.Graphics.FillEllipse(
                        decoration,
                        _welcomePanel.Width - 285,
                        125,
                        45,
                        45);
                }

                using (Pen detailPen = new Pen(
                    Color.FromArgb(65, 255, 255, 255), 2))
                {
                    e.Graphics.DrawEllipse(
                        detailPen,
                        _welcomePanel.Width - 245,
                        20,
                        55,
                        55);

                    e.Graphics.DrawEllipse(
                        detailPen,
                        _welcomePanel.Width - 95,
                        20,
                        30,
                        30);
                }
            };

            Label welcomeTitle = new Label
            {
                Text = "Mutfağına Hoş Geldin!",
                Font = new Font("Segoe UI", 23F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(30, 27),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            Label welcomeDescription = new Label
            {
                Text = "Bugün kendine güzel bir tarif seç ve mutfakta harikalar yarat.",
                Font = new Font("Segoe UI", 10.5F),
                ForeColor = Color.White,
                Location = new Point(33, 82),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            Label dailyMessage = new Label
            {
                Text = GetDailyGreeting(),
                Font = new Font("Segoe UI Semibold", 10F),
                ForeColor = Color.FromArgb(255, 245, 225),
                Location = new Point(33, 125),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            _welcomeEmoji = new Label
            {
                Text = "👩‍🍳",
                Font = new Font("Segoe UI Emoji", 68F),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            _welcomePanel.Controls.Add(welcomeTitle);
            _welcomePanel.Controls.Add(welcomeDescription);
            _welcomePanel.Controls.Add(dailyMessage);
            _welcomePanel.Controls.Add(_welcomeEmoji);

            // QUICK ACTIONS
            _actionsPanel = new FlowLayoutPanel
            {
                Height = 65,
                WrapContents = false,
                Margin = new Padding(0, 0, 0, 22),
                Padding = new Padding(0),
                BackColor = ThemeColors.Background
            };

            Button addButton = CreateActionButton(
                "+  Yeni Tarif Ekle",
                ThemeColors.Accent);

            addButton.Click += (s, e) =>
            {
                _mainForm.SetContent(
                    "Yeni Tarif Ekle",
                    new RecipeEditControl(_recipeService, _mainForm, null));
            };

            Button searchButton = CreateActionButton(
                "⌕  Tarif Ara",
                ThemeColors.Secondary);

            searchButton.Click += (s, e) =>
            {
                _mainForm.SetContent(
                    "Tarif Ara",
                    new SearchControl(_recipeService, _mainForm));
            };

            Button randomButton = CreateActionButton(
                "✦  Şansımı Dene",
                Color.FromArgb(155, 139, 190));

            randomButton.Click += (s, e) =>
            {
                var recipes = _recipeService.GetAllRecipes().ToList();

                if (recipes.Count == 0)
                {
                    MessageBox.Show(
                        "Henüz tarif bulunmuyor. Önce bir tarif ekleyebilirsin.",
                        "RecipeBook",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return;
                }

                Random random = new Random();
                var selected = recipes[random.Next(recipes.Count)];

                _mainForm.NavigateToRecipe(selected.Id);
            };

            _actionsPanel.Controls.Add(addButton);
            _actionsPanel.Controls.Add(searchButton);
            _actionsPanel.Controls.Add(randomButton);

            // STATISTICS
            _statsPanel = new FlowLayoutPanel
            {
                Height = 130,
                WrapContents = false,
                Margin = new Padding(0, 0, 0, 25),
                BackColor = ThemeColors.Background
            };

            int totalRecipes = _recipeService.GetTotalRecipeCount();
            int favoriteCount = _recipeService.GetFavoriteCount();

            int categoryCount = _recipeService.GetAllRecipes()
                .Select(r => r.Category)
                .Distinct()
                .Count();

            _statsPanel.Controls.Add(
                CreateStatCard(
                    "TOPLAM TARİF",
                    totalRecipes.ToString(),
                    ThemeColors.Accent,
                    ThemeColors.Peach));

            _statsPanel.Controls.Add(
                CreateStatCard(
                    "KATEGORİLER",
                    categoryCount.ToString(),
                    ThemeColors.Secondary,
                    ThemeColors.Hover));

            _statsPanel.Controls.Add(
                CreateStatCard(
                    "FAVORİLERİM",
                    favoriteCount.ToString(),
                    Color.FromArgb(155, 139, 190),
                    Color.FromArgb(241, 235, 250)));

            // RECENT RECIPES
            Label recentTitle = new Label
            {
                Text = "Son Eklenen Tarifler",
                Font = new Font("Segoe UI Semibold", 16F),
                ForeColor = ThemeColors.TextPrimary,
                AutoSize = true,
                Margin = new Padding(0, 5, 0, 15)
            };

            _recentRecipes = new FlowLayoutPanel
            {
                AutoSize = true,
                WrapContents = true,
                Margin = new Padding(0),
                Padding = new Padding(0),
                BackColor = ThemeColors.Background
            };

            var recipes = _recipeService.GetAllRecipes()
                .Take(4)
                .ToList();

            if (recipes.Count == 0)
            {
                Label emptyLabel = new Label
                {
                    Text = "Henüz tarif eklemedin. İlk tarifini oluşturmaya ne dersin?",
                    Font = new Font("Segoe UI", 10F),
                    ForeColor = ThemeColors.TextSecondary,
                    AutoSize = true,
                    Padding = new Padding(10)
                };

                _recentRecipes.Controls.Add(emptyLabel);
            }
            else
            {
                foreach (var recipe in recipes)
                {
                    _recentRecipes.Controls.Add(
                        new RecipeCard(recipe, _mainForm));
                }
            }

            // MAIN LAYOUT
            _mainLayout.Controls.Add(_welcomePanel);
            _mainLayout.Controls.Add(_actionsPanel);
            _mainLayout.Controls.Add(_statsPanel);
            _mainLayout.Controls.Add(recentTitle);
            _mainLayout.Controls.Add(_recentRecipes);

            this.Controls.Add(_mainLayout);

            UpdateLayoutWidths();

            this.Resize += (s, e) => UpdateLayoutWidths();
        }

        // DAILY GREETING
        private string GetDailyGreeting()
        {
            int hour = DateTime.Now.Hour;

            if (hour >= 6 && hour < 12)
                return "Günaydın! Güne lezzetli bir başlangıç yapmaya ne dersin?";

            if (hour >= 12 && hour < 18)
                return "İyi günler! Bugün mutfağında yeni lezzetler keşfet.";

            if (hour >= 18 && hour < 22)
                return "İyi akşamlar! Akşam yemeği için güzel bir tarif seç.";

            return "İyi geceler! Yarın denemek istediğin tarifleri keşfet.";
        }

        // ACTION BUTTON
        private Button CreateActionButton(string text, Color color)
        {
            Button button = new Button
            {
                Text = text,
                Size = new Size(175, 48),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 10F),
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 15, 0)
            };

            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor =
                ControlPaint.Dark(color, 0.10F);

            return button;
        }

        // STATISTIC CARD
        private Panel CreateStatCard(
            string title,
            string value,
            Color accentColor,
            Color backgroundColor)
        {
            Panel card = new Panel
            {
                Size = new Size(200, 105),
                BackColor = backgroundColor,
                Margin = new Padding(0, 0, 20, 0)
            };

            Panel accent = new Panel
            {
                Dock = DockStyle.Left,
                Width = 5,
                BackColor = accentColor
            };

            Label valueLabel = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 24F, FontStyle.Bold),
                ForeColor = accentColor,
                Location = new Point(15, 10),
                Size = new Size(170, 50),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label titleLabel = new Label
            {
                Text = title,
                Font = new Font("Segoe UI Semibold", 9F),
                ForeColor = ThemeColors.TextSecondary,
                Location = new Point(10, 65),
                Size = new Size(180, 25),
                TextAlign = ContentAlignment.MiddleCenter
            };

            card.Controls.Add(valueLabel);
            card.Controls.Add(titleLabel);
            card.Controls.Add(accent);

            return card;
        }

        // RESPONSIVE LAYOUT
        private void UpdateLayoutWidths()
        {
            int width = Math.Max(500, this.ClientSize.Width - 70);

            _welcomePanel.Width = width;
            _actionsPanel.Width = width;
            _statsPanel.Width = width;
            _recentRecipes.Width = width;

            if (_welcomeEmoji != null)
            {
                _welcomeEmoji.Location = new Point(
                    Math.Max(350, width - _welcomeEmoji.Width - 45),
                    20);
            }

            _welcomePanel.Invalidate();
        }
    }
}
