using SmartBudget.Services;
using SmartBudget.UI;

namespace SmartBudget.Forms;

public class RegisterForm : AuthFormBase
{
    public string RegisteredUsername { get; private set; } = "";

    private readonly InputField txtFullName, txtUsername, txtEmail, txtPassword, txtConfirm;
    private readonly Label lblError;

    public RegisterForm() : base(
        "Bir neçə saniyəyə hesab yaradın.",
        "Qeydiyyatdan sonra hazır kateqoriyalar avtomatik əlavə olunacaq: Ərzaq, Nəqliyyat, Maaş və s.",
        600)
    {
        Body.Controls.Add(new Label
        {
            Text = "Qeydiyyat",
            Font = Theme.H1,
            ForeColor = Theme.Text,
            AutoSize = true,
            Location = new Point(54, 52)
        });
        Body.Controls.Add(new Label
        {
            Text = "Məlumatlarınızı daxil edin.",
            Font = Theme.Body,
            ForeColor = Theme.Muted,
            AutoSize = true,
            Location = new Point(57, 94)
        });

        txtFullName = AddField("Ad və soyad", 56, 140, 408, false);
        txtUsername = AddField("İstifadəçi adı", 56, 214, 408, false);
        txtUsername.Placeholder = "məs. aysel_m";
        txtEmail = AddField("E-poçt", 56, 288, 408, false);
        txtPassword = AddField("Parol", 56, 362, 198, true);
        txtConfirm = AddField("Parolu təkrarlayın", 266, 362, 198, true);

        lblError = new Label
        {
            Font = Theme.Small,
            ForeColor = Theme.Expense,
            Location = new Point(56, 436),
            Size = new Size(408, 22)
        };
        Body.Controls.Add(lblError);

        var btnRegister = new RoundedButton { Text = "Hesab yarat", Location = new Point(56, 464), Size = new Size(408, 46) };
        btnRegister.Click += (_, _) => DoRegister();
        Body.Controls.Add(btnRegister);
        AcceptButton = btnRegister;

        AddLinkRow(56, 528, "Artıq hesabınız var?", "Daxil olun", () => Close());

        ResumeLayout(false);
    }

    private void DoRegister()
    {
        lblError.Text = "";
        if (txtPassword.Value != txtConfirm.Value)
        {
            lblError.Text = "Parollar eyni deyil.";
            return;
        }

        var (ok, message) = AuthService.Register(txtUsername.Value, txtFullName.Value, txtEmail.Value, txtPassword.Value);
        if (!ok)
        {
            lblError.Text = message;
            return;
        }

        Dialog.Success(this, "Hesab yaradıldı", "İndi istifadəçi adınız və parolunuzla daxil ola bilərsiniz.");
        RegisteredUsername = txtUsername.Value.Trim();
        DialogResult = DialogResult.OK;
        Close();
    }
}