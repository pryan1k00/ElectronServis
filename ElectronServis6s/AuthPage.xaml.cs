using System.Windows;
using System.Windows.Controls;

namespace ElectronServis6s
{
    public partial class AuthPage : Page
    {
        public AuthPage()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginTextBox.Text;
            string password = PasswordBox.Password;

            if ((login == "Admin" && password == "Admin") || (login == "User" && password == "User"))
            {
                bool isAdmin = (login == "Admin");
                NavigationService.Navigate(new MainMenuPage(isAdmin));
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}