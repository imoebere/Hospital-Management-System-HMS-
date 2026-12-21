using HMS.Domain.Common;
using HMS.Domain.Entities.Staff;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMS.Domain.Entities.Laboratory
{
    public class LabResult : BaseEntity 
    {
        public Guid LabRequestId { get; set; }

        public LabRequest LabRequest { get; set; } = null!;

        public Guid PerformedByTechnicianId { get; set; }

        public LabTechnician PerformedByTechnician { get; set; } = null!;

        public string ResultValue { get; set; } = string.Empty;

        public string? Unit { get; set; }

        /// <summary>e.g. "4.0 to 11.0".</summary>
        public string? ReferenceRange { get; set; }

        public bool IsAbnormal { get; set; }

        public string? Interpretation { get; set; }

        public DateTime ResultDate { get; set; } = DateTime.UtcNow;

        /// <summary>Optional link to an uploaded report (S3 key or URL).</summary>
        public string? AttachmentUrl { get; set; }
    }
}
