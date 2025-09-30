using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace ElectronServis6s
{
    public partial class CustomersPage : Page
    {
        private readonly bool _isAdmin;
        private List<Customer> _customers;

        public CustomersPage(bool isAdmin)
        {
            InitializeComponent();
            _isAdmin = isAdmin;
            DataContext = new { IsAdmin = _isAdmin };
            LoadCustomers();
            SetAdminFeatures();
        }

        private void LoadCustomers()
        {
            _customers = new List<Customer>
            {
                new Customer { CustomerID = 1, FirstName = "Иван", LastName = "Иванов", Phone = "+79123456789", Email = "ivanov@mail.com", Address = "ул. Ленина, 10" },
                new Customer { CustomerID = 2, FirstName = "Петр", LastName = "Петров", Phone = "+79234567890", Email = "petrov@mail.com", Address = "ул. Пушкина, 15" },
                new Customer { CustomerID = 3, FirstName = "Сергей", LastName = "Сергеев", Phone = "+79345678901", Email = "sergeev@mail.com", Address = "ул. Гагарина, 20" },
                new Customer { CustomerID = 4, FirstName = "Алексей", LastName = "Алексеев", Phone = "+79456789012", Email = "alexeev@mail.com", Address = "ул. Советская, 25" },
                new Customer { CustomerID = 5, FirstName = "Дмитрий", LastName = "Дмитриев", Phone = "+79567890123", Email = "dmitriev@mail.com", Address = "ул. Мира, 30" },
                new Customer { CustomerID = 6, FirstName = "Анна", LastName = "Иванова", Phone = "+79678901234", Email = "ivanova@mail.com", Address = "ул. Садовая, 35" }
            };

            CustomersDataGrid.ItemsSource = _customers;
        }

        private void SetAdminFeatures()
        {
            if (_isAdmin)
            {
                AddButton.Visibility = Visibility.Visible;
                CustomersDataGrid.IsReadOnly = false;
            }
            else
            {
                CustomersDataGrid.IsReadOnly = true;
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (!_isAdmin) return;

            var button = (Button)sender;
            var customer = (Customer)button.DataContext;

            var result = MessageBox.Show(
                $"Вы уверены, что хотите удалить клиента {customer.FirstName} {customer.LastName}?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                _customers.Remove(customer);
                CustomersDataGrid.ItemsSource = null;
                CustomersDataGrid.ItemsSource = _customers;
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (!_isAdmin) return;

            var newCustomer = new Customer
            {
                CustomerID = _customers.Count > 0 ? _customers.Max(c => c.CustomerID) + 1 : 1,
                FirstName = "",
                LastName = "",
                Phone = "",
                Email = "",
                Address = ""
            };

            _customers.Add(newCustomer);
            CustomersDataGrid.ItemsSource = null;
            CustomersDataGrid.ItemsSource = _customers;
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void ExportButton_Click(object sender, RoutedEventArgs e)
        {
            var dataToExport = CustomersDataGrid.ItemsSource as IEnumerable<Customer>;
            if (dataToExport != null)
            {
                ExcelExporter.ExportToExcel(dataToExport, "Клиенты");
            }
        }

        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            ApplySearch();
        }

        private void SearchTextBox_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                ApplySearch();
            }
        }

        private void ApplySearch()
        {
            string searchText = SearchTextBox.Text.ToLower();
            if (string.IsNullOrWhiteSpace(searchText))
            {
                CustomersDataGrid.ItemsSource = _customers;
            }
            else
            {
                var filtered = _customers.Where(c =>
                    c.FirstName.ToLower().Contains(searchText) ||
                    c.LastName.ToLower().Contains(searchText) ||
                    c.Phone.Contains(searchText) ||
                    c.Email.ToLower().Contains(searchText) ||
                    c.Address.ToLower().Contains(searchText)).ToList();
                CustomersDataGrid.ItemsSource = filtered;
            }
        }
    }

    public class Customer
    {
        public int CustomerID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
    }
} 