using HMS.Domain.Common;
using HMS.Domain.Enums;
using System;


namespace HMS.Domain.Entities.Billing
{
    public class InvoiceItem : BaseEntity
    {
        public Guid InvoiceId { get; set; }

        public Invoice Invoice { get; set; } = null!;

        public InvoiceItemType ItemType { get; set; }

        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// Id of the source record (Appointment, PrescriptionItem, LabRequest, Admission)
        /// so a charge can be traced back. Not a hard FK because it points at different tables.
        /// </summary>
        public Guid? ReferenceId { get; set; }

        public int Quantity { get; set; } = 1;

        public decimal UnitPrice { get; set; }

        public decimal LineTotal => Quantity * UnitPrice;
    }
}
