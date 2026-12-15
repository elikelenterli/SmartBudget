using SmartBudget.Services;
using SmartBudget.UI;

namespace SmartBudget.Forms;

public class LoginForm : AuthFormBase
{
    private readonly InputField txtUsername, txtPassword;
    private readonly Label lblError;

    public LoginForm() : base(
        "Gəlir və xərclərinizi bir yerdə izləyin.",
        "Büdcə limitləri qoyun, statistikaya baxın və pulunuzun hara getdiyini görün.",
        540)
    {
        Body.Controls.Add(new Label
        {
            Text = "Daxil olun",
            Font = Theme.H1,
            ForeColor = Theme.Text,
            AutoSize = true,
            Location = new Point(54, 64)
        });
        Body.Controls.Add(new Label
        {
            Text = "Hesabınıza daxil olaraq davam edin.",
            Font = Theme.Body,
            ForeColor = Theme.Muted,
            AutoSize = true,
            Location = new Point(57, 106)
        });

        txtUsername = AddField("İstifadəçi adı", 56, 160, 408, false);
        txtPassword = AddField("Parol", 56, 244, 408, true);

        lblError = new Label { Font = Theme.Small, ForeColor = Theme.Expense, AutoSize = true, Location = new Point(56, 318) };
        Body.Controls.Add(lblError);

        var btnLogin = new RoundedButton { Text = "Daxil ol", Location = new Point(56, 346), Size = new Size(408, 46) };
        btnLogin.Click += (_, _) => DoLogin();
        Body.Controls.Add(btnLogin);
        AcceptButton = btnLogin;

        AddLinkRow(56, 412, "Hesabınız yoxdur?", "Qeydiyyatdan keçin", OpenRegister);

        ResumeLayout(false);
    }

    private void DoLogin()
    {
        lblError.Text = "";
        if (txtUsername.Value.Trim() == "" || txtPassword.Value == "")
        {
            lblError.Text = "İstifadəçi adı və parolu daxil edin.";
            return;
        }

        var user = AuthService.Login(txtUsername.Value, txtPassword.Value);
        if (user == null)
        {
            lblError.Text = "İstifadəçi adı və ya parol yanlışdır.";
            return;
        }

        Session.CurrentUser = user;
        DialogResult = DialogResult.OK;
        Close();
    }

    private void OpenRegister()
    {
        using var reg = new RegisterForm();
        if (reg.ShowDialog(this) == DialogResult.OK)
        {
            txtUsername.Value = reg.RegisteredUsername;
            txtPassword.Value = "";
            txtPassword.Inner.Focus();
        }
    }
}