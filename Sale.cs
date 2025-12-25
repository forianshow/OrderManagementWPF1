using System;
using System.ComponentModel.DataAnnotations;

namespace OrderManagementWPF.Models
{
    public class Sale
    {
        [Key]
        public int Id { get; set; }

        public DateTime Date { get; set; }

        [Required]
        public int TradingPointId { get; set; }
        public virtual TradingPoint TradingPoint { get; set; }

        [Required]
        public int ProductId { get; set; }
        public virtual Product Product { get; set; }

        public decimal Quantity { get; set; }
        public decimal Price { get; set; }        // Цена продажи
        public decimal TotalAmount => Quantity * Price;

        // Кто продал
        public int EmployeeId { get; set; }
        public virtual Employee Employee { get; set; }

        // Кто купил (только для универмагов и магазинов)
        public int? CustomerId { get; set; }
        public virtual Customer Customer { get; set; }

        // Дополнительная информация
        public string PaymentMethod { get; set; } // Наличные, карта
        public string ReceiptNumber { get; set; } // Номер чека

        public decimal? Discount { get; set; }    // Скидка
        public decimal? FinalAmount => TotalAmount - (Discount ?? 0);

        // Для аналитики
        public bool IsReturn { get; set; } = false; // Возврат товара
        public int? OriginalSaleId { get; set; }  // Для связи с оригинальной продажей при возврате
    }
}