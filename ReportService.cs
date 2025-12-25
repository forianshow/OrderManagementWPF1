using Microsoft.EntityFrameworkCore;
using OrderManagementWPF.Data;
using OrderManagementWPF.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace OrderManagementWPF.Services
{
    public class ReportService
    {
        private readonly AppDbContext _context;

        public ReportService(AppDbContext context)
        {
            _context = context;
        }

        // 1. Поставщики товара
        public async Task<List<SupplierReport>> GetSuppliersByProductReport(
            int productId, DateTime? startDate, DateTime? endDate, decimal? minVolume)
        {
            var query = _context.Deliveries
                .Include(d => d.PurchaseOrder)
                .ThenInclude(po => po.Supplier)
                .Include(d => d.Product)
                .Where(d => d.ProductId == productId);

            if (startDate.HasValue)
                query = query.Where(d => d.DeliveryDate >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(d => d.DeliveryDate <= endDate.Value);

            var deliveries = await query.ToListAsync();

            var result = deliveries
                .GroupBy(d => d.PurchaseOrder.Supplier)
                .Select(g => new SupplierReport
                {
                    SupplierName = g.Key.Name,
                    ProductName = g.First().Product.Name,
                    TotalQuantity = g.Sum(x => x.Quantity),
                    TotalAmount = g.Sum(x => x.TotalPrice),
                    DeliveryCount = g.Count(),
                    FirstDelivery = g.Min(x => x.DeliveryDate),
                    LastDelivery = g.Max(x => x.DeliveryDate)
                });

            if (minVolume.HasValue)
                result = result.Where(r => r.TotalQuantity >= minVolume.Value);

            return result.OrderByDescending(r => r.TotalAmount).ToList();
        }

        // 2. Покупатели товара
        public async Task<List<CustomerReport>> GetCustomersByProductReport(
            int productId, DateTime? startDate, DateTime? endDate, decimal? minVolume)
        {
            var query = _context.Sales
                .Include(s => s.Customer)
                .Include(s => s.Product)
                .Where(s => s.ProductId == productId && !s.IsReturn && s.CustomerId != null);

            if (startDate.HasValue)
                query = query.Where(s => s.Date >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(s => s.Date <= endDate.Value);

            var sales = await query.ToListAsync();

            var result = sales
                .GroupBy(s => s.Customer)
                .Select(g => new CustomerReport
                {
                    CustomerName = g.Key.FullName,
                    ProductName = g.First().Product.Name,
                    PurchaseCount = g.Count(),
                    TotalQuantity = g.Sum(x => x.Quantity),
                    TotalAmount = g.Sum(x => x.TotalAmount),
                    FirstPurchase = g.Min(x => x.Date),
                    LastPurchase = g.Max(x => x.Date)
                });

            if (minVolume.HasValue)
                result = result.Where(r => r.TotalQuantity >= minVolume.Value);

            return result.OrderByDescending(r => r.TotalAmount).ToList();
        }

        // 3. Товары в торговой точке
        public async Task<List<ProductStockReport>> GetProductsInTradingPoint(int tradingPointId)
        {
            // Получаем текущие остатки из поставок и продаж
            var deliveries = await _context.Deliveries
                .Include(d => d.Product)
                .Where(d => d.TradingPointId == tradingPointId)
                .ToListAsync();

            var sales = await _context.Sales
                .Where(s => s.TradingPointId == tradingPointId && !s.IsReturn)
                .ToListAsync();

            var result = deliveries
                .GroupBy(d => d.Product)
                .Select(g => new ProductStockReport
                {
                    ProductName = g.Key.Name,
                    Category = g.Key.Category,
                    Unit = g.Key.Unit,
                    TotalDelivered = g.Sum(x => x.Quantity),
                    TotalSold = sales.Where(s => s.ProductId == g.Key.Id).Sum(s => s.Quantity),
                    CurrentStock = g.Sum(x => x.Quantity) -
                                  sales.Where(s => s.ProductId == g.Key.Id).Sum(s => s.Quantity),
                    MinStockLevel = g.Key.MinStockLevel
                })
                .Where(r => r.CurrentStock > 0)
                .OrderByDescending(r => r.CurrentStock)
                .ToList();

            return result;
        }

        // 4. Цены на товар
        public async Task<List<ProductPriceReport>> GetProductPricesReport(
            int productId, int? tradingPointId, TradingPointType? pointType)
        {
            var query = _context.Sales
                .Include(s => s.TradingPoint)
                .Include(s => s.Product)
                .Where(s => s.ProductId == productId && !s.IsReturn);

            if (tradingPointId.HasValue)
                query = query.Where(s => s.TradingPointId == tradingPointId.Value);

            if (pointType.HasValue)
                query = query.Where(s => s.TradingPoint.Type == pointType.Value);

            var sales = await query.ToListAsync();

            var result = sales
                .GroupBy(s => s.TradingPoint)
                .Select(g => new ProductPriceReport
                {
                    TradingPointName = g.Key.Name,
                    TradingPointType = g.Key.Type.ToString(),
                    CurrentPrice = g.OrderByDescending(x => x.Date).FirstOrDefault()?.Price ?? 0,
                    AveragePrice = g.Average(x => x.Price),
                    SalesCount = g.Count(),
                    TotalQuantity = g.Sum(x => x.Quantity),
                    TotalAmount = g.Sum(x => x.TotalAmount)
                })
                .OrderByDescending(r => r.TotalAmount)
                .ToList();

            return result;
        }

        // 5. Выработка на продавца
        public async Task<List<EmployeeProductivityReport>> GetEmployeeProductivityReport(
            DateTime startDate, DateTime endDate, TradingPointType? pointType)
        {
            var query = _context.Sales
                .Include(s => s.Employee)
                .ThenInclude(e => e.TradingPoint)
                .Where(s => s.Date >= startDate && s.Date <= endDate && !s.IsReturn);

            if (pointType.HasValue)
                query = query.Where(s => s.Employee.TradingPoint.Type == pointType.Value);

            var sales = await query.ToListAsync();

            var result = sales
                .GroupBy(s => new { s.Employee, s.Employee.TradingPoint })
                .Select(g => new EmployeeProductivityReport
                {
                    TradingPointName = g.Key.TradingPoint.Name,
                    EmployeeName = g.Key.Employee.FullName,
                    SalesCount = g.Count(),
                    TotalAmount = g.Sum(x => x.TotalAmount),
                    AverageSale = g.Average(x => x.TotalAmount),
                    WorkingDays = g.Select(x => x.Date.Date).Distinct().Count()
                })
                .OrderByDescending(r => r.TotalAmount)
                .ToList();

            return result;
        }

        // 6. Выработка конкретного продавца
        public async Task<List<SpecificEmployeeReport>> GetSpecificEmployeeReport(
            DateTime startDate, DateTime endDate, int tradingPointId)
        {
            var sales = await _context.Sales
                .Include(s => s.Employee)
                .Include(s => s.TradingPoint)
                .Where(s => s.TradingPointId == tradingPointId &&
                           s.Date >= startDate && s.Date <= endDate && !s.IsReturn)
                .ToListAsync();

            var result = sales
                .GroupBy(s => s.Employee)
                .Select(g => new SpecificEmployeeReport
                {
                    EmployeeName = g.Key.FullName,
                    TradingPointName = g.First().TradingPoint.Name,
                    DaysWorked = g.Select(x => x.Date.Date).Distinct().Count(),
                    TotalSales = g.Sum(x => x.TotalAmount),
                    AverageDailySales = g.Select(x => x.Date.Date).Distinct().Count() > 0 ?
                        g.Sum(x => x.TotalAmount) / g.Select(x => x.Date.Date).Distinct().Count() : 0,
                    BestDay = g.GroupBy(x => x.Date.Date)
                              .Select(gr => new { Date = gr.Key, Amount = gr.Sum(x => x.TotalAmount) })
                              .OrderByDescending(x => x.Amount)
                              .FirstOrDefault()?.Date
                })
                .OrderByDescending(r => r.TotalSales)
                .ToList();

            return result;
        }

        // 7. Объем продаж товара
        public async Task<List<ProductSalesVolumeReport>> GetProductSalesVolumeReport(
            int productId, DateTime startDate, DateTime endDate,
            int? tradingPointId, TradingPointType? pointType)
        {
            var query = _context.Sales
                .Include(s => s.TradingPoint)
                .Include(s => s.Product)
                .Where(s => s.ProductId == productId &&
                           s.Date >= startDate && s.Date <= endDate && !s.IsReturn);

            if (tradingPointId.HasValue)
                query = query.Where(s => s.TradingPointId == tradingPointId.Value);

            if (pointType.HasValue)
                query = query.Where(s => s.TradingPoint.Type == pointType.Value);

            var sales = await query.ToListAsync();

            var result = sales
                .GroupBy(s => s.TradingPoint)
                .Select(g => new ProductSalesVolumeReport
                {
                    TradingPointName = g.Key.Name,
                    TradingPointType = g.Key.Type.ToString(),
                    TotalQuantity = g.Sum(x => x.Quantity),
                    TotalAmount = g.Sum(x => x.TotalAmount),
                    AveragePrice = g.Average(x => x.Price),
                    SalesCount = g.Count()
                })
                .OrderByDescending(r => r.TotalAmount)
                .ToList();

            return result;
        }

        // 8. Зарплата продавцов
        public async Task<List<EmployeeSalaryReport>> GetEmployeeSalaryReport(
            int? tradingPointId, TradingPointType? pointType)
        {
            var query = _context.Employees
                .Include(e => e.TradingPoint)
                .AsQueryable();

            if (tradingPointId.HasValue)
                query = query.Where(e => e.TradingPointId == tradingPointId.Value);

            if (pointType.HasValue)
                query = query.Where(e => e.TradingPoint.Type == pointType.Value);

            var employees = await query.ToListAsync();

            var result = employees
                .Select(e => new EmployeeSalaryReport
                {
                    TradingPointName = e.TradingPoint.Name,
                    EmployeeName = e.FullName,
                    Position = e.Position,
                    Salary = e.Salary,
                    HireDate = e.HireDate,
                    ExperienceDays = (DateTime.Now - e.HireDate).Days,
                    TradingPointType = e.TradingPoint.Type.ToString()
                })
                .OrderByDescending(r => r.Salary)
                .ToList();

            return result;
        }

        // 9. Поставки от поставщика
        public async Task<List<SupplierDeliveriesReport>> GetSupplierDeliveriesReport(
            int supplierId, int productId, DateTime? startDate, DateTime? endDate)
        {
            var query = _context.Deliveries
                .Include(d => d.PurchaseOrder)
                .ThenInclude(po => po.Supplier)
                .Include(d => d.Product)
                .Where(d => d.PurchaseOrder.SupplierId == supplierId && d.ProductId == productId);

            if (startDate.HasValue)
                query = query.Where(d => d.DeliveryDate >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(d => d.DeliveryDate <= endDate.Value);

            var deliveries = await query.ToListAsync();

            var result = deliveries
                .Select(d => new SupplierDeliveriesReport
                {
                    DeliveryDate = d.DeliveryDate,
                    OrderNumber = d.PurchaseOrder.OrderNumber,
                    ProductName = d.Product.Name,
                    Quantity = d.Quantity,
                    UnitPrice = d.UnitPrice,
                    TotalPrice = d.TotalPrice,
                    TradingPointName = d.TradingPoint.Name
                })
                .OrderByDescending(r => r.DeliveryDate)
                .ToList();

            return result;
        }

        // 10. Эффективность торговой точки
        public async Task<List<TradingPointEfficiencyReport>> GetTradingPointEfficiencyReport(
            DateTime startDate, DateTime endDate, TradingPointType? pointType)
        {
            var tradingPoints = await _context.TradingPoints
                .Where(tp => !pointType.HasValue || tp.Type == pointType.Value)
                .ToListAsync();

            var sales = await _context.Sales
                .Where(s => s.Date >= startDate && s.Date <= endDate && !s.IsReturn)
                .ToListAsync();

            var result = new List<TradingPointEfficiencyReport>();

            foreach (var tp in tradingPoints)
            {
                var tpSales = sales.Where(s => s.TradingPointId == tp.Id).ToList();
                var totalSales = tpSales.Sum(s => s.TotalAmount);

                result.Add(new TradingPointEfficiencyReport
                {
                    TradingPointName = tp.Name,
                    TradingPointType = tp.Type.ToString(),
                    TotalSales = totalSales,
                    Area = tp.Area,
                    HallsCount = tp.HallsCount,
                    Counters = tp.Counters,
                    SalesPerArea = tp.Area > 0 ? totalSales / tp.Area : 0,
                    SalesPerHall = tp.HallsCount > 0 ? totalSales / tp.HallsCount : 0,
                    SalesPerCounter = tp.Counters > 0 ? totalSales / tp.Counters : 0,
                    EfficiencyRatio = CalculateEfficiencyRatio(tp, totalSales)
                });
            }

            return result.OrderByDescending(r => r.EfficiencyRatio).ToList();
        }

        private decimal CalculateEfficiencyRatio(TradingPoint tp, decimal totalSales)
        {
            // Простая формула эффективности
            var baseValue = tp.Area * 1000; // Условная базовая эффективность
            return baseValue > 0 ? totalSales / baseValue : 0;
        }

        // 11. Рентабельность
        public async Task<List<ProfitabilityReport>> GetProfitabilityReport(
            DateTime startDate, DateTime endDate, int? tradingPointId, TradingPointType? pointType)
        {
            var query = _context.TradingPoints.AsQueryable();

            if (tradingPointId.HasValue)
                query = query.Where(tp => tp.Id == tradingPointId.Value);

            if (pointType.HasValue)
                query = query.Where(tp => tp.Type == pointType.Value);

            var tradingPoints = await query.ToListAsync();

            var sales = await _context.Sales
                .Where(s => s.Date >= startDate && s.Date <= endDate && !s.IsReturn)
                .ToListAsync();

            var employees = await _context.Employees.ToListAsync();

            var result = new List<ProfitabilityReport>();

            foreach (var tp in tradingPoints)
            {
                var tpSales = sales.Where(s => s.TradingPointId == tp.Id).ToList();
                var tpEmployees = employees.Where(e => e.TradingPointId == tp.Id).ToList();

                var totalSales = tpSales.Sum(s => s.TotalAmount);
                var totalSalaries = tpEmployees.Sum(e => e.Salary);
                var totalExpenses = totalSalaries + tp.Rent + tp.Utilities;
                var profit = totalSales - totalExpenses;

                result.Add(new ProfitabilityReport
                {
                    TradingPointName = tp.Name,
                    TradingPointType = tp.Type.ToString(),
                    TotalSales = totalSales,
                    TotalExpenses = totalExpenses,
                    Salaries = totalSalaries,
                    Rent = tp.Rent,
                    Utilities = tp.Utilities,
                    Profit = profit,
                    ProfitMargin = totalSales > 0 ? profit / totalSales : 0
                });
            }

            return result.OrderByDescending(r => r.ProfitMargin).ToList();
        }

        // 12. Поставки по заказу
        public async Task<List<OrderDeliveriesReport>> GetOrderDeliveriesReport(string orderNumber)
        {
            var query = _context.Deliveries
                .Include(d => d.PurchaseOrder)
                .Include(d => d.Product)
                .Include(d => d.TradingPoint)
                .AsQueryable();

            if (!string.IsNullOrEmpty(orderNumber))
                query = query.Where(d => d.PurchaseOrder.OrderNumber.Contains(orderNumber));

            var deliveries = await query.ToListAsync();

            var result = deliveries
                .Select(d => new OrderDeliveriesReport
                {
                    OrderNumber = d.PurchaseOrder.OrderNumber,
                    ProductName = d.Product.Name,
                    DeliveryDate = d.DeliveryDate,
                    Quantity = d.Quantity,
                    UnitPrice = d.UnitPrice,
                    TotalPrice = d.TotalPrice,
                    TradingPointName = d.TradingPoint.Name,
                    Status = d.PurchaseOrder.Status.ToString()
                })
                .OrderByDescending(r => r.DeliveryDate)
                .ToList();

            return result;
        }

        // 13. Покупатели товара (детально)
        public async Task<List<ProductCustomersDetailReport>> GetProductCustomersDetailReport(
            int productId, DateTime startDate, DateTime endDate,
            int? tradingPointId, TradingPointType? pointType)
        {
            var query = _context.Sales
                .Include(s => s.Customer)
                .Include(s => s.TradingPoint)
                .Include(s => s.Product)
                .Where(s => s.ProductId == productId &&
                           s.Date >= startDate && s.Date <= endDate &&
                           !s.IsReturn && s.CustomerId != null);

            if (tradingPointId.HasValue)
                query = query.Where(s => s.TradingPointId == tradingPointId.Value);

            if (pointType.HasValue)
                query = query.Where(s => s.TradingPoint.Type == pointType.Value);

            var sales = await query.ToListAsync();

            var result = sales
                .Select(s => new ProductCustomersDetailReport
                {
                    CustomerName = s.Customer.FullName,
                    TradingPointName = s.TradingPoint.Name,
                    PurchaseDate = s.Date,
                    Quantity = s.Quantity,
                    Price = s.Price,
                    Amount = s.TotalAmount,
                    EmployeeName = s.Employee.FullName
                })
                .OrderByDescending(r => r.PurchaseDate)
                .ToList();

            return result;
        }

        // 14. Активные покупатели
        public async Task<List<ActiveCustomersReport>> GetActiveCustomersReport(
            DateTime startDate, DateTime endDate, int? tradingPointId, TradingPointType? pointType)
        {
            var query = _context.Sales
                .Include(s => s.Customer)
                .Include(s => s.TradingPoint)
                .Where(s => s.Date >= startDate && s.Date <= endDate &&
                           !s.IsReturn && s.CustomerId != null);

            if (tradingPointId.HasValue)
                query = query.Where(s => s.TradingPointId == tradingPointId.Value);

            if (pointType.HasValue)
                query = query.Where(s => s.TradingPoint.Type == pointType.Value);

            var sales = await query.ToListAsync();

            var result = sales
                .GroupBy(s => s.Customer)
                .Select(g => new ActiveCustomersReport
                {
                    CustomerName = g.Key.FullName,
                    PurchaseCount = g.Count(),
                    TotalAmount = g.Sum(x => x.TotalAmount),
                    LastPurchaseDate = g.Max(x => x.Date),
                    AveragePurchase = g.Average(x => x.TotalAmount),
                    FavoriteTradingPoint = g.GroupBy(x => x.TradingPoint)
                                           .OrderByDescending(gr => gr.Count())
                                           .FirstOrDefault()?.Key.Name
                })
                .OrderByDescending(r => r.TotalAmount)
                .Take(50) // Топ-50 активных покупателей
                .ToList();

            return result;
        }

        // 15. Товарооборот
        public async Task<List<TurnoverReport>> GetTurnoverReport(
            DateTime startDate, DateTime endDate, int? tradingPointId, TradingPointType? pointType)
        {
            var query = _context.TradingPoints.AsQueryable();

            if (tradingPointId.HasValue)
                query = query.Where(tp => tp.Id == tradingPointId.Value);

            if (pointType.HasValue)
                query = query.Where(tp => tp.Type == pointType.Value);

            var tradingPoints = await query.ToListAsync();

            var sales = await _context.Sales
                .Where(s => s.Date >= startDate && s.Date <= endDate && !s.IsReturn)
                .ToListAsync();

            var deliveries = await _context.Deliveries
                .Where(d => d.DeliveryDate >= startDate && d.DeliveryDate <= endDate)
                .ToListAsync();

            var result = new List<TurnoverReport>();

            foreach (var tp in tradingPoints)
            {
                var tpSales = sales.Where(s => s.TradingPointId == tp.Id).ToList();
                var tpDeliveries = deliveries.Where(d => d.TradingPointId == tp.Id).ToList();

                var totalSales = tpSales.Sum(s => s.TotalAmount);
                var totalCost = tpDeliveries.Sum(d => d.TotalPrice);
                var turnover = totalSales - totalCost;

                result.Add(new TurnoverReport
                {
                    TradingPointName = tp.Name,
                    TradingPointType = tp.Type.ToString(),
                    TotalSales = totalSales,
                    TotalCost = totalCost,
                    Turnover = turnover,
                    TurnoverRatio = totalCost > 0 ? totalSales / totalCost : 0,
                    SalesCount = tpSales.Count,
                    DeliveryCount = tpDeliveries.Count
                });
            }

            return result.OrderByDescending(r => r.Turnover).ToList();
        }

        // Вспомогательные методы
        public List<Sale> GetSalesByPeriod(DateTime startDate, DateTime endDate)
        {
            return _context.Sales
                .Where(s => s.Date >= startDate && s.Date <= endDate && !s.IsReturn)
                .ToList();
        }
    }

    // Классы отчетов
    public class SupplierReport
    {
        public string SupplierName { get; set; }
        public string ProductName { get; set; }
        public decimal TotalQuantity { get; set; }
        public decimal TotalAmount { get; set; }
        public int DeliveryCount { get; set; }
        public DateTime? FirstDelivery { get; set; }
        public DateTime? LastDelivery { get; set; }
    }

    public class CustomerReport
    {
        public string CustomerName { get; set; }
        public string ProductName { get; set; }
        public int PurchaseCount { get; set; }
        public decimal TotalQuantity { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime? FirstPurchase { get; set; }
        public DateTime? LastPurchase { get; set; }
    }

    public class ProductStockReport
    {
        public string ProductName { get; set; }
        public string Category { get; set; }
        public string Unit { get; set; }
        public decimal TotalDelivered { get; set; }
        public decimal TotalSold { get; set; }
        public decimal CurrentStock { get; set; }
        public decimal MinStockLevel { get; set; }
    }

    public class ProductPriceReport
    {
        public string TradingPointName { get; set; }
        public string TradingPointType { get; set; }
        public decimal CurrentPrice { get; set; }
        public decimal AveragePrice { get; set; }
        public int SalesCount { get; set; }
        public decimal TotalQuantity { get; set; }
        public decimal TotalAmount { get; set; }
    }

    public class EmployeeProductivityReport
    {
        public string TradingPointName { get; set; }
        public string EmployeeName { get; set; }
        public int SalesCount { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal AverageSale { get; set; }
        public int WorkingDays { get; set; }
    }

    public class SpecificEmployeeReport
    {
        public string EmployeeName { get; set; }
        public string TradingPointName { get; set; }
        public int DaysWorked { get; set; }
        public decimal TotalSales { get; set; }
        public decimal AverageDailySales { get; set; }
        public DateTime? BestDay { get; set; }
    }

    public class ProductSalesVolumeReport
    {
        public string TradingPointName { get; set; }
        public string TradingPointType { get; set; }
        public decimal TotalQuantity { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal AveragePrice { get; set; }
        public int SalesCount { get; set; }
    }

    public class EmployeeSalaryReport
    {
        public string TradingPointName { get; set; }
        public string EmployeeName { get; set; }
        public string Position { get; set; }
        public decimal Salary { get; set; }
        public DateTime HireDate { get; set; }
        public int ExperienceDays { get; set; }
        public string TradingPointType { get; set; }
    }

    public class SupplierDeliveriesReport
    {
        public DateTime DeliveryDate { get; set; }
        public string OrderNumber { get; set; }
        public string ProductName { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
        public string TradingPointName { get; set; }
    }

    public class TradingPointEfficiencyReport
    {
        public string TradingPointName { get; set; }
        public string TradingPointType { get; set; }
        public decimal TotalSales { get; set; }
        public decimal Area { get; set; }
        public int HallsCount { get; set; }
        public int Counters { get; set; }
        public decimal SalesPerArea { get; set; }
        public decimal SalesPerHall { get; set; }
        public decimal SalesPerCounter { get; set; }
        public decimal EfficiencyRatio { get; set; }
    }

    public class ProfitabilityReport
    {
        public string TradingPointName { get; set; }
        public string TradingPointType { get; set; }
        public decimal TotalSales { get; set; }
        public decimal TotalExpenses { get; set; }
        public decimal Salaries { get; set; }
        public decimal Rent { get; set; }
        public decimal Utilities { get; set; }
        public decimal Profit { get; set; }
        public decimal ProfitMargin { get; set; }
    }

    public class OrderDeliveriesReport
    {
        public string OrderNumber { get; set; }
        public string ProductName { get; set; }
        public DateTime DeliveryDate { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
        public string TradingPointName { get; set; }
        public string Status { get; set; }
    }

    public class ProductCustomersDetailReport
    {
        public string CustomerName { get; set; }
        public string TradingPointName { get; set; }
        public DateTime PurchaseDate { get; set; }
        public decimal Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal Amount { get; set; }
        public string EmployeeName { get; set; }
    }

    public class ActiveCustomersReport
    {
        public string CustomerName { get; set; }
        public int PurchaseCount { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime LastPurchaseDate { get; set; }
        public decimal AveragePurchase { get; set; }
        public string FavoriteTradingPoint { get; set; }
    }

    public class TurnoverReport
    {
        public string TradingPointName { get; set; }
        public string TradingPointType { get; set; }
        public decimal TotalSales { get; set; }
        public decimal TotalCost { get; set; }
        public decimal Turnover { get; set; }
        public decimal TurnoverRatio { get; set; }
        public int SalesCount { get; set; }
        public int DeliveryCount { get; set; }
    }
}