using HMS.Domain.Common;
using HMS.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMS.Domain.Entities.Medical
{
    public class Diagnosis : BaseEntity
    {
        public Guid MedicalRecordId { get; set; }

        public MedicalRecord MedicalRecord { get; set; } = null!;

        /// <summary>ICD 10 code, e.g. "B54" (malaria, unspecified).</summary>
        public string Code { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public DiagnosisType Type { get; set; } = DiagnosisType.Primary;

        public string? Notes { get; set; }
    }
}
