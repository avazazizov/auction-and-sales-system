using System.Drawing.Drawing2D;
using Microsoft.EntityFrameworkCore;
using Auction_and_Sales_System.Data;
using Auction_and_Sales_System.Models;
using Auction_and_Sales_System.Services;
using Auction_and_Sales_System.UI;

namespace Auction_and_Sales_System.Views;

public enum AccountMode { MyLots, MyBids, Won }

public class AccountView : UserControl
{
    private record Row(int LotId, byte[]? Image, string Title, string Subtitle,
                       string ColA, string ColB, string Status, Color StatusColor);

    private readonly AccountMode mode;
    private readonly Action<int> openLot;
    private readonly List<Image> images = new();

    public AccountView(AccountMode mode, Action<int> openLot)
    {
        this.mode = mode;
        this.openLot = openLot;
        BackColor = Theme.Background;
        AutoScroll = true;

        Disposed += (_, _) => { foreach (var img in images) img.Dispose(); };
        Load += (_, _) => Build();
    }

    // ---------- Məlumatı yüklə ----------
    private (List<Row> rows, string headA, string headB, string countWord, string emptyText) LoadData()
    {
        using var db = new AppDbContext();
        var me = Session.CurrentUser!.Id;
        var now = DateTime.UtcNow;

        switch (mode)
        {
            case AccountMode.MyLots:
                {
                    var data = db.Lots.AsNoTracking()
                        .Where(l => l.SellerId == me)
                        .OrderByDescending(l => l.StartsAt)
                        .Select(l => new
                        {
                            l.Id,
                            l.Title,
                            Category = l.Category.Name,
                            l.ImageData,
                            l.CurrentPrice,
                            l.Status,
                            l.EndsAt,
                            BidCount = l.Bids.Count
                        })
                        .ToList();

                    var rows = data.Select(l =>
                    {
                        var (status, color) = l.Status switch
                        {
                            LotStatus.Sold => ("Satıldı", Theme.Success),
                            LotStatus.Unsold => ("Satılmadı", Theme.Muted),
                            LotStatus.Cancelled => ("Ləğv edildi", Theme.Danger),
                            _ when l.EndsAt > now => ("Aktiv", Theme.Ink),
                            _ => ("Bağlanır...", Theme.Muted)
                        };
                        return new Row(l.Id, l.ImageData, l.Title,
                            $"{l.Category}  ·  bitmə {l.EndsAt.ToLocalTime():dd.MM.yyyy HH:mm}",
                            $"{l.CurrentPrice:N2} ₼", $"{l.BidCount} təklif", status, color);
                    }).ToList();

                    return (rows, "QİYMƏT", "TƏKLİFLƏR", "LOT", "Hələ heç bir lot yerləşdirməmisiniz.");
                }

            case AccountMode.MyBids:
                {
                    var data = db.Lots.AsNoTracking()
                        .Where(l => l.Bids.Any(b => b.BidderId == me))
                        .Select(l => new
                        {
                            l.Id,
                            l.Title,
                            Category = l.Category.Name,
                            l.ImageData,
                            l.CurrentPrice,
                            l.Status,
                            l.EndsAt,
                            l.WinnerId,
                            MyMax = l.Bids.Where(b => b.BidderId == me).Max(b => b.Amount),
                            LastBidAt = l.Bids.Where(b => b.BidderId == me).Max(b => b.CreatedAt),
                            TopBidderId = l.Bids.OrderByDescending(b => b.Amount).Select(b => b.BidderId).FirstOrDefault()
                        })
                        .OrderByDescending(x => x.LastBidAt)
                        .ToList();

                    var rows = data.Select(l =>
                    {
                        bool active = l.Status == LotStatus.Active && l.EndsAt > now;
                        var (status, color) =
                            l.Status == LotStatus.Cancelled ? ("Ləğv edildi", Theme.Muted) :
                            active && l.TopBidderId == me ? ("Öndəsiniz", Theme.Success) :
                            active ? ("Keçildiniz", Theme.Accent) :
                            l.WinnerId == me ? ("Qazandınız", Theme.Success) :
                                                            ("Uduzdunuz", Theme.Muted);
                        return new Row(l.Id, l.ImageData, l.Title,
                            $"{l.Category}  ·  son təklif {l.LastBidAt.ToLocalTime():dd.MM.yyyy HH:mm}",
                            $"{l.MyMax:N2} ₼", $"{l.CurrentPrice:N2} ₼", status, color);
                    }).ToList();

                    return (rows, "SİZİN TƏKLİF", "CARİ QİYMƏT", "LOT", "Hələ heç bir lota təklif verməmisiniz.");
                }

            default: // Won
                {
                    var data = db.Orders.AsNoTracking()
                        .Where(o => o.BuyerId == me)
                        .OrderByDescending(o => o.CreatedAt)
                        .Select(o => new
                        {
                            o.LotId,
                            o.Lot.Title,
                            Category = o.Lot.Category.Name,
                            o.Lot.ImageData,
                            o.FinalPrice,
                            o.IsBuyNow,
                            o.CreatedAt,
                            Seller = o.Lot.Seller.FullName
                        })
                        .ToList();

                    var rows = data.Select(o => new Row(o.LotId, o.ImageData, o.Title,
                        $"{o.Category}  ·  satıcı {o.Seller}  ·  {o.CreatedAt.ToLocalTime():dd.MM.yyyy}",
                        $"{o.FinalPrice:N2} ₼", o.IsBuyNow ? "İndi al" : "Hərrac",
                        "Alındı", Theme.Success)).ToList();

                    return (rows, "YEKUN QİYMƏT", "ÜSUL", "ALIŞ", "Hələ heç nə qazanmamısınız. Uğurlar!");
                }
        }
    }

    // ---------- Səhifəni qur ----------
    private void Build()
    {
        var (rows, headA, headB, countWord, emptyText) = LoadData();

        SuspendLayout();
        var body = new Panel { Location = new Point(0, 0), Size = new Size(968, 100), BackColor = Theme.Background };

        body.Controls.Add(new Label
        {
            Text = $"{rows.Count} {countWord}",
            Font = Theme.Eyebrow,
            ForeColor = Theme.Muted,
            AutoSize = true,
            Location = new Point(0, 0)
        });

        // Cədvəl başlığı
        int y = 40;
        AddHeader(body, "LOT", 0, y, 300, ContentAlignment.TopLeft);
        AddHeader(body, headA, 480, y, 150, ContentAlignment.TopLeft);
        AddHeader(body, headB, 640, y, 150, ContentAlignment.TopLeft);
        AddHeader(body, "VƏZİYYƏT", 800, y, 168, ContentAlignment.TopRight);
        body.Controls.Add(new Panel { BackColor = Theme.Border, Location = new Point(0, y + 24), Size = new Size(968, 1) });
        y += 26;

        if (rows.Count == 0)
        {
            body.Controls.Add(new Label
            {
                Text = emptyText,
                Font = new Font("Georgia", 14f),
                ForeColor = Theme.Muted,
                AutoSize = true,
                Location = new Point(0, y + 24)
            });
            y += 90;
        }
        else
        {
            foreach (var r in rows)
            {
                var row = CreateRow(r);
                row.Location = new Point(0, y);
                body.Controls.Add(row);
                y += row.Height;
            }
        }

        body.Height = y + 24;
        float scale = DeviceDpi / 96f;
        if (scale != 1f) body.Scale(new SizeF(scale, scale));
        Controls.Add(body);
        ResumeLayout();
    }

    private static void AddHeader(Panel parent, string text, int x, int y, int w, ContentAlignment align)
    {
        parent.Controls.Add(new Label
        {
            Text = text,
            Font = Theme.Eyebrow,
            ForeColor = Theme.Muted,
            Location = new Point(x, y),
            Size = new Size(w, 18),
            TextAlign = align
        });
    }

    // Bir sətir: şəkil, ad, alt yazı, iki sütun, status
    private Panel CreateRow(Row r)
    {
        var row = new Panel { Size = new Size(968, 76), BackColor = Theme.Background, Cursor = Cursors.Hand };
        row.Paint += (_, e) =>
        {
            using var pen = new Pen(Theme.Border);
            e.Graphics.DrawLine(pen, 0, row.Height - 1, row.Width, row.Height - 1);
        };

        Image? img = r.Image != null ? ImageHelper.FromBytes(r.Image) : null;
        if (img != null) images.Add(img);

        var thumb = new PictureBox { Location = new Point(0, 14), Size = new Size(64, 48), BackColor = Color.FromArgb(240, 237, 230) };
        thumb.Paint += (_, e) =>
        {
            if (img == null) return;
            e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            float s = Math.Max((float)thumb.Width / img.Width, (float)thumb.Height / img.Height);
            int w = (int)(img.Width * s), h = (int)(img.Height * s);
            e.Graphics.DrawImage(img, (thumb.Width - w) / 2, (thumb.Height - h) / 2, w, h);
        };

        var controls = new Control[]
        {
            thumb,
            new Label { Text = r.Title, Font = new Font("Georgia", 11.5f), ForeColor = Theme.Text,
                        Location = new Point(84, 14), Size = new Size(370, 24), AutoEllipsis = true },
            new Label { Text = r.Subtitle, Font = Theme.Small, ForeColor = Theme.Muted,
                        Location = new Point(84, 42), Size = new Size(380, 18), AutoEllipsis = true },
            new Label { Text = r.ColA, Font = new Font("Segoe UI Semibold", 10.5f), ForeColor = Theme.Text,
                        Location = new Point(480, 26), Size = new Size(150, 24) },
            new Label { Text = r.ColB, Font = Theme.Body, ForeColor = Theme.Muted,
                        Location = new Point(640, 26), Size = new Size(150, 24) },
            new Label { Text = r.Status, Font = new Font("Segoe UI Semibold", 10f), ForeColor = r.StatusColor,
                        Location = new Point(800, 26), Size = new Size(168, 24), TextAlign = ContentAlignment.MiddleRight }
        };
        row.Controls.AddRange(controls);

        // Klik → lotu aç; üzərinə gələndə fon dəyişsin
        void Enter(object? s, EventArgs e) => row.BackColor = Theme.SidebarHover;
        void Leave(object? s, EventArgs e)
        {
            if (!row.ClientRectangle.Contains(row.PointToClient(Cursor.Position)))
                row.BackColor = Theme.Background;
        }
        void Click(object? s, EventArgs e) => openLot(r.LotId);

        row.MouseEnter += Enter; row.MouseLeave += Leave; row.Click += Click;
        foreach (var c in controls)
        {
            c.Cursor = Cursors.Hand;
            c.MouseEnter += Enter; c.MouseLeave += Leave; c.Click += Click;
        }
        return row;
    }
}