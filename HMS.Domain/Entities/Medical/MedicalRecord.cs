using HMS.Domain.Common;
using HMS.Domain.Entities.Appointments;
using HMS.Domain.Entities.Billing;
using HMS.Domain.Entities.Laboratory;
using HMS.Domain.Entities.Patients;
using HMS.Domain.Entities.Pharmacy;
using HMS.Domain.Entities.Staff;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace HMS.Domain.Entities.Medical
{
    /// <summary>
    /// One clinical encounter (consultation note). Diagnoses are now a child
    /// collection instead of a single string, so a visit can carry several.
    /// </summary>
    public class MedicalRecord : BaseEntity
    {
        public Guid PatientId { get; set; }

        public Patient Patient { get; set; } = null!;

        public Guid DoctorId { get; set; }

        public Doctor Doctor { get; set; } = null!;

        public Guid? AppointmentId { get; set; }

        public Appointment? Appointment { get; set; }

        public DateTime RecordDate { get; set; }

        public string ChiefComplaint { get; set; } = string.Empty;

        public string Symptoms { get; set; } = string.Empty;

        public string TreatmentPlan { get; set; } = string.Empty;

        public string? Notes { get; set; }

        public ICollection<Diagnosis> Diagnoses { get; set; } = new List<Diagnosis>();

        public ICollection<VitalSign> VitalSigns { get; set; } = new List<VitalSign>();

        public ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();

        public ICollection<LabRequest> LabRequests { get; set; } = new List<LabRequest>();
    }
}
