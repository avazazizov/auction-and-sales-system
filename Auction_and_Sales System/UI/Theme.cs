using System.Drawing.Drawing2D;

namespace Auction_and_Sales_System.UI;

public static class Theme
{
    // Palitra: kağız + mürəkkəb + bir aksent
    public static readonly Color Background = Color.FromArgb(247, 245, 240); // isti kağız
    public static readonly Color Surface = Color.White;
    public static readonly Color Ink = Color.FromArgb(28, 27, 25);    // mürəkkəb-qara
    public static readonly Color Text = Ink;
    public static readonly Color Muted = Color.FromArgb(120, 114, 105);
    public static readonly Color Border = Color.FromArgb(226, 221, 211);
    public static readonly Color Accent = Color.FromArgb(166, 75, 42);   // terrakota
    public static readonly Color Success = Color.FromArgb(46, 110, 72);
    public static readonly Color Danger = Color.FromArgb(166, 48, 40);

    public static readonly Color Primary = Ink;                           // düymələr
    public static readonly Color PrimaryDark = Color.FromArgb(64, 61, 56);    // düymə hover
    public static readonly Color Sidebar = Background;
    public static readonly Color SidebarHover = Color.FromArgb(237, 233, 225);
    public static readonly Color InputBg = Color.White;
    public static readonly Color Purple = Ink;   // köhnə ad (login paneli üçün saxlanılıb)

    // Şriftlər
    public static readonly Font H1 = new("Georgia", 22f);
    public static readonly Font H2 = new("Georgia", 14f);
    public static readonly Font Price = new("Segoe UI Semibold", 15f);
    public static readonly Font Body = new("Segoe UI", 10f);
    public static readonly Font Label = new("Segoe UI Semibold", 9f);
    public static readonly Font Small = new("Segoe UI", 9f);
    public static readonly Font Eyebrow = new("Segoe UI Semibold", 8f);   // kiçik böyük hərfli başlıqlar

    public static GraphicsPath RoundedRect(Rectangle r, int radius)
    {
        int d = radius * 2;
        var p = new GraphicsPath();
        p.AddArc(r.X, r.Y, d, d, 180, 90);
        p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }
}