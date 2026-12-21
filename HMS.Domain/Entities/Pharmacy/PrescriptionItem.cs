using HMS.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMS.Domain.Entities.Pharmacy
{
    public class PrescriptionItem : BaseEntity
    {
        public Guid PrescriptionId { get; set; }

        public Prescription Prescription { get; set; } = null!;

        public Guid MedicationId { get; set; }

        public Medication Medication { get; set; } = null!;

        /// <summary>e.g. "1 tablet".</summary>
        public string Dosage { get; set; } = string.Empty;

        /// <summary>e.g. "Twice daily".</summary>
        public string Frequency { get; set; } = string.Empty;

        public int DurationInDays { get; set; }

        public int Quantity { get; set; }

        public int QuantityDispensed { get; set; }

        public string? Instructions { get; set; }
    }
}
