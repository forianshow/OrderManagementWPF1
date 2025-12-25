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
    public partial class MainViewModel : ObservableObject
    {
        private readonly DataService _dataService;
        private readonly ReportService _reportService;

        [ObservableProperty]
        private ObservableCollection<TradingPoint> _tradingPoints;

        [ObservableProperty]
        private ObservableCollection<Sale> _recentSales;

        [ObservableProperty]
        private ObservableCollection<PurchaseOrder> _pendingOrders;

        [ObservableProperty]
        private DashboardStats _dashboardStats;

        [ObservableProperty]
        private string _statusMessage;

        public MainViewModel(DataService dataService, ReportService reportService)
        {
            _dataService = dataService;
            _reportService = reportService;

            LoadData();
        }

        private void LoadData()
        {
            try
            {
                TradingPoints = new ObservableCollection<TradingPoint>(
                    _dataService.GetTradingPoints());

                RecentSales = new ObservableCollection<Sale>(
                    _dataService.GetRecentSales(10));

                PendingOrders = new ObservableCollection<PurchaseOrder>(
                    _dataService.GetPendingOrders());

                UpdateDashboardStats();

                StatusMessage = $"Данные загружены: {DateTime.Now:HH:mm:ss}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateDashboardStats()
        {
            var stats = new DashboardStats();

            var today = DateTime.Today;
            var monthStart = new DateTime(today.Year, today.Month, 1);

            // Получаем статистику через ReportService
            stats.TotalTradingPoints = TradingPoints.Count;
            stats.ActiveEmployees = _dataService.GetActiveEmployeeCount();
            stats.TotalCustomers = _dataService.GetCustomerCount();

            // Продажи за сегодня
            var todaySales = _reportService.GetSalesByPeriod(today, today);
            stats.TodaySales = todaySales.Sum(s => s.TotalAmount);
            stats.TodayTransactions = todaySales.Count;

            // Продажи за месяц
            var monthSales = _reportService.GetSalesByPeriod(monthStart, today);
            stats.MonthSales = monthSales.Sum(s => s.TotalAmount);
            stats.MonthTransactions = monthSales.Count;

            // Заказы
            stats.PendingOrdersCount = PendingOrders.Count;

            DashboardStats = stats;
        }

        [RelayCommand]
        private void RefreshData()
        {
            LoadData();
        }

        [RelayCommand]
        private void AddNewSale()
        {
            // Открытие окна добавления продажи
            MessageBox.Show("Функция добавления продажи", "В разработке",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        [RelayCommand]
        private void GenerateReport()
        {
            // Открытие окна отчетов
            MessageBox.Show("Открытие окна отчетов", "В разработке",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        [RelayCommand]
        private void ManageTradingPoints()
        {
            // Открытие управления торговыми точками
            MessageBox.Show("Управление торговыми точками", "В разработке",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    public class DashboardStats
    {
        public int TotalTradingPoints { get; set; }
        public int ActiveEmployees { get; set; }
        public int TotalCustomers { get; set; }
        public decimal TodaySales { get; set; }
        public int TodayTransactions { get; set; }
        public decimal MonthSales { get; set; }
        public int MonthTransactions { get; set; }
        public int PendingOrdersCount { get; set; }
    }
}