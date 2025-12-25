using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace OrderManagementWPF.Models
{
    public class Customer
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string FullName { get; set; }

        [StringLength(20)]
        public string Phone { get; set; }

        [StringLength(100)]
        [EmailAddress]
        public string Email { get; set; }

        public DateTime RegistrationDate { get; set; }
        public decimal TotalPurchasesAmount { get; set; } // Общая сумма покупок

        // Дополнительные характеристики
        [StringLength(50)]
        public string CustomerType { get; set; } // Постоянный, VIP, Новый и т.д.

        public DateTime? LastPurchaseDate { get; set; }

        // Навигационные свойства
        public virtual ICollection<Sale> Purchases { get; set; }

        public Customer()
        {
            Purchases = new List<Sale>();
        }
    }
}