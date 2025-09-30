using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ElectronServis6s
{
    public partial class EmployeesPage : Page
    {
        private readonly bool _isAdmin;
        private List<Employee> _employees;

        public EmployeesPage(bool isAdmin)
        {
            InitializeComponent();
            _isAdmin = isAdmin;
            DataContext = new { IsAdmin = _isAdmin };
            LoadEmployees();
            SetAdminFeatures();
        }

        private void LoadEmployees()
        {
            _employees = new List<Employee>
            {
                new Employee { EmployeeID = 1, FirstName = "Александр", LastName = "Смирнов", Position = "Мастер по ремонту", Phone = "+79111111111", Email = "smirnov@service.com" },
                new Employee { EmployeeID = 2, FirstName = "Михаил", LastName = "Кузнецов", Position = "Менеджер", Phone = "+79222222222", Email = "kuznetsov@service.com" },
                new Employee { EmployeeID = 3, FirstName = "Артем", LastName = "Попов", Position = "Диагност", Phone = "+79333333333", Email = "popov@service.com" },
                new Employee { EmployeeID = 4, FirstName = "Денис", LastName = "Васильев", Position = "Мастер по ремонту", Phone = "+79444444444", Email = "vasiliev@service.com" },
                new Employee { EmployeeID = 5, FirstName = "Андрей", LastName = "Петров", Position = "Техник", Phone = "+79555555555", Email = "petrov@service.com" },
                new Employee { EmployeeID = 6, FirstName = "Екатерина", LastName = "Соколова", Position = "Менеджер", Phone = "+79666666666", Email = "sokolova@service.com" }
            };

            EmployeesDataGrid.ItemsSource = _employees;
        }

        private void SetAdminFeatures()
        {
            if (_isAdmin)
            {
                AddButton.Visibility = Visibility.Visible;
                EmployeesDataGrid.IsReadOnly = false;
            }
            else
            {
                EmployeesDataGrid.IsReadOnly = true;
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (!_isAdmin) return;

            var button = (Button)sender;
            var employee = (Employee)button.DataContext;

            var result = MessageBox.Show(
                $"Вы уверены, что хотите удалить сотрудника {employee.FirstName} {employee.LastName}?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                _employees.Remove(employee);
                EmployeesDataGrid.ItemsSource = null;
                EmployeesDataGrid.ItemsSource = _employees;
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (!_isAdmin) return;

            var newEmployee = new Employee
            {
                EmployeeID = _employees.Count > 0 ? _employees.Max(emp => emp.EmployeeID) + 1 : 1,
                FirstName = "",
                LastName = "",
                Position = "",
                Phone = "",
                Email = ""
            };

            _employees.Add(newEmployee);
            EmployeesDataGrid.ItemsSource = null;
            EmployeesDataGrid.ItemsSource = _employees;
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void ExportButton_Click(object sender, RoutedEventArgs e)
        {
            var dataToExport = EmployeesDataGrid.ItemsSource as IEnumerable<Employee>;
            if (dataToExport != null)
            {
                ExcelExporter.ExportToExcel(dataToExport, "Сотрудники");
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
                EmployeesDataGrid.ItemsSource = _employees;
            }
            else
            {
                var filtered = _employees.Where(e =>
                    e.FirstName.ToLower().Contains(searchText) ||
                    e.LastName.ToLower().Contains(searchText) ||
                    e.Position.ToLower().Contains(searchText) ||
                    e.Phone.Contains(searchText) ||
                    e.Email.ToLower().Contains(searchText)).ToList();
                EmployeesDataGrid.ItemsSource = filtered;
            }
        }
    }

    public class Employee
    {
        public int EmployeeID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Position { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
    }
} 