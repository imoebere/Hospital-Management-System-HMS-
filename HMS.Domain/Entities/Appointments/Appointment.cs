using HMS.Domain.Common;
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

namespace HMS.Domain.Entities.Appointments
{
    public class Appointment : BaseEntity
    {
        public Guid PatientId { get; set; }

        public Patient Patient { get; set; } = null!;

        public Guid DoctorId { get; set; }

        public Doctor Doctor { get; set; } = null!;

        public DateTime AppointmentDate { get; set; }

        public int DurationInMinutes { get; set; } = 30;

        public string Reason { get; set; } = string.Empty;

        public AppointmentStatus Status { get; set; } = AppointmentStatus.Scheduled;

        public string? Notes { get; set; }

        public MedicalRecord? MedicalRecord { get; set; }
    }
}
