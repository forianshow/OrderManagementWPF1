using System;
using System.ComponentModel.DataAnnotations;

namespace OrderManagementWPF.Models
{
    public class Delivery
    {
        [Key]
        public int Id { get; set; }

        public DateTime DeliveryDate { get; set; }

        public int PurchaseOrderId { get; set; }
        public virtual PurchaseOrder PurchaseOrder { get; set; }

        public int ProductId { get; set; }
        public virtual Product Product { get; set; }

        // Куда доставлено
        public int TradingPointId { get; set; }
        public virtual TradingPoint TradingPoint { get; set; }

        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice => Quantity * UnitPrice;

        public string BatchNumber { get; set; }   // Номер партии
        public DateTime? ExpiryDate { get; set; } // Срок годности (для продуктов)

        public bool IsDistributed { get; set; } = true; // Распределен по торговой точке
    }
}