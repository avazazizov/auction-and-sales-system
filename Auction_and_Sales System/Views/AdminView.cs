using Microsoft.EntityFrameworkCore;
using Auction_and_Sales_System.Data;
using Auction_and_Sales_System.Models;
using Auction_and_Sales_System.Services;
using Auction_and_Sales_System.UI;

namespace Auction_and_Sales_System.Views;

public class AdminView : UserControl
{
    private readonly Action<int> openLot;
    private readonly ChipGroup tabs;
    private Panel? body;
    private string statusText = "";
    private bool statusIsError;

    private static readonly Font ActionFont = new("Segoe UI Semibold", 9.5f);
    private static readonly Font ActionHover = new("Segoe UI Semibold", 9.5f, FontStyle.Underline);
    private static readonly Font RowTitle = new("Georgia", 11f);
    private static readonly Font BigNumber = new("Segoe UI Semibold", 22f);

    public AdminView(Action<int> openLot)
    {
        this.openLot = openLot;
        BackColor = Theme.Background;
        AutoScroll = true;

        tabs = new ChipGroup { Location = new Point(0, 0), Size = new Size(968, 44) };
        tabs.AddChip("Statistika", "stats");
        tabs.AddChip("Lotlar", "lots");
        tabs.AddChip("İstifadəçilər", "users");
        tabs.AddChip("Kateqoriyalar", "cats");
        tabs.SelectValue("stats");
        tabs.SelectionChanged += (_, _) => { statusText = ""; Build(); };
        Controls.Add(tabs);

        Load += (_, _) => Build();
    }

    // ================= Ümumi quruluş =================
    private void Build()
    {
        SuspendLayout();
        body?.Dispose();
        body = new Panel { Location = new Point(0, 64), Size = new Size(968, 100), BackColor = Theme.Background };

        int top = 0;
        if (statusText != "")
        {
            AddText(statusText, Theme.Body, statusIsError ? Theme.Danger : Theme.Success, 0, 0);
            top = 36;
        }

        int bottom;
        try
        {
            bottom = tabs.SelectedValue switch
            {
                "lots" => BuildLots(top),
                "users" => BuildUsers(top),
                "cats" => BuildCategories(top),
                _ => BuildStats(top)
            };
        }
        catch (Exception ex)
        {
            AddText("Xəta: " + (ex.InnerException?.Message ?? ex.Message), Theme.Body, Theme.Danger, 0, top);
            bottom = top + 40;
        }

        body.Height = bottom + 32;
        float scale = DeviceDpi / 96f;
        if (scale != 1f) body.Scale(new SizeF(scale, scale));
        Controls.Add(body);
        ResumeLayout();
    }

    private void ShowStatus(string text, bool isError)
    {
        statusText = text;
        statusIsError = isError;
        Build();
    }

    // ================= 1. STATİSTİKA =================
    private int BuildStats(int top)
    {
        using var db = new AppDbContext();
        var now = DateTime.UtcNow;

        int active = db.Lots.Count(l => l.Status == LotStatus.Active && l.EndsAt > now);
        int sold = db.Lots.Count(l => l.Status == LotStatus.Sold);
        decimal revenue = db.Orders.Sum(o => (decimal?)o.FinalPrice) ?? 0;
        int users = db.Users.Count();

        var tiles = new (string caption, string value)[]
        {
            ("AKTİV LOTLAR", active.ToString()),
            ("SATILMIŞ LOTLAR", sold.ToString()),
            ("ÜMUMİ SATIŞ", $"{revenue:N2} ₼"),
            ("İSTİFADƏÇİLƏR", users.ToString())
        };
        for (int i = 0; i < tiles.Length; i++)
        {
            var tile = new Panel { Location = new Point(i * 248, top), Size = new Size(224, 112), BackColor = Theme.Surface };
            tile.Paint += (_, e) =>
            {
                using var pen = new Pen(Theme.Border);
                e.Graphics.DrawRectangle(pen, 0, 0, tile.Width - 1, tile.Height - 1);
            };
            tile.Controls.Add(new Label { Text = tiles[i].caption, Font = Theme.Eyebrow, ForeColor = Theme.Muted, AutoSize = true, Location = new Point(20, 20) });
            tile.Controls.Add(new Label { Text = tiles[i].value, Font = BigNumber, ForeColor = Theme.Text, AutoSize = true, Location = new Point(17, 48) });
            body!.Controls.Add(tile);
        }

        // --- Sol: kateqoriyalar üzrə diaqram ---
        int y = top + 152;
        AddEyebrow("KATEQORİYALAR ÜZRƏ LOTLAR", 0, y, 456);
        y += 44;
        var cats = db.Categories
            .Select(c => new { c.Name, Count = c.Lots.Count })
            .OrderByDescending(c => c.Count)
            .ToList();
        int max = Math.Max(1, cats.Count == 0 ? 1 : cats.Max(c => c.Count));
        bool firstBar = true;
        foreach (var c in cats)
        {
            AddText(c.Name, Theme.Body, Theme.Text, 0, y, 140);
            int barWidth = Math.Max(2, (int)(250.0 * c.Count / max));
            body!.Controls.Add(new Panel
            {
                Location = new Point(150, y + 7),
                Size = new Size(barWidth, 10),
                BackColor = firstBar && c.Count > 0 ? Theme.Accent : Theme.Ink
            });
            AddText(c.Count.ToString(), Theme.Label, Theme.Muted, 150 + barWidth + 10, y);
            y += 34;
            firstBar = false;
        }

        // --- Sağ: son təkliflər ---
        int x = 512, w = 456;
        int ry = top + 152;
        AddEyebrow("SON TƏKLİFLƏR", x, ry, w);
        ry += 44;
        var bids = db.Bids
            .OrderByDescending(b => b.CreatedAt)
            .Take(8)
            .Select(b => new { b.LotId, Lot = b.Lot.Title, Bidder = b.Bidder.FullName, b.Amount, b.CreatedAt })
            .ToList();

        if (bids.Count == 0)
        {
            AddText("Hələ təklif yoxdur.", Theme.Body, Theme.Muted, x, ry);
            ry += 30;
        }
        foreach (var b in bids)
        {
            AddLink(b.Lot, RowTitle, Theme.Text, x, ry, 280, () => openLot(b.LotId));
            AddText($"{b.Bidder}  ·  {b.CreatedAt.ToLocalTime():dd.MM.yyyy HH:mm}", Theme.Small, Theme.Muted, x, ry + 22, 300);
            AddText($"{b.Amount:N2} ₼", new Font("Segoe UI Semibold", 10.5f), Theme.Text, x + w - 150, ry + 8, 150, ContentAlignment.MiddleRight);
            AddLine(x, ry + 48, w);
            ry += 58;
        }

        return Math.Max(y, ry);
    }

    // ================= 2. LOTLAR =================
    private int BuildLots(int top)
    {
        using var db = new AppDbContext();
        var now = DateTime.UtcNow;
        var lots = db.Lots.AsNoTracking()
            .OrderByDescending(l => l.StartsAt)
            .Select(l => new { l.Id, l.Title, Seller = l.Seller.FullName, l.CurrentPrice, l.Status, l.EndsAt, Bids = l.Bids.Count })
            .ToList();

        int y = top;
        AddText($"{lots.Count} LOT", Theme.Eyebrow, Theme.Muted, 0, y);
        y += 36;
        AddHeader("LOT", 0, y); AddHeader("SATICI", 400, y); AddHeader("QİYMƏT", 570, y); AddHeader("VƏZİYYƏT", 700, y);
        AddLine(0, y + 24, 968);
        y += 26;

        foreach (var l in lots)
        {
            bool isActive = l.Status == LotStatus.Active && l.EndsAt > now;
            var (status, color) = l.Status switch
            {
                LotStatus.Sold => ("Satıldı", Theme.Success),
                LotStatus.Unsold => ("Satılmadı", Theme.Muted),
                LotStatus.Cancelled => ("Ləğv edildi", Theme.Danger),
                _ => isActive ? ("Aktiv", Theme.Ink) : ("Bağlanır", Theme.Muted)
            };

            AddLink(l.Title, RowTitle, Theme.Text, 0, y + 10, 380, () => openLot(l.Id));
            AddText($"{l.Bids} təklif  ·  bitmə {l.EndsAt.ToLocalTime():dd.MM.yyyy HH:mm}", Theme.Small, Theme.Muted, 0, y + 34, 380);
            AddText(l.Seller, Theme.Body, Theme.Text, 400, y + 20, 160);
            AddText($"{l.CurrentPrice:N2} ₼", new Font("Segoe UI Semibold", 10f), Theme.Text, 570, y + 20, 120);
            AddText(status, new Font("Segoe UI Semibold", 10f), color, 700, y + 20, 110);

            int lotId = l.Id;
            string title = l.Title;
            if (isActive)
                AddAction("Ləğv et", 830, y + 20, Theme.Ink, () => CancelLot(lotId, title));
            AddAction("Sil", 920, y + 20, Theme.Danger, () => DeleteLot(lotId, title));

            AddLine(0, y + 62, 968);
            y += 64;
        }
        return y;
    }

    private void CancelLot(int lotId, string title)
    {
        if (!Dialog.Confirm(FindForm(), "Lotu ləğv et", 
            $"\"{title}\" hərracı dayandırılsın? Verilmiş təkliflər qüvvədən düşəcək.", "Ləğv et", danger: true)) return;

        using var db = new AppDbContext();
        var lot = db.Lots.Find(lotId);
        if (lot == null) { ShowStatus("Lot tapılmadı.", true); return; }
        lot.Status = LotStatus.Cancelled;
        db.SaveChanges();
        ShowStatus($"\"{title}\" ləğv edildi.", false);
    }

    private void DeleteLot(int lotId, string title)
    {
        if (!Dialog.Confirm(FindForm(), "Lotu sil", 
            $"\"{title}\" lotu və onun bütün təklifləri birdəfəlik silinəcək. Bu əməliyyat geri qaytarılmır.", "Sil", danger: true)) return;

        using var db = new AppDbContext();
        db.Lots.Where(l => l.Id == lotId).ExecuteDelete();   // təkliflər və sifarişlər cascade ilə silinir
        ShowStatus($"\"{title}\" silindi.", false);
    }

    // ================= 3. İSTİFADƏÇİLƏR =================
    private int BuildUsers(int top)
    {
        using var db = new AppDbContext();
        var me = Session.CurrentUser!.Id;
        var users = db.Users.AsNoTracking()
            .OrderBy(u => u.CreatedAt)
            .Select(u => new
            {
                u.Id,
                u.FullName,
                u.Username,
                u.Email,
                u.Role,
                u.CreatedAt,
                Lots = db.Lots.Count(l => l.SellerId == u.Id),
                Bids = db.Bids.Count(b => b.BidderId == u.Id)
            })
            .ToList();

        int y = top;
        AddText($"{users.Count} İSTİFADƏÇİ", Theme.Eyebrow, Theme.Muted, 0, y);
        y += 36;
        AddHeader("İSTİFADƏÇİ", 0, y); AddHeader("ROL", 420, y); AddHeader("FƏALİYYƏT", 560, y); AddHeader("QEYDİYYAT", 720, y);
        AddLine(0, y + 24, 968);
        y += 26;

        foreach (var u in users)
        {
            AddText(u.Id == me ? $"{u.FullName}  (siz)" : u.FullName, RowTitle, Theme.Text, 0, y + 10, 400);
            AddText($"@{u.Username}  ·  {u.Email}", Theme.Small, Theme.Muted, 0, y + 34, 400);
            AddText(u.Role == "Admin" ? "Administrator" : "İstifadəçi", new Font("Segoe UI Semibold", 10f),
                    u.Role == "Admin" ? Theme.Accent : Theme.Text, 420, y + 20, 130);
            AddText($"{u.Lots} lot  ·  {u.Bids} təklif", Theme.Body, Theme.Muted, 560, y + 20, 150);
            AddText(u.CreatedAt.ToLocalTime().ToString("dd.MM.yyyy"), Theme.Body, Theme.Muted, 720, y + 20, 110);

            if (u.Id != me)
            {
                int userId = u.Id;
                bool isAdmin = u.Role == "Admin";
                AddAction(isAdmin ? "Adminliyi al" : "Admin et", 850, y + 20, Theme.Ink,
                          () => ToggleAdmin(userId, !isAdmin));
            }

            AddLine(0, y + 62, 968);
            y += 64;
        }
        return y;
    }

    private void ToggleAdmin(int userId, bool makeAdmin)
    {
        using var db = new AppDbContext();
        var user = db.Users.Find(userId);
        if (user == null) { ShowStatus("İstifadəçi tapılmadı.", true); return; }
        user.Role = makeAdmin ? "Admin" : "User";
        db.SaveChanges();
        ShowStatus(makeAdmin ? $"{user.FullName} artıq administratordur." : $"{user.FullName} adi istifadəçidir.", false);
    }

    // ================= 4. KATEQORİYALAR =================
    private int BuildCategories(int top)
    {
        using var db = new AppDbContext();
        var cats = db.Categories.AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new { c.Id, c.Name, Count = c.Lots.Count })
            .ToList();

        int y = top;
        AddText("Yeni kateqoriya", Theme.Label, Theme.Text, 0, y);
        var txtName = AddInput(0, y + 22, 320, 40, "Məsələn: Kitablar");
        var btnAdd = new RoundedButton { Text = "Əlavə et", Location = new Point(332, y + 22), Size = new Size(120, 40), Radius = 4 };
        btnAdd.Click += (_, _) => AddCategory(txtName.Text);
        txtName.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; btnAdd.PerformClick(); } };
        body!.Controls.Add(btnAdd);
        y += 96;

        AddHeader("KATEQORİYA", 0, y); AddHeader("LOT SAYI", 400, y);
        AddLine(0, y + 24, 600);
        y += 26;

        foreach (var c in cats)
        {
            AddText(c.Name, RowTitle, Theme.Text, 0, y + 14, 380);
            AddText(c.Count.ToString(), Theme.Body, Theme.Muted, 400, y + 16, 80);
            if (c.Count == 0)
            {
                int catId = c.Id;
                string name = c.Name;
                AddAction("Sil", 560, y + 16, Theme.Danger, () => DeleteCategory(catId, name));
            }
            else
            {
                AddText("istifadədədir", Theme.Small, Theme.Muted, 500, y + 18, 100, ContentAlignment.TopRight);
            }
            AddLine(0, y + 52, 600);
            y += 54;
        }
        return y;
    }

    private void AddCategory(string name)
    {
        name = name.Trim();
        if (name == "") { ShowStatus("Kateqoriya adını yazın.", true); return; }
        if (name.Length > 60) { ShowStatus("Ad 60 simvoldan uzun olmamalıdır.", true); return; }

        using var db = new AppDbContext();
        if (db.Categories.Any(c => c.Name.ToLower() == name.ToLower()))
        { ShowStatus("Bu adda kateqoriya artıq var.", true); return; }

        db.Categories.Add(new Category { Name = name });
        db.SaveChanges();
        ShowStatus($"\"{name}\" əlavə edildi.", false);
    }

    private void DeleteCategory(int catId, string name)
    {
        if (!Dialog.Confirm(FindForm(), "Kateqoriyanı sil", $"\"{name}\" kateqoriyası silinsin?", "Sil", danger: true)) return;

        using var db = new AppDbContext();
        db.Categories.Where(c => c.Id == catId && !c.Lots.Any()).ExecuteDelete();
        ShowStatus($"\"{name}\" silindi.", false);
    }

    // ================= Köməkçilər =================
    // Yazının 96 DPI-dəki hündürlüyü (miqyas sonra body.Scale ilə tətbiq olunur)
    private static int LineHeight(Font font) => (int)Math.Ceiling(font.SizeInPoints * 96f / 72f) + 8;

    private void AddText(string text, Font font, Color color, int x, int y, int width = 0,
                         ContentAlignment align = ContentAlignment.TopLeft)
    {
        var label = new Label { Text = text, Font = font, ForeColor = color, Location = new Point(x, y) };
        if (width > 0)
        {
            label.Size = new Size(width, LineHeight(font));
            label.AutoEllipsis = true;
            label.TextAlign = align;
        }
        else label.AutoSize = true;
        body!.Controls.Add(label);
    }

    private void AddLink(string text, Font font, Color color, int x, int y, int width, Action onClick)
    {
        var label = new Label
        {
            Text = text,
            Font = font,
            ForeColor = color,
            Location = new Point(x, y),
            Size = new Size(width, LineHeight(font)),
            AutoEllipsis = true,
            Cursor = Cursors.Hand
        };
        label.MouseEnter += (_, _) => label.ForeColor = Theme.Accent;
        label.MouseLeave += (_, _) => label.ForeColor = color;
        label.Click += (_, _) => onClick();
        body!.Controls.Add(label);
    }

    private void AddAction(string text, int x, int y, Color color, Action onClick)
    {
        var label = new Label
        {
            Text = text,
            Font = ActionFont,
            ForeColor = color,
            AutoSize = true,
            Location = new Point(x, y),
            Cursor = Cursors.Hand
        };
        label.MouseEnter += (_, _) => label.Font = ActionHover;
        label.MouseLeave += (_, _) => label.Font = ActionFont;
        label.Click += (_, _) => onClick();
        body!.Controls.Add(label);
    }

    private void AddHeader(string text, int x, int y) => AddText(text, Theme.Eyebrow, Theme.Muted, x, y);

    private void AddLine(int x, int y, int width) =>
        body!.Controls.Add(new Panel { BackColor = Theme.Border, Location = new Point(x, y), Size = new Size(width, 1) });

    private void AddEyebrow(string text, int x, int y, int width)
    {
        AddText(text, Theme.Eyebrow, Theme.Muted, x, y);
        AddLine(x, y + 24, width);
    }

    private TextBox AddInput(int x, int y, int w, int h, string placeholder)
    {
        var host = new Panel
        {
            Location = new Point(x, y),
            Size = new Size(w, h),
            BackColor = Theme.Surface,
            Padding = new Padding(12, 10, 12, 4)
        };
        var txt = new TextBox
        {
            BorderStyle = BorderStyle.None,
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10.5f),
            BackColor = Theme.Surface,
            ForeColor = Theme.Text,
            PlaceholderText = placeholder
        };
        host.Controls.Add(txt);
        host.Paint += (_, e) =>
        {
            using var pen = new Pen(txt.Focused ? Theme.Ink : Theme.Border);
            e.Graphics.DrawRectangle(pen, 0, 0, host.Width - 1, host.Height - 1);
        };
        txt.Enter += (_, _) => host.Invalidate();
        txt.Leave += (_, _) => host.Invalidate();
        host.Click += (_, _) => txt.Focus();
        body!.Controls.Add(host);
        return txt;
    }
}