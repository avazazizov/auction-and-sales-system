using System.Drawing.Drawing2D;
using System.Drawing.Text;
using Auction_and_Sales_System.Data;
using Auction_and_Sales_System.Models;
using Auction_and_Sales_System.UI;

namespace Auction_and_Sales_System.Services;

// Təqdimat üçün nümunə məlumatlar. Yalnız bir dəfə əlavə olunur.
public static class DemoData
{
    private const string MarkerTitle = "Leica M3 plyonkalı kamera, 1957";

    public static string Seed()
    {
        using var db = new AppDbContext();
        if (db.Lots.Any(l => l.Title == MarkerTitle))
            return "Demo məlumatlar artıq əlavə olunub.";

        var now = DateTime.UtcNow;

        // ===== Kateqoriyalar =====
        Category Cat(string name)
        {
            var c = db.Categories.FirstOrDefault(x => x.Name == name);
            if (c == null) { c = new Category { Name = name }; db.Categories.Add(c); db.SaveChanges(); }
            return c;
        }
        var antique = Cat("Antikvar");
        var cars = Cat("Avtomobil");
        var tech = Cat("Elektronika");
        var home = Cat("Ev əşyaları");
        var clothes = Cat("Geyim");

        // ===== Demo istifadəçilər (parol: demo123) =====
        User U(string username, string fullName)
        {
            var u = db.Users.FirstOrDefault(x => x.Username == username);
            if (u == null)
            {
                u = new User
                {
                    Username = username,
                    FullName = fullName,
                    Email = $"{username}@demo.az",
                    PasswordHash = PasswordHasher.Hash("demo123"),
                    CreatedAt = now.AddDays(-12)
                };
                db.Users.Add(u);
                db.SaveChanges();
            }
            return u;
        }
        var leyla = U("leyla", "Leyla Məmmədova");
        var rashad = U("rashad", "Rəşad Əliyev");
        var nigar = U("nigar", "Nigar Həsənova");
        var tural = U("tural", "Tural Quliyev");

        int number = 0;

        // Lot yaradan köməkçi
        Lot AddLot(string title, string description, Category cat, User seller,
                   decimal start, decimal step, decimal? buyNow, TimeSpan endsIn, Color plateColor)
        {
            number++;
            var lot = new Lot
            {
                Title = title,
                Description = description,
                CategoryId = cat.Id,
                SellerId = seller.Id,
                StartPrice = start,
                CurrentPrice = start,
                MinIncrement = step,
                BuyNowPrice = buyNow,
                StartsAt = now.Add(endsIn).AddDays(-7) < now ? now.AddDays(-2) : now.AddHours(-6),
                EndsAt = now.Add(endsIn),
                Status = LotStatus.Active,
                ImageData = LoadImage(number) ?? MakePlate(number, title, cat.Name, plateColor)
            };
            db.Lots.Add(lot);
            db.SaveChanges();
            return lot;
        }

        // Təklif əlavə edən köməkçi (zamanlar keçmişə doğru paylanır)
        void AddBids(Lot lot, params (User user, decimal amount)[] bids)
        {
            var lastMoment = lot.EndsAt < now ? lot.EndsAt.AddMinutes(-5) : now.AddMinutes(-3);
            for (int i = 0; i < bids.Length; i++)
            {
                db.Bids.Add(new Bid
                {
                    LotId = lot.Id,
                    BidderId = bids[i].user.Id,
                    Amount = bids[i].amount,
                    CreatedAt = lastMoment.AddMinutes(-(bids.Length - 1 - i) * 47)
                });
            }
            if (bids.Length > 0) lot.CurrentPrice = bids[^1].amount;
            db.SaveChanges();
        }

        // ===== 10 LOT =====

        // 1. Aktiv, 4 təklif, "İndi al" var
        var l1 = AddLot(MarkerTitle,
            "Tam işlək vəziyyətdə, Summicron 50mm f/2 obyektivi ilə birlikdə. Gövdədə kiçik istifadə izləri var, optika təmizdir. Orijinal dəri qabı ilə satılır.",
            antique, leyla, 1800, 50, 3500, TimeSpan.FromDays(3).Add(TimeSpan.FromHours(4)), Color.FromArgb(28, 27, 25));
        AddBids(l1, (rashad, 1800), (tural, 1900), (rashad, 2050), (nigar, 2200));

        // 2. Aktiv, 2 təklif
        var l2 = AddLot("Omega Seamaster qol saatı, 1968",
            "Avtomatik mexanizm, 2024-cü ildə tam servisdən keçib. Orijinal siferblat, polad korpus, yeni dəri qayış.",
            antique, nigar, 950, 25, null, TimeSpan.FromDays(5), Color.FromArgb(54, 64, 74));
        AddBids(l2, (tural, 950), (leyla, 1000));

        // 3. 40 dəqiqəyə bitir, çox təklif (geri sayım terrakota görünəcək)
        var l3 = AddLot("\"Raketa\" divar saatı, 1970-ci illər",
            "Sovet istehsalı mexaniki divar saatı. Dəqiq işləyir, taxta korpus bərpa olunub. Açarı ilə birlikdə.",
            antique, rashad, 120, 10, null, TimeSpan.FromMinutes(40), Color.FromArgb(166, 75, 42));
        AddBids(l3, (leyla, 120), (tural, 140), (nigar, 160), (leyla, 180), (tural, 200));

        // 4. Aktiv, "İndi al" var
        var l4 = AddLot("iPhone 15 Pro, 256 GB, Natural Titanium",
            "Bir il istifadə olunub, batareya sağlamlığı 91%. Ekranda cızıq yoxdur. Qutusu, kabeli və iki örtüklə birlikdə.",
            tech, tural, 1400, 20, 1950, TimeSpan.FromDays(2), Color.FromArgb(36, 48, 72));
        AddBids(l4, (nigar, 1400), (rashad, 1450));

        // 5. Aktiv, hələ təklif yoxdur
        AddLot("Sony WH-1000XM5 qulaqlıq",
            "Səs-küyü söndürən simsiz qulaqlıq. Az istifadə olunub, qutusu və çantası var. Zəmanəti hələ 6 ay qüvvədədir.",
            tech, rashad, 380, 10, null, TimeSpan.FromHours(20), Color.FromArgb(86, 92, 64));

        // 6. "İndi al" ilə SATILIB
        var l6 = AddLot("Nintendo Switch OLED + 3 oyun",
            "Ağ rəngli OLED versiya. Zelda: Tears of the Kingdom, Mario Kart 8 və Animal Crossing ilə birlikdə.",
            tech, leyla, 450, 15, 620, TimeSpan.FromHours(-2), Color.FromArgb(110, 40, 48));
        AddBids(l6, (nigar, 450), (rashad, 480));
        l6.Status = LotStatus.Sold;
        l6.WinnerId = tural.Id;
        l6.CurrentPrice = 620;
        db.Orders.Add(new Order { LotId = l6.Id, BuyerId = tural.Id, FinalPrice = 620, IsBuyNow = true, CreatedAt = l6.EndsAt });
        db.SaveChanges();

        // 7. Aktiv, avtomobil
        var l7 = AddLot("Mercedes-Benz W124 E220, 1994",
            "Kolleksiya vəziyyətində. Mexaniki ötürmə qutusu, 212 000 km yürüş. Bütün sənədləri və servis kitabçası var.",
            cars, tural, 9500, 200, 14500, TimeSpan.FromDays(7), Color.FromArgb(38, 70, 56));
        AddBids(l7, (rashad, 9500), (leyla, 10000), (rashad, 10400));

        // 8. Aktiv, ev əşyası
        var l8 = AddLot("Əl toxuması Qarabağ xalçası, 2×3 m",
            "Yun xalça, təbii boyalar. Təxminən 40 il əvvəl toxunub, yaxşı qorunub. Peşəkar təmizlikdən keçib.",
            home, nigar, 1200, 50, null, TimeSpan.FromDays(5).Add(TimeSpan.FromHours(6)), Color.FromArgb(92, 64, 46));
        AddBids(l8, (leyla, 1200), (rashad, 1300), (tural, 1450));

        // 9. 3 saata bitir, geyim
        var l9 = AddLot("Dəri gödəkçə, İtaliya istehsalı, M ölçü",
            "Təbii dəri, qara rəng. Bir mövsüm geyinilib, heç bir qüsuru yoxdur.",
            clothes, leyla, 180, 10, null, TimeSpan.FromHours(3), Color.FromArgb(140, 120, 96));
        AddBids(l9, (nigar, 180));

        // 10. Hərracla SATILIB
        var l10 = AddLot("Mis səməvar, XIX əsr",
            "Tula istehsalı, damğası oxunur. Kolleksiya üçün nadir nümunədir, daxili hissəsi təmizdir.",
            antique, rashad, 650, 25, null, TimeSpan.FromDays(-1), Color.FromArgb(176, 128, 52));
        AddBids(l10, (leyla, 650), (nigar, 700), (tural, 750), (nigar, 820));
        l10.Status = LotStatus.Sold;
        l10.WinnerId = nigar.Id;
        db.Orders.Add(new Order { LotId = l10.Id, BuyerId = nigar.Id, FinalPrice = 820, IsBuyNow = false, CreatedAt = l10.EndsAt });
        db.SaveChanges();

        return "10 demo lot əlavə olundu.";
    }

    // Masaüstündəki "lot-sekilleri" qovluğundan şəkil oxu (1.jpg, 2.png ...)
    private static byte[]? LoadImage(int number)
    {
        var folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "lot-sekilleri");
        foreach (var ext in new[] { ".jpg", ".jpeg", ".png" })
        {
            var path = Path.Combine(folder, number + ext);
            if (!File.Exists(path)) continue;
            try
            {
                using var img = Image.FromFile(path);
                return ImageHelper.ToJpegBytes(img, 1000);
            }
            catch { return null; }
        }
        return null;
    }

    // Şəkil yoxdursa: kataloq üslubunda kart çək
    private static byte[] MakePlate(int number, string title, string category, Color background)
    {
        using var bmp = new Bitmap(1000, 750);
        using (var g = Graphics.FromImage(bmp))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            g.Clear(background);

            using var white = new SolidBrush(Color.FromArgb(240, 255, 255, 255));
            using var soft = new SolidBrush(Color.FromArgb(150, 255, 255, 255));
            using var eyebrow = new Font("Segoe UI Semibold", 22f, GraphicsUnit.Pixel);
            using var titleFont = new Font("Georgia", 62f, GraphicsUnit.Pixel);
            using var linePen = new Pen(Color.FromArgb(150, 255, 255, 255), 3);

            g.DrawString($"LOT {number:00}", eyebrow, soft, 72, 72);
            g.DrawLine(linePen, 74, 120, 134, 120);
            g.DrawString(title, titleFont, white, new RectangleF(70, 250, 860, 330));
            g.DrawString(category.ToUpper(), eyebrow, soft, 72, 640);
            g.DrawString("AuctionHub", eyebrow, soft, new RectangleF(600, 640, 328, 40),
                new StringFormat { Alignment = StringAlignment.Far });
        }
        return ImageHelper.ToJpegBytes(bmp, 1000);
    }
}