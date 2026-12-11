using System.Drawing.Drawing2D;
using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Auction_and_Sales_System.Data;
using Auction_and_Sales_System.Models;
using Auction_and_Sales_System.Services;
using Auction_and_Sales_System.UI;

namespace Auction_and_Sales_System.Views;

public class LotDetailsView : UserControl
{
    private readonly int lotId;
    private readonly Action goBack;
    private readonly System.Windows.Forms.Timer clock = new() { Interval = 1000 };

    private Lot? lot;
    private Image? image;
    private Panel? body;
    private Label? lblCountdown;
    private string statusText = "";
    private bool statusIsError;
    private bool closing;

    public LotDetailsView(int lotId, Action goBack)
    {
        this.lotId = lotId;
        this.goBack = goBack;
        BackColor = Theme.Background;
        AutoScroll = true;

        clock.Tick += (_, _) => Tick();
        Disposed += (_, _) => { clock.Dispose(); image?.Dispose(); };
        Load += (_, _) => { Reload(); clock.Start(); };
    }

    // ---------- Məlumatı bazadan yüklə ----------
    private void Reload()
    {
        using var db = new AppDbContext();
        lot = db.Lots
            .AsNoTracking()
            .Include(l => l.Category)
            .Include(l => l.Seller)
            .Include(l => l.Winner)
            .Include(l => l.Bids.OrderByDescending(b => b.Amount)).ThenInclude(b => b.Bidder)
            .FirstOrDefault(l => l.Id == lotId);

        image?.Dispose();
        image = lot?.ImageData != null ? ImageHelper.FromBytes(lot.ImageData) : null;
        Build();
    }

    private bool IsActive => lot != null && lot.Status == LotStatus.Active && lot.EndsAt > DateTime.UtcNow;

    // ---------- Səhifəni qur ----------
    private void Build()
    {
        SuspendLayout();
        body?.Dispose();
        lblCountdown = null;
        body = new Panel { Location = new Point(0, 0), Size = new Size(968, 900), BackColor = Theme.Background };

        // Geri qayıt
        var back = new Label
        {
            Text = "←  Kataloqa qayıt",
            Font = Theme.Body,
            ForeColor = Theme.Muted,
            AutoSize = true,
            Cursor = Cursors.Hand,
            Location = new Point(0, 0)
        };
        back.MouseEnter += (_, _) => back.ForeColor = Theme.Accent;
        back.MouseLeave += (_, _) => back.ForeColor = Theme.Muted;
        back.Click += (_, _) => goBack();
        body.Controls.Add(back);

        if (lot == null)
        {
            body.Controls.Add(new Label
            {
                Text = "Lot tapılmadı.",
                Font = new Font("Georgia", 15f),
                ForeColor = Theme.Text,
                AutoSize = true,
                Location = new Point(0, 48)
            });
            FinishBuild(200);
            return;
        }

        var me = Session.CurrentUser!.Id;

        // ===== SOL: şəkil və təsvir =====
        var pic = new PictureBox { Location = new Point(0, 40), Size = new Size(560, 420), BackColor = Color.FromArgb(240, 237, 230) };
        pic.Paint += (_, e) =>
        {
            if (image != null)
            {
                e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                float s = Math.Max((float)pic.Width / image.Width, (float)pic.Height / image.Height);
                int w = (int)(image.Width * s), h = (int)(image.Height * s);
                e.Graphics.DrawImage(image, (pic.Width - w) / 2, (pic.Height - h) / 2, w, h);
            }
            using var pen = new Pen(Theme.Border);
            e.Graphics.DrawRectangle(pen, 0, 0, pic.Width - 1, pic.Height - 1);
        };
        body.Controls.Add(pic);

        AddEyebrow("TƏSVİR", 0, 488, 560);
        var lblDescription = new Label
        {
            Text = lot.Description,
            Font = new Font("Segoe UI", 10.5f),
            ForeColor = Theme.Text,
            AutoSize = true,
            MaximumSize = new Size(560, 0),
            Location = new Point(0, 528)
        };
        body.Controls.Add(lblDescription);

        // ===== SAĞ: məlumat və təklif =====
        int x = 608, w = 360;

        AddLabel(lot.Category.Name.ToUpper(), Theme.Eyebrow, Theme.Muted, x, 40);
        body.Controls.Add(new Label
        {
            Text = lot.Title,
            Font = new Font("Georgia", 20f),
            ForeColor = Theme.Text,
            Location = new Point(x, 60),
            Size = new Size(w, 72),
            AutoEllipsis = true
        });
        AddLabel($"Satıcı: {(lot.SellerId == me ? "Siz" : lot.Seller.FullName)}", Theme.Small, Theme.Muted, x, 136);
        AddLine(x, 166, w);

        // Qiymət və geri sayım
        AddLabel(lot.Bids.Count > 0 ? "Cari təklif" : "Başlanğıc qiymət", Theme.Small, Theme.Muted, x, 184);
        AddLabel($"{lot.CurrentPrice:N2} ₼", new Font("Segoe UI Semibold", 22f), Theme.Text, x - 2, 202);

        body.Controls.Add(new Label
        {
            Text = IsActive ? "Qalıb" : "Vəziyyət",
            Font = Theme.Small,
            ForeColor = Theme.Muted,
            Location = new Point(x + w - 160, 184),
            Size = new Size(160, 18),
            TextAlign = ContentAlignment.TopRight
        });
        lblCountdown = new Label
        {
            Font = new Font("Segoe UI Semibold", 14f),
            Location = new Point(x + w - 200, 206),
            Size = new Size(200, 34),
            TextAlign = ContentAlignment.MiddleRight
        };
        body.Controls.Add(lblCountdown);
        UpdateCountdown();

        AddLabel($"Başlanğıc {lot.StartPrice:N2} ₼   ·   Addım {lot.MinIncrement:N2} ₼   ·   {lot.Bids.Count} təklif",
                 Theme.Small, Theme.Muted, x, 254);
        AddLine(x, 284, w);

        int y = 304;
        bool isSeller = lot.SellerId == me;
        bool iAmTop = lot.Bids.Count > 0 && lot.Bids[0].BidderId == me;

        if (IsActive && !isSeller && !iAmTop)
        {
            decimal minimum = lot.Bids.Count > 0 ? lot.CurrentPrice + lot.MinIncrement : lot.StartPrice;

            AddLabel("Sizin təklifiniz, ₼", Theme.Label, Theme.Text, x, y);
            var txtBid = AddInput(x, y + 22, w - 152, 44, minimum.ToString("N2"));
            var btnBid = new RoundedButton
            {
                Text = "Təklif ver",
                Location = new Point(x + w - 140, y + 22),
                Size = new Size(140, 44),
                Radius = 4
            };
            btnBid.Click += (_, _) =>
            {
                if (!TryMoney(txtBid.Text, out var amount))
                {
                    SetStatus("Məbləği düzgün yazın.", true);
                    Build();
                    return;
                }
                var (ok, message) = AuctionService.PlaceBid(lotId, amount);
                SetStatus(message, !ok);
                Reload();
            };
            txtBid.KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; btnBid.PerformClick(); }
            };
            body.Controls.Add(btnBid);
            AddLabel($"Minimum təklif: {minimum:N2} ₼", Theme.Small, Theme.Muted, x, y + 74);
            y += 108;

            if (lot.BuyNowPrice is decimal buyNow && buyNow > lot.CurrentPrice)
            {
                var btnBuy = new Button
                {
                    Text = $"İndi al   —   {buyNow:N2} ₼",
                    Location = new Point(x, y),
                    Size = new Size(w, 44),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Theme.Background,
                    ForeColor = Theme.Ink,
                    Font = new Font("Segoe UI Semibold", 10.5f),
                    Cursor = Cursors.Hand
                };
                btnBuy.FlatAppearance.BorderColor = Theme.Ink;
                btnBuy.FlatAppearance.MouseOverBackColor = Theme.SidebarHover;
                btnBuy.Click += (_, _) =>
                {
                    if (!Dialog.Confirm(FindForm(), "İndi al", 
                        $"Bu lotu {buyNow:N2} ₼-ə dərhal almaq istəyirsiniz? Hərrac dərhal bitəcək.", "Satın al")) return;
                    var (ok, message) = AuctionService.BuyNow(lotId);
                    SetStatus(message, !ok);
                    Reload();
                };
                body.Controls.Add(btnBuy);
                y += 60;
            }
        }
        else
        {
            string note;
            if (IsActive && isSeller)
                note = "Bu sizin lotunuzdur.";
            else if (IsActive && iAmTop)
                note = "Ən yüksək təklif sizindir. Kimsə artırsa, yenidən təklif verə bilərsiniz.";
            else if (lot.Status == LotStatus.Cancelled)
                note = "Bu lot administrator tərəfindən ləğv edilib.";
            else if (lot.Status == LotStatus.Sold)
                note = $"Satılıb.  Qalib: {(lot.WinnerId == me ? "Siz" : lot.Winner?.FullName)}  —  {lot.CurrentPrice:N2} ₼";
            else
                note = "Hərrac bitdi. Heç bir təklif verilmədi.";

            body.Controls.Add(new Label
            {
                Text = note,
                Font = new Font("Georgia", 12f),
                ForeColor = Theme.Text,
                Location = new Point(x, y),
                Size = new Size(w, 54)
            });
            y += 66;
        }

        // Status mesajı
        if (statusText != "")
        {
            body.Controls.Add(new Label
            {
                Text = statusText,
                Font = Theme.Body,
                ForeColor = statusIsError ? Theme.Danger : Theme.Success,
                AutoSize = true,
                MaximumSize = new Size(w, 0),
                Location = new Point(x, y)
            });
            y += 40;
        }

        // ===== Təkliflər tarixçəsi =====
        y += 8;
        AddEyebrow("TƏKLİFLƏR", x, y, w);
        y += 40;

        if (lot.Bids.Count == 0)
        {
            AddLabel(IsActive ? "Hələ təklif yoxdur. İlk siz olun." : "Təklif yoxdur.", Theme.Body, Theme.Muted, x, y);
            y += 30;
        }
        else
        {
            bool first = true;
            foreach (var bid in lot.Bids.Take(8))
            {
                AddLabel(MaskName(bid.Bidder), first ? new Font("Segoe UI Semibold", 10f) : Theme.Body, Theme.Text, x, y);
                AddLabel(bid.CreatedAt.ToLocalTime().ToString("dd.MM.yyyy  HH:mm"), Theme.Small, Theme.Muted, x, y + 20);
                body.Controls.Add(new Label
                {
                    Text = $"{bid.Amount:N2} ₼",
                    Font = first ? new Font("Segoe UI Semibold", 11f) : new Font("Segoe UI", 10.5f),
                    ForeColor = first ? Theme.Accent : Theme.Text,
                    Location = new Point(x + w - 180, y + 4),
                    Size = new Size(180, 24),
                    TextAlign = ContentAlignment.MiddleRight
                });
                AddLine(x, y + 46, w);
                y += 56;
                first = false;
            }
        }

        FinishBuild(Math.Max(lblDescription.Bottom, y) + 40);
    }

    private void FinishBuild(int height)
    {
        body!.Height = height;
        float scale = DeviceDpi / 96f;
        if (scale != 1f) body.Scale(new SizeF(scale, scale));
        Controls.Add(body);
        ResumeLayout();
    }

    // ---------- Geri sayım ----------
    private void Tick()
    {
        UpdateCountdown();

        // Vaxt bitdisə, hərracı bağla və səhifəni yenilə
        if (lot != null && lot.Status == LotStatus.Active && lot.EndsAt <= DateTime.UtcNow && !closing)
        {
            closing = true;
            try { AuctionService.CloseExpired(); } catch { }
            Reload();
            closing = false;
        }
    }

    private void UpdateCountdown()
    {
        if (lblCountdown == null || lot == null) return;

        if (lot.Status == LotStatus.Sold) { lblCountdown.Text = "Satılıb"; lblCountdown.ForeColor = Theme.Success; return; }
        if (lot.Status == LotStatus.Cancelled) { lblCountdown.Text = "Ləğv edilib"; lblCountdown.ForeColor = Theme.Danger; return; }
        if (!IsActive) { lblCountdown.Text = "Bitdi"; lblCountdown.ForeColor = Theme.Muted; return; }

        var left = lot.EndsAt - DateTime.UtcNow;
        lblCountdown.Text = left.TotalDays >= 1
            ? $"{(int)left.TotalDays}g {left.Hours}s {left.Minutes}d"
            : $"{(int)left.TotalHours:00}:{left.Minutes:00}:{left.Seconds:00}";
        lblCountdown.ForeColor = left.TotalMinutes < 5 ? Theme.Accent : Theme.Text;
    }

    // ---------- Köməkçilər ----------
    private void SetStatus(string text, bool isError)
    {
        statusText = text;
        statusIsError = isError;
    }

    private static string MaskName(User user)
    {
        if (user.Id == Session.CurrentUser!.Id) return "Siz";
        var name = user.FullName.Trim();
        return name.Length <= 2 ? name : $"{name[0]}***{name[^1]}";
    }

    private static bool TryMoney(string text, out decimal value) =>
        decimal.TryParse(text.Trim().Replace(',', '.'), NumberStyles.Number,
                         CultureInfo.InvariantCulture, out value);

    private void AddLabel(string text, Font font, Color color, int x, int y)
    {
        body!.Controls.Add(new Label { Text = text, Font = font, ForeColor = color, AutoSize = true, Location = new Point(x, y) });
    }

    private void AddLine(int x, int y, int width)
    {
        body!.Controls.Add(new Panel { BackColor = Theme.Border, Location = new Point(x, y), Size = new Size(width, 1) });
    }

    private void AddEyebrow(string text, int x, int y, int width)
    {
        AddLabel(text, Theme.Eyebrow, Theme.Muted, x, y);
        AddLine(x, y + 24, width);
    }

    private TextBox AddInput(int x, int y, int w, int h, string placeholder)
    {
        var host = new Panel
        {
            Location = new Point(x, y),
            Size = new Size(w, h),
            BackColor = Theme.Surface,
            Padding = new Padding(12, 12, 12, 4)
        };
        var txt = new TextBox
        {
            BorderStyle = BorderStyle.None,
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 11f),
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