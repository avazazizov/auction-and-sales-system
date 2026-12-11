using System.Runtime.InteropServices;
using Auction_and_Sales_System.Services;
using Auction_and_Sales_System.UI;

namespace Auction_and_Sales_System.Forms;

public class RegisterForm : Form
{
    public string RegisteredUsername { get; private set; } = "";

    private readonly TextBox txtFullName;
    private readonly TextBox txtUsername;
    private readonly TextBox txtEmail;
    private readonly TextBox txtPassword;
    private readonly TextBox txtConfirm;
    private readonly Label lblError;

    public RegisterForm()
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(900, 640);
        BackColor = Theme.Background;
        Text = "AuctionHub - Qeydiyyat";
        DoubleBuffered = true;

        // ===== SOL TƏRƏF =====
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
            Location = new Point(42, 300)
        });
        left.Controls.Add(new Label
        {
            Text = "Hesab yarat,\nhərraca qoşul.",
            Font = new Font("Georgia", 24f),
            ForeColor = Color.White,
            BackColor = Theme.Ink,
            AutoSize = true,
            Location = new Point(38, 318)
        });
        left.Controls.Add(new Label
        {
            Text = "—  Lot yerləşdir\n—  Təklif ver\n—  Qazan və al",
            Font = new Font("Segoe UI", 10f),
            ForeColor = Color.FromArgb(190, 184, 174),
            BackColor = Theme.Ink,
            AutoSize = true,
            Location = new Point(42, 430)
        });
        left.Controls.Add(new Label
        {
            Text = "© 2026  ·  Bakı",
            Font = Theme.Small,
            ForeColor = Color.FromArgb(150, 144, 134),
            BackColor = Theme.Ink,
            AutoSize = true,
            Location = new Point(42, 592)
        });
        Controls.Add(left);

        // ===== SAĞ TƏRƏF =====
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
            Text = "Qeydiyyat",
            Font = Theme.H1,
            ForeColor = Theme.Text,
            AutoSize = true,
            Location = new Point(456, 40)
        });
        Controls.Add(new Label
        {
            Text = "Bir neçə saniyəyə hesabınızı yaradın.",
            Font = Theme.Body,
            ForeColor = Theme.Muted,
            AutoSize = true,
            Location = new Point(458, 82)
        });

        txtFullName = AddInput("Ad və soyad", 122, false);
        txtUsername = AddInput("İstifadəçi adı", 190, false);
        txtEmail = AddInput("E-poçt", 258, false);
        txtPassword = AddInput("Parol (ən azı 6 simvol)", 326, true);
        txtConfirm = AddInput("Parolu təkrarlayın", 394, true);

        lblError = new Label
        {
            Font = Theme.Small,
            ForeColor = Theme.Danger,
            AutoSize = true,
            Location = new Point(458, 466)
        };
        Controls.Add(lblError);

        var btnRegister = new RoundedButton
        {
            Text = "Hesab yarat",
            Location = new Point(458, 490),
            Size = new Size(380, 44),
            Radius = 4
        };
        btnRegister.Click += BtnRegister_Click;
        Controls.Add(btnRegister);
        AcceptButton = btnRegister;

        Controls.Add(new Label
        {
            Text = "Artıq hesabınız var?",
            Font = Theme.Body,
            ForeColor = Theme.Muted,
            AutoSize = true,
            Location = new Point(458, 554)
        });
        var lnkLogin = new LinkLabel
        {
            Text = "Daxil olun",
            Font = new Font("Segoe UI Semibold", 10f),
            LinkColor = Theme.Ink,
            ActiveLinkColor = Theme.Accent,
            LinkBehavior = LinkBehavior.HoverUnderline,
            AutoSize = true,
            Location = new Point(590, 554)
        };
        lnkLogin.Click += (_, _) => Close();
        Controls.Add(lnkLogin);

        MouseDown += DragWindow;
        ResumeLayout(false);
    }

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
            Size = new Size(380, 40),
            BackColor = Theme.Surface,
            Padding = new Padding(12, 10, 12, 0)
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

    private void BtnRegister_Click(object? sender, EventArgs e)
    {
        lblError.Text = "";

        var email = txtEmail.Text.Trim();
        if (!email.Contains('@') || !email.Contains('.'))
        {
            lblError.Text = "E-poçt ünvanı düzgün deyil.";
            return;
        }
        if (txtPassword.Text != txtConfirm.Text)
        {
            lblError.Text = "Parollar eyni deyil.";
            return;
        }

        try
        {
            var (ok, message) = AuthService.Register(
                txtUsername.Text, txtFullName.Text, email, txtPassword.Text);

            if (!ok)
            {
                lblError.Text = message;
                return;
            }

            Dialog.Info(this, "Hesab yaradıldı", "İndi istifadəçi adınız və parolunuzla daxil ola bilərsiniz.");
            RegisteredUsername = txtUsername.Text.Trim();
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            Dialog.Error(this, "Xəta baş verdi", ex.Message);
        }
    }

    [DllImport("user32.dll")] private static extern bool ReleaseCapture();
    [DllImport("user32.dll")] private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

    private void DragWindow(object? sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left) return;
        ReleaseCapture();
        SendMessage(Handle, 0xA1, 0x2, 0);
    }

    [DllImport("dwmapi.dll")] private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        int preference = 2;
        DwmSetWindowAttribute(Handle, 33, ref preference, sizeof(int));
    }
}