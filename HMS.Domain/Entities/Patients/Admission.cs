using HMS.Domain.Common;
using HMS.Domain.Entities.Billing;
using HMS.Domain.Entities.Hospital;
using HMS.Domain.Entities.Staff;
using HMS.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace HMS.Domain.Entities.Patients
{
    public class Admission : BaseEntity
    {
        public string AdmissionNumber { get; set; } = string.Empty;

        public Guid PatientId { get; set; }

        public Patient Patient { get; set; } = null!;

        public Guid BedId { get; set; }

        public Bed Bed { get; set; } = null!;

        public Guid AdmittingDoctorId { get; set; }

        public Doctor AdmittingDoctor { get; set; } = null!;

        public DateTime AdmissionDate { get; set; }

        public DateTime? DischargeDate { get; set; }

        public string ReasonForAdmission { get; set; } = string.Empty;

        public AdmissionStatus Status { get; set; } = AdmissionStatus.Admitted;

        public string? DischargeSummary { get; set; }
    }
}
