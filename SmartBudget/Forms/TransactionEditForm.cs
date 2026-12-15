using System.Globalization;
using SmartBudget.Models;
using SmartBudget.Services;
using SmartBudget.UI;

namespace SmartBudget.Forms;

public class TransactionEditForm : Form
{
    private readonly Transaction item;
    private readonly Chip chipExpense, chipIncome;
    private readonly InputField txtAmount, txtNote;
    private readonly DateTimePicker dtpDate;
    private readonly ComboBox cmbCategory;
    private readonly Label lblError;
    private TransactionType type;

    public TransactionEditForm(int? transactionId)
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.CenterParent;
        ShowInTaskbar = false;
        BackColor = Color.White;
        Font = Theme.Body;
        ClientSize = new Size(480, 452);
        DoubleBuffered = true;

        // Mövcud əməliyyat və ya yenisi
        var existing = transactionId is int id ? TransactionService.Get(id) : null;
        item = existing != null
            ? new Transaction
            {
                Id = existing.Id,
                Type = existing.Type,
                Amount = existing.Amount,
                CategoryId = existing.CategoryId,
                Date = existing.Date,
                Note = existing.Note
            }
            : new Transaction { Type = TransactionType.Expense, Date = DateOnly.FromDateTime(DateTime.Today) };
        type = item.Type;

        // ===== Başlıq =====
        Controls.Add(new Label
        {
            Text = item.Id == 0 ? "Yeni əməliyyat" : "Əməliyyatı redaktə et",
            Font = new Font("Segoe UI Semibold", 15f),
            ForeColor = Theme.Text,
            AutoSize = true,
            Location = new Point(26, 22)
        });
        var close = new Label { Text = "✕", Font = new Font("Segoe UI", 12f), ForeColor = Theme.Muted, AutoSize = true, Location = new Point(446, 14), Cursor = Cursors.Hand };
        close.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        Controls.Add(close);

        // ===== Xərc / Gəlir =====
        chipExpense = new Chip { Text = "Xərc", Location = new Point(28, 72), Size = new Size(120, 38), SelectedColor = Theme.Expense };
        chipIncome = new Chip { Text = "Gəlir", Location = new Point(156, 72), Size = new Size(120, 38), SelectedColor = Theme.Income };
        chipExpense.Click += (_, _) => SetType(TransactionType.Expense);
        chipIncome.Click += (_, _) => SetType(TransactionType.Income);
        Controls.Add(chipExpense);
        Controls.Add(chipIncome);

        // ===== Məbləğ və tarix =====
        AddCaption("Məbləğ (₼)", 28, 128);
        txtAmount = new InputField { Location = new Point(28, 152), Size = new Size(200, 42), Placeholder = "0.00" };
        Controls.Add(txtAmount);

        AddCaption("Tarix", 244, 128);
        dtpDate = new DateTimePicker
        {
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "dd.MM.yyyy",
            Font = new Font("Segoe UI", 11f),
            Location = new Point(244, 158),
            Width = 208
        };
        Controls.Add(dtpDate);

        // ===== Kateqoriya =====
        AddCaption("Kateqoriya", 28, 208);
        cmbCategory = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 11f),
            BackColor = Color.White,
            ForeColor = Theme.Text,
            Location = new Point(28, 232),
            Width = 424,
            DisplayMember = "Name",
            ValueMember = "Id"
        };
        Controls.Add(cmbCategory);

        // ===== Qeyd =====
        AddCaption("Qeyd (istəyə bağlı)", 28, 282);
        txtNote = new InputField { Location = new Point(28, 306), Size = new Size(424, 42), Placeholder = "Məsələn: həftəlik bazarlıq" };
        Controls.Add(txtNote);

        // ===== Alt hissə =====
        lblError = new Label { Font = Theme.Small, ForeColor = Theme.Expense, AutoSize = true, Location = new Point(28, 360) };
        Controls.Add(lblError);

        var btnCancel = new RoundedButton { Text = "İmtina", Variant = ButtonVariant.Outline, Location = new Point(228, 388), Size = new Size(104, 42), DialogResult = DialogResult.Cancel };
        Controls.Add(btnCancel);
        CancelButton = btnCancel;

        var btnSave = new RoundedButton { Text = "Yadda saxla", Location = new Point(342, 388), Size = new Size(110, 42) };
        btnSave.Click += (_, _) => Save();
        Controls.Add(btnSave);
        AcceptButton = btnSave;

        // ===== Dəyərləri doldur =====
        dtpDate.Value = item.Date.ToDateTime(TimeOnly.MinValue);
        if (item.Id != 0)
        {
            txtAmount.Value = item.Amount.ToString("0.00", CultureInfo.InvariantCulture);
            txtNote.Value = item.Note;
        }

        // ComboBox bağlantısı forma açılanda hazır olur
        Load += (_, _) =>
        {
            SetType(type);
            if (item.CategoryId != 0) cmbCategory.SelectedValue = item.CategoryId;
            txtAmount.Inner.Focus();
        };

        WindowHelper.MakeDraggable(this);
        WindowHelper.RoundCorners(this);
        ResumeLayout(false);
    }

    private void AddCaption(string text, int x, int y) =>
        Controls.Add(new Label { Text = text, Font = Theme.Label, ForeColor = Theme.Text, AutoSize = true, Location = new Point(x, y) });

    // Tip dəyişəndə kateqoriya siyahısı da dəyişir
    private void SetType(TransactionType newType)
    {
        type = newType;
        chipExpense.Selected = type == TransactionType.Expense;
        chipIncome.Selected = type == TransactionType.Income;
        cmbCategory.DataSource = TransactionService.GetCategories(type)
            .Select(c => new { c.Id, c.Name }).ToList();
    }

    private void Save()
    {
        lblError.Text = "";

        string raw = txtAmount.Value.Trim().Replace(',', '.');
        if (!decimal.TryParse(raw, NumberStyles.Number, CultureInfo.InvariantCulture, out var amount))
        {
            lblError.Text = "Məbləği düzgün yazın (məsələn: 25.50).";
            return;
        }
        if (cmbCategory.SelectedValue is not int categoryId)
        {
            lblError.Text = "Kateqoriya seçin.";
            return;
        }

        item.Type = type;
        item.Amount = Math.Round(amount, 2);
        item.CategoryId = categoryId;
        item.Date = DateOnly.FromDateTime(dtpDate.Value);
        item.Note = txtNote.Value;

        var (ok, message) = TransactionService.Save(item);
        if (!ok)
        {
            lblError.Text = message;
            return;
        }

        // Xərc limiti keçibsə, xəbərdarlıq et
        if (type == TransactionType.Expense && BudgetService.Check(categoryId, item.Date) is var (limit, spent) && spent > limit)
        {
            Dialog.Error(this, "Büdcə limiti keçildi",
                $"Bu kateqoriya üzrə aylıq limit {Theme.Money(limit)}, xərc isə artıq {Theme.Money(spent)} oldu.");
        }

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