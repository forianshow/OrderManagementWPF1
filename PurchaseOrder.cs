using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace OrderManagementWPF.Models
{
    public enum OrderStatus
    {
        Draft,
        Confirmed,
        InProgress,
        Shipped,
        Delivered,
        Completed,
        Cancelled
    }

    public class PurchaseOrder
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string OrderNumber { get; set; }

        public DateTime OrderDate { get; set; }

        public int SupplierId { get; set; }
        public virtual Supplier Supplier { get; set; }

        // На основе какой заявки создан (может быть несколько)
        public int? RequestId { get; set; }
        public virtual Request Request { get; set; }

        public OrderStatus Status { get; set; }
        public DateTime? ExpectedDeliveryDate { get; set; }
        public DateTime? ActualDeliveryDate { get; set; }

        public decimal TotalAmount { get; set; }
        public string Notes { get; set; }

        // Навигационные свойства
        public virtual ICollection<Delivery> Deliveries { get; set; }

        public PurchaseOrder()
        {
            Deliveries = new List<Delivery>();
        }
    }
}