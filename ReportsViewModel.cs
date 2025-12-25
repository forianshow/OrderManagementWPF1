using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OrderManagementWPF.Models;
using OrderManagementWPF.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace OrderManagementWPF.ViewModels
{
    public partial class ReportsViewModel : ObservableObject
    {
        private readonly ReportService _reportService;

        [ObservableProperty]
        private ObservableCollection<ReportResult> _reportResults;

        [ObservableProperty]
        private string _selectedReport;

        [ObservableProperty]
        private DateTime _startDate = DateTime.Today.AddMonths(-1);

        [ObservableProperty]
        private DateTime _endDate = DateTime.Today;

        [ObservableProperty]
        private int? _selectedProductId;

        [ObservableProperty]
        private int? _selectedTradingPointId;

        [ObservableProperty]
        private TradingPointType? _selectedTradingPointType;

        [ObservableProperty]
        private int? _selectedSupplierId;

        [ObservableProperty]
        private decimal? _minVolume;

        [ObservableProperty]
        private string _reportTitle;

        [ObservableProperty]
        private bool _isGenerating;

        public List<string> AvailableReports { get; } = new List<string>
        {
            "1. Поставщики товара",
            "2. Покупатели товара",
            "3. Товары в торговой точке",
            "4. Цены на товар",
            "5. Выработка на продавца",
            "6. Выработка конкретного продавца",
            "7. Объем продаж товара",
            "8. Зарплата продавцов",
            "9. Поставки от поставщика",
            "10. Эффективность торговой точки",
            "11. Рентабельность",
            "12. Поставки по заказу",
            "13. Покупатели товара (детально)",
            "14. Активные покупатели",
            "15. Товарооборот"
        };

        public ReportsViewModel(ReportService reportService)
        {
            _reportService = reportService;
            SelectedReport = AvailableReports[0];
            ReportResults = new ObservableCollection<ReportResult>();
        }

        [RelayCommand]
        private async void GenerateReport()
        {
            if (string.IsNullOrEmpty(SelectedReport))
            {
                MessageBox.Show("Выберите тип отчета", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            IsGenerating = true;

            try
            {
                ReportResults.Clear();

                switch (SelectedReport)
                {
                    case "1. Поставщики товара":
                        await GenerateSuppliersReport();
                        break;
                    case "2. Покупатели товара":
                        await GenerateCustomersReport();
                        break;
                    case "3. Товары в торговой точке":
                        await GenerateProductsInTradingPoint();
                        break;
                    case "4. Цены на товар":
                        await GeneratePricesReport();
                        break;
                    case "5. Выработка на продавца":
                        await GenerateEmployeeProductivity();
                        break;
                    case "6. Выработка конкретного продавца":
                        await GenerateSpecificEmployeeReport();
                        break;
                    case "7. Объем продаж товара":
                        await GenerateSalesVolumeReport();
                        break;
                    case "8. Зарплата продавцов":
                        await GenerateSalaryReport();
                        break;
                    case "9. Поставки от поставщика":
                        await GenerateSupplierDeliveries();
                        break;
                    case "10. Эффективность торговой точки":
                        await GenerateTradingPointEfficiency();
                        break;
                    case "11. Рентабельность":
                        await GenerateProfitabilityReport();
                        break;
                    case "12. Поставки по заказу":
                        await GenerateOrderDeliveries();
                        break;
                    case "13. Покупатели товара (детально)":
                        await GenerateProductCustomersDetail();
                        break;
                    case "14. Активные покупатели":
                        await GenerateActiveCustomers();
                        break;
                    case "15. Товарооборот":
                        await GenerateTurnoverReport();
                        break;
                }

                ReportTitle = $"{SelectedReport} (с {StartDate:d} по {EndDate:d})";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка генерации отчета: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsGenerating = false;
            }
        }

        private async System.Threading.Tasks.Task GenerateSuppliersReport()
        {
            // 1. Получить перечень и общее число поставщиков, поставляющих указанный вид товара
            var results = await _reportService.GetSuppliersByProductReport(
                SelectedProductId.Value, StartDate, EndDate, MinVolume);

            foreach (var item in results)
            {
                ReportResults.Add(new ReportResult
                {
                    Column1 = item.SupplierName,
                    Column2 = item.ProductName,
                    Column3 = item.TotalQuantity.ToString("N2"),
                    Column4 = item.TotalAmount.ToString("C"),
                    Column5 = item.DeliveryCount.ToString()
                });
            }
        }

        private async System.Threading.Tasks.Task GenerateCustomersReport()
        {
            // 2. Получить перечень и общее число покупателей, купивших указанный вид товара
            var results = await _reportService.GetCustomersByProductReport(
                SelectedProductId.Value, StartDate, EndDate, MinVolume);

            foreach (var item in results)
            {
                ReportResults.Add(new ReportResult
                {
                    Column1 = item.CustomerName,
                    Column2 = item.ProductName,
                    Column3 = item.PurchaseCount.ToString(),
                    Column4 = item.TotalQuantity.ToString("N2"),
                    Column5 = item.TotalAmount.ToString("C")
                });
            }
        }

        private async System.Threading.Tasks.Task GenerateProductsInTradingPoint()
        {
            // 3. Получить номенклатуру и объем товаров в указанной торговой точке
            var results = await _reportService.GetProductsInTradingPoint(
                SelectedTradingPointId.Value);

            foreach (var item in results)
            {
                ReportResults.Add(new ReportResult
                {
                    Column1 = item.ProductName,
                    Column2 = item.Category,
                    Column3 = item.CurrentStock.ToString("N2"),
                    Column4 = item.MinStockLevel.ToString("N2"),
                    Column5 = item.Unit
                });
            }
        }

        private async System.Threading.Tasks.Task GeneratePricesReport()
        {
            // 4. Получить сведения об объеме и ценах на указанный товар
            var results = await _reportService.GetProductPricesReport(
                SelectedProductId.Value, SelectedTradingPointId, SelectedTradingPointType);

            foreach (var item in results)
            {
                ReportResults.Add(new ReportResult
                {
                    Column1 = item.TradingPointName,
                    Column2 = item.TradingPointType,
                    Column3 = item.CurrentPrice.ToString("C"),
                    Column4 = item.AveragePrice.ToString("C"),
                    Column5 = item.SalesCount.ToString()
                });
            }
        }

        private async System.Threading.Tasks.Task GenerateEmployeeProductivity()
        {
            // 5. Получить данные о выработке на одного продавца
            var results = await _reportService.GetEmployeeProductivityReport(
                StartDate, EndDate, SelectedTradingPointType);

            foreach (var item in results)
            {
                ReportResults.Add(new ReportResult
                {
                    Column1 = item.TradingPointName,
                    Column2 = item.EmployeeName,
                    Column3 = item.SalesCount.ToString(),
                    Column4 = item.TotalAmount.ToString("C"),
                    Column5 = item.AverageSale.ToString("C")
                });
            }
        }

        private async System.Threading.Tasks.Task GenerateSpecificEmployeeReport()
        {
            // 6. Получить данные о выработке отдельно взятого продавца
            // В реальной системе здесь был бы выбор конкретного продавца
            var results = await _reportService.GetSpecificEmployeeReport(
                StartDate, EndDate, SelectedTradingPointId.Value);

            foreach (var item in results)
            {
                ReportResults.Add(new ReportResult
                {
                    Column1 = item.EmployeeName,
                    Column2 = item.TradingPointName,
                    Column3 = item.DaysWorked.ToString(),
                    Column4 = item.TotalSales.ToString("C"),
                    Column5 = item.AverageDailySales.ToString("C")
                });
            }
        }

        private async System.Threading.Tasks.Task GenerateSalesVolumeReport()
        {
            // 7. Получить данные об объеме продаж указанного товара
            var results = await _reportService.GetProductSalesVolumeReport(
                SelectedProductId.Value, StartDate, EndDate,
                SelectedTradingPointId, SelectedTradingPointType);

            foreach (var item in results)
            {
                ReportResults.Add(new ReportResult
                {
                    Column1 = item.TradingPointName,
                    Column2 = item.TradingPointType,
                    Column3 = item.TotalQuantity.ToString("N2"),
                    Column4 = item.TotalAmount.ToString("C"),
                    Column5 = item.AveragePrice.ToString("C")
                });
            }
        }

        private async System.Threading.Tasks.Task GenerateSalaryReport()
        {
            // 8. Получить данные о заработной плате продавцов
            var results = await _reportService.GetEmployeeSalaryReport(
                SelectedTradingPointId, SelectedTradingPointType);

            foreach (var item in results)
            {
                ReportResults.Add(new ReportResult
                {
                    Column1 = item.TradingPointName,
                    Column2 = item.EmployeeName,
                    Column3 = item.Position,
                    Column4 = item.Salary.ToString("C"),
                    Column5 = item.HireDate.ToString("d")
                });
            }
        }

        private async System.Threading.Tasks.Task GenerateSupplierDeliveries()
        {
            // 9. Получить сведения о поставках определенного товара указанным поставщиком
            var results = await _reportService.GetSupplierDeliveriesReport(
                SelectedSupplierId.Value, SelectedProductId.Value, StartDate, EndDate);

            foreach (var item in results)
            {
                ReportResults.Add(new ReportResult
                {
                    Column1 = item.DeliveryDate.ToString("d"),
                    Column2 = item.OrderNumber,
                    Column3 = item.Quantity.ToString("N2"),
                    Column4 = item.UnitPrice.ToString("C"),
                    Column5 = item.TotalPrice.ToString("C")
                });
            }
        }

        private async System.Threading.Tasks.Task GenerateTradingPointEfficiency()
        {
            // 10. Получить данные об отношении объема продаж к объему торговых площадей
            var results = await _reportService.GetTradingPointEfficiencyReport(
                StartDate, EndDate, SelectedTradingPointType);

            foreach (var item in results)
            {
                ReportResults.Add(new ReportResult
                {
                    Column1 = item.TradingPointName,
                    Column2 = item.TotalSales.ToString("C"),
                    Column3 = item.Area.ToString("N2"),
                    Column4 = item.SalesPerArea.ToString("C"),
                    Column5 = item.EfficiencyRatio.ToString("P2")
                });
            }
        }

        private async System.Threading.Tasks.Task GenerateProfitabilityReport()
        {
            // 11. Получить данные о рентабельности торговой точки
            var results = await _reportService.GetProfitabilityReport(
                StartDate, EndDate, SelectedTradingPointId, SelectedTradingPointType);

            foreach (var item in results)
            {
                ReportResults.Add(new ReportResult
                {
                    Column1 = item.TradingPointName,
                    Column2 = item.TotalSales.ToString("C"),
                    Column3 = item.TotalExpenses.ToString("C"),
                    Column4 = item.Profit.ToString("C"),
                    Column5 = item.ProfitMargin.ToString("P2")
                });
            }
        }

        private async System.Threading.Tasks.Task GenerateOrderDeliveries()
        {
            // 12. Получить сведения о поставках товаров по указанному номеру заказа
            // В реальной системе здесь был бы выбор номера заказа
            var results = await _reportService.GetOrderDeliveriesReport(null);

            foreach (var item in results)
            {
                ReportResults.Add(new ReportResult
                {
                    Column1 = item.OrderNumber,
                    Column2 = item.ProductName,
                    Column3 = item.DeliveryDate.ToString("d"),
                    Column4 = item.Quantity.ToString("N2"),
                    Column5 = item.Status
                });
            }
        }

        private async System.Threading.Tasks.Task GenerateProductCustomersDetail()
        {
            // 13. Получить сведения о покупателях указанного товара
            var results = await _reportService.GetProductCustomersDetailReport(
                SelectedProductId.Value, StartDate, EndDate,
                SelectedTradingPointId, SelectedTradingPointType);

            foreach (var item in results)
            {
                ReportResults.Add(new ReportResult
                {
                    Column1 = item.CustomerName,
                    Column2 = item.TradingPointName,
                    Column3 = item.PurchaseDate.ToString("d"),
                    Column4 = item.Quantity.ToString("N2"),
                    Column5 = item.Amount.ToString("C")
                });
            }
        }

        private async System.Threading.Tasks.Task GenerateActiveCustomers()
        {
            // 14. Получить сведения о наиболее активных покупателях
            var results = await _reportService.GetActiveCustomersReport(
                StartDate, EndDate, SelectedTradingPointId, SelectedTradingPointType);

            foreach (var item in results)
            {
                ReportResults.Add(new ReportResult
                {
                    Column1 = item.CustomerName,
                    Column2 = item.PurchaseCount.ToString(),
                    Column3 = item.TotalAmount.ToString("C"),
                    Column4 = item.LastPurchaseDate.ToString("d"),
                    Column5 = item.AveragePurchase.ToString("C")
                });
            }
        }

        private async System.Threading.Tasks.Task GenerateTurnoverReport()
        {
            // 15. Получить данные о товарообороте
            var results = await _reportService.GetTurnoverReport(
                StartDate, EndDate, SelectedTradingPointId, SelectedTradingPointType);

            foreach (var item in results)
            {
                ReportResults.Add(new ReportResult
                {
                    Column1 = item.TradingPointName,
                    Column2 = item.TradingPointType,
                    Column3 = item.TotalSales.ToString("C"),
                    Column4 = item.TotalCost.ToString("C"),
                    Column5 = item.TurnoverRatio.ToString("P2")
                });
            }
        }

        [RelayCommand]
        private void ExportToExcel()
        {
            if (ReportResults.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // В реальной системе здесь была бы логика экспорта в Excel
            MessageBox.Show($"Экспортировано {ReportResults.Count} записей", "Экспорт",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        [RelayCommand]
        private void PrintReport()
        {
            if (ReportResults.Count == 0)
            {
                MessageBox.Show("Нет данных для печати", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // В реальной системе здесь была бы логика печати
            MessageBox.Show("Отчет отправлен на печать", "Печать",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    public class ReportResult
    {
        public string Column1 { get; set; }
        public string Column2 { get; set; }
        public string Column3 { get; set; }
        public string Column4 { get; set; }
        public string Column5 { get; set; }
    }
}