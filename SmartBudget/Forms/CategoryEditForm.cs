using SmartBudget.Models;
using SmartBudget.Services;
using SmartBudget.UI;

namespace SmartBudget.Forms;

public class CategoryEditForm : Form
{
    private readonly Category item;
    private readonly InputField txtName;
    private readonly ColorPicker picker;
    private readonly Label lblError;
    private readonly Chip? chipExpense, chipIncome;

    public CategoryEditForm(Category? existing, TransactionType defaultType)
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.CenterParent;
        ShowInTaskbar = false;
        BackColor = Color.White;
        Font = Theme.Body;
        ClientSize = new Size(420, 404);

        item = existing != null
            ? new Category { Id = existing.Id, Name = existing.Name, Type = existing.Type, ColorHex = existing.ColorHex }
            : new Category { Type = defaultType, ColorHex = ColorPicker.Palette[0] };

        Controls.Add(new Label
        {
            Text = item.Id == 0 ? "Yeni kateqoriya" : "Kateqoriyanı redaktə et",
            Font = new Font("Segoe UI Semibold", 15f),
            ForeColor = Theme.Text,
            AutoSize = true,
            Location = new Point(26, 22)
        });

        // Tip: yalnız yeni kateqoriyada seçilir
        if (item.Id == 0)
        {
            chipExpense = new Chip { Text = "Xərc", Location = new Point(28, 70), Size = new Size(110, 36), SelectedColor = Theme.Expense };
            chipIncome = new Chip { Text = "Gəlir", Location = new Point(146, 70), Size = new Size(110, 36), SelectedColor = Theme.Income };
            chipExpense.Click += (_, _) => SetType(TransactionType.Expense);
            chipIncome.Click += (_, _) => SetType(TransactionType.Income);
            Controls.Add(chipExpense);
            Controls.Add(chipIncome);
            SetType(item.Type);
        }
        else
        {
            Controls.Add(new Label
            {
                Text = item.Type == TransactionType.Income ? "Tip: Gəlir" : "Tip: Xərc",
                Font = Theme.Body,
                ForeColor = Theme.Muted,
                AutoSize = true,
                Location = new Point(28, 78)
            });
        }

        Controls.Add(new Label { Text = "Ad", Font = Theme.Label, ForeColor = Theme.Text, AutoSize = true, Location = new Point(28, 122) });
        txtName = new InputField { Location = new Point(28, 146), Size = new Size(364, 42), Placeholder = "Məsələn: Kafe və restoran", Value = item.Name };
        Controls.Add(txtName);

        Controls.Add(new Label { Text = "Rəng", Font = Theme.Label, ForeColor = Theme.Text, AutoSize = true, Location = new Point(28, 202) });
        picker = new ColorPicker { Location = new Point(28, 226), Size = new Size(364, 84), SelectedHex = item.ColorHex };
        Controls.Add(picker);

        lblError = new Label { Font = Theme.Small, ForeColor = Theme.Expense, AutoSize = true, Location = new Point(28, 318) };
        Controls.Add(lblError);

        var btnCancel = new RoundedButton { Text = "İmtina", Variant = ButtonVariant.Outline, Location = new Point(178, 344), Size = new Size(100, 42), DialogResult = DialogResult.Cancel };
        Controls.Add(btnCancel);
        CancelButton = btnCancel;

        var btnSave = new RoundedButton { Text = "Yadda saxla", Location = new Point(286, 344), Size = new Size(106, 42) };
        btnSave.Click += (_, _) => Save();
        Controls.Add(btnSave);
        AcceptButton = btnSave;

        Load += (_, _) => txtName.Inner.Focus();
        WindowHelper.MakeDraggable(this);
        WindowHelper.RoundCorners(this);
        ResumeLayout(false);
    }

    private void SetType(TransactionType type)
    {
        item.Type = type;
        if (chipExpense != null) chipExpense.Selected = type == TransactionType.Expense;
        if (chipIncome != null) chipIncome.Selected = type == TransactionType.Income;
    }

    private void Save()
    {
        lblError.Text = "";
        item.Name = txtName.Value;
        item.ColorHex = picker.SelectedHex;

        var (ok, message) = CategoryService.Save(item);
        if (!ok) { lblError.Text = message; return; }
        DialogResult = DialogResult.OK;
        Close();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        using var pen = new Pen(Theme.Border);
        e.Graphics.DrawRectangle(pen, 0, 0, ClientSize.Width - 1, ClientSize.Height - 1);
    }
}