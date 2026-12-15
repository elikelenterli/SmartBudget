using System.Drawing.Drawing2D;
using System.Globalization;
using SmartBudget.Services;
using SmartBudget.UI;
using SmartBudget.Views;

namespace SmartBudget.Forms;

public class MainForm : Form
{
    public bool LoggedOut { get; private set; }

    private readonly Panel content;
    private readonly Label lblTitle;
    private readonly Dictionary<string, SidebarButton> navButtons = new();
    private string currentKey = "dashboard";

    private readonly Font logoFont = new("Segoe UI", 14f, FontStyle.Bold);
    private readonly Font brandFont = new("Segoe UI Semibold", 15f);

    // Menyu bölmələri: açar, ad, ikon
    private static readonly (string key, string text, string icon)[] Sections =
    {
        ("dashboard",    "İcmal",          "\uE80F"),
        ("transactions", "Əməliyyatlar",   "\uE8FD"),
        ("budgets",      "Büdcə",          "\uE8EF"),
        ("categories",   "Kateqoriyalar",  "\uE8EC"),
        ("reports",      "Hesabat",        "\uE8A5"),
    };

    public MainForm()
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "Büdcəm";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1280, 780);
        MinimumSize = new Size(1150, 700);
        WindowState = FormWindowState.Maximized;
        BackColor = Theme.Page;
        Font = Theme.Body;
        DoubleBuffered = true;

        var user = Session.CurrentUser!;

        // ===== Sağ tərəf: yuxarı zolaq + məzmun =====
        var main = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Page };

        content = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Page, Padding = new Padding(32, 24, 32, 24) };
        main.Controls.Add(content);

        var topBar = new Panel { Dock = DockStyle.Top, Height = 84, BackColor = Theme.Page };
        topBar.Paint += (_, e) =>
        {
            using var pen = new Pen(Theme.Border);
            e.Graphics.DrawLine(pen, 0, topBar.Height - 1, topBar.Width, topBar.Height - 1);
        };

        var topRight = new Panel { Dock = DockStyle.Right, Width = 240, BackColor = Theme.Page };
        var btnAdd = new RoundedButton { Text = "+   Yeni əməliyyat", Location = new Point(0, 22), Size = new Size(208, 42) };
        btnAdd.Click += (_, _) => OpenAddTransaction();
        topRight.Controls.Add(btnAdd);
        topBar.Controls.Add(topRight);

        lblTitle = new Label { Font = Theme.H1, ForeColor = Theme.Text, AutoSize = true, Location = new Point(30, 12) };
        topBar.Controls.Add(lblTitle);

        var az = new CultureInfo("az-Latn-AZ");
        topBar.Controls.Add(new Label
        {
            Text = DateTime.Now.ToString("d MMMM yyyy, dddd", az),
            Font = Theme.Small,
            ForeColor = Theme.Muted,
            AutoSize = true,
            Location = new Point(33, 52)
        });
        main.Controls.Add(topBar);
        Controls.Add(main);

        // ===== Sol menyu =====
        var sidebar = new Panel { Dock = DockStyle.Left, Width = 240, BackColor = Theme.Sidebar };
        sidebar.Paint += DrawLogo;

        int y = 104;
        foreach (var (key, text, icon) in Sections)
        {
            var btn = new SidebarButton { Text = text, Icon = icon, Location = new Point(16, y) };
            btn.Click += (_, _) => Navigate(key);
            navButtons[key] = btn;
            sidebar.Controls.Add(btn);
            y += 48;
        }

        // Aşağıda: istifadəçi və çıxış
        var userBlock = new Panel { Dock = DockStyle.Bottom, Height = 128, BackColor = Theme.Sidebar };
        userBlock.Paint += (_, e) =>
        {
            using var pen = new Pen(Color.FromArgb(40, 255, 255, 255));
            e.Graphics.DrawLine(pen, (int)(16 * DeviceDpi / 96f), 0, userBlock.Width - (int)(16 * DeviceDpi / 96f), 0);
        };
        userBlock.Controls.Add(new Label
        {
            Text = user.FullName,
            Font = new Font("Segoe UI Semibold", 10.5f),
            ForeColor = Color.White,
            AutoEllipsis = true,
            Location = new Point(24, 18),
            Size = new Size(200, 22)
        });
        userBlock.Controls.Add(new Label
        {
            Text = user.Email,
            Font = Theme.Small,
            ForeColor = Theme.SidebarText,
            AutoEllipsis = true,
            Location = new Point(24, 42),
            Size = new Size(200, 20)
        });
        var btnLogout = new SidebarButton { Text = "Çıxış", Icon = "\uE7E8", Location = new Point(16, 72), Size = new Size(208, 40) };
        btnLogout.Click += (_, _) => Logout();
        userBlock.Controls.Add(btnLogout);
        sidebar.Controls.Add(userBlock);

        Controls.Add(sidebar);

        Load += (_, _) => Navigate("dashboard");
        ResumeLayout(false);
    }

    // ===== Loqo =====
    private void DrawLogo(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        float s = DeviceDpi / 96f;
        int Y(int v) => (int)(v * s);

        var box = new Rectangle(Y(24), Y(30), Y(40), Y(40));
        using (var path = Theme.RoundedRect(box, Y(11)))
        using (var brush = new SolidBrush(Theme.Accent))
            g.FillPath(brush, path);
        TextRenderer.DrawText(g, "₼", logoFont, box, Color.White,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        TextRenderer.DrawText(g, "Büdcəm", brandFont, new Rectangle(box.Right + Y(12), box.Y, Y(160), box.Height),
            Color.White, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
    }

    // ===== Bölmələr arasında keçid =====
    public void Navigate(string key)
    {
        currentKey = key;
        foreach (var (k, btn) in navButtons) btn.Active = k == key;
        lblTitle.Text = Sections.First(x => x.key == key).text;

        UserControl view = key switch
        {
            "dashboard" => new DashboardView(this),
            "transactions" => new TransactionsView(this),
            "budgets" => new BudgetsView(this),
            "categories" => new CategoriesView(this),
            _ => new ReportView(this)
        };
        ShowView(view);
    }

    // "+ Yeni əməliyyat" düyməsi: əlavə edəndən sonra cari səhifə yenilənir
    public void OpenAddTransaction()
    {
        using var form = new TransactionEditForm(null);
        if (form.ShowDialog(this) == DialogResult.OK) Navigate(currentKey);
    }

    public void ShowView(UserControl view)
    {
        content.SuspendLayout();
        foreach (var c in content.Controls.Cast<Control>().ToList()) c.Dispose();

        float s = DeviceDpi / 96f;
        view.Scale(new SizeF(s, s));   // böyük ekran miqyası (125%, 150%) üçün
        view.Dock = DockStyle.Fill;
        content.Controls.Add(view);
        content.ResumeLayout();
    }

    private void Logout()
    {
        if (!Dialog.Confirm(this, "Çıxış", "Hesabınızdan çıxmaq istəyirsiniz?", "Çıxış et", "İmtina"))
            return;
        Session.CurrentUser = null;
        LoggedOut = true;
        Close();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) { logoFont.Dispose(); brandFont.Dispose(); }
        base.Dispose(disposing);
    }
}