using System.Windows;

namespace ElectronServis6s
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            MainWindow mainWindow = new MainWindow();
            mainWindow.MainFrame.Navigate(new AuthPage());
            mainWindow.Show();
        }
    }
}