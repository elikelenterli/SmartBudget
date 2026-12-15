using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace SmartBudget.UI;

public class InputField : UserControl
{
    private readonly TextBox box;
    private bool focused;

    public InputField()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Size = new Size(320, 42);
        Padding = new Padding(12, 11, 12, 6);
        Cursor = Cursors.IBeam;

        box = new TextBox
        {
            BorderStyle = BorderStyle.None,
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10.5f),
            BackColor = Color.White,
            ForeColor = Theme.Text
        };
        box.Enter += (_, _) => { focused = true; Invalidate(); };
        box.Leave += (_, _) => { focused = false; Invalidate(); };
        Controls.Add(box);
        Click += (_, _) => box.Focus();
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Value { get => box.Text; set => box.Text = value; }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Placeholder { get => box.PlaceholderText; set => box.PlaceholderText = value; }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool Password { get => box.UseSystemPasswordChar; set => box.UseSystemPasswordChar = value; }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool Multiline
    {
        get => box.Multiline;
        set { box.Multiline = value; box.ScrollBars = value ? ScrollBars.Vertical : ScrollBars.None; }
    }

    // KeyDown kimi hadisələr üçün daxili TextBox
    public TextBox Inner => box;

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? Theme.Page);

        var rect = new Rectangle(1, 1, Width - 3, Height - 3);
        using var path = Theme.RoundedRect(rect, Theme.Radius);
        using (var fill = new SolidBrush(Color.White)) g.FillPath(fill, path);

        // Fokusda yaşıl haşiyə və yumşaq "parıltı"
        if (focused)
        {
            using var glow = new Pen(Theme.PrimarySoft, 4f);
            g.DrawPath(glow, path);
        }
        using var pen = new Pen(focused ? Theme.Primary : Theme.Border, focused ? 1.5f : 1f);
        g.DrawPath(pen, path);
    }
}