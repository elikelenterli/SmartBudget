using SmartBudget.Forms;
using SmartBudget.Models;
using SmartBudget.Services;
using SmartBudget.UI;

namespace SmartBudget.Views;

public class CategoriesView : UserControl
{
    private readonly MainForm main;
    private readonly CardPanel colExpense, colIncome;
    private readonly Panel listExpense, listIncome;

    public CategoriesView(MainForm main)
    {
        this.main = main;
        BackColor = Theme.Page;

        colExpense = MakeColumn("Xərc kateqoriyaları", TransactionType.Expense, out listExpense);
        colIncome = MakeColumn("Gəlir kateqoriyaları", TransactionType.Income, out listIncome);
    }

    // Bir sütun: başlıq + "Əlavə et" + siyahı
    private CardPanel MakeColumn(string title, TransactionType type, out Panel list)
    {
        var card = new CardPanel { Padding = new Padding(22, 16, 22, 16), Size = new Size(400, 500) };

        list = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Color.White };
        card.Controls.Add(list);

        var header = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Color.White };
        header.Controls.Add(new Label { Text = title, Font = Theme.H2, ForeColor = Theme.Text, AutoSize = true, Location = new Point(0, 8) });
        var btnAdd = new RoundedButton { Text = "+  Əlavə et", Variant = ButtonVariant.Soft, Size = new Size(124, 36), Location = new Point(0, 2) };
        btnAdd.Click += (_, _) => Edit(null, type);
        header.Resize += (_, _) => btnAdd.Left = header.Width - btnAdd.Width;
        header.Controls.Add(btnAdd);
        card.Controls.Add(header);

        Controls.Add(card);
        return card;
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        Reload();
        LayoutColumns();
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        LayoutColumns();
    }

    // İki bərabər sütun
    private void LayoutColumns()
    {
        if (colExpense == null) return;
        int gap = (int)(20 * DeviceDpi / 96f);
        int w = (ClientSize.Width - gap) / 2;
        colExpense.Bounds = new Rectangle(0, 0, w, ClientSize.Height);
        colIncome.Bounds = new Rectangle(w + gap, 0, ClientSize.Width - w - gap, ClientSize.Height);
    }

    private void Reload()
    {
        Fill(listExpense, TransactionType.Expense);
        Fill(listIncome, TransactionType.Income);
    }

    private void Fill(Panel list, TransactionType type)
    {
        var categories = TransactionService.GetCategories(type);
        list.SuspendLayout();
        foreach (var c in list.Controls.Cast<Control>().ToList()) c.Dispose();

        for (int i = categories.Count - 1; i >= 0; i--)   // Dock = Top üçün tərsinə
        {
            var item = new CategoryItem(categories[i], CategoryService.UsageCount(categories[i].Id)) { Dock = DockStyle.Top };
            item.EditLink.Click += (_, _) => BeginInvoke(() => Edit(item.Category, type));
            item.DeleteLink.Click += (_, _) => BeginInvoke(() => Delete(item.Category));
            list.Controls.Add(item);
        }
        list.ResumeLayout();
        list.AutoScrollPosition = new Point(0, 0);
    }

    private void Edit(Category? category, TransactionType type)
    {
        using var form = new CategoryEditForm(category, type);
        if (form.ShowDialog(main) == DialogResult.OK) Reload();
    }

    private void Delete(Category category)
    {
        if (!Dialog.Confirm(main, "Kateqoriyanı sil", $"\"{category.Name}\" kateqoriyası silinsin?", "Sil", "İmtina", danger: true))
            return;
        var (ok, message) = CategoryService.Delete(category.Id);
        if (!ok) Dialog.Error(main, "Silinmədi", message);
        Reload();
    }
}