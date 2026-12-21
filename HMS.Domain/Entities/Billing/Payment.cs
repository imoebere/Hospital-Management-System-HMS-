using HMS.Domain.Common;
using HMS.Domain.Entities.Staff;
using HMS.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMS.Domain.Entities.Billing
{
    public class Payment : BaseEntity
    {
        public string PaymentReference { get; set; } = string.Empty;

        public Guid InvoiceId { get; set; }

        public Invoice Invoice { get; set; } = null!;

        public decimal Amount { get; set; }

        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;

        public PaymentMethod Method { get; set; }

        public PaymentStatus Status { get; set; } = PaymentStatus.Pending;

        /// <summary>Gateway or bank transaction id (Paystack, Flutterwave, POS slip).</summary>
        public string? TransactionId { get; set; }

        public Guid? ReceivedByAccountantId { get; set; }

        public Accountant? ReceivedByAccountant { get; set; }

        public string? Notes { get; set; }
    }
}
