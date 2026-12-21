using HMS.Domain.Common;
using HMS.Domain.Entities.Billing;
using HMS.Domain.Entities.Medical;
using HMS.Domain.Entities.Patients;
using HMS.Domain.Entities.Staff;
using HMS.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace HMS.Domain.Entities.Laboratory
{
    public class LabRequest : BaseEntity
    {
        public string RequestNumber { get; set; } = string.Empty;

        public Guid PatientId { get; set; }

        public Patient Patient { get; set; } = null!;

        public Guid RequestedByDoctorId { get; set; }

        public Doctor RequestedByDoctor { get; set; } = null!;

        public Guid? MedicalRecordId { get; set; }

        public MedicalRecord? MedicalRecord { get; set; }

        /// <summary>e.g. "Full Blood Count", "Malaria Parasite".</summary>
        public string TestName { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public LabPriority Priority { get; set; } = LabPriority.Routine;

        public LabRequestStatus Status { get; set; } = LabRequestStatus.Requested;

        public DateTime RequestedAt { get; set; } = DateTime.UtcNow;

        public DateTime? SampleCollectedAt { get; set; }

        public string? ClinicalNotes { get; set; }

        /// <summary>One request produces one result (1:1).</summary>
        public LabResult? Result { get; set; }

    }
}
