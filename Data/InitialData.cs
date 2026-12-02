using System;
using System.Collections.Generic;
using RecipeBookApp.Models;

namespace RecipeBookApp.Data
{
    public static class InitialData
    {
        public static List<Recipe> GetSeedRecipes()
        {
            return new List<Recipe>
            {
                // Çorbalar
                new Recipe
                {
                    Name = "Mercimek Çorbası",
                    Category = CategoryType.Corbalar,
                    Description = "Klasik bir Türk mutfağı lezzeti.",
                    Ingredients = new List<string> { "1 su bardağı kırmızı mercimek", "1 adet soğan", "1 adet havuç", "1 yemek kaşığı salça", "Sıvı yağ", "Tuz", "Nane", "Pul biber" },
                    Instructions = new List<string> { "Mercimekleri yıkayın.", "Soğan ve havucu rendeleyip yağda kavurun.", "Salçayı ekleyip biraz daha kavurun.", "Mercimekleri ve suyu ekleyip pişirin.", "Pişince blenderdan geçirin.", "Baharatları ekleyip servis yapın." },
                    PrepTimeMinutes = 10,
                    CookTimeMinutes = 25,
                    Servings = 4,
                    Difficulty = DifficultyLevel.Kolay
                },
                new Recipe
                {
                    Name = "Tarhana Çorbası",
                    Category = CategoryType.Corbalar,
                    Description = "Geleneksel ve besleyici bir kış çorbası.",
                    Ingredients = new List<string> { "3 yemek kaşığı tarhana", "1 yemek kaşığı tereyağı", "1 yemek kaşığı salça", "1 diş sarımsak", "Kuru nane", "Tuz" },
                    Instructions = new List<string> { "Tarhanayı bir bardak suda çözdürün.", "Tencerede tereyağını eritip salça ve sarımsağı kavurun.", "Suyu ve çözdürülmüş tarhanayı ekleyin.", "Kaynayana kadar karıştırın.", "Nane ve tuz ekleyip kısık ateşte pişirin." },
                    PrepTimeMinutes = 5,
                    CookTimeMinutes = 15,
                    Servings = 4,
                    Difficulty = DifficultyLevel.Kolay
                },
                new Recipe
                {
                    Name = "Yayla Çorbası",
                    Category = CategoryType.Corbalar,
                    Description = "Yoğurtlu ve ferahlatıcı bir çorba.",
                    Ingredients = new List<string> { "1 çay bardağı pirinç", "2 su bardağı yoğurt", "1 yumurta sarısı", "1 yemek kaşığı un", "Nane", "Tereyağı" },
                    Instructions = new List<string> { "Pirinçleri haşlayın.", "Ayrı bir kapta yoğurt, un ve yumurta sarısını çırpın.", "Haşlanan pirincin suyundan bir kepçe alıp karışıma ekleyerek ılıştırın.", "Karışımı tencereye yavaşça ekleyin ve karıştırarak pişirin.", "Üzerine naneli tereyağı yakıp gezdirin." },
                    PrepTimeMinutes = 10,
                    CookTimeMinutes = 20,
                    Servings = 6,
                    Difficulty = DifficultyLevel.Orta
                },

                // Ana Yemekler
                new Recipe
                {
                    Name = "Karnıyarık",
                    Category = CategoryType.AnaYemekler,
                    Description = "Patlıcan ve kıymanın mükemmel uyumu.",
                    Ingredients = new List<string> { "6 adet patlıcan", "300g kıyma", "2 adet domates", "1 adet soğan", "2 adet yeşil biber", "Salça", "Maydanoz" },
                    Instructions = new List<string> { "Patlıcanları alacalı soyup kızartın.", "İç harç için soğan, kıyma, biber ve domatesi kavurun.", "Patlıcanların ortasını açıp harcı doldurun.", "Üzerine salçalı su döküp fırında pişirin." },
                    PrepTimeMinutes = 30,
                    CookTimeMinutes = 40,
                    Servings = 6,
                    Difficulty = DifficultyLevel.Zor
                },
                new Recipe
                {
                    Name = "İzmir Köfte",
                    Category = CategoryType.AnaYemekler,
                    Description = "Fırında patatesli ve soslu leziz köfteler.",
                    Ingredients = new List<string> { "500g kıyma", "4 adet patates", "1 adet soğan", "1 adet yumurta", "Galeta unu", "Salça", "Baharatlar" },
                    Instructions = new List<string> { "Köfte malzemelerini yoğurup şekil verin.", "Patatesleri elma dilim doğrayın.", "Köfte ve patatesleri hafifçe kızartın.", "Tepsiye dizip salçalı sos ekleyin ve fırınlayın." },
                    PrepTimeMinutes = 25,
                    CookTimeMinutes = 45,
                    Servings = 4,
                    Difficulty = DifficultyLevel.Orta
                },
                new Recipe
                {
                    Name = "Mantı",
                    Category = CategoryType.AnaYemekler,
                    Description = "Kayseri usulü el açması mantı.",
                    Ingredients = new List<string> { "3 su bardağı un", "1 yumurta", "200g kıyma", "1 adet soğan", "Yoğurt", "Sarımsak", "Tereyağı", "Pul biber" },
                    Instructions = new List<string> { "Hamuru yoğurup dinlendirin.", "Kıyma ve rendelenmiş soğanı karıştırıp iç harcı hazırlayın.", "Hamuru açıp küçük kareler kesin, harcı koyup kapatın.", "Haşlayıp üzerine sarımsaklı yoğurt ve sos dökün." },
                    PrepTimeMinutes = 60,
                    CookTimeMinutes = 15,
                    Servings = 4,
                    Difficulty = DifficultyLevel.Zor
                },

                // Kahvaltılıklar
                new Recipe
                {
                    Name = "Menemen",
                    Category = CategoryType.Kahvaltiliklar,
                    Description = "Pazar kahvaltılarının vazgeçilmezi.",
                    Ingredients = new List<string> { "2 adet domates", "3 adet yeşil biber", "2 adet yumurta", "Sıvı yağ", "Tuz", "Karabiber" },
                    Instructions = new List<string> { "Biberleri doğrayıp yağda kavurun.", "Kabukları soyulmuş domatesleri ekleyip pişirin.", "Yumurtaları kırıp karıştırın.", "Baharatları ekleyip sıcak servis yapın." },
                    PrepTimeMinutes = 10,
                    CookTimeMinutes = 10,
                    Servings = 2,
                    Difficulty = DifficultyLevel.Kolay
                },
                new Recipe
                {
                    Name = "Mıhlama (Kuymak)",
                    Category = CategoryType.Kahvaltiliklar,
                    Description = "Karadeniz yöresine özgü peynir şöleni.",
                    Ingredients = new List<string> { "2 yemek kaşığı tereyağı", "2 yemek kaşığı mısır unu", "1 su bardağı su", "200g kolot peyniri" },
                    Instructions = new List<string> { "Tereyağını eritip mısır ununu kavurun.", "Suyu ekleyip unun şişmesini bekleyin.", "Peyniri ekleyip eriyene ve yağı çıkana kadar pişirin." },
                    PrepTimeMinutes = 5,
                    CookTimeMinutes = 15,
                    Servings = 2,
                    Difficulty = DifficultyLevel.Orta
                },
                new Recipe
                {
                    Name = "Pişi",
                    Category = CategoryType.Kahvaltiliklar,
                    Description = "Pofuduk ve lezzetli hamur kızartması.",
                    Ingredients = new List<string> { "1 paket maya", "1 su bardağı ılık su", "1 tatlı kaşığı şeker", "Un", "Tuz" },
                    Instructions = new List<string> { "Hamuru yoğurup mayalandırın.", "Parçalar koparıp şekil verin.", "Kızgın yağda önlü arkalı kızartın." },
                    PrepTimeMinutes = 40,
                    CookTimeMinutes = 15,
                    Servings = 4,
                    Difficulty = DifficultyLevel.Orta
                },

                // Ara Öğünler ve Atıştırmalıklar
                new Recipe
                {
                    Name = "Mercimek Köftesi",
                    Category = CategoryType.AraOgunlerVeAtistirmaliklar,
                    Description = "Çay saatlerinin yıldızı.",
                    Ingredients = new List<string> { "1 su bardağı kırmızı mercimek", "1.5 su bardağı ince bulgur", "1 adet soğan", "Taze soğan", "Maydanoz", "Salça", "Limon" },
                    Instructions = new List<string> { "Mercimeği haşlayıp suyunu çekince bulguru ekleyip demlendirin.", "Soğanı salçayla kavurup karışıma ekleyin.", "Yeşillikleri ve baharatları ekleyip şekil verin." },
                    PrepTimeMinutes = 30,
                    CookTimeMinutes = 20,
                    Servings = 8,
                    Difficulty = DifficultyLevel.Orta
                },
                new Recipe
                {
                    Name = "Mücver",
                    Category = CategoryType.AraOgunlerVeAtistirmaliklar,
                    Description = "Kabaklı nefis sebze köftesi.",
                    Ingredients = new List<string> { "3 adet kabak", "2 adet yumurta", "3 yemek kaşığı un", "Dereotu", "Beyaz peynir", "Tuz" },
                    Instructions = new List<string> { "Kabakları rendeleyip suyunu sıkın.", "Diğer malzemeleri ekleyip karıştırın.", "Kaşıkla alıp kızgın yağda kızartın." },
                    PrepTimeMinutes = 20,
                    CookTimeMinutes = 15,
                    Servings = 4,
                    Difficulty = DifficultyLevel.Kolay
                },
                new Recipe
                {
                    Name = "Sigara Böreği",
                    Category = CategoryType.AraOgunlerVeAtistirmaliklar,
                    Description = "Çıtır çıtır peynirli börekler.",
                    Ingredients = new List<string> { "3 adet yufka", "200g lor peyniri", "Maydanoz", "Kızartmak için yağ" },
                    Instructions = new List<string> { "Yufkaları üçgen parçalara bölün.", "Peynir ve maydanoz karışımını koyup rulo yapın.", "Uçlarını suyla ıslatıp kapatın ve kızartın." },
                    PrepTimeMinutes = 15,
                    CookTimeMinutes = 10,
                    Servings = 6,
                    Difficulty = DifficultyLevel.Kolay
                },

                // Salatalar ve Mezeler
                new Recipe
                {
                    Name = "Çoban Salatası",
                    Category = CategoryType.SalatalarVeMezeler,
                    Description = "Taze ve klasik bir salata.",
                    Ingredients = new List<string> { "3 adet domates", "2 adet salatalık", "1 adet biber", "1 adet soğan", "Zeytinyağı", "Limon" },
                    Instructions = new List<string> { "Tüm sebzeleri küçük küçük doğrayın.", "Geniş bir kapta karıştırın.", "Sosunu ekleyip servis yapın." },
                    PrepTimeMinutes = 10,
                    CookTimeMinutes = 0,
                    Servings = 4,
                    Difficulty = DifficultyLevel.Kolay
                },
                new Recipe
                {
                    Name = "Haydari",
                    Category = CategoryType.SalatalarVeMezeler,
                    Description = "Süzme yoğurtlu ve dereotlu meze.",
                    Ingredients = new List<string> { "2 su bardağı süzme yoğurt", "1 dilim beyaz peynir", "2 diş sarımsak", "Dereotu", "Kuru nane" },
                    Instructions = new List<string> { "Peyniri ezip yoğurtla karıştırın.", "Sarımsak ve ince kıyılmış dereotunu ekleyin.", "Nane ekleyip karıştırın ve servis tabağına alın." },
                    PrepTimeMinutes = 10,
                    CookTimeMinutes = 0,
                    Servings = 4,
                    Difficulty = DifficultyLevel.Kolay
                },
                new Recipe
                {
                    Name = "Humus",
                    Category = CategoryType.SalatalarVeMezeler,
                    Description = "Nohut ve tahinin muhteşem buluşması.",
                    Ingredients = new List<string> { "2 su bardağı haşlanmış nohut", "Yarım su bardağı tahin", "2 diş sarımsak", "Limon suyu", "Kimyon", "Zeytinyağı" },
                    Instructions = new List<string> { "Nohutların kabuklarını soyun.", "Nohut, tahin, sarımsak, limon ve kimyonu mutfak robotundan geçirin.", "Kıvamı için az su ekleyebilirsiniz.", "Üzerine zeytinyağı ve pul biberli sos yakıp servis edin." },
                    PrepTimeMinutes = 15,
                    CookTimeMinutes = 0,
                    Servings = 4,
                    Difficulty = DifficultyLevel.Orta
                },

                // İçecekler
                new Recipe
                {
                    Name = "Naneli Ayran",
                    Category = CategoryType.Icecekler,
                    Description = "Ferahlatıcı geleneksel içecek.",
                    Ingredients = new List<string> { "2 su bardağı yoğurt", "3 su bardağı soğuk su", "Tuz", "Taze nane" },
                    Instructions = new List<string> { "Yoğurdu pürüzsüz olana kadar çırpın.", "Suyu ve tuzu ekleyip köpürene kadar karıştırın.", "İnce kıyılmış taze nane ekleyip servis yapın." },
                    PrepTimeMinutes = 5,
                    CookTimeMinutes = 0,
                    Servings = 4,
                    Difficulty = DifficultyLevel.Kolay
                },
                new Recipe
                {
                    Name = "Türk Kahvesi",
                    Category = CategoryType.Icecekler,
                    Description = "Kırk yıl hatırı olan lezzet.",
                    Ingredients = new List<string> { "1 tatlı kaşığı Türk kahvesi", "1 fincan su", "Şeker (isteğe bağlı)" },
                    Instructions = new List<string> { "Cezveye kahve, su ve şekeri koyun.", "Kısık ateşte karıştırmadan pişirin.", "Köpükleri fincana alıp bir taşım kaynatıp fincanı doldurun." },
                    PrepTimeMinutes = 2,
                    CookTimeMinutes = 5,
                    Servings = 1,
                    Difficulty = DifficultyLevel.Orta
                },
                new Recipe
                {
                    Name = "Limonata",
                    Category = CategoryType.Icecekler,
                    Description = "Ev yapımı doğal limonata.",
                    Ingredients = new List<string> { "4 adet limon", "1 su bardağı şeker", "1 litre su", "Taze nane yaprakları" },
                    Instructions = new List<string> { "Limonların kabuklarını rendeleyin ve suyunu sıkın.", "Şeker ve rendelenmiş kabukları ovun.", "Limon suyunu ve suyu ekleyip karıştırın.", "Süzerek soğuk servis yapın." },
                    PrepTimeMinutes = 20,
                    CookTimeMinutes = 0,
                    Servings = 5,
                    Difficulty = DifficultyLevel.Orta
                },

                // Tatlılar
                new Recipe
                {
                    Name = "Sütlaç",
                    Category = CategoryType.Tatlilar,
                    Description = "Fırında üzeri yanık sütlü tatlı.",
                    Ingredients = new List<string> { "1 litre süt", "1 çay bardağı pirinç", "1 su bardağı şeker", "1 yemek kaşığı nişasta", "Vanilya" },
                    Instructions = new List<string> { "Pirinçleri haşlayın.", "Sütü ve şekeri ekleyip kaynatın.", "Nişastayı suyla açıp ekleyin.", "Kaplara paylaştırıp fırının üst rafında üzerini kızartın." },
                    PrepTimeMinutes = 15,
                    CookTimeMinutes = 30,
                    Servings = 6,
                    Difficulty = DifficultyLevel.Orta
                },
                new Recipe
                {
                    Name = "İrmik Helvası",
                    Category = CategoryType.Tatlilar,
                    Description = "Klasik ve tam kıvamında helva.",
                    Ingredients = new List<string> { "2 su bardağı irmik", "2 su bardağı süt", "1.5 su bardağı şeker", "100g tereyağı", "Dolmalık fıstık" },
                    Instructions = new List<string> { "Tereyağını eritip fıstıkları ve irmiği kavurun.", "Ayrı bir yerde süt ve şekeri karıştırıp ısıtın.", "İrmik renk alınca sıcak şerbeti ekleyip kapağını kapatın.", "Suyunu çekince demlenmeye bırakın." },
                    PrepTimeMinutes = 10,
                    CookTimeMinutes = 20,
                    Servings = 6,
                    Difficulty = DifficultyLevel.Orta
                },
                new Recipe
                {
                    Name = "Revani",
                    Category = CategoryType.Tatlilar,
                    Description = "Şerbetli ve irmikli yumuşacık kek.",
                    Ingredients = new List<string> { "3 yumurta", "1 su bardağı şeker", "1 su bardağı yoğurt", "1 su bardağı irmik", "1 su bardağı un", "Şerbet için: 3 bardak su, 3 bardak şeker" },
                    Instructions = new List<string> { "Önce şerbeti kaynatıp soğutun.", "Kek malzemelerini çırpıp fırınlayın.", "Sıcak kekin üzerine soğuk şerbeti dökün." },
                    PrepTimeMinutes = 20,
                    CookTimeMinutes = 30,
                    Servings = 8,
                    Difficulty = DifficultyLevel.Orta
                }
            };
        }
    }
}
