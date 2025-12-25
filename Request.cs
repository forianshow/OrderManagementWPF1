using System;
using System.ComponentModel.DataAnnotations;

namespace OrderManagementWPF.Models
{
    public enum RequestStatus
    {
        New,
        Processing,
        Approved,
        Rejected,
        Completed
    }

    public class Request
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string RequestNumber { get; set; }

        public DateTime RequestDate { get; set; }

        // Откуда поступила заявка
        public int TradingPointId { get; set; }
        public virtual TradingPoint TradingPoint { get; set; }

        public int ProductId { get; set; }
        public virtual Product Product { get; set; }

        public decimal RequestedQuantity { get; set; }
        public decimal? ApprovedQuantity { get; set; } // Утвержденное менеджером количество

        public RequestStatus Status { get; set; }
        public string Notes { get; set; }

        public DateTime? ApprovalDate { get; set; }
        public string ApprovedBy { get; set; } // Менеджер, утвердивший заявку
    }
}