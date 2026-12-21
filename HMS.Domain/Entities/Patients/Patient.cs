using HMS.Domain.Common;
using HMS.Domain.Entities.Appointments;
using HMS.Domain.Entities.Billing;
using HMS.Domain.Entities.Laboratory;
using HMS.Domain.Entities.Medical;
using HMS.Domain.Entities.Pharmacy;
using HMS.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMS.Domain.Entities.Patients
{
    public class Patient : BaseEntity
    {
        /// <summary>
        /// Optional: walk in patients registered by reception may not have a login yet.
        /// </summary>
        public Guid? UserId { get; set; }

        public string PatientNumber { get; set; } = string.Empty;

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public DateTime DateOfBirth { get; set; }

        public Gender Gender { get; set; }

        public BloodGroup? BloodGroup { get; set; }

        public string PhoneNumber { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public string? Allergies { get; set; }

        public string EmergencyContactName { get; set; } = string.Empty;

        public string EmergencyContactPhone { get; set; } = string.Empty;

        public string FullName => $"{FirstName} {LastName}";

        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

        public ICollection<MedicalRecord> MedicalRecords { get; set; } = new List<MedicalRecord>();

        public ICollection<VitalSign> VitalSigns { get; set; } = new List<VitalSign>();

        public ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();

        public ICollection<LabRequest> LabRequests { get; set; } = new List<LabRequest>();

        public ICollection<Admission> Admissions { get; set; } = new List<Admission>();

        public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
    }
}
