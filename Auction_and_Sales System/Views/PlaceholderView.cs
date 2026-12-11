using Auction_and_Sales_System.UI;

namespace Auction_and_Sales_System.Views;

// Hələ hazırlanmamış bölmələr üçün sadə mətn
public class PlaceholderView : UserControl
{
    public PlaceholderView(string description)
    {
        BackColor = Theme.Background;

        Controls.Add(new Label
        {
            Text = "TEZLİKLƏ",
            Font = Theme.Eyebrow,
            ForeColor = Theme.Accent,
            AutoSize = true,
            Location = new Point(0, 4)
        });
        Controls.Add(new Label
        {
            Text = description,
            Font = new Font("Georgia", 15f),
            ForeColor = Theme.Text,
            Size = new Size(560, 70),
            Location = new Point(0, 28)
        });
        Controls.Add(new Label
        {
            Text = "Bu bölmə növbəti addımlarda hazırlanacaq.",
            Font = Theme.Body,
            ForeColor = Theme.Muted,
            AutoSize = true,
            Location = new Point(0, 100)
        });
    }
}