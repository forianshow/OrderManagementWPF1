using System.Collections.Generic;

namespace OrderManagementWPF.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public string Unit { get; set; }
        public decimal PurchasePrice { get; set; }
        public decimal MinStockLevel { get; set; }
        public decimal CurrentStock { get; set; }

        public virtual ICollection<Sale> Sales { get; set; }

        public Product()
        {
            Sales = new List<Sale>();
        }
    }
}