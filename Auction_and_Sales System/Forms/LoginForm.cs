using System.Runtime.InteropServices;
using Auction_and_Sales_System.Services;
using Auction_and_Sales_System.UI;

namespace Auction_and_Sales_System.Forms;

public class LoginForm : Form
{
    private readonly TextBox txtUsername;
    private readonly TextBox txtPassword;
    private readonly Label lblError;

    public LoginForm()
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(900, 540);
        BackColor = Theme.Background;
        Text = "AuctionHub - Giriş";
        DoubleBuffered = true;

        // ===== SOL TƏRƏF: brend paneli =====
        var left = new Panel { Dock = DockStyle.Left, Width = 380, BackColor = Theme.Ink };
        left.MouseDown += DragWindow;

        left.Controls.Add(new Label
        {
            Text = "AuctionHub",
            Font = new Font("Georgia", 18f),
            ForeColor = Color.White,
            BackColor = Theme.Ink,
            AutoSize = true,
            Location = new Point(40, 44)
        });
        left.Controls.Add(new Label
        {
            Text = "HƏRRAC VƏ SATIŞ PLATFORMASI",
            Font = Theme.Eyebrow,
            ForeColor = Color.FromArgb(150, 144, 134),
            BackColor = Theme.Ink,
            AutoSize = true,
            Location = new Point(42, 78)
        });

        left.Controls.Add(new Panel
        {
            BackColor = Theme.Accent,
            Size = new Size(36, 2),
            Location = new Point(42, 280)
        });
        left.Controls.Add(new Label
        {
            Text = "Ən yaxşı təklifi ver,\nqalib sən ol.",
            Font = new Font("Georgia", 24f),
            ForeColor = Color.White,
            BackColor = Theme.Ink,
            AutoSize = true,
            Location = new Point(38, 298)
        });

        left.Controls.Add(new Label
        {
            Text = "© 2026  ·  Bakı",
            Font = Theme.Small,
            ForeColor = Color.FromArgb(150, 144, 134),
            BackColor = Theme.Ink,
            AutoSize = true,
            Location = new Point(42, 492)
        });
        Controls.Add(left);

        // ===== SAĞ TƏRƏF: giriş forması =====
        var btnClose = new Label
        {
            Text = "✕",
            Font = new Font("Segoe UI", 11f),
            ForeColor = Theme.Muted,
            AutoSize = true,
            Location = new Point(864, 12),
            Cursor = Cursors.Hand
        };
        btnClose.Click += (_, _) => Close();
        btnClose.MouseEnter += (_, _) => btnClose.ForeColor = Theme.Accent;
        btnClose.MouseLeave += (_, _) => btnClose.ForeColor = Theme.Muted;
        Controls.Add(btnClose);

        Controls.Add(new Label
        {
            Text = "Daxil olun",
            Font = Theme.H1,
            ForeColor = Theme.Text,
            AutoSize = true,
            Location = new Point(456, 84)
        });
        Controls.Add(new Label
        {
            Text = "Hesabınıza daxil olaraq hərraclara qoşulun.",
            Font = Theme.Body,
            ForeColor = Theme.Muted,
            AutoSize = true,
            Location = new Point(458, 126)
        });

        txtUsername = AddInput("İstifadəçi adı", 180, false);
        txtPassword = AddInput("Parol", 252, true);

        lblError = new Label
        {
            Font = Theme.Small,
            ForeColor = Theme.Danger,
            AutoSize = true,
            Location = new Point(458, 326)
        };
        Controls.Add(lblError);

        var btnLogin = new RoundedButton
        {
            Text = "Daxil ol",
            Location = new Point(458, 350),
            Size = new Size(380, 44),
            Radius = 4
        };
        btnLogin.Click += BtnLogin_Click;
        Controls.Add(btnLogin);
        AcceptButton = btnLogin;

        Controls.Add(new Label
        {
            Text = "Hesabınız yoxdur?",
            Font = Theme.Body,
            ForeColor = Theme.Muted,
            AutoSize = true,
            Location = new Point(458, 414)
        });
        var lnkRegister = new LinkLabel
        {
            Text = "Qeydiyyatdan keçin",
            Font = new Font("Segoe UI Semibold", 10f),
            LinkColor = Theme.Ink,
            ActiveLinkColor = Theme.Accent,
            LinkBehavior = LinkBehavior.HoverUnderline,
            AutoSize = true,
            Location = new Point(578, 414)
        };
        lnkRegister.Click += (_, _) =>
        {
            using var reg = new RegisterForm();
            if (reg.ShowDialog(this) == DialogResult.OK)
            {
                txtUsername.Text = reg.RegisteredUsername;
                txtPassword.Focus();
            }
        };
        Controls.Add(lnkRegister);

        MouseDown += DragWindow;
        ResumeLayout(false);
    }

    // İnput: başlıq + nazik çərçivəli sahə
    private TextBox AddInput(string caption, int y, bool isPassword)
    {
        Controls.Add(new Label
        {
            Text = caption,
            Font = Theme.Label,
            ForeColor = Theme.Text,
            AutoSize = true,
            Location = new Point(458, y)
        });

        var box = new Panel
        {
            Location = new Point(458, y + 22),
            Size = new Size(380, 42),
            BackColor = Theme.Surface,
            Padding = new Padding(12, 11, 12, 0)
        };
        var txt = new TextBox
        {
            BorderStyle = BorderStyle.None,
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10.5f),
            BackColor = Theme.Surface,
            ForeColor = Theme.Text,
            UseSystemPasswordChar = isPassword
        };
        box.Controls.Add(txt);
        box.Paint += (_, e) =>
        {
            using var pen = new Pen(txt.Focused ? Theme.Ink : Theme.Border);
            e.Graphics.DrawRectangle(pen, 0, 0, box.Width - 1, box.Height - 1);
        };
        txt.Enter += (_, _) => box.Invalidate();
        txt.Leave += (_, _) => box.Invalidate();
        box.Click += (_, _) => txt.Focus();

        Controls.Add(box);
        return txt;
    }

    private void BtnLogin_Click(object? sender, EventArgs e)
    {
        lblError.Text = "";
        if (txtUsername.Text.Trim() == "" || txtPassword.Text == "")
        {
            lblError.Text = "İstifadəçi adı və parolu daxil edin.";
            return;
        }

        try
        {
            var user = AuthService.Login(txtUsername.Text.Trim(), txtPassword.Text);
            if (user == null)
            {
                lblError.Text = "İstifadəçi adı və ya parol yanlışdır.";
                return;
            }
            Session.CurrentUser = user;
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            lblError.Text = "Bazaya qoşulmaq mümkün olmadı.";
            Dialog.Error(this, "Bazaya qoşulmaq olmadı", ex.Message);
        }
    }

    // ===== Çərçivəsiz pəncərəni sürükləmək =====
    [DllImport("user32.dll")] private static extern bool ReleaseCapture();
    [DllImport("user32.dll")] private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

    private void DragWindow(object? sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left) return;
        ReleaseCapture();
        SendMessage(Handle, 0xA1, 0x2, 0);
    }

    // ===== Windows 11 yuvarlaq pəncərə küncləri =====
    [DllImport("dwmapi.dll")] private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        int preference = 2;
        DwmSetWindowAttribute(Handle, 33, ref preference, sizeof(int));
    }
}