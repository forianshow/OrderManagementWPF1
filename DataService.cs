using Microsoft.EntityFrameworkCore;
using OrderManagementWPF.Data;
using OrderManagementWPF.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace OrderManagementWPF.Services
{
    public class DataService
    {
        private readonly AppDbContext _context;

        public DataService(AppDbContext context)
        {
            _context = context;
        }

        // Торговые точки
        public List<TradingPoint> GetTradingPoints()
        {
            return _context.TradingPoints
                .Include(tp => tp.Employees)
                .Include(tp => tp.Sections)
                .Include(tp => tp.Halls)
                .ToList();
        }

        public TradingPoint GetTradingPointById(int id)
        {
            return _context.TradingPoints
                .Include(tp => tp.Employees)
                .Include(tp => tp.Sections)
                .Include(tp => tp.Halls)
                .FirstOrDefault(tp => tp.Id == id);
        }

        public void AddTradingPoint(TradingPoint tradingPoint)
        {
            _context.TradingPoints.Add(tradingPoint);
            _context.SaveChanges();
        }

        public void UpdateTradingPoint(TradingPoint tradingPoint)
        {
            _context.TradingPoints.Update(tradingPoint);
            _context.SaveChanges();
        }

        public void DeleteTradingPoint(int id)
        {
            var tradingPoint = _context.TradingPoints.Find(id);
            if (tradingPoint != null)
            {
                _context.TradingPoints.Remove(tradingPoint);
                _context.SaveChanges();
            }
        }

        // Сотрудники
        public List<Employee> GetEmployees()
        {
            return _context.Employees
                .Include(e => e.TradingPoint)
                .ToList();
        }

        public int GetActiveEmployeeCount()
        {
            return _context.Employees.Count();
        }

        // Поставщики
        public List<Supplier> GetActiveSuppliers()
        {
            return _context.Suppliers
                .Where(s => s.IsActive)
                .ToList();
        }

        // Товары
        public List<Product> GetProducts()
        {
            return _context.Products.ToList();
        }

        // Покупатели
        public List<Customer> GetCustomers()
        {
            return _context.Customers.ToList();
        }

        public int GetCustomerCount()
        {
            return _context.Customers.Count();
        }

        // Продажи
        public List<Sale> GetRecentSales(int count)
        {
            return _context.Sales
                .Include(s => s.TradingPoint)
                .Include(s => s.Product)
                .Include(s => s.Employee)
                .Include(s => s.Customer)
                .OrderByDescending(s => s.Date)
                .Take(count)
                .ToList();
        }

        public List<Sale> GetSalesByPeriod(DateTime startDate, DateTime endDate)
        {
            return _context.Sales
                .Include(s => s.TradingPoint)
                .Include(s => s.Product)
                .Include(s => s.Employee)
                .Include(s => s.Customer)
                .Where(s => s.Date >= startDate && s.Date <= endDate && !s.IsReturn)
                .ToList();
        }

        public void AddSale(Sale sale)
        {
            _context.Sales.Add(sale);

            // Обновляем общую сумму покупок у покупателя
            if (sale.CustomerId.HasValue)
            {
                var customer = _context.Customers.Find(sale.CustomerId.Value);
                if (customer != null)
                {
                    customer.TotalPurchasesAmount += sale.TotalAmount;
                    customer.LastPurchaseDate = sale.Date;
                }
            }

            // Обновляем остаток товара
            var product = _context.Products.Find(sale.ProductId);
            if (product != null)
            {
                product.CurrentStock -= sale.Quantity;
            }

            _context.SaveChanges();
        }

        public void DeleteSale(int id)
        {
            var sale = _context.Sales.Find(id);
            if (sale != null)
            {
                _context.Sales.Remove(sale);
                _context.SaveChanges();
            }
        }

        // Заказы
        public List<PurchaseOrder> GetAllOrders()
        {
            return _context.PurchaseOrders
                .Include(po => po.Supplier)
                .Include(po => po.Deliveries)
                .ToList();
        }

        public List<PurchaseOrder> GetPendingOrders()
        {
            return _context.PurchaseOrders
                .Where(po => po.Status == OrderStatus.InProgress ||
                            po.Status == OrderStatus.Confirmed ||
                            po.Status == OrderStatus.Shipped)
                .ToList();
        }

        public void AddPurchaseOrder(PurchaseOrder order)
        {
            _context.PurchaseOrders.Add(order);
            _context.SaveChanges();
        }

        public void UpdatePurchaseOrder(PurchaseOrder order)
        {
            _context.PurchaseOrders.Update(order);
            _context.SaveChanges();
        }

        public void DeletePurchaseOrder(int id)
        {
            var order = _context.PurchaseOrders.Find(id);
            if (order != null)
            {
                _context.PurchaseOrders.Remove(order);
                _context.SaveChanges();
            }
        }

        // Заявки
        public List<Request> GetPendingRequests()
        {
            return _context.Requests
                .Include(r => r.TradingPoint)
                .Include(r => r.Product)
                .Where(r => r.Status == RequestStatus.New ||
                           r.Status == RequestStatus.Processing)
                .ToList();
        }

        public void UpdateRequest(Request request)
        {
            _context.Requests.Update(request);
            _context.SaveChanges();
        }

        // Поставки
        public void AddDelivery(Delivery delivery)
        {
            _context.Deliveries.Add(delivery);

            // Обновляем остаток товара
            var product = _context.Products.Find(delivery.ProductId);
            if (product != null)
            {
                product.CurrentStock += delivery.Quantity;
            }

            _context.SaveChanges();
        }

        // Изменения цен
        public void AddPriceChange(PriceChange priceChange)
        {
            _context.PriceChanges.Add(priceChange);
            _context.SaveChanges();
        }

        // Перемещения товаров
        public void AddTransfer(Transfer transfer)
        {
            _context.Transfers.Add(transfer);

            // Обновляем остатки на торговых точках
            var product = _context.Products.Find(transfer.ProductId);
            // В реальной системе здесь была бы сложная логика обновления остатков

            _context.SaveChanges();
        }

        // Статистика
        public decimal GetTotalSales(DateTime startDate, DateTime endDate)
        {
            return _context.Sales
                .Where(s => s.Date >= startDate && s.Date <= endDate && !s.IsReturn)
                .Sum(s => s.TotalAmount);
        }

        public int GetTransactionCount(DateTime startDate, DateTime endDate)
        {
            return _context.Sales
                .Count(s => s.Date >= startDate && s.Date <= endDate && !s.IsReturn);
        }
    }
}