using System.Drawing.Drawing2D;
using System.Globalization;

namespace SmartBudget.UI;

public static class Theme
{
    // ===== Əsas rənglər =====
    public static readonly Color Page = Color.FromArgb(255, 252, 248);        // isti ağ fon
    public static readonly Color Soft = Color.FromArgb(246, 239, 230);        // krem #F6EFE6
    public static readonly Color Border = Color.FromArgb(234, 223, 210);
    public static readonly Color Text = Color.FromArgb(43, 29, 20);           // tünd qəhvəyi mətn
    public static readonly Color Muted = Color.FromArgb(138, 117, 99);

    // ===== Qəhvə (əsas) =====
    public static readonly Color Primary = Color.FromArgb(111, 78, 55);       // #6F4E37
    public static readonly Color PrimaryDark = Color.FromArgb(84, 58, 40);
    public static readonly Color PrimarySoft = Color.FromArgb(243, 233, 223);
    public static readonly Color PrimarySoftHover = Color.FromArgb(234, 219, 203);

    // ===== Vurğu: karamel =====
    public static readonly Color Accent = Color.FromArgb(192, 133, 82);       // #C08552

    // ===== Sol menyu: espresso =====
    public static readonly Color Sidebar = Color.FromArgb(59, 42, 32);        // #3B2A20
    public static readonly Color SidebarHover = Color.FromArgb(77, 56, 43);
    public static readonly Color SidebarText = Color.FromArgb(217, 198, 180);

    // ===== Gəlir, xərc, xəbərdarlıq =====
    public static readonly Color Income = Color.FromArgb(94, 140, 74);        // zeytun yaşılı #5E8C4A
    public static readonly Color IncomeSoft = Color.FromArgb(234, 242, 228);
    public static readonly Color Expense = Color.FromArgb(192, 69, 58);       // kərpic qırmızısı #C0453A
    public static readonly Color ExpenseDark = Color.FromArgb(160, 52, 43);
    public static readonly Color ExpenseSoft = Color.FromArgb(250, 233, 230);
    public static readonly Color Warning = Color.FromArgb(201, 123, 22);
    public static readonly Color WarningSoft = Color.FromArgb(253, 241, 222);

    public const int Radius = 8;

    // ===== Şriftlər =====
    public static readonly Font H1 = new("Segoe UI Semibold", 18f);
    public static readonly Font H2 = new("Segoe UI Semibold", 12.5f);
    public static readonly Font Body = new("Segoe UI", 10f);
    public static readonly Font Label = new("Segoe UI Semibold", 9.5f);
    public static readonly Font Small = new("Segoe UI", 9f);
    public static readonly Font Number = new("Segoe UI", 19f, FontStyle.Bold);

    // Yumşaq künclü düzbucaqlı
    public static GraphicsPath RoundedRect(Rectangle r, int radius)
    {
        var path = new GraphicsPath();
        int d = Math.Min(radius * 2, Math.Min(r.Width, r.Height));
        if (d <= 0)
        {
            path.AddRectangle(r);
            return path;
        }
        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    // "#6F4E37" → Color
    public static Color FromHex(string hex)
    {
        try { return ColorTranslator.FromHtml(hex); }
        catch { return Primary; }
    }

    // 1250.5 → "1,250.50 ₼"
    public static string Money(decimal value) =>
        value.ToString("#,0.00", CultureInfo.InvariantCulture) + " ₼";
}