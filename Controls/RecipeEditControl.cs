
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using RecipeBookApp.Interfaces;
using RecipeBookApp.Models;
using RecipeBookApp.Services;
using RecipeBookApp.Utilities;

namespace RecipeBookApp.Controls
{
    public class RecipeEditControl : UserControl
    {
        private readonly IRecipeService _recipeService;
        private readonly ImageStorageService _imageStorageService = new ImageStorageService();
        private readonly MainForm _mainForm;
        private readonly Guid? _recipeId;

        private TextBox _nameTxt, _descTxt, _ingTxt, _instTxt, _prepTxt, _cookTxt, _servTxt;
        private ComboBox _catCombo, _diffCombo;
        private string? _coverImagePath;
        private PictureBox _coverPicBox;
        private Button _removeCoverBtn;
        private List<string> _selectedImagePaths = new List<string>();
        private FlowLayoutPanel _imagePreviewPanel;

        public RecipeEditControl(IRecipeService recipeService, MainForm mainForm, Guid? recipeId)
        {
            _recipeService = recipeService;
            _mainForm = mainForm;
            _recipeId = recipeId;

            InitializeComponent();

            if (_recipeId.HasValue)
                LoadRecipeData();
        }

        private void InitializeComponent()
        {
            AutoScroll = true;
            BackColor = ThemeColors.Background;
            Padding = new Padding(25);

            TableLayoutPanel layout = new TableLayoutPanel
            {
                ColumnCount = 2,
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Padding = new Padding(0, 0, 20, 20),
                BackColor = ThemeColors.Background
            };

            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 200F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            AddInput(layout, "Tarif Adı:",
                _nameTxt = CreateTextBox());

            AddInput(layout, "Kategori:",
                _catCombo = CreateComboBox());

            AddInput(layout, "Açıklama:",
                _descTxt = CreateTextBox(true, 60));

            AddInput(layout, "Malzemeler (Her satıra bir tane):",
                _ingTxt = CreateTextBox(true, 100));

            AddInput(layout, "Hazırlanış (Her satıra bir adım):",
                _instTxt = CreateTextBox(true, 150));

            AddInput(layout, "Hazırlık Süresi (dk):",
                _prepTxt = CreateTextBox());

            AddInput(layout, "Pişirme Süresi (dk):",
                _cookTxt = CreateTextBox());

            AddInput(layout, "Kaç Kişilik:",
                _servTxt = CreateTextBox());

            AddInput(layout, "Zorluk:",
                _diffCombo = CreateComboBox());

            // KAPAK FOTOĞRAFI

            _coverPicBox = new PictureBox
            {
                Width = 140,
                Height = 140,
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = ThemeColors.SurfaceAlt,
                Cursor = Cursors.Hand
            };

            _coverPicBox.Click += SelectCoverImage_Click;

            Button selectCoverBtn = CreateActionButton(
                "Kapak Fotoğrafı Seç", ThemeColors.Secondary, 140, 30);

            selectCoverBtn.Click += SelectCoverImage_Click;

            _removeCoverBtn = CreateActionButton(
                "Kaldır", Color.IndianRed, 140, 26);

            _removeCoverBtn.Visible = false;

            _removeCoverBtn.Click += (s, e) =>
            {
                _coverImagePath = null;

                if (_coverPicBox.Image != null)
                {
                    _coverPicBox.Image.Dispose();
                    _coverPicBox.Image = null;
                }

                _removeCoverBtn.Visible = false;
            };

            FlowLayoutPanel coverContainer = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                AutoSize = true,
                WrapContents = false,
                BackColor = ThemeColors.Background
            };

            coverContainer.Controls.Add(_coverPicBox);
            coverContainer.Controls.Add(selectCoverBtn);
            coverContainer.Controls.Add(_removeCoverBtn);

            FlowLayoutPanel coverWrapper = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.LeftToRight,
                AutoSize = true,
                WrapContents = true,
                BackColor = ThemeColors.Background
            };

            coverWrapper.Controls.Add(coverContainer);

            Label coverInfoLbl = new Label
            {
                Text = "Yemeğin genel bitmiş halinin fotoğrafını ekleyebilirsiniz.\n(Opsiyonel)",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Italic),
                ForeColor = ThemeColors.TextSecondary,
                AutoSize = true,
                MaximumSize = new Size(350, 0),
                Margin = new Padding(15, 5, 0, 0)
            };

            coverWrapper.Controls.Add(coverInfoLbl);

            AddInput(layout, "Kapak Fotoğrafı:", coverWrapper);

            // ADIM FOTOĞRAFLARI

            Button selectImagesBtn = CreateActionButton(
                "Adım Fotoğrafı Ekle...", ThemeColors.Secondary, 170, 35);

            selectImagesBtn.Click += SelectImages_Click;

            Label stepInfoLbl = new Label
            {
                Text = "Yemeğin tarifinde yer alan adımların uygulanışını gösteren resimleri sırasıyla ekleyiniz. (Opsiyonel)\nEklenen bir fotoğrafa tıklayarak listeden silebilirsiniz.",
                Font = new Font("Segoe UI", 9F, FontStyle.Italic),
                ForeColor = ThemeColors.TextSecondary,
                AutoSize = true,
                MaximumSize = new Size(500, 0),
                Margin = new Padding(0, 5, 0, 5)
            };

            _imagePreviewPanel = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                AutoSize = true,
                MaximumSize = new Size(600, 0),
                Margin = new Padding(0, 5, 0, 0),
                BackColor = ThemeColors.Background
            };

            FlowLayoutPanel imageContainer = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                AutoSize = true,
                WrapContents = false,
                BackColor = ThemeColors.Background
            };

            imageContainer.Controls.Add(selectImagesBtn);
            imageContainer.Controls.Add(stepInfoLbl);
            imageContainer.Controls.Add(_imagePreviewPanel);

            AddInput(layout, "Adım Fotoğrafları:", imageContainer);

            // KATEGORİLER

            var categories = new[]
            {
                new { Value = CategoryType.Corbalar, Text = "Çorbalar" },
                new { Value = CategoryType.AnaYemekler, Text = "Ana Yemekler" },
                new { Value = CategoryType.Kahvaltiliklar, Text = "Kahvaltılıklar" },
                new { Value = CategoryType.AraOgunlerVeAtistirmaliklar, Text = "Ara Öğünler ve Atıştırmalıklar" },
                new { Value = CategoryType.SalatalarVeMezeler, Text = "Salatalar ve Mezeler" },
                new { Value = CategoryType.Icecekler, Text = "İçecekler" },
                new { Value = CategoryType.Tatlilar, Text = "Tatlılar" }
            };

            _catCombo.DataSource = categories;
            _catCombo.DisplayMember = "Text";
            _catCombo.ValueMember = "Value";

            // ZORLUK DERECELERİ

            foreach (DifficultyLevel diff in Enum.GetValues(typeof(DifficultyLevel)))
                _diffCombo.Items.Add(diff);

            _diffCombo.SelectedIndex = 1;

            // KAYDET BUTONU

            Button saveBtn = CreateActionButton(
                "Kaydet", ThemeColors.Accent, 150, 45);

            saveBtn.Font = new Font("Segoe UI Semibold", 10F);
            saveBtn.Click += SaveRecipe;

            Panel btnPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                Padding = new Padding(200, 15, 0, 0),
                BackColor = ThemeColors.Background
            };

            btnPanel.Controls.Add(saveBtn);

            EnableMouseWheelScrolling(_descTxt);
            EnableMouseWheelScrolling(_ingTxt);
            EnableMouseWheelScrolling(_instTxt);

            Controls.Add(btnPanel);
            Controls.Add(layout);
        }

        // METİN KUTUSU TASARIMI

        private TextBox CreateTextBox(bool multiline = false, int height = 35)
        {
            return new TextBox
            {
                Dock = DockStyle.Fill,
                Multiline = multiline,
                Height = height,
                ScrollBars = multiline ? ScrollBars.Vertical : ScrollBars.None,
                Font = new Font("Segoe UI", 10F),
                BackColor = ThemeColors.Surface,
                ForeColor = ThemeColors.TextPrimary,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(3, 5, 3, 5)
            };
        }

        // AÇILIR KUTU TASARIMI

        private ComboBox CreateComboBox()
        {
            return new ComboBox
            {
                Dock = DockStyle.Fill,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10F),
                BackColor = ThemeColors.Surface,
                ForeColor = ThemeColors.TextPrimary,
                Margin = new Padding(3, 5, 3, 5)
            };
        }

        // BUTON TASARIMI

        private Button CreateActionButton(string text, Color color, int width, int height)
        {
            Button button = new Button
            {
                Text = text,
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(width, height),
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI Semibold", 9F),
                Margin = new Padding(0, 5, 0, 0)
            };

            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor =
                ControlPaint.Dark(color, 0.10F);

            return button;
        }

        private void AddInput(TableLayoutPanel layout, string label, Control input)
        {
            int row = layout.RowCount++;

            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            layout.Controls.Add(new Label
            {
                Text = label,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = ThemeColors.TextPrimary,
                BackColor = ThemeColors.Background,
                Padding = new Padding(0, 5, 8, 5)
            }, 0, row);

            layout.Controls.Add(input, 1, row);
        }

        private void EnableMouseWheelScrolling(TextBox textBox)
        {
            textBox.MouseEnter += (s, e) =>
            {
                textBox.Focus();
            };
        }

        // KAPAK FOTOĞRAFI SEÇME

        private void SelectCoverImage_Click(object? sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string savedPath =
                            _imageStorageService.SaveImage(ofd.FileName);

                        string absolutePath =
                            _imageStorageService.GetAbsolutePath(savedPath);

                        if (_coverPicBox.Image != null)
                        {
                            _coverPicBox.Image.Dispose();
                            _coverPicBox.Image = null;
                        }

                        using (Image image = Image.FromFile(absolutePath))
                        {
                            _coverPicBox.Image = new Bitmap(image);
                        }

                        _coverImagePath = savedPath;
                        _removeCoverBtn.Visible = true;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            "Fotoğraf kaydedilemedi: " + ex.Message,
                            "Fotoğraf Hatası",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
            }
        }

        // ADIM FOTOĞRAFLARI SEÇME

        private void SelectImages_Click(object? sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Multiselect = true;
                ofd.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    foreach (string file in ofd.FileNames)
                    {
                        try
                        {
                            string savedPath =
                                _imageStorageService.SaveImage(file);

                            if (!_selectedImagePaths.Contains(savedPath))
                            {
                                _selectedImagePaths.Add(savedPath);
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(
                                "Bir fotoğraf kaydedilemedi: " + ex.Message,
                                "Fotoğraf Hatası",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                        }
                    }

                    RefreshImagePreviews();
                }
            }
        }

        // FOTOĞRAF ÖNİZLEMELERİ

        private void RefreshImagePreviews()
        {
            foreach (Control control in _imagePreviewPanel.Controls)
            {
                if (control is PictureBox pictureBox && pictureBox.Image != null)
                {
                    pictureBox.Image.Dispose();
                }
            }

            _imagePreviewPanel.Controls.Clear();

            foreach (var path in _selectedImagePaths)
            {
                string currentPath = path;

                string absolutePath =
                    _imageStorageService.GetAbsolutePath(currentPath);

                try
                {
                    if (File.Exists(absolutePath))
                    {
                        PictureBox pic = new PictureBox
                        {
                            Width = 85,
                            Height = 85,
                            SizeMode = PictureBoxSizeMode.Zoom,
                            BorderStyle = BorderStyle.FixedSingle,
                            Margin = new Padding(0, 0, 5, 5),
                            Cursor = Cursors.Hand,
                            BackColor = ThemeColors.SurfaceAlt
                        };

                        using (Image image = Image.FromFile(absolutePath))
                        {
                            pic.Image = new Bitmap(image);
                        }

                        pic.Click += (s, e) =>
                        {
                            if (MessageBox.Show(
                                "Bu fotoğrafı listeden kaldırmak istiyor musunuz?",
                                "Fotoğrafı Kaldır",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Question) == DialogResult.Yes)
                            {
                                _selectedImagePaths.Remove(currentPath);
                                RefreshImagePreviews();
                            }
                        };

                        _imagePreviewPanel.Controls.Add(pic);
                    }
                }
                catch
                {
                    // Yüklenemeyen görseller atlanır.
                }
            }
        }

        // TARİF BİLGİLERİNİ YÜKLEME

        private void LoadRecipeData()
        {
            if (!_recipeId.HasValue)
                return;

            var recipe = _recipeService.GetRecipeById(_recipeId.Value);

            if (recipe == null)
                return;

            _nameTxt.Text = recipe.Name;
            _descTxt.Text = recipe.Description;
            _catCombo.SelectedValue = recipe.Category;
            _ingTxt.Text = string.Join(Environment.NewLine, recipe.Ingredients);
            _instTxt.Text = string.Join(Environment.NewLine, recipe.Instructions);
            _prepTxt.Text = recipe.PrepTimeMinutes.ToString();
            _cookTxt.Text = recipe.CookTimeMinutes.ToString();
            _servTxt.Text = recipe.Servings.ToString();
            _diffCombo.SelectedItem = recipe.Difficulty;

            if (!string.IsNullOrEmpty(recipe.CoverImagePath))
            {
                string absolutePath =
                    _imageStorageService.GetAbsolutePath(recipe.CoverImagePath);

                if (File.Exists(absolutePath))
                {
                    _coverImagePath = recipe.CoverImagePath;

                    try
                    {
                        using (Image image = Image.FromFile(absolutePath))
                        {
                            _coverPicBox.Image = new Bitmap(image);
                        }

                        _removeCoverBtn.Visible = true;
                    }
                    catch
                    {
                        // Görsel yüklenemezse boş bırakılır.
                    }
                }
            }

            if (recipe.ImagePaths != null)
            {
                _selectedImagePaths = new List<string>(recipe.ImagePaths);
                RefreshImagePreviews();
            }
        }

        // TARİFİ KAYDETME

        private void SaveRecipe(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_nameTxt.Text) ||
                string.IsNullOrWhiteSpace(_ingTxt.Text) ||
                string.IsNullOrWhiteSpace(_instTxt.Text) ||
                string.IsNullOrWhiteSpace(_prepTxt.Text) ||
                string.IsNullOrWhiteSpace(_cookTxt.Text) ||
                string.IsNullOrWhiteSpace(_servTxt.Text))
            {
                MessageBox.Show(
                    "Lütfen zorunlu alanları eksiksiz doldurunuz. (Açıklama alanı isteğe bağlıdır.)",
                    "Eksik Alan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (!int.TryParse(_prepTxt.Text, out int prep) ||
                !int.TryParse(_cookTxt.Text, out int cook) ||
                !int.TryParse(_servTxt.Text, out int serv))
            {
                MessageBox.Show(
                    "Hazırlık süresi, pişirme süresi ve kişi sayısı alanları sayısal değer olmalıdır.",
                    "Geçersiz Format",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            var recipe = _recipeId.HasValue
                ? _recipeService.GetRecipeById(_recipeId.Value)
                : new Recipe();

            if (recipe == null)
                recipe = new Recipe();

            recipe.Name = _nameTxt.Text.Trim();
            recipe.Description = _descTxt.Text?.Trim() ?? string.Empty;

            recipe.Category = _catCombo.SelectedValue != null
                ? (CategoryType)_catCombo.SelectedValue
                : CategoryType.Corbalar;

            recipe.Ingredients = _ingTxt.Lines
                .Where(l => !string.IsNullOrWhiteSpace(l))
                .ToList();

            recipe.Instructions = _instTxt.Lines
                .Where(l => !string.IsNullOrWhiteSpace(l))
                .ToList();

            recipe.PrepTimeMinutes = prep;
            recipe.CookTimeMinutes = cook;
            recipe.Servings = serv;

            recipe.Difficulty = _diffCombo.SelectedItem != null
                ? (DifficultyLevel)_diffCombo.SelectedItem
                : DifficultyLevel.Orta;

            recipe.CoverImagePath = _coverImagePath;
            recipe.ImagePaths = new List<string>(_selectedImagePaths);

            if (_recipeId.HasValue)
                _recipeService.UpdateRecipe(recipe);
            else
                _recipeService.AddRecipe(recipe);

            MessageBox.Show(
                "Tarif başarıyla kaydedildi.",
                "Başarılı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            _mainForm.NavigateToRecipe(recipe.Id);
        }
    }
}
