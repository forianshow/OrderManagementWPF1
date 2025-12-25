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
    public partial class TradingPointsViewModel : ObservableObject
    {
        private readonly DataService _dataService;

        [ObservableProperty]
        private ObservableCollection<TradingPoint> _tradingPoints;

        [ObservableProperty]
        private ObservableCollection<TradingPoint> _filteredTradingPoints;

        [ObservableProperty]
        private TradingPoint _selectedTradingPoint;

        [ObservableProperty]
        private string _searchText;

        [ObservableProperty]
        private TradingPointType? _selectedType;

        [ObservableProperty]
        private bool _showOnlyActive = true;

        public TradingPointsViewModel(DataService dataService)
        {
            _dataService = dataService;
            LoadTradingPoints();
        }

        private void LoadTradingPoints()
        {
            TradingPoints = new ObservableCollection<TradingPoint>(
                _dataService.GetTradingPoints());
            FilteredTradingPoints = new ObservableCollection<TradingPoint>(TradingPoints);
        }

        partial void OnSearchTextChanged(string value)
        {
            FilterTradingPoints();
        }

        partial void OnSelectedTypeChanged(TradingPointType? value)
        {
            FilterTradingPoints();
        }

        partial void OnShowOnlyActiveChanged(bool value)
        {
            FilterTradingPoints();
        }

        private void FilterTradingPoints()
        {
            var query = TradingPoints.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                query = query.Where(tp =>
                    tp.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    tp.Address.Contains(SearchText, StringComparison.OrdinalIgnoreCase));
            }

            if (SelectedType.HasValue)
            {
                query = query.Where(tp => tp.Type == SelectedType.Value);
            }

            FilteredTradingPoints = new ObservableCollection<TradingPoint>(query);
        }

        [RelayCommand]
        private void AddTradingPoint()
        {
            try
            {
                var newTradingPoint = new TradingPoint
                {
                    Name = "Новая торговая точка",
                    Type = TradingPointType.Shop,
                    Address = "Адрес не указан",
                    Area = 100,
                    Rent = 10000,
                    Utilities = 3000,
                    Counters = 10,
                    HallsCount = 1
                };

                _dataService.AddTradingPoint(newTradingPoint);
                TradingPoints.Add(newTradingPoint);
                FilterTradingPoints();

                SelectedTradingPoint = newTradingPoint;

                MessageBox.Show("Торговая точка добавлена", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        [RelayCommand]
        private void DeleteTradingPoint()
        {
            if (SelectedTradingPoint == null)
            {
                MessageBox.Show("Выберите торговую точку для удаления", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Удалить торговую точку '{SelectedTradingPoint.Name}'?",
                "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    _dataService.DeleteTradingPoint(SelectedTradingPoint.Id);
                    TradingPoints.Remove(SelectedTradingPoint);
                    FilterTradingPoints();

                    MessageBox.Show("Торговая точка удалена", "Успех",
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
        private void SaveChanges()
        {
            if (SelectedTradingPoint == null) return;

            try
            {
                _dataService.UpdateTradingPoint(SelectedTradingPoint);
                MessageBox.Show("Изменения сохранены", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        [RelayCommand]
        private void ShowDetails()
        {
            if (SelectedTradingPoint == null) return;

            var details = $"Название: {SelectedTradingPoint.Name}\n" +
                         $"Тип: {SelectedTradingPoint.Type}\n" +
                         $"Адрес: {SelectedTradingPoint.Address}\n" +
                         $"Площадь: {SelectedTradingPoint.Area} кв.м.\n" +
                         $"Аренда: {SelectedTradingPoint.Rent:C}\n" +
                         $"Коммунальные: {SelectedTradingPoint.Utilities:C}\n" +
                         $"Прилавки: {SelectedTradingPoint.Counters}\n" +
                         $"Залы: {SelectedTradingPoint.HallsCount}";

            MessageBox.Show(details, "Подробная информация",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}