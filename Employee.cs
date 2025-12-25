using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace OrderManagementWPF.Models
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string FullName { get; set; }

        [StringLength(100)]
        public string Position { get; set; }      // Должность

        public DateTime HireDate { get; set; }
        public decimal Salary { get; set; }       // Зарплата в месяц

        // Внешний ключ
        public int TradingPointId { get; set; }
        public virtual TradingPoint TradingPoint { get; set; }

        // Навигационные свойства
        public virtual ICollection<Sale> Sales { get; set; }

        public Employee()
        {
            Sales = new List<Sale>();
        }
    }
}