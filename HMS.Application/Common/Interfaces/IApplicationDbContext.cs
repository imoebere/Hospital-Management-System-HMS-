using HMS.Domain.Entities.Appointments;
using HMS.Domain.Entities.Billing;
using HMS.Domain.Entities.Hospital;
using HMS.Domain.Entities.Laboratory;
using HMS.Domain.Entities.Medical;
using HMS.Domain.Entities.Patients;
using HMS.Domain.Entities.Pharmacy;
using HMS.Domain.Entities.Staff;
using Microsoft.EntityFrameworkCore;
using System;


namespace HMS.Application.Common.Interfaces
{
    public interface IApplicationDbContext
    {
        // Hospital structure
        DbSet<Department> Departments { get; }
        DbSet<Ward> Wards { get; }
        DbSet<Room> Rooms { get; }
        DbSet<Bed> Beds { get; }

        // Staff
        DbSet<Doctor> Doctors { get; }
        DbSet<Nurse> Nurses { get; }
        DbSet<Pharmacist> Pharmacists { get; }
        DbSet<LabTechnician> LabTechnicians { get; }
        DbSet<Receptionist> Receptionists { get; }
        DbSet<Accountant> Accountants { get; }

        // Patients
        DbSet<Patient> Patients { get; }
        DbSet<Admission> Admissions { get; }

        // Clinical
        DbSet<Appointment> Appointments { get; }
        DbSet<MedicalRecord> MedicalRecords { get; }
        DbSet<Diagnosis> Diagnoses { get; }
        DbSet<VitalSign> VitalSigns { get; }

        // Pharmacy
        DbSet<Medication> Medications { get; }
        DbSet<Prescription> Prescriptions { get; }
        DbSet<PrescriptionItem> PrescriptionItems { get; }

        // Laboratory
        DbSet<LabRequest> LabRequests { get; }
        DbSet<LabResult> LabResults { get; }

        // Billing
        DbSet<Invoice> Invoices { get; }
        DbSet<InvoiceItem> InvoiceItems { get; }
        DbSet<Payment> Payments { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
