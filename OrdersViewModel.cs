using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OrderManagementWPF.Models;
using OrderManagementWPF.Services;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace OrderManagementWPF.ViewModels
{
    public partial class OrdersViewModel : ObservableObject
    {
        private readonly DataService _dataService;

        [ObservableProperty]
        private ObservableCollection<PurchaseOrder> _orders;

        [ObservableProperty]
        private ObservableCollection<PurchaseOrder> _filteredOrders;

        [ObservableProperty]
        private ObservableCollection<Supplier> _suppliers;

        [ObservableProperty]
        private ObservableCollection<Request> _pendingRequests;

        [ObservableProperty]
        private PurchaseOrder _selectedOrder;

        [ObservableProperty]
        private Request _selectedRequest;

        [ObservableProperty]
        private OrderStatus? _selectedStatus;

        [ObservableProperty]
        private DateTime? _startDate;

        [ObservableProperty]
        private DateTime? _endDate;

        [ObservableProperty]
        private PurchaseOrder _newOrder = new PurchaseOrder();

        public OrdersViewModel(DataService dataService)
        {
            _dataService = dataService;
            LoadData();
        }

        private void LoadData()
        {
            Orders = new ObservableCollection<PurchaseOrder>(
                _dataService.GetAllOrders());
            FilteredOrders = new ObservableCollection<PurchaseOrder>(Orders);

            Suppliers = new ObservableCollection<Supplier>(
                _dataService.GetActiveSuppliers());

            PendingRequests = new ObservableCollection<Request>(
                _dataService.GetPendingRequests());

            // Инициализация нового заказа
            NewOrder.OrderDate = DateTime.Today;
            NewOrder.Status = OrderStatus.Draft;
            if (Suppliers.Count > 0) NewOrder.SupplierId = Suppliers[0].Id;
        }

        partial void OnSelectedStatusChanged(OrderStatus? value)
        {
            FilterOrders();
        }

        partial void OnStartDateChanged(DateTime? value)
        {
            FilterOrders();
        }

        partial void OnEndDateChanged(DateTime? value)
        {
            FilterOrders();
        }

        private void FilterOrders()
        {
            var query = Orders.AsEnumerable();

            if (SelectedStatus.HasValue)
            {
                query = query.Where(o => o.Status == SelectedStatus.Value);
            }

            if (StartDate.HasValue)
            {
                query = query.Where(o => o.OrderDate >= StartDate.Value);
            }

            if (EndDate.HasValue)
            {
                query = query.Where(o => o.OrderDate <= EndDate.Value);
            }

            FilteredOrders = new ObservableCollection<PurchaseOrder>(query);
        }

        [RelayCommand]
        private void CreateOrderFromRequest()
        {
            if (SelectedRequest == null)
            {
                MessageBox.Show("Выберите заявку для создания заказа", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                // Создание заказа на основе заявки
                var newOrder = new PurchaseOrder
                {
                    OrderNumber = $"PO-{DateTime.Now:yyyyMMdd}-{Orders.Count + 1:000}",
                    OrderDate = DateTime.Now,
                    SupplierId = SelectBestSupplier(SelectedRequest.ProductId),
                    RequestId = SelectedRequest.Id,
                    Status = OrderStatus.Draft,
                    ExpectedDeliveryDate = DateTime.Now.AddDays(7),
                    Notes = $"Создан на основе заявки {SelectedRequest.RequestNumber}"
                };

                _dataService.AddPurchaseOrder(newOrder);
                Orders.Add(newOrder);
                FilterOrders();

                // Обновление статуса заявки
                SelectedRequest.Status = RequestStatus.Processing;
                SelectedRequest.ApprovalDate = DateTime.Now;
                _dataService.UpdateRequest(SelectedRequest);

                MessageBox.Show($"Заказ создан: {newOrder.OrderNumber}", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private int SelectBestSupplier(int productId)
        {
            // Логика выбора лучшего поставщика
            // В реальной системе здесь была бы сложная логика
            return Suppliers.FirstOrDefault()?.Id ?? 0;
        }

        [RelayCommand]
        private void AddNewOrder()
        {
            if (NewOrder.SupplierId == 0)
            {
                MessageBox.Show("Выберите поставщика", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                if (string.IsNullOrEmpty(NewOrder.OrderNumber))
                {
                    NewOrder.OrderNumber = $"PO-{DateTime.Now:yyyyMMdd}-{Orders.Count + 1:000}";
                }

                NewOrder.Id = 0;
                _dataService.AddPurchaseOrder(NewOrder);
                Orders.Add(NewOrder);
                FilterOrders();

                // Сброс формы
                NewOrder = new PurchaseOrder
                {
                    OrderDate = DateTime.Today,
                    Status = OrderStatus.Draft
                };

                MessageBox.Show("Заказ добавлен", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        [RelayCommand]
        private void UpdateOrderStatus(OrderStatus newStatus)
        {
            if (SelectedOrder == null) return;

            try
            {
                SelectedOrder.Status = newStatus;

                if (newStatus == OrderStatus.Delivered || newStatus == OrderStatus.Completed)
                {
                    SelectedOrder.ActualDeliveryDate = DateTime.Now;
                }

                _dataService.UpdatePurchaseOrder(SelectedOrder);

                MessageBox.Show($"Статус заказа обновлен: {newStatus}", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        [RelayCommand]
        private void DeleteOrder()
        {
            if (SelectedOrder == null) return;

            if (SelectedOrder.Status != OrderStatus.Draft &&
                SelectedOrder.Status != OrderStatus.Cancelled)
            {
                MessageBox.Show("Можно удалять только черновики и отмененные заказы",
                    "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Удалить заказ {SelectedOrder.OrderNumber}?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    _dataService.DeletePurchaseOrder(SelectedOrder.Id);
                    Orders.Remove(SelectedOrder);
                    FilterOrders();

                    MessageBox.Show("Заказ удален", "Успех",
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
        private void RefreshOrders()
        {
            LoadData();
        }
    }
}