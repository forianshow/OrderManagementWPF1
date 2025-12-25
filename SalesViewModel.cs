using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OrderManagementWPF.Models;
using OrderManagementWPF.Services;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace OrderManagementWPF.ViewModels
{
    public partial class SalesViewModel : ObservableObject
    {
        private readonly DataService _dataService;
        private readonly ReportService _reportService;

        [ObservableProperty]
        private ObservableCollection<Sale> _sales;

        [ObservableProperty]
        private ObservableCollection<Sale> _filteredSales;

        [ObservableProperty]
        private Sale _selectedSale;

        [ObservableProperty]
        private ObservableCollection<TradingPoint> _tradingPoints;

        [ObservableProperty]
        private ObservableCollection<Product> _products;

        [ObservableProperty]
        private ObservableCollection<Employee> _employees;

        [ObservableProperty]
        private ObservableCollection<Customer> _customers;

        [ObservableProperty]
        private DateTime _startDate = DateTime.Today.AddDays(-30);

        [ObservableProperty]
        private DateTime _endDate = DateTime.Today;

        [ObservableProperty]
        private int? _selectedTradingPointId;

        [ObservableProperty]
        private int? _selectedProductId;

        [ObservableProperty]
        private bool _includeReturns = false;

        [ObservableProperty]
        private Sale _newSale = new Sale();

        [ObservableProperty]
        private decimal _totalSalesAmount;

        [ObservableProperty]
        private int _totalSalesCount;

        public SalesViewModel(DataService dataService, ReportService reportService)
        {
            _dataService = dataService;
            _reportService = reportService;

            LoadData();
            LoadSales();
        }

        private void LoadData()
        {
            TradingPoints = new ObservableCollection<TradingPoint>(
                _dataService.GetTradingPoints());
            Products = new ObservableCollection<Product>(
                _dataService.GetProducts());
            Employees = new ObservableCollection<Employee>(
                _dataService.GetEmployees());
            Customers = new ObservableCollection<Customer>(
                _dataService.GetCustomers());

            // Инициализация новой продажи
            NewSale.Date = DateTime.Now;
            if (Employees.Count > 0) NewSale.EmployeeId = Employees[0].Id;
        }

        private void LoadSales()
        {
            Sales = new ObservableCollection<Sale>(
                _dataService.GetSalesByPeriod(StartDate, EndDate));
            FilterSales();
            UpdateStats();
        }

        partial void OnStartDateChanged(DateTime value)
        {
            LoadSales();
        }

        partial void OnEndDateChanged(DateTime value)
        {
            LoadSales();
        }

        partial void OnSelectedTradingPointIdChanged(int? value)
        {
            FilterSales();
        }

        partial void OnSelectedProductIdChanged(int? value)
        {
            FilterSales();
        }

        partial void OnIncludeReturnsChanged(bool value)
        {
            FilterSales();
        }

        private void FilterSales()
        {
            var query = Sales.AsEnumerable();

            if (SelectedTradingPointId.HasValue)
            {
                query = query.Where(s => s.TradingPointId == SelectedTradingPointId.Value);
            }

            if (SelectedProductId.HasValue)
            {
                query = query.Where(s => s.ProductId == SelectedProductId.Value);
            }

            if (!IncludeReturns)
            {
                query = query.Where(s => !s.IsReturn);
            }

            FilteredSales = new ObservableCollection<Sale>(query);
            UpdateStats();
        }

        private void UpdateStats()
        {
            TotalSalesAmount = FilteredSales.Sum(s => s.TotalAmount);
            TotalSalesCount = FilteredSales.Count;
        }

        [RelayCommand]
        private void AddSale()
        {
            if (NewSale.TradingPointId == 0 || NewSale.ProductId == 0 || NewSale.Quantity <= 0)
            {
                MessageBox.Show("Заполните все обязательные поля", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                // Проверка, нужно ли указывать покупателя
                var tradingPoint = TradingPoints.FirstOrDefault(tp => tp.Id == NewSale.TradingPointId);
                if ((tradingPoint?.Type == TradingPointType.DepartmentStore ||
                     tradingPoint?.Type == TradingPointType.Shop) &&
                    NewSale.CustomerId == 0)
                {
                    MessageBox.Show("Для универмагов и магазинов необходимо указать покупателя",
                        "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Для киосков и лотков сбрасываем CustomerId
                if (tradingPoint?.Type == TradingPointType.Kiosk ||
                    tradingPoint?.Type == TradingPointType.Stall)
                {
                    NewSale.CustomerId = null;
                }

                NewSale.Id = 0; // Для новой записи
                _dataService.AddSale(NewSale);

                Sales.Add(NewSale);
                FilterSales();

                // Сброс формы
                NewSale = new Sale
                {
                    Date = DateTime.Now,
                    EmployeeId = NewSale.EmployeeId
                };

                MessageBox.Show("Продажа добавлена", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        [RelayCommand]
        private void DeleteSale()
        {
            if (SelectedSale == null)
            {
                MessageBox.Show("Выберите продажу для удаления", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show("Удалить выбранную продажу?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    _dataService.DeleteSale(SelectedSale.Id);
                    Sales.Remove(SelectedSale);
                    FilterSales();

                    MessageBox.Show("Продажа удалена", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        [RelayCommand]
        private void ProcessReturn()
        {
            if (SelectedSale == null || SelectedSale.IsReturn)
            {
                MessageBox.Show("Выберите продажу для возврата", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show("Оформить возврат по выбранной продаже?",
                "Возврат товара", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var returnSale = new Sale
                    {
                        Date = DateTime.Now,
                        TradingPointId = SelectedSale.TradingPointId,
                        ProductId = SelectedSale.ProductId,
                        Quantity = SelectedSale.Quantity,
                        Price = SelectedSale.Price,
                        EmployeeId = SelectedSale.EmployeeId,
                        CustomerId = SelectedSale.CustomerId,
                        IsReturn = true,
                        OriginalSaleId = SelectedSale.Id
                    };

                    _dataService.AddSale(returnSale);
                    Sales.Add(returnSale);
                    FilterSales();

                    MessageBox.Show("Возврат оформлен", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        [RelayCommand]
        private void RefreshSales()
        {
            LoadSales();
        }
    }
}