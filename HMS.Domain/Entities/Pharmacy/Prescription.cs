using HMS.Domain.Common;
using HMS.Domain.Entities.Medical;
using HMS.Domain.Entities.Patients;
using HMS.Domain.Entities.Staff;
using HMS.Domain.Enums;
using System;


namespace HMS.Domain.Entities.Pharmacy
{
    public class Prescription : BaseEntity
    {
        public Guid PatientId { get; set; }

        public Patient Patient { get; set; } = null!;

        public Guid DoctorId { get; set; }

        public Doctor Doctor { get; set; } = null!;

        public Guid? MedicalRecordId { get; set; }

        public MedicalRecord? MedicalRecord { get; set; }

        public DateTime PrescriptionDate { get; set; }

        public PrescriptionStatus Status { get; set; } = PrescriptionStatus.Pending;

        public Guid? DispensedByPharmacistId { get; set; }

        public Pharmacist? DispensedByPharmacist { get; set; }

        public DateTime? DispensedAt { get; set; }

        public string? Notes { get; set; }

        public ICollection<PrescriptionItem> Items { get; set; } = new List<PrescriptionItem>();
    }
}
