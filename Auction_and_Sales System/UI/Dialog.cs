using System.Runtime.InteropServices;

namespace Auction_and_Sales_System.UI;

// Proqramın dizaynında öz dialoq pəncərəmiz (MessageBox əvəzinə)
public class Dialog : Form
{
    private Dialog(string title, string message, string okText, string? cancelText, bool danger)
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        BackColor = Theme.Background;
        DoubleBuffered = true;

        const int width = 440;
        const int pad = 32;

        // Kiçik aksent xətt + başlıq
        Controls.Add(new Panel
        {
            BackColor = danger ? Theme.Danger : Theme.Accent,
            Location = new Point(pad, 30),
            Size = new Size(32, 2)
        });
        Controls.Add(new Label
        {
            Text = title,
            Font = new Font("Georgia", 16f),
            ForeColor = Theme.Text,
            AutoSize = true,
            Location = new Point(pad - 2, 44)
        });

        // Mesaj (uzun olsa sətirlərə bölünür)
        var messageFont = new Font("Segoe UI", 10.5f);
        float scale = DeviceDpi / 96f;
        var measured = TextRenderer.MeasureText(message, messageFont,
            new Size((int)((width - pad * 2) * scale), 0), TextFormatFlags.WordBreak);
        int messageHeight = (int)Math.Ceiling(measured.Height / scale);

        Controls.Add(new Label
        {
            Text = message,
            Font = messageFont,
            ForeColor = Theme.Muted,
            Location = new Point(pad, 88),
            Size = new Size(width - pad * 2, messageHeight + 4)
        });

        // Düymələr
        int y = 88 + messageHeight + 32;

        var ok = new RoundedButton
        {
            Text = okText,
            Radius = 4,
            Size = new Size(130, 42),
            Location = new Point(width - pad - 130, y),
            DialogResult = DialogResult.OK
        };
        if (danger)
        {
            ok.BackColor = Theme.Danger;
            ok.HoverColor = Color.FromArgb(128, 36, 30);
        }
        Controls.Add(ok);
        AcceptButton = ok;

        if (cancelText != null)
        {
            var cancel = new Button
            {
                Text = cancelText,
                Size = new Size(110, 42),
                Location = new Point(width - pad - 130 - 12 - 110, y),
                FlatStyle = FlatStyle.Flat,
                BackColor = Theme.Background,
                ForeColor = Theme.Ink,
                Font = new Font("Segoe UI Semibold", 10f),
                Cursor = Cursors.Hand,
                DialogResult = DialogResult.Cancel
            };
            cancel.FlatAppearance.BorderColor = Theme.Border;
            cancel.FlatAppearance.MouseOverBackColor = Theme.SidebarHover;
            Controls.Add(cancel);
            CancelButton = cancel;
        }
        else
        {
            CancelButton = ok;   // Esc da bağlasın
        }

        ClientSize = new Size(width, y + 42 + 28);
        MouseDown += DragWindow;
        ResumeLayout(false);
    }

    // ===== İstifadə üçün hazır metodlar =====
    public static bool Confirm(IWin32Window? owner, string title, string message,
                               string okText = "Bəli", string cancelText = "İmtina", bool danger = false)
    {
        using var d = new Dialog(title, message, okText, cancelText, danger);
        d.StartPosition = owner == null ? FormStartPosition.CenterScreen : FormStartPosition.CenterParent;
        return d.ShowDialog(owner) == DialogResult.OK;
    }

    public static void Info(IWin32Window? owner, string title, string message)
    {
        using var d = new Dialog(title, message, "Oldu", null, false);
        d.StartPosition = owner == null ? FormStartPosition.CenterScreen : FormStartPosition.CenterParent;
        d.ShowDialog(owner);
    }

    public static void Error(IWin32Window? owner, string title, string message)
    {
        using var d = new Dialog(title, message, "Bağla", null, true);
        d.StartPosition = owner == null ? FormStartPosition.CenterScreen : FormStartPosition.CenterParent;
        d.ShowDialog(owner);
    }

    // ===== Görünüş: kölgə, çərçivə, yuvarlaq künclər =====
    protected override CreateParams CreateParams
    {
        get
        {
            var cp = base.CreateParams;
            cp.ClassStyle |= 0x00020000;   // CS_DROPSHADOW: pəncərə kölgəsi
            return cp;
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        using var pen = new Pen(Theme.Border);
        e.Graphics.DrawRectangle(pen, 0, 0, ClientSize.Width - 1, ClientSize.Height - 1);
    }

    [DllImport("dwmapi.dll")] private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);
    [DllImport("user32.dll")] private static extern bool ReleaseCapture();
    [DllImport("user32.dll")] private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        int preference = 2;
        DwmSetWindowAttribute(Handle, 33, ref preference, sizeof(int));
    }

    private void DragWindow(object? sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left) return;
        ReleaseCapture();
        SendMessage(Handle, 0xA1, 0x2, 0);
    }
}