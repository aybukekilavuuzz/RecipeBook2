
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using RecipeBookApp.Interfaces;
using RecipeBookApp.Models;
using RecipeBookApp.Utilities;

namespace RecipeBookApp.Controls
{
    public class CategoriesControl : UserControl
    {
        private readonly IRecipeService _recipeService;
        private readonly MainForm _mainForm;
        private FlowLayoutPanel _flowPanel;

        public CategoriesControl(IRecipeService recipeService, MainForm mainForm)
        {
            _recipeService = recipeService;
            _mainForm = mainForm;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.AutoScroll = true;
            this.BackColor = ThemeColors.Background;

            _flowPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                WrapContents = true,
                Padding = new Padding(15, 20, 15, 20),
                BackColor = ThemeColors.Background
            };

            AddCategoryCard(
                "Çorbalar", CategoryType.Corbalar,
                "Corbalar.jpg", "🍲",
                ThemeColors.Accent);

            AddCategoryCard(
                "Ana Yemekler", CategoryType.AnaYemekler,
                "AnaYemekler.jpg", "🍗",
                ThemeColors.Secondary);

            AddCategoryCard(
                "Kahvaltılıklar", CategoryType.Kahvaltiliklar,
                "Kahvaltiliklar.jpg", "🍳",
                Color.FromArgb(190, 151, 91));

            AddCategoryCard(
                "Ara Öğünler ve Atıştırmalıklar",
                CategoryType.AraOgunlerVeAtistirmaliklar,
                "Atistirmaliklar.jpg", "🥪",
                Color.FromArgb(196, 135, 105));

            AddCategoryCard(
                "Salatalar ve Mezeler",
                CategoryType.SalatalarVeMezeler,
                "Salatalar.jpg", "🥗",
                ThemeColors.Secondary);

            AddCategoryCard(
                "İçecekler", CategoryType.Icecekler,
                "Icecekler.jpg", "🥤",
                Color.FromArgb(104, 157, 173));

            AddCategoryCard(
                "Tatlılar", CategoryType.Tatlilar,
                "Tatlilar.jpg", "🍰",
                Color.FromArgb(175, 139, 181));

            this.Controls.Add(_flowPanel);
        }

        private void AddCategoryCard(
            string name,
            CategoryType type,
            string imageName,
            string emoji,
            Color accentColor)
        {
            int count = _recipeService.GetRecipesByCategory(type).Count();

            Panel card = new Panel
            {
                Size = new Size(235, 265),
                BackColor = ThemeColors.Surface,
                Margin = new Padding(0, 0, 20, 20),
                Cursor = Cursors.Hand
            };

            // IMAGE AREA
            Panel imagePanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 170,
                BackColor = ThemeColors.SurfaceAlt
            };

            string imagePath = Path.Combine(
                Application.StartupPath,
                "Assets",
                "Categories",
                imageName);

            if (File.Exists(imagePath))
            {
                try
                {
                    Image categoryImage;

                    using (Image original = Image.FromFile(imagePath))
                    {
                        categoryImage = new Bitmap(original);
                    }

                    PictureBox picture = new PictureBox
                    {
                        Dock = DockStyle.Fill,
                        Image = categoryImage,
                        SizeMode = PictureBoxSizeMode.Zoom,
                        Cursor = Cursors.Hand,
                        BackColor = ThemeColors.SurfaceAlt
                    };

                    imagePanel.Controls.Add(picture);
                }
                catch
                {
                    AddEmojiPlaceholder(imagePanel, emoji, accentColor);
                }
            }
            else
            {
                AddEmojiPlaceholder(imagePanel, emoji, accentColor);
            }

            
            // CATEGORY NAME
            Label nameLabel = new Label
            {
                Text = name == "Ara Öğünler ve Atıştırmalıklar"
                    ? "Ara Öğünler ve\nAtıştırmalıklar"
                    : name,
                Font = new Font("Segoe UI Semibold", 10.5F),
                ForeColor = ThemeColors.TextPrimary,
                Location = new Point(12, 175),
                Size = new Size(211, 48),
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand,
                AutoEllipsis = false
            };


            // RECIPE COUNT
            Label countLabel = new Label
            {
                Text = $"{count} Tarif",
                Font = new Font("Segoe UI", 9F),
                ForeColor = accentColor,
                Location = new Point(12, 225),
                Size = new Size(205, 25),
                Cursor = Cursors.Hand
            };

            // SMALL ACCENT LINE
            Panel accentLine = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 4,
                BackColor = accentColor
            };

            card.Controls.Add(countLabel);
            card.Controls.Add(nameLabel);
            card.Controls.Add(imagePanel);
            card.Controls.Add(accentLine);

            // CARD BORDER
            card.Paint += (s, e) =>
            {
                using (Pen borderPen = new Pen(ThemeColors.Border))
                {
                    e.Graphics.DrawRectangle(
                        borderPen,
                        0,
                        0,
                        card.Width - 1,
                        card.Height - 1);
                }
            };

            // HOVER EFFECT
            card.MouseEnter += (s, e) =>
            {
                card.BackColor = ThemeColors.Hover;
            };

            card.MouseLeave += (s, e) =>
            {
                card.BackColor = ThemeColors.Surface;
            };

            // CLICK NAVIGATION
            AttachClickEvents(card, type, name);

            _flowPanel.Controls.Add(card);
        }

        private void AddEmojiPlaceholder(
            Panel container,
            string emoji,
            Color accentColor)
        {
            container.BackColor = ThemeColors.Peach;

            Label emojiLabel = new Label
            {
                Text = emoji,
                Font = new Font("Segoe UI Emoji", 55F),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent,
                ForeColor = accentColor
            };

            container.Controls.Add(emojiLabel);
        }

        private void AttachClickEvents(
            Control parent,
            CategoryType type,
            string name)
        {
            parent.Click += (s, e) =>
            {
                _mainForm.NavigateToCategory(type, name);
            };

            foreach (Control control in parent.Controls)
            {
                AttachClickEvents(control, type, name);
            }
        }
    }
}
