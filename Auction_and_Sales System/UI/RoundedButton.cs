using System.ComponentModel;
namespace Auction_and_Sales_System.UI;

public class RoundedButton : Button
{
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int Radius { get; set; } = 10;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color HoverColor { get; set; } = Theme.PrimaryDark;
    private Color _normalColor;

    public RoundedButton()
    {
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        BackColor = _normalColor = Theme.Primary;
        ForeColor = Color.White;
        Font = new Font("Segoe UI Semibold", 10.5f);
        Cursor = Cursors.Hand;
        Size = new Size(160, 44);
    }

    protected override void OnBackColorChanged(EventArgs e)
    {
        base.OnBackColorChanged(e);
        if (BackColor != HoverColor) _normalColor = BackColor;
    }

    protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); BackColor = HoverColor; }
    protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); BackColor = _normalColor; }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        using var path = Theme.RoundedRect(new Rectangle(0, 0, Width, Height), Radius);
        Region = new Region(path);
    }
}