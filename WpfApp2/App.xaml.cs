using System.Windows;

namespace WpfApp2
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            // Запускаем окно входа вместо MainWindow
            var loginWindow = new LoginWindow();
            loginWindow.Show();
        }
    }
}