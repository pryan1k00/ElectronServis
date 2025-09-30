using System.Windows;
using System.Windows.Controls;

namespace ElectronServis6s
{
    public partial class MainMenuPage : Page
    {
        private readonly bool _isAdmin;

        public MainMenuPage(bool isAdmin)
        {
            InitializeComponent();
            _isAdmin = isAdmin;
        }

        private void NavigateToTablePage(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            string tableName = button.Content.ToString();

            Page page = null;
            switch (tableName)
            {
                case "Клиенты":
                    page = new CustomersPage(_isAdmin);
                    break;
                case "Сотрудники":
                    page = new EmployeesPage(_isAdmin);
                    break;
                case "Заказы":
                    page = new OrdersPage(_isAdmin);
                    break;
                case "Позиции заказов":
                    page = new OrderItemsPage(_isAdmin);
                    break;
            }

            if (page != null)
            {
                NavigationService.Navigate(page);
            }
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "Вы уверены, что хотите выйти из аккаунта?",
                "Подтверждение выхода",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                NavigationService.Navigate(new AuthPage());
            }
        }
    }
}