using System.Drawing.Drawing2D;
using Auction_and_Sales_System.Models;

namespace Auction_and_Sales_System.UI;

public class LotCard : UserControl
{
    public event Action<int>? OpenRequested;

    private readonly Label lblTime;
    private readonly DateTime endsUtc;
    private bool hover;

    public LotCard(Lot lot, string categoryName, int bidCount)
    {
        endsUtc = lot.EndsAt;
        Size = new Size(264, 372);
        Margin = new Padding(0, 0, 24, 24);
        BackColor = Theme.Surface;
        Cursor = Cursors.Hand;
        DoubleBuffered = true;

        // ===== Şəkil: kartın yuxarısını tam doldurur (hər ölçüdə) =====
        var pic = new PictureBox
        {
            Location = new Point(1, 1),
            Size = new Size(262, 196),
            BackColor = Color.FromArgb(240, 237, 230)
        };
        Image? original = lot.ImageData != null ? ImageHelper.FromBytes(lot.ImageData) : null;
        pic.Paint += (_, e) =>
        {
            if (original == null) return;
            e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            float scale = Math.Max((float)pic.Width / original.Width, (float)pic.Height / original.Height);
            int w = (int)(original.Width * scale);
            int h = (int)(original.Height * scale);
            e.Graphics.DrawImage(original, (pic.Width - w) / 2, (pic.Height - h) / 2, w, h);
        };
        pic.Resize += (_, _) => pic.Invalidate();
        Disposed += (_, _) => original?.Dispose();

        var lblCategory = new Label
        {
            Text = categoryName.ToUpper(),
            Font = Theme.Eyebrow,
            ForeColor = Theme.Muted,
            AutoSize = true,
            Location = new Point(16, 214)
        };
        var lblTitle = new Label
        {
            Text = lot.Title,
            Font = new Font("Georgia", 12f),
            ForeColor = Theme.Text,
            Location = new Point(16, 234),
            Size = new Size(232, 48),
            AutoEllipsis = true
        };
        var line = new Panel { BackColor = Theme.Border, Location = new Point(16, 294), Size = new Size(232, 1) };

        var lblPriceCaption = new Label
        {
            Text = bidCount > 0 ? $"Cari təklif · {bidCount}" : "Başlanğıc qiymət",
            Font = Theme.Small,
            ForeColor = Theme.Muted,
            AutoSize = true,
            Location = new Point(16, 306)
        };
        var lblPrice = new Label
        {
            Text = $"{lot.CurrentPrice:N2} ₼",
            Font = Theme.Price,
            ForeColor = Theme.Text,
            AutoSize = true,
            Location = new Point(13, 326)
        };
        var lblTimeCaption = new Label
        {
            Text = "Qalıb",
            Font = Theme.Small,
            ForeColor = Theme.Muted,
            Size = new Size(100, 18),
            Location = new Point(148, 306),
            TextAlign = ContentAlignment.TopRight
        };
        lblTime = new Label
        {
            Font = new Font("Segoe UI Semibold", 11f),
            Size = new Size(130, 26),
            Location = new Point(118, 328),
            TextAlign = ContentAlignment.MiddleRight
        };

        Controls.AddRange(new Control[] { pic, lblCategory, lblTitle, line, lblPriceCaption, lblPrice, lblTimeCaption, lblTime });

        // Kartın istənilən yerinə klik → lotu aç; üzərinə gələndə çərçivə qaralsın
        Click += (_, _) => OpenRequested?.Invoke(lot.Id);
        MouseEnter += (_, _) => SetHover(true);
        MouseLeave += (_, _) => CheckLeave();
        foreach (Control c in Controls)
        {
            c.Cursor = Cursors.Hand;
            c.Click += (_, _) => OpenRequested?.Invoke(lot.Id);
            c.MouseEnter += (_, _) => SetHover(true);
            c.MouseLeave += (_, _) => CheckLeave();
        }

        UpdateCountdown();
    }

    public void UpdateCountdown()
    {
        var left = endsUtc - DateTime.UtcNow;
        if (left <= TimeSpan.Zero)
        {
            lblTime.Text = "Bitdi";
            lblTime.ForeColor = Theme.Muted;
            return;
        }
        lblTime.Text = left.TotalDays >= 1
            ? $"{(int)left.TotalDays}g {left.Hours}s"
            : $"{(int)left.TotalHours:00}:{left.Minutes:00}:{left.Seconds:00}";
        lblTime.ForeColor = left.TotalMinutes < 5 ? Theme.Accent : Theme.Text;
    }

    private void SetHover(bool value)
    {
        if (hover == value) return;
        hover = value;
        Invalidate();
    }

    private void CheckLeave()
    {
        if (!ClientRectangle.Contains(PointToClient(Cursor.Position))) SetHover(false);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        using var pen = new Pen(hover ? Theme.Ink : Theme.Border);
        e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
    }
}