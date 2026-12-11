using Microsoft.EntityFrameworkCore;
using Auction_and_Sales_System.Data;
using Auction_and_Sales_System.Models;
using Auction_and_Sales_System.UI;

namespace Auction_and_Sales_System.Views;

public record LotItem(Lot Lot, string Category, int BidCount);

public class HomeView : UserControl
{
    private readonly Action<int> openLot;
    private readonly TextBox txtSearch;
    private readonly ChipGroup sortChips;
    private readonly ChipGroup categoryChips;
    private readonly Label lblCount;
    private readonly Panel line;
    private readonly FlowLayoutPanel flow;
    private readonly Label lblEmpty;
    private readonly System.Windows.Forms.Timer clock = new() { Interval = 1000 };
    private List<LotItem> allLots = new();

    public HomeView(Action<int> openLot)
    {
        this.openLot = openLot;
        BackColor = Theme.Background;

        // ===== Axtarış =====
        var searchHost = new Panel
        {
            Location = new Point(0, 0),
            Size = new Size(360, 40),
            BackColor = Theme.Surface,
            Padding = new Padding(12, 10, 12, 4)
        };
        txtSearch = new TextBox
        {
            BorderStyle = BorderStyle.None,
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10.5f),
            BackColor = Theme.Surface,
            ForeColor = Theme.Text,
            PlaceholderText = "Lot axtar..."
        };
        searchHost.Controls.Add(txtSearch);
        searchHost.Paint += (_, e) =>
        {
            using var pen = new Pen(txtSearch.Focused ? Theme.Ink : Theme.Border);
            e.Graphics.DrawRectangle(pen, 0, 0, searchHost.Width - 1, searchHost.Height - 1);
        };
        txtSearch.Enter += (_, _) => searchHost.Invalidate();
        txtSearch.Leave += (_, _) => searchHost.Invalidate();
        txtSearch.TextChanged += (_, _) => Render();
        Controls.Add(searchHost);

        // ===== Sıralama =====
        sortChips = new ChipGroup { Location = new Point(384, 0), Size = new Size(620, 44) };
        sortChips.AddChip("Bitməyə az qalan", "ending");
        sortChips.AddChip("Yeni", "new");
        sortChips.AddChip("Ucuz", "cheap");
        sortChips.AddChip("Bahalı", "expensive");
        sortChips.SelectValue("ending");
        sortChips.SelectionChanged += (_, _) => Render();
        Controls.Add(sortChips);

        // ===== Kateqoriyalar =====
        categoryChips = new ChipGroup { Location = new Point(0, 56), Size = new Size(1000, 44) };
        categoryChips.AddChip("Hamısı", 0);
        using (var db = new AppDbContext())
            foreach (var c in db.Categories.OrderBy(c => c.Name).ToList())
                categoryChips.AddChip(c.Name, c.Id);
        categoryChips.SelectValue(0);
        categoryChips.SelectionChanged += (_, _) => Render();
        Controls.Add(categoryChips);

        // ===== Say və xətt =====
        lblCount = new Label
        {
            Font = Theme.Eyebrow,
            ForeColor = Theme.Muted,
            AutoSize = true,
            Location = new Point(0, 116)
        };
        Controls.Add(lblCount);
        line = new Panel { BackColor = Theme.Border, Location = new Point(0, 140), Size = new Size(1000, 1) };
        Controls.Add(line);

        // ===== Kartlar =====
        flow = new FlowLayoutPanel
        {
            Location = new Point(0, 164),
            AutoScroll = true,
            BackColor = Theme.Background,
            Padding = Padding.Empty
        };
        Controls.Add(flow);

        lblEmpty = new Label
        {
            Text = "Bu seçimə uyğun aktiv lot tapılmadı.",
            Font = new Font("Georgia", 14f),
            ForeColor = Theme.Muted,
            AutoSize = true,
            Location = new Point(0, 170),
            Visible = false
        };
        Controls.Add(lblEmpty);
        lblEmpty.BringToFront();

        Resize += (_, _) =>
        {
            line.Width = ClientSize.Width;
            flow.Size = new Size(ClientSize.Width, Math.Max(0, ClientSize.Height - flow.Top));
        };

        // Geri sayım hər saniyə yenilənsin
        clock.Tick += (_, _) =>
        {
            foreach (var card in flow.Controls.OfType<LotCard>()) card.UpdateCountdown();
        };
        Disposed += (_, _) => clock.Dispose();

        // Məlumat səhifə göstəriləndə yüklənsin (miqyas tətbiq olunduqdan sonra)
        Load += (_, _) =>
        {
            LoadLots();
            Render();
            clock.Start();
        };
    }

    private void LoadLots()
    {
        using var db = new AppDbContext();
        var now = DateTime.UtcNow;
        allLots = db.Lots
            .AsNoTracking()
            .Where(l => l.Status == LotStatus.Active && l.EndsAt > now)
            .Select(l => new LotItem(l, l.Category.Name, l.Bids.Count))
            .ToList();
    }

    private void Render()
    {
        IEnumerable<LotItem> query = allLots;

        var search = txtSearch.Text.Trim();
        if (search != "")
            query = query.Where(x => x.Lot.Title.Contains(search, StringComparison.CurrentCultureIgnoreCase));

        if (categoryChips.SelectedValue is int categoryId && categoryId != 0)
            query = query.Where(x => x.Lot.CategoryId == categoryId);

        query = sortChips.SelectedValue switch
        {
            "new" => query.OrderByDescending(x => x.Lot.StartsAt),
            "cheap" => query.OrderBy(x => x.Lot.CurrentPrice),
            "expensive" => query.OrderByDescending(x => x.Lot.CurrentPrice),
            _ => query.OrderBy(x => x.Lot.EndsAt)
        };

        var list = query.ToList();
        float scale = DeviceDpi / 96f;

        flow.SuspendLayout();
        foreach (var old in flow.Controls.Cast<Control>().ToList()) old.Dispose();
        flow.Controls.Clear();

        foreach (var item in list)
        {
            var card = new LotCard(item.Lot, item.Category, item.BidCount);
            if (scale != 1f) card.Scale(new SizeF(scale, scale));
            card.OpenRequested += openLot;
            flow.Controls.Add(card);
        }
        flow.ResumeLayout();

        lblCount.Text = $"{list.Count} AKTİV LOT";
        lblEmpty.Visible = list.Count == 0;
    }
}