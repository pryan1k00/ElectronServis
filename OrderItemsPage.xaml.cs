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
    public partial class OrderItemsPage : Page
    {
        private readonly bool _isAdmin;
        private List<OrderItem> _orderItems;
        private readonly Random _random = new Random();

        public OrderItemsPage(bool isAdmin)
        {
            InitializeComponent();
            _isAdmin = isAdmin;
            DataContext = new { IsAdmin = _isAdmin };
            LoadOrderItems();
            SetAdminFeatures();
        }

        private void LoadOrderItems()
        {
            _orderItems = GenerateRandomOrderItems(20); // Генерируем 20 случайных позиций
            OrderItemsDataGrid.ItemsSource = _orderItems;
        }

        private List<OrderItem> GenerateRandomOrderItems(int count)
        {
            var items = new List<OrderItem>();
            var itemTypes = new[] { "Услуга", "Запчасть" };
            var serviceNames = new[] { "Диагностика", "Замена экрана", "Прошивка", "Чистка", "Ремонт разъема" };
            var partNames = new[] { "Аккумулятор", "Экран", "Камера", "Кнопка питания", "Динамик", "Микрофон" };

            for (int i = 1; i <= count; i++)
            {
                var itemType = itemTypes[_random.Next(itemTypes.Length)];
                var itemName = itemType == "Услуга" 
                    ? serviceNames[_random.Next(serviceNames.Length)]
                    : partNames[_random.Next(partNames.Length)];

                var quantity = _random.Next(1, 4);
                var unitPrice = itemType == "Услуга" 
                    ? _random.Next(1000, 5000)
                    : _random.Next(2000, 15000);

                items.Add(new OrderItem
                {
                    OrderItemID = i,
                    OrderID = _random.Next(1, 6), // Связываем с существующими заказами
                    ItemType = itemType,
                    ItemName = itemName,
                    Quantity = quantity,
                    UnitPrice = unitPrice,
                    ItemCost = quantity * unitPrice
                });
            }

            return items;
        }

        private void SetAdminFeatures()
        {
            if (_isAdmin)
            {
                AddButton.Visibility = Visibility.Visible;
                OrderItemsDataGrid.IsReadOnly = false;
            }
            else
            {
                OrderItemsDataGrid.IsReadOnly = true;
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (!_isAdmin) return;

            var button = (Button)sender;
            var orderItem = (OrderItem)button.DataContext;

            var result = MessageBox.Show(
                $"Вы уверены, что хотите удалить позицию #{orderItem.OrderItemID}?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                _orderItems.Remove(orderItem);
                OrderItemsDataGrid.ItemsSource = null;
                OrderItemsDataGrid.ItemsSource = _orderItems;
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (!_isAdmin) return;

            var newOrderItem = new OrderItem
            {
                OrderItemID = _orderItems.Count > 0 ? _orderItems.Max(oi => oi.OrderItemID) + 1 : 1,
                OrderID = 1,
                ItemType = "Услуга",
                ItemName = "",
                Quantity = 1,
                UnitPrice = 0,
                ItemCost = 0
            };

            _orderItems.Add(newOrderItem);
            OrderItemsDataGrid.ItemsSource = null;
            OrderItemsDataGrid.ItemsSource = _orderItems;
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void ExportButton_Click(object sender, RoutedEventArgs e)
        {
            var dataToExport = OrderItemsDataGrid.ItemsSource as IEnumerable<OrderItem>;
            if (dataToExport != null)
            {
                ExcelExporter.ExportToExcel(dataToExport, "Элементы_заказа");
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
                OrderItemsDataGrid.ItemsSource = _orderItems;
            }
            else
            {
                var filtered = _orderItems.Where(oi =>
                    oi.OrderItemID.ToString().Contains(searchText) ||
                    oi.OrderID.ToString().Contains(searchText) ||
                    oi.ItemType.ToLower().Contains(searchText) ||
                    oi.ItemName.ToLower().Contains(searchText) ||
                    oi.Quantity.ToString().Contains(searchText) ||
                    oi.UnitPrice.ToString().Contains(searchText) ||
                    oi.ItemCost.ToString().Contains(searchText)).ToList();
                OrderItemsDataGrid.ItemsSource = filtered;
            }
        }
    }

    public class OrderItem : INotifyPropertyChanged
    {
        private int _orderItemID;
        private int _orderID;
        private string _itemType;
        private string _itemName;
        private int _quantity;
        private decimal _unitPrice;
        private decimal _itemCost;

        public int OrderItemID
        {
            get => _orderItemID;
            set
            {
                _orderItemID = value;
                OnPropertyChanged();
            }
        }

        public int OrderID
        {
            get => _orderID;
            set
            {
                _orderID = value;
                OnPropertyChanged();
            }
        }

        public string ItemType
        {
            get => _itemType;
            set
            {
                _itemType = value;
                OnPropertyChanged();
            }
        }

        public string ItemName
        {
            get => _itemName;
            set
            {
                _itemName = value;
                OnPropertyChanged();
            }
        }

        public int Quantity
        {
            get => _quantity;
            set
            {
                _quantity = value;
                OnPropertyChanged();
                UpdateItemCost();
            }
        }

        public decimal UnitPrice
        {
            get => _unitPrice;
            set
            {
                _unitPrice = value;
                OnPropertyChanged();
                UpdateItemCost();
            }
        }

        public decimal ItemCost
        {
            get => _itemCost;
            set
            {
                _itemCost = value;
                OnPropertyChanged();
            }
        }

        private void UpdateItemCost()
        {
            ItemCost = Quantity * UnitPrice;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
} 