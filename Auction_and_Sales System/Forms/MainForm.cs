using Auction_and_Sales_System.Services;
using Auction_and_Sales_System.UI;
using Auction_and_Sales_System.Views;

namespace Auction_and_Sales_System.Forms;

public class MainForm : Form
{
    private readonly Panel content;
    private readonly Panel sidebar;
    private readonly Label lblPageTitle;
    private readonly List<(SidebarButton button, Action open)> menu = new();
    private int nextY = 104;

    public MainForm()
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "AuctionHub";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1280, 800);
        MinimumSize = new Size(1100, 700);
        WindowState = FormWindowState.Maximized;
        BackColor = Theme.Background;
        DoubleBuffered = true;

        // ⚠️ Sıra vacibdir: Fill → Top → Left

        // ===== MƏZMUN =====
        content = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Background, Padding = new Padding(40, 8, 40, 32) };
        Controls.Add(content);

        // ===== BAŞLIQ =====
        var header = new Panel { Dock = DockStyle.Top, Height = 96, BackColor = Theme.Background };
        lblPageTitle = new Label
        {
            Font = Theme.H1,
            ForeColor = Theme.Text,
            AutoSize = true,
            Location = new Point(36, 36)
        };
        header.Controls.Add(lblPageTitle);
        Controls.Add(header);

        // ===== SIDEBAR =====
        sidebar = new Panel { Dock = DockStyle.Left, Width = 232, BackColor = Theme.Sidebar };
        sidebar.Paint += (_, e) =>
        {
            using var pen = new Pen(Theme.Border);
            e.Graphics.DrawLine(pen, sidebar.Width - 1, 0, sidebar.Width - 1, sidebar.Height);
        };
        sidebar.Controls.Add(new Label
        {
            Text = "AuctionHub",
            Font = new Font("Georgia", 17f),
            ForeColor = Theme.Text,
            AutoSize = true,
            Location = new Point(24, 32)
        });
        sidebar.Controls.Add(new Label
        {
            Text = "Hərrac və satış",
            Font = Theme.Small,
            ForeColor = Theme.Muted,
            AutoSize = true,
            Location = new Point(26, 64)
        });

        AddSection("BAZAR");
        AddMenu("Ana səhifə", () => new HomeView(OpenLot));
        AddMenu("Lot yerləşdir", () => new CreateLotView());

        AddSection("HESABIM");
        AddMenu("Mənim lotlarım", () => new AccountView(AccountMode.MyLots, OpenLot));
        AddMenu("Təkliflərim", () => new AccountView(AccountMode.MyBids, OpenLot));
        AddMenu("Qazandıqlarım", () => new AccountView(AccountMode.Won, OpenLot));

        if (Session.IsAdmin)
        {
            AddSection("İDARƏETMƏ");
            AddMenu("Admin panel", () => new AdminView(OpenLot));
        }

        var userBlock = CreateUserBlock();
        sidebar.Controls.Add(userBlock);
        userBlock.Dock = DockStyle.Bottom;
        Controls.Add(sidebar);

        ResumeLayout(false);

        // Vaxtı bitən hərracları bağla: açılışda və hər 30 saniyədən bir
        try { AuctionService.CloseExpired(); } catch { }
        var closer = new System.Windows.Forms.Timer { Interval = 30_000 };
        closer.Tick += (_, _) => { try { AuctionService.CloseExpired(); } catch { } };
        closer.Start();

        menu[0].open();
    }

    private void AddSection(string title)
    {
        nextY += 16;
        sidebar.Controls.Add(new Label
        {
            Text = title,
            Font = Theme.Eyebrow,
            ForeColor = Theme.Muted,
            AutoSize = true,
            Location = new Point(26, nextY)
        });
        nextY += 24;
    }

    private void AddMenu(string text, Func<UserControl> createView)
    {
        var btn = new SidebarButton(text) { Location = new Point(0, nextY) };
        nextY += 38;

        void Open()
        {
            foreach (var m in menu) m.button.Active = m.button == btn;
            ShowView(text, createView());
        }
        btn.Click += (_, _) => Open();
        menu.Add((btn, Open));
        sidebar.Controls.Add(btn);
    }

    // Kataloqda karta klik edəndə çağırılır
    private void OpenLot(int lotId)
    {
        foreach (var m in menu) m.button.Active = false;
        ShowView("Lot", new LotDetailsView(lotId, () => menu[0].open()));
    }

    public void ShowView(string title, UserControl view)
    {
        lblPageTitle.Text = title;

        float scale = DeviceDpi / 96f;
        if (scale != 1f) view.Scale(new SizeF(scale, scale));

        content.SuspendLayout();
        foreach (var old in content.Controls.Cast<Control>().ToList())
            old.Dispose();
        content.Controls.Clear();
        view.Dock = DockStyle.Fill;
        content.Controls.Add(view);
        content.ResumeLayout();
    }

    // Sidebar-ın altında: avatar, ad, rol və "Çıxış"
    private Panel CreateUserBlock()
    {
        var user = Session.CurrentUser!;
        var nameFont = new Font("Segoe UI Semibold", 9.5f);
        var initialFont = new Font("Georgia", 12f);

        var block = new Panel { Size = new Size(231, 76), BackColor = Theme.Sidebar };
        block.Paint += (_, e) =>
        {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (var pen = new Pen(Theme.Border))
            {
                g.DrawLine(pen, 20, 0, block.Width - 20, 0);                       // yuxarı xətt
                g.DrawLine(pen, block.Width - 1, 0, block.Width - 1, block.Height); // sağ xətt
            }

            int size = block.Height / 2;
            int y = (block.Height - size) / 2;
            var avatar = new Rectangle(24, y, size, size);
            using (var b = new SolidBrush(Theme.Ink)) g.FillEllipse(b, avatar);
            TextRenderer.DrawText(g, user.FullName[..1].ToUpper(), initialFont, avatar, Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

            int tx = avatar.Right + 12;
            int tw = block.Width - tx - 80;
            TextRenderer.DrawText(g, user.FullName, nameFont, new Rectangle(tx, y, tw, size / 2),
                Theme.Text, TextFormatFlags.Left | TextFormatFlags.Bottom | TextFormatFlags.EndEllipsis);
            TextRenderer.DrawText(g, user.Role == "Admin" ? "Administrator" : "İstifadəçi", Theme.Small,
                new Rectangle(tx, y + size / 2, tw, size / 2), Theme.Muted, TextFormatFlags.Left | TextFormatFlags.Top);
        };

        // "Çıxış" sağa yapışır, ona görə hər miqyasda görünür
        var logout = new Label
        {
            Text = "Çıxış",
            Font = Theme.Small,
            ForeColor = Theme.Muted,
            AutoSize = false,
            Dock = DockStyle.Right,
            Width = 70,
            TextAlign = ContentAlignment.MiddleCenter,
            Cursor = Cursors.Hand,
            BackColor = Theme.Sidebar
        };
        logout.MouseEnter += (_, _) => logout.ForeColor = Theme.Accent;
        logout.MouseLeave += (_, _) => logout.ForeColor = Theme.Muted;
        logout.Click += (_, _) =>
        {
            if (Dialog.Confirm(this, "Çıxış", "Hesabdan çıxmaq istəyirsiniz?", "Çıxış et", "Qal"))
            {
                Session.CurrentUser = null;
                Application.Restart();
            }
        };
        block.Controls.Add(logout);

        return block;
    }
}