using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ElectronServis6s
{
    public partial class OrdersPage : Page
    {
        private readonly bool _isAdmin;
        private List<Order> _orders;

        public OrdersPage(bool isAdmin)
        {
            InitializeComponent();
            _isAdmin = isAdmin;
            DataContext = new { IsAdmin = _isAdmin };
            LoadOrders();
            SetAdminFeatures();
        }

        private void LoadOrders()
        {
            _orders = new List<Order>
            {
                new Order { OrderID = 1, CustomerID = 1, EmployeeID = 1, ReceiptDate = DateTime.Now.AddDays(-5), CompletionDate = DateTime.Now.AddDays(2), Status = "В работе", Diagnosis = "Не включается", TotalCost = 5000 },
                new Order { OrderID = 2, CustomerID = 2, EmployeeID = 2, ReceiptDate = DateTime.Now.AddDays(-4), CompletionDate = DateTime.Now.AddDays(1), Status = "Готов к выдаче", Diagnosis = "Разбит экран", TotalCost = 12000 },
                new Order { OrderID = 3, CustomerID = 3, EmployeeID = 3, ReceiptDate = DateTime.Now.AddDays(-3), CompletionDate = DateTime.Now.AddDays(3), Status = "Ожидает запчастей", Diagnosis = "Не заряжается", TotalCost = 3500 },
                new Order { OrderID = 4, CustomerID = 4, EmployeeID = 4, ReceiptDate = DateTime.Now.AddDays(-2), CompletionDate = DateTime.Now.AddDays(5), Status = "В работе", Diagnosis = "Не работает камера", TotalCost = 8000 },
                new Order { OrderID = 5, CustomerID = 5, EmployeeID = 5, ReceiptDate = DateTime.Now.AddDays(-1), CompletionDate = DateTime.Now.AddDays(4), Status = "Выдан", Diagnosis = "Замена аккумулятора", TotalCost = 4500 }
            };

            OrdersDataGrid.ItemsSource = _orders;
        }

        private void SetAdminFeatures()
        {
            if (_isAdmin)
            {
                AddButton.Visibility = Visibility.Visible;
                OrdersDataGrid.IsReadOnly = false;
            }
            else
            {
                OrdersDataGrid.IsReadOnly = true;
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (!_isAdmin) return;

            var button = (Button)sender;
            var order = (Order)button.DataContext;

            var result = MessageBox.Show(
                $"Вы уверены, что хотите удалить заказ #{order.OrderID}?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                _orders.Remove(order);
                OrdersDataGrid.ItemsSource = null;
                OrdersDataGrid.ItemsSource = _orders;
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (!_isAdmin) return;

            var newOrder = new Order
            {
                OrderID = _orders.Count > 0 ? _orders.Max(o => o.OrderID) + 1 : 1,
                CustomerID = 1,
                EmployeeID = 1,
                ReceiptDate = DateTime.Now,
                CompletionDate = DateTime.Now.AddDays(7),
                Status = "В работе",
                Diagnosis = "",
                TotalCost = 0
            };

            _orders.Add(newOrder);
            OrdersDataGrid.ItemsSource = null;
            OrdersDataGrid.ItemsSource = _orders;
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void ExportButton_Click(object sender, RoutedEventArgs e)
        {
            var dataToExport = OrdersDataGrid.ItemsSource as IEnumerable<Order>;
            if (dataToExport != null)
            {
                ExcelExporter.ExportToExcel(dataToExport, "Заказы");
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
                OrdersDataGrid.ItemsSource = _orders;
            }
            else
            {
                var filtered = _orders.Where(o =>
                    o.OrderID.ToString().Contains(searchText) ||
                    o.CustomerID.ToString().Contains(searchText) ||
                    o.EmployeeID.ToString().Contains(searchText) ||
                    o.Status.ToLower().Contains(searchText) ||
                    o.Diagnosis.ToLower().Contains(searchText) ||
                    o.TotalCost.ToString().Contains(searchText)).ToList();
                OrdersDataGrid.ItemsSource = filtered;
            }
        }
    }

    public class Order : INotifyPropertyChanged
    {
        private int _orderID;
        private int _customerID;
        private int _employeeID;
        private DateTime _receiptDate;
        private DateTime _completionDate;
        private string _status;
        private string _diagnosis;
        private decimal _totalCost;
        private int _repairDuration;

        public int OrderID
        {
            get => _orderID;
            set
            {
                _orderID = value;
                OnPropertyChanged();
            }
        }

        public int CustomerID
        {
            get => _customerID;
            set
            {
                _customerID = value;
                OnPropertyChanged();
            }
        }

        public int EmployeeID
        {
            get => _employeeID;
            set
            {
                _employeeID = value;
                OnPropertyChanged();
            }
        }

        public DateTime ReceiptDate
        {
            get => _receiptDate;
            set
            {
                _receiptDate = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(RepairDuration));
            }
        }

        public DateTime CompletionDate
        {
            get => _completionDate;
            set
            {
                _completionDate = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(RepairDuration));
            }
        }

        public string Status
        {
            get => _status;
            set
            {
                _status = value;
                OnPropertyChanged();
            }
        }

        public string Diagnosis
        {
            get => _diagnosis;
            set
            {
                _diagnosis = value;
                OnPropertyChanged();
            }
        }

        public decimal TotalCost
        {
            get => _totalCost;
            set
            {
                _totalCost = value;
                OnPropertyChanged();
            }
        }

        public int RepairDuration
        {
            get
            {
                if (CompletionDate == default(DateTime) || ReceiptDate == default(DateTime))
                    return 0;
                return Math.Max(0, (int)(CompletionDate - ReceiptDate).TotalDays);
            }
            set
            {
                if (value < 0) return;
                _repairDuration = value;
                CompletionDate = ReceiptDate.AddDays(value);
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
} 