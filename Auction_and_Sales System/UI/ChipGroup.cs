using System.ComponentModel;

namespace Auction_and_Sales_System.UI;

public class ChipGroup : FlowLayoutPanel
{
    private readonly List<Label> chips = new();

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public object? SelectedValue { get; private set; }

    public event EventHandler? SelectionChanged;

    public ChipGroup()
    {
        WrapContents = true;
        Padding = Padding.Empty;
        Margin = Padding.Empty;
        BackColor = Theme.Background;
    }

    public void AddChip(string text, object value)
    {
        var chip = new Label
        {
            Text = text,
            Tag = value,
            AutoSize = true,
            Font = new Font("Segoe UI", 9.5f),
            Padding = new Padding(14, 7, 14, 7),
            Margin = new Padding(0, 0, 8, 8),
            Cursor = Cursors.Hand
        };
        chip.Paint += (_, e) =>
        {
            if (Equals(chip.Tag, SelectedValue)) return;
            using var pen = new Pen(Theme.Border);
            e.Graphics.DrawRectangle(pen, 0, 0, chip.Width - 1, chip.Height - 1);
        };
        chip.MouseEnter += (_, _) => { if (!Equals(chip.Tag, SelectedValue)) chip.BackColor = Theme.SidebarHover; };
        chip.MouseLeave += (_, _) => ApplyStyle(chip);
        chip.Click += (_, _) => SelectValue(chip.Tag);

        chips.Add(chip);
        Controls.Add(chip);
        ApplyStyle(chip);
    }

    public void SelectValue(object? value)
    {
        SelectedValue = value;
        foreach (var c in chips) ApplyStyle(c);
        SelectionChanged?.Invoke(this, EventArgs.Empty);
    }

    private void ApplyStyle(Label chip)
    {
        bool selected = Equals(chip.Tag, SelectedValue);
        chip.BackColor = selected ? Theme.Ink : Theme.Background;
        chip.ForeColor = selected ? Color.White : Theme.Text;
        chip.Invalidate();
    }
}