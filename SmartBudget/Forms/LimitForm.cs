using System.Globalization;
using SmartBudget.UI;

namespace SmartBudget.Forms;

public class LimitForm : Form
{
    public decimal Limit { get; private set; }
    public bool Removed { get; private set; }

    private readonly InputField txtLimit;
    private readonly Label lblError;

    public LimitForm(string categoryName, decimal? current)
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.CenterParent;
        ShowInTaskbar = false;
        BackColor = Color.White;
        Font = Theme.Body;
        ClientSize = new Size(400, 250);

        Controls.Add(new Label
        {
            Text = $"Aylıq limit: {categoryName}",
            Font = new Font("Segoe UI Semibold", 14f),
            ForeColor = Theme.Text,
            AutoSize = true,
            Location = new Point(26, 22)
        });
        Controls.Add(new Label
        {
            Text = "Bu kateqoriyaya ayda nə qədər xərcləmək istəyirsiniz?",
            Font = Theme.Small,
            ForeColor = Theme.Muted,
            AutoSize = true,
            Location = new Point(28, 58)
        });

        Controls.Add(new Label { Text = "Limit (₼)", Font = Theme.Label, ForeColor = Theme.Text, AutoSize = true, Location = new Point(28, 92) });
        txtLimit = new InputField { Location = new Point(28, 116), Size = new Size(344, 42), Placeholder = "Məsələn: 300" };
        if (current is decimal c) txtLimit.Value = c.ToString("0.00", CultureInfo.InvariantCulture);
        Controls.Add(txtLimit);

        lblError = new Label { Font = Theme.Small, ForeColor = Theme.Expense, AutoSize = true, Location = new Point(28, 164) };
        Controls.Add(lblError);

        // Mövcud limiti silmək
        if (current != null)
        {
            var lnkRemove = new LinkLabel
            {
                Text = "Limiti sil",
                Font = new Font("Segoe UI Semibold", 9.5f),
                LinkColor = Theme.Expense,
                ActiveLinkColor = Theme.ExpenseDark,
                LinkBehavior = LinkBehavior.HoverUnderline,
                AutoSize = true,
                Location = new Point(28, 204)
            };
            lnkRemove.Click += (_, _) => { Removed = true; DialogResult = DialogResult.OK; Close(); };
            Controls.Add(lnkRemove);
        }

        var btnCancel = new RoundedButton { Text = "İmtina", Variant = ButtonVariant.Outline, Location = new Point(158, 192), Size = new Size(100, 40), DialogResult = DialogResult.Cancel };
        Controls.Add(btnCancel);
        CancelButton = btnCancel;

        var btnSave = new RoundedButton { Text = "Yadda saxla", Location = new Point(266, 192), Size = new Size(106, 40) };
        btnSave.Click += (_, _) =>
        {
            string raw = txtLimit.Value.Trim().Replace(',', '.');
            if (!decimal.TryParse(raw, NumberStyles.Number, CultureInfo.InvariantCulture, out var value) || value <= 0)
            {
                lblError.Text = "Limiti düzgün yazın (məsələn: 300).";
                return;
            }
            Limit = value;
            DialogResult = DialogResult.OK;
            Close();
        };
        Controls.Add(btnSave);
        AcceptButton = btnSave;

        Load += (_, _) => txtLimit.Inner.Focus();
        WindowHelper.MakeDraggable(this);
        WindowHelper.RoundCorners(this);
        ResumeLayout(false);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        using var pen = new Pen(Theme.Border);
        e.Graphics.DrawRectangle(pen, 0, 0, ClientSize.Width - 1, ClientSize.Height - 1);
    }
}