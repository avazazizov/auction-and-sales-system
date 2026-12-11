using System.Drawing.Drawing2D;
using System.Globalization;
using Auction_and_Sales_System.Data;
using Auction_and_Sales_System.Models;
using Auction_and_Sales_System.Services;
using Auction_and_Sales_System.UI;

namespace Auction_and_Sales_System.Views;

public class CreateLotView : UserControl
{
    private readonly TextBox txtTitle;
    private readonly TextBox txtDescription;
    private readonly TextBox txtStartPrice;
    private readonly TextBox txtMinStep;
    private readonly TextBox txtBuyNow;
    private readonly ChipGroup categories;
    private readonly ChipGroup durations;
    private readonly PictureBox picImage;
    private readonly Label lblStatus;
    private byte[]? imageBytes;

    public CreateLotView()
    {
        BackColor = Theme.Background;
        AutoScroll = true;

        // ===== 01 MƏHSUL =====
        AddSectionTitle("01    MƏHSUL", 0, 0, 560);

        AddCaption("Ad", 0, 44);
        txtTitle = AddTextBox(0, 66, 560, 40, "Məsələn: Leica M3 plyonkalı kamera");

        AddCaption("Kateqoriya", 0, 124);
        categories = new ChipGroup { Location = new Point(0, 146), Size = new Size(560, 44) };
        Controls.Add(categories);

        AddCaption("Təsvir", 0, 198);
        txtDescription = AddTextBox(0, 220, 560, 110, "Vəziyyəti, ölçüləri, istehsal ili...", multiline: true);

        // ===== 02 QİYMƏT =====
        AddSectionTitle("02    QİYMƏT", 0, 362, 560);

        AddCaption("Başlanğıc, ₼", 0, 406);
        txtStartPrice = AddTextBox(0, 428, 176, 40, "0.00");
        AddCaption("Minimum addım, ₼", 192, 406);
        txtMinStep = AddTextBox(192, 428, 176, 40, "1.00");
        AddCaption("İndi al, ₼", 384, 406);
        txtBuyNow = AddTextBox(384, 428, 176, 40, "istəyə görə");

        // ===== 03 MÜDDƏT =====
        AddSectionTitle("03    MÜDDƏT", 0, 500, 560);
        durations = new ChipGroup { Location = new Point(0, 544), Size = new Size(560, 44) };
        durations.AddChip("1 saat", TimeSpan.FromHours(1));
        durations.AddChip("1 gün", TimeSpan.FromDays(1));
        durations.AddChip("3 gün", TimeSpan.FromDays(3));
        durations.AddChip("7 gün", TimeSpan.FromDays(7));
        durations.AddChip("14 gün", TimeSpan.FromDays(14));
        durations.SelectValue(TimeSpan.FromDays(3));
        Controls.Add(durations);

        // ===== ŞƏKİL (sağ sütun) =====
        AddSectionTitle("ŞƏKİL", 608, 0, 360);

        picImage = new PictureBox
        {
            Location = new Point(608, 44),
            Size = new Size(360, 270),
            SizeMode = PictureBoxSizeMode.Zoom,
            BackColor = Theme.Surface,
            Cursor = Cursors.Hand
        };
        picImage.Paint += (_, e) =>
        {
            var rect = new Rectangle(0, 0, picImage.Width - 1, picImage.Height - 1);
            if (picImage.Image == null)
            {
                using var dashed = new Pen(Theme.Border) { DashStyle = DashStyle.Dash };
                e.Graphics.DrawRectangle(dashed, rect);
                TextRenderer.DrawText(e.Graphics, "Şəkil seçmək üçün klik edin\nJPG və ya PNG",
                    Theme.Body, picImage.ClientRectangle, Theme.Muted,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
            else
            {
                using var pen = new Pen(Theme.Border);
                e.Graphics.DrawRectangle(pen, rect);
            }
        };
        picImage.Click += ChooseImage;
        Controls.Add(picImage);

        var btnSubmit = new RoundedButton
        {
            Text = "Hərraca çıxar",
            Location = new Point(608, 544),
            Size = new Size(360, 44),
            Radius = 4
        };
        btnSubmit.Click += Submit;
        Controls.Add(btnSubmit);

        lblStatus = new Label
        {
            Font = Theme.Body,
            AutoSize = true,
            MaximumSize = new Size(360, 0),
            Location = new Point(608, 600)
        };
        Controls.Add(lblStatus);

        LoadCategories();
    }

    // ---------- Dizayn köməkçiləri ----------
    private void AddSectionTitle(string text, int x, int y, int width)
    {
        Controls.Add(new Label
        {
            Text = text,
            Font = Theme.Eyebrow,
            ForeColor = Theme.Muted,
            AutoSize = true,
            Location = new Point(x, y)
        });
        Controls.Add(new Panel { Location = new Point(x, y + 24), Size = new Size(width, 1), BackColor = Theme.Border });
    }

    private void AddCaption(string text, int x, int y)
    {
        Controls.Add(new Label
        {
            Text = text,
            Font = Theme.Label,
            ForeColor = Theme.Text,
            AutoSize = true,
            Location = new Point(x, y)
        });
    }

    private TextBox AddTextBox(int x, int y, int w, int h, string placeholder, bool multiline = false)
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
            PlaceholderText = placeholder,
            Multiline = multiline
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
        Controls.Add(host);
        return txt;
    }

    // ---------- Məntiq ----------
    private void LoadCategories()
    {
        using var db = new AppDbContext();
        foreach (var c in db.Categories.OrderBy(c => c.Name).ToList())
            categories.AddChip(c.Name, c.Id);
    }

    private void ChooseImage(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Lot üçün şəkil seçin",
            Filter = "Şəkillər|*.jpg;*.jpeg;*.png;*.bmp"
        };
        if (dialog.ShowDialog() != DialogResult.OK) return;

        try
        {
            using var original = Image.FromFile(dialog.FileName);
            imageBytes = ImageHelper.ToJpegBytes(original, 1000);
            picImage.Image?.Dispose();
            picImage.Image = ImageHelper.FromBytes(imageBytes);
        }
        catch
        {
            ShowStatus("Bu şəkil açıla bilmədi.", true);
        }
    }

    private static bool TryMoney(string text, out decimal value) =>
        decimal.TryParse(text.Trim().Replace(',', '.'), NumberStyles.Number,
                         CultureInfo.InvariantCulture, out value);

    private void Submit(object? sender, EventArgs e)
    {
        ShowStatus("", false);

        if (string.IsNullOrWhiteSpace(txtTitle.Text)) { ShowStatus("Lotun adını yazın.", true); return; }
        if (txtTitle.Text.Trim().Length > 120) { ShowStatus("Ad 120 simvoldan uzun olmamalıdır.", true); return; }
        if (categories.SelectedValue is not int categoryId) { ShowStatus("Kateqoriya seçin.", true); return; }
        if (string.IsNullOrWhiteSpace(txtDescription.Text)) { ShowStatus("Təsvir yazın.", true); return; }

        if (!TryMoney(txtStartPrice.Text, out var startPrice) || startPrice <= 0)
        { ShowStatus("Başlanğıc qiyməti düzgün yazın.", true); return; }

        decimal minStep = 1;
        if (txtMinStep.Text.Trim() != "" && (!TryMoney(txtMinStep.Text, out minStep) || minStep <= 0))
        { ShowStatus("Minimum addımı düzgün yazın.", true); return; }

        decimal? buyNow = null;
        if (txtBuyNow.Text.Trim() != "")
        {
            if (!TryMoney(txtBuyNow.Text, out var bn) || bn <= startPrice)
            { ShowStatus("\"İndi al\" qiyməti başlanğıc qiymətdən böyük olmalıdır.", true); return; }
            buyNow = bn;
        }

        if (durations.SelectedValue is not TimeSpan duration) { ShowStatus("Müddət seçin.", true); return; }
        if (imageBytes == null) { ShowStatus("Lot üçün şəkil seçin.", true); return; }

        try
        {
            using var db = new AppDbContext();
            db.Lots.Add(new Lot
            {
                Title = txtTitle.Text.Trim(),
                Description = txtDescription.Text.Trim(),
                CategoryId = categoryId,
                SellerId = Session.CurrentUser!.Id,
                StartPrice = startPrice,
                CurrentPrice = startPrice,
                MinIncrement = minStep,
                BuyNowPrice = buyNow,
                StartsAt = DateTime.UtcNow,
                EndsAt = DateTime.UtcNow.Add(duration),
                Status = LotStatus.Active,
                ImageData = imageBytes
            });
            db.SaveChanges();

            ClearForm();
            ShowStatus("Lot hərraca çıxarıldı.", false);
        }
        catch (Exception ex)
        {
            ShowStatus(ex.InnerException?.Message ?? ex.Message, true);
        }
    }

    private void ShowStatus(string text, bool isError)
    {
        lblStatus.Text = text;
        lblStatus.ForeColor = isError ? Theme.Danger : Theme.Success;
    }

    private void ClearForm()
    {
        txtTitle.Clear();
        txtDescription.Clear();
        txtStartPrice.Clear();
        txtMinStep.Clear();
        txtBuyNow.Clear();
        categories.SelectValue(null);
        durations.SelectValue(TimeSpan.FromDays(3));
        imageBytes = null;
        picImage.Image?.Dispose();
        picImage.Image = null;
        picImage.Invalidate();
    }
}