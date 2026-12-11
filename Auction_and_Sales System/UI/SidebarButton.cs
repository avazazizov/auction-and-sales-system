using System.ComponentModel;

namespace Auction_and_Sales_System.UI;

public class SidebarButton : Button
{
    private static readonly Font NormalFont = new("Segoe UI", 10f);
    private static readonly Font ActiveFont = new("Segoe UI Semibold", 10f);
    private bool _active;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool Active
    {
        get => _active;
        set
        {
            _active = value;
            ForeColor = value ? Theme.Text : Theme.Muted;
            Font = value ? ActiveFont : NormalFont;
            Invalidate();
        }
    }

    public SidebarButton(string text)
    {
        Text = text;
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        FlatAppearance.MouseOverBackColor = Theme.SidebarHover;
        FlatAppearance.MouseDownBackColor = Theme.SidebarHover;
        BackColor = Theme.Sidebar;
        ForeColor = Theme.Muted;
        Font = NormalFont;
        TextAlign = ContentAlignment.MiddleLeft;
        Padding = new Padding(26, 0, 0, 0);
        Size = new Size(231, 38);
        Cursor = Cursors.Hand;
    }
    protected override bool ShowFocusCues => false;
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (_active)
        {
            using var brush = new SolidBrush(Theme.Accent);
            e.Graphics.FillRectangle(brush, 0, 9, 3, Height - 18);
        }
    }
}