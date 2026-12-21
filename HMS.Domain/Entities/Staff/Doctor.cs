using HMS.Domain.Common;
using HMS.Domain.Entities.Appointments;
using HMS.Domain.Entities.Hospital;
using HMS.Domain.Entities.Laboratory;
using HMS.Domain.Entities.Medical;
using HMS.Domain.Entities.Patients;
using HMS.Domain.Entities.Pharmacy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMS.Domain.Entities.Staff
{
    public class Doctor : StaffMember
    {
        public string LicenseNumber { get; set; } = string.Empty;

        public string Specialization { get; set; } = string.Empty;

        public decimal ConsultationFee { get; set; }

        public Guid DepartmentId { get; set; }

        public Department Department { get; set; } = null!;

        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

        public ICollection<MedicalRecord> MedicalRecords { get; set; } = new List<MedicalRecord>();

        public ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();

        public ICollection<LabRequest> LabRequests { get; set; } = new List<LabRequest>();

        public ICollection<Admission> Admissions { get; set; } = new List<Admission>();
    }
}
