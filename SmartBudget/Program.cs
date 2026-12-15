using SmartBudget.Data;
using SmartBudget.Forms;
using SmartBudget.Services;


namespace SmartBudget;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        DataStore.Load();
        DemoData.EnsureDemoUser();

        while (true)
        {
            using var login = new LoginForm();
            if (login.ShowDialog() != DialogResult.OK) break;

            var main = new MainForm();
            Application.Run(main);
            if (!main.LoggedOut) break;   // pəncərə bağlandısa, proqram bitir
        }
    }
}