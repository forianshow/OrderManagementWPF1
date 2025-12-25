using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace OrderManagementWPF.Models
{
    public class Supplier
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Name { get; set; }

        [StringLength(150)]
        public string ContactPerson { get; set; }

        [StringLength(20)]
        public string Phone { get; set; }

        [StringLength(100)]
        [EmailAddress]
        public string Email { get; set; }

        [StringLength(500)]
        public string Address { get; set; }

        public DateTime? CooperationStartDate { get; set; }
        public DateTime? CooperationEndDate { get; set; }
        public bool IsActive { get; set; } = true;

        // Навигационные свойства
        public virtual ICollection<PurchaseOrder> PurchaseOrders { get; set; }

        public Supplier()
        {
            PurchaseOrders = new List<PurchaseOrder>();
        }
    }
}