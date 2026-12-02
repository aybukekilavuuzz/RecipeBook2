using System;
using System.Collections.Generic;

namespace RecipeBookApp.Models
{
    public class Recipe : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public CategoryType Category { get; set; }
        public string Description { get; set; } = string.Empty;
        public List<string> Ingredients { get; set; } = new List<string>();
        public List<string> Instructions { get; set; } = new List<string>();
        public int PrepTimeMinutes { get; set; }
        public int CookTimeMinutes { get; set; }
        public int Servings { get; set; }
        public DifficultyLevel Difficulty { get; set; }
        
        public string? CoverImagePath { get; set; } // Sağ üstteki büyük kare kapak fotoğrafı
        public List<string> ImagePaths { get; set; } = new List<string>(); // Adım adım / galeri fotoğrafları
        
        public bool IsFavorite { get; set; }

        public string DisplayCategory => Category switch
        {
            CategoryType.Corbalar => "Çorbalar",
            CategoryType.AnaYemekler => "Ana Yemekler",
            CategoryType.Kahvaltiliklar => "Kahvaltılıklar",
            CategoryType.AraOgunlerVeAtistirmaliklar => "Ara Öğünler ve Atıştırmalıklar",
            CategoryType.SalatalarVeMezeler => "Salatalar ve Mezeler",
            CategoryType.Icecekler => "İçecekler",
            CategoryType.Tatlilar => "Tatlılar",
            _ => "Genel"
        };
    }
}
