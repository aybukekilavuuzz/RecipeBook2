
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using RecipeBookApp.Models;
using RecipeBookApp.Utilities;
using RecipeBookApp.Services;

namespace RecipeBookApp.Controls
{
    public class RecipeCard : Panel
    {
        private readonly Recipe _recipe;
        private readonly MainForm _mainForm;
        private readonly ImageStorageService _imageStorageService;

        public RecipeCard(Recipe recipe, MainForm mainForm)
        {
            _recipe = recipe;
            _mainForm = mainForm;
            _imageStorageService = new ImageStorageService();

            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Size = new Size(220, 280);
            BackColor = ThemeColors.Surface;
            Margin = new Padding(0, 0, 20, 20);
            Cursor = Cursors.Hand;
            BorderStyle = BorderStyle.FixedSingle;

            // KAPAK FOTOĞRAFI ALANI
            Panel imagePlaceholder = new Panel
            {
                Size = new Size(220, 150),
                BackColor = ThemeColors.SurfaceAlt,
                Dock = DockStyle.Top
            };

            // KAPAK FOTOĞRAFI VARSA GÖSTER
            string absoluteImagePath =
                _imageStorageService.GetAbsolutePath(_recipe.CoverImagePath);

            if (!string.IsNullOrWhiteSpace(absoluteImagePath) &&
                File.Exists(absoluteImagePath))
            {
                try
                {
                    Image coverImage;

                    // Dosyanın kilitlenmesini önlemek için kopyasını yükle
                    using (FileStream stream = new FileStream(
                        absoluteImagePath,
                        FileMode.Open,
                        FileAccess.Read,
                        FileShare.ReadWrite))
                    {
                        using (Image originalImage = Image.FromStream(stream))
                        {
                            coverImage = new Bitmap(originalImage);
                        }
                    }

                    PictureBox coverPicture = new PictureBox
                    {
                        Dock = DockStyle.Fill,
                        SizeMode = PictureBoxSizeMode.Zoom,
                        Image = coverImage,
                        BackColor = ThemeColors.SurfaceAlt,
                        Cursor = Cursors.Hand
                    };

                    imagePlaceholder.Controls.Add(coverPicture);
                }
                catch
                {
                    AddPlaceholderLetter(imagePlaceholder);
                }
            }
            else
            {
                AddPlaceholderLetter(imagePlaceholder);
            }

            // TARİF ADI
            Label nameLabel = new Label
            {
                Text = _recipe.Name,
                Font = new Font("Segoe UI Semibold", 11F),
                ForeColor = ThemeColors.TextPrimary,
                Dock = DockStyle.Top,
                Height = 40,
                Padding = new Padding(10, 5, 10, 0),
                AutoEllipsis = true,
                BackColor = ThemeColors.Surface
            };

            // KATEGORİ
            Label categoryLabel = new Label
            {
                Text = _recipe.DisplayCategory,
                Font = new Font("Segoe UI", 9F),
                ForeColor = ThemeColors.Secondary,
                Dock = DockStyle.Top,
                Height = 25,
                Padding = new Padding(10, 0, 10, 0),
                BackColor = ThemeColors.Surface
            };

            // SÜRE VE ZORLUK
            Label infoLabel = new Label
            {
                Text = $"{_recipe.PrepTimeMinutes + _recipe.CookTimeMinutes} dk • {_recipe.Difficulty}",
                Font = new Font("Segoe UI", 8F),
                ForeColor = ThemeColors.TextSecondary,
                Dock = DockStyle.Bottom,
                Height = 30,
                Padding = new Padding(10, 0, 10, 5),
                BackColor = ThemeColors.Surface
            };

            // KONTROLLERİ KARTA EKLE
            Controls.Add(categoryLabel);
            Controls.Add(nameLabel);
            Controls.Add(infoLabel);
            Controls.Add(imagePlaceholder);

            // KARTIN HER NOKTASINI TIKLANABİLİR YAP
            AttachClickEvents(this);

            // HOVER GÖRÜNÜMÜ
            AttachHoverEvents(this);
        }

        // FOTOĞRAF YOKSA BAŞ HARFİ GÖSTER
        private void AddPlaceholderLetter(Panel container)
        {
            string firstLetter = string.IsNullOrWhiteSpace(_recipe.Name)
                ? "?"
                : _recipe.Name.Substring(0, 1).ToUpper();

            Label placeholderText = new Label
            {
                Text = firstLetter,
                Font = new Font("Segoe UI", 40F, FontStyle.Bold),
                ForeColor = ThemeColors.Lavender,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill,
                Cursor = Cursors.Hand,
                BackColor = ThemeColors.SurfaceAlt
            };

            container.Controls.Add(placeholderText);
        }

        // KARTIN TÜM ALT KONTROLLERİNE TIKLAMA EKLE
        private void AttachClickEvents(Control parent)
        {
            parent.Cursor = Cursors.Hand;

            parent.Click += (s, e) =>
            {
                _mainForm.NavigateToRecipe(_recipe.Id);
            };

            foreach (Control control in parent.Controls)
            {
                AttachClickEvents(control);
            }
        }

        // KARTIN TÜM ALT KONTROLLERİNE HOVER EKLE
        private void AttachHoverEvents(Control parent)
        {
            parent.MouseEnter += (s, e) =>
            {
                BackColor = ThemeColors.Hover;
            };

            parent.MouseLeave += (s, e) =>
            {
                Point cursorPosition = PointToClient(Cursor.Position);

                if (!ClientRectangle.Contains(cursorPosition))
                {
                    BackColor = ThemeColors.Surface;
                }
            };

            foreach (Control control in parent.Controls)
            {
                AttachHoverEvents(control);
            }
        }
    }
}
