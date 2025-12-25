using System;
using System.ComponentModel.DataAnnotations;

namespace OrderManagementWPF.Models
{
    public class PriceChange
    {
        [Key]
        public int Id { get; set; }

        public DateTime ChangeDate { get; set; }

        public int ProductId { get; set; }
        public virtual Product Product { get; set; }

        public int TradingPointId { get; set; }
        public virtual TradingPoint TradingPoint { get; set; }

        public decimal OldPrice { get; set; }
        public decimal NewPrice { get; set; }

        public string Reason { get; set; }        // Причина изменения цены

        public string ChangedBy { get; set; }     // Кто изменил цену

        public bool IsActive { get; set; } = true;

        // Для аналитики
        public decimal PercentageChange => OldPrice > 0 ?
            ((NewPrice - OldPrice) / OldPrice) * 100 : 0;
    }
}