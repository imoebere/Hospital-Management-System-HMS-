using HMS.Domain.Common;
using HMS.Domain.Entities.Billing;
using HMS.Domain.Entities.Patients;
using HMS.Domain.Entities.Staff;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMS.Domain.Entities.Medical
{
    public class VitalSign : BaseEntity
    {
        public Guid PatientId { get; set; }

        public Patient Patient { get; set; } = null!;

        public Guid? MedicalRecordId { get; set; }

        public MedicalRecord? MedicalRecord { get; set; }

        public Guid? RecordedByNurseId { get; set; }

        public Nurse? RecordedByNurse { get; set; }

        public DateTime RecordedAt { get; set; } = DateTime.UtcNow;

        /// <summary>Degrees Celsius.</summary>
        public decimal? Temperature { get; set; }

        public int? SystolicBloodPressure { get; set; }

        public int? DiastolicBloodPressure { get; set; }

        /// <summary>Beats per minute.</summary>
        public int? PulseRate { get; set; }

        /// <summary>Breaths per minute.</summary>
        public int? RespiratoryRate { get; set; }

        /// <summary>SpO2 percentage.</summary>
        public decimal? OxygenSaturation { get; set; }

        /// <summary>Kilograms.</summary>
        public decimal? Weight { get; set; }

        /// <summary>Centimetres.</summary>
        public decimal? Height { get; set; }
    }
}
