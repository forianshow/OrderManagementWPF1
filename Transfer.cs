using System;
using System.ComponentModel.DataAnnotations;

namespace OrderManagementWPF.Models
{
    public class Transfer
    {
        [Key]
        public int Id { get; set; }

        public DateTime TransferDate { get; set; }

        public int ProductId { get; set; }
        public virtual Product Product { get; set; }

        public int FromTradingPointId { get; set; }
        public virtual TradingPoint FromTradingPoint { get; set; }

        public int ToTradingPointId { get; set; }
        public virtual TradingPoint ToTradingPoint { get; set; }

        public decimal Quantity { get; set; }
        public string Reason { get; set; }        // Причина перемещения

        public string ApprovedBy { get; set; }    // Кто утвердил перемещение
        public DateTime? ApprovalDate { get; set; }

        public TransferStatus Status { get; set; }
    }

    public enum TransferStatus
    {
        Requested,
        Approved,
        Rejected,
        InTransit,
        Completed,
        Cancelled
    }
}