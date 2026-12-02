
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using RecipeBookApp.Interfaces;
using RecipeBookApp.Models;
using RecipeBookApp.Utilities;
using RecipeBookApp.Services;

namespace RecipeBookApp.Controls
{
    public class RecipeDetailControl : UserControl
    {
        private readonly IRecipeService _recipeService;
        private readonly MainForm _mainForm;
        private readonly Guid _recipeId;
        private readonly ImageStorageService _imageStorageService;

        public RecipeDetailControl(IRecipeService recipeService, MainForm mainForm, Guid recipeId)
        {
            _recipeService = recipeService;
            _mainForm = mainForm;
            _recipeId = recipeId;
            _imageStorageService = new ImageStorageService();

            InitializeComponent();
        }

        private void InitializeComponent()
        {
            var recipe = _recipeService.GetRecipeById(_recipeId);
            if (recipe == null) return;

            BackColor = ThemeColors.Background;
            AutoScroll = true;

            TableLayoutPanel mainTable = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(30),
                Margin = new Padding(0),
                GrowStyle = TableLayoutPanelGrowStyle.FixedSize,
                BackColor = ThemeColors.Background
            };

            mainTable.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            mainTable.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 360F));

            mainTable.RowStyles.Add(
                new RowStyle(SizeType.AutoSize));

            Controls.Add(mainTable);

            // SOL SÜTUN: TARİF BİLGİLERİ
            TableLayoutPanel leftPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 1,
                RowCount = 0,
                Margin = new Padding(0, 0, 20, 0),
                Padding = new Padding(0),
                BackColor = ThemeColors.Background
            };

            leftPanel.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            mainTable.Controls.Add(leftPanel, 0, 0);

            // TARİF ADI
            Label nameLabel = new Label
            {
                Text = recipe.Name,
                Font = new Font("Segoe UI Semibold", 24F),
                ForeColor = ThemeColors.Accent,
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 10)
            };

            AddLeftRow(leftPanel, nameLabel);

            // TARİF BİLGİLERİ
            Label infoLabel = new Label
            {
                Text = $"{recipe.DisplayCategory} • {recipe.PrepTimeMinutes + recipe.CookTimeMinutes} dk • {recipe.Servings} Kişilik • {recipe.Difficulty}",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = ThemeColors.TextSecondary,
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 15)
            };

            AddLeftRow(leftPanel, infoLabel);

            // AÇIKLAMA
            if (!string.IsNullOrWhiteSpace(recipe.Description))
            {
                Label descLabel = new Label
                {
                    Text = recipe.Description,
                    Font = new Font("Segoe UI", 11.5F, FontStyle.Italic),
                    ForeColor = ThemeColors.TextPrimary,
                    AutoSize = true,
                    MaximumSize = new Size(650, 0),
                    Margin = new Padding(0, 0, 0, 15)
                };

                AddLeftRow(leftPanel, descLabel);
            }

            // MALZEMELER
            AddSection(
                leftPanel,
                "Malzemeler",
                string.Join("\n", recipe.Ingredients));

            // HAZIRLANIŞ
            AddSection(
                leftPanel,
                "Hazırlanışı",
                string.Join("\n\n", recipe.Instructions));

            // SAĞ SÜTUN: BUTONLAR VE KAPAK FOTOĞRAFI
            TableLayoutPanel rightPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 1,
                RowCount = 2,
                Margin = new Padding(0),
                Padding = new Padding(0),
                BackColor = ThemeColors.Background
            };

            rightPanel.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 360F));

            rightPanel.RowStyles.Add(
                new RowStyle(SizeType.AutoSize));

            rightPanel.RowStyles.Add(
                new RowStyle(SizeType.AutoSize));

            mainTable.Controls.Add(rightPanel, 1, 0);

            // BUTONLAR
            TableLayoutPanel actionsPanel = new TableLayoutPanel
            {
                ColumnCount = 3,
                RowCount = 1,
                Width = 360,
                Height = 45,
                Margin = new Padding(0, 0, 0, 12),
                Padding = new Padding(0),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BackColor = ThemeColors.Background
            };

            actionsPanel.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 160F));

            actionsPanel.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 100F));

            actionsPanel.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 80F));

            // FAVORİ BUTONU
            Button favBtn = CreateButton(
                recipe.IsFavorite ? "Favoriden Kaldır" : "Favoriye Ekle",
                ThemeColors.Secondary,
                150);

            favBtn.Click += (s, e) =>
            {
                _recipeService.ToggleFavorite(_recipeId);
                _mainForm.NavigateToRecipe(_recipeId);
            };

            // DÜZENLE BUTONU
            Button editBtn = CreateButton(
                "Düzenle",
                ThemeColors.Accent,
                85);

            editBtn.Click += (s, e) =>
                _mainForm.NavigateToEditRecipe(_recipeId);

            // SİL BUTONU
            Button deleteBtn = CreateButton(
                "Sil",
                Color.IndianRed,
                65);

            deleteBtn.Click += (s, e) =>
            {
                if (MessageBox.Show(
                    "Bu tarifi silmek istediğinize emin misiniz?",
                    "Onay",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    _recipeService.DeleteRecipe(_recipeId);

                    _mainForm.SetContent(
                        "Ana Sayfa",
                        new DashboardControl(_recipeService, _mainForm));
                }
            };

            actionsPanel.Controls.Add(favBtn, 0, 0);
            actionsPanel.Controls.Add(editBtn, 1, 0);
            actionsPanel.Controls.Add(deleteBtn, 2, 0);

            rightPanel.Controls.Add(actionsPanel, 0, 0);

            // KAPAK FOTOĞRAFI
            string coverAbsolutePath =
                _imageStorageService.GetAbsolutePath(recipe.CoverImagePath);

            if (!string.IsNullOrEmpty(coverAbsolutePath) &&
                File.Exists(coverAbsolutePath))
            {
                try
                {
                    PictureBox coverPic = new PictureBox
                    {
                        Width = 330,
                        Height = 330,
                        SizeMode = PictureBoxSizeMode.Zoom,
                        Image = Image.FromFile(coverAbsolutePath),
                        BorderStyle = BorderStyle.FixedSingle,
                        BackColor = ThemeColors.SurfaceAlt,
                        Cursor = Cursors.Hand,
                        Margin = new Padding(0),
                        Anchor = AnchorStyles.Top | AnchorStyles.Right
                    };

                    coverPic.Click += (s, e) =>
                        ShowFullImage(coverAbsolutePath);

                    rightPanel.Controls.Add(coverPic, 0, 1);
                }
                catch
                {
                    // Fotoğraf yüklenemezse diğer içerikler gösterilir.
                }
            }

            // TARİF ADIM FOTOĞRAFLARI
            if (recipe.ImagePaths != null &&
                recipe.ImagePaths.Count > 0)
            {
                Label photoTitle = new Label
                {
                    Text = "Tarif Adım Fotoğrafları",
                    Font = new Font("Segoe UI Semibold", 14F),
                    ForeColor = ThemeColors.Accent,
                    AutoSize = true,
                    Margin = new Padding(0, 20, 0, 10)
                };

                AddLeftRow(leftPanel, photoTitle);

                TableLayoutPanel photoPanel = new TableLayoutPanel
                {
                    AutoSize = true,
                    AutoSizeMode = AutoSizeMode.GrowAndShrink,
                    ColumnCount = 3,
                    RowCount = 0,
                    Margin = new Padding(0),
                    Padding = new Padding(0),
                    BackColor = ThemeColors.Background
                };

                for (int i = 0; i < 3; i++)
                {
                    photoPanel.ColumnStyles.Add(
                        new ColumnStyle(SizeType.Absolute, 185F));
                }

                int photoIndex = 0;

                foreach (var path in recipe.ImagePaths)
                {
                    try
                    {
                        string absolutePath =
                            _imageStorageService.GetAbsolutePath(path);

                        if (string.IsNullOrWhiteSpace(absolutePath) ||
                            !File.Exists(absolutePath))
                        {
                            continue;
                        }

                        PictureBox pic = new PictureBox
                        {
                            Width = 160,
                            Height = 160,
                            SizeMode = PictureBoxSizeMode.Zoom,
                            Image = Image.FromFile(absolutePath),
                            BorderStyle = BorderStyle.FixedSingle,
                            BackColor = ThemeColors.SurfaceAlt,
                            Margin = new Padding(0, 0, 12, 12),
                            Cursor = Cursors.Hand
                        };

                        string imagePath = absolutePath;

                        pic.Click += (s, e) =>
                            ShowFullImage(imagePath);

                        int row = photoIndex / 3;
                        int column = photoIndex % 3;

                        if (column == 0)
                        {
                            photoPanel.RowCount = row + 1;

                            photoPanel.RowStyles.Add(
                                new RowStyle(SizeType.Absolute, 175F));
                        }

                        photoPanel.Controls.Add(pic, column, row);

                        photoIndex++;
                    }
                    catch
                    {
                        // Hatalı fotoğraf diğer fotoğrafları etkilemez.
                    }
                }

                if (photoPanel.Controls.Count > 0)
                {
                    AddLeftRow(leftPanel, photoPanel);
                }
            }
        }

        // SOL SÜTUNA YENİ SATIR EKLEME
        private void AddLeftRow(TableLayoutPanel panel, Control control)
        {
            int row = panel.RowCount;

            panel.RowCount++;

            panel.RowStyles.Add(
                new RowStyle(SizeType.AutoSize));

            control.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            panel.Controls.Add(control, 0, row);
        }

        // BÖLÜM EKLEME
        private void AddSection(
            TableLayoutPanel container,
            string title,
            string content)
        {
            Label titleLabel = new Label
            {
                Text = title,
                Font = new Font("Segoe UI Semibold", 14F),
                ForeColor = ThemeColors.Accent,
                AutoSize = true,
                Margin = new Padding(0, 15, 0, 5)
            };

            AddLeftRow(container, titleLabel);

            Label contentLabel = new Label
            {
                Text = content,
                Font = new Font("Segoe UI", 11F),
                ForeColor = ThemeColors.TextPrimary,
                AutoSize = true,
                MaximumSize = new Size(650, 0),
                Margin = new Padding(0, 0, 0, 10)
            };

            AddLeftRow(container, contentLabel);
        }

        // FOTOĞRAF ÖNİZLEME
        private void ShowFullImage(string path)
        {
            string absolutePath =
                _imageStorageService.GetAbsolutePath(path);

            if (string.IsNullOrWhiteSpace(absolutePath) ||
                !File.Exists(absolutePath))
            {
                MessageBox.Show(
                    "Fotoğraf dosyası bulunamadı.",
                    "Fotoğraf",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            Form imgForm = new Form
            {
                Text = "Fotoğraf Önizleme",
                Size = new Size(700, 700),
                StartPosition = FormStartPosition.CenterScreen,
                BackColor = ThemeColors.Background
            };

            PictureBox fullPic = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                Image = Image.FromFile(absolutePath),
                BackColor = ThemeColors.SurfaceAlt
            };

            imgForm.Controls.Add(fullPic);

            imgForm.FormClosed += (s, e) =>
            {
                fullPic.Image?.Dispose();
                fullPic.Image = null;
            };

            imgForm.ShowDialog();
        }

        // BUTON TASARIMI
        private Button CreateButton(string text, Color color, int width)
        {
            Button button = new Button
            {
                Text = text,
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Width = width,
                Height = 35,
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 5, 0),
                Font = new Font("Segoe UI Semibold", 9F)
            };

            button.FlatAppearance.BorderSize = 0;

            button.FlatAppearance.MouseOverBackColor =
                ControlPaint.Dark(color, 0.10F);

            return button;
        }
    }
}
