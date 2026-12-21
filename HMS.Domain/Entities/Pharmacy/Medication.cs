using HMS.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMS.Domain.Entities.Pharmacy
{
    public class Medication : BaseEntity
    {
        public string Name { get; set; } = string.Empty;

        public string GenericName { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        /// <summary>Tablet, Capsule, Syrup, Injection, etc.</summary>
        public string DosageForm { get; set; } = string.Empty;

        /// <summary>e.g. "500mg".</summary>
        public string Strength { get; set; } = string.Empty;

        public int QuantityInStock { get; set; }

        public int ReorderLevel { get; set; }

        public decimal UnitPrice { get; set; }

        public DateTime? ExpiryDate { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<PrescriptionItem> PrescriptionItems { get; set; } = new List<PrescriptionItem>();
    }
}
