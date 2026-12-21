using HMS.Domain.Common;
using HMS.Domain.Entities.Patients;
using HMS.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMS.Domain.Entities.Billing
{
    public class Invoice : BaseEntity
    {
        public string InvoiceNumber { get; set; } = string.Empty;

        public Guid PatientId { get; set; }

        public Patient Patient { get; set; } = null!;

        public Guid? AdmissionId { get; set; }

        public Admission? Admission { get; set; }

        public DateTime IssueDate { get; set; } = DateTime.UtcNow;

        public DateTime? DueDate { get; set; }

        public decimal SubTotal { get; set; }

        public decimal DiscountAmount { get; set; }

        public decimal TaxAmount { get; set; }

        public decimal TotalAmount { get; set; }

        public decimal AmountPaid { get; set; }

        /// <summary>Computed, not stored (no setter, so EF Core ignores it).</summary>
        public decimal Balance => TotalAmount - AmountPaid;

        public InvoiceStatus Status { get; set; } = InvoiceStatus.Draft;

        public string? Notes { get; set; }

        public ICollection<InvoiceItem> Items { get; set; } = new List<InvoiceItem>();

        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}
