using HMS.Application.Common.Interfaces;
using HMS.Domain.Common;
using HMS.Domain.Entities.Appointments;
using HMS.Domain.Entities.Billing;
using HMS.Domain.Entities.Hospital;
using HMS.Domain.Entities.Laboratory;
using HMS.Domain.Entities.Medical;
using HMS.Domain.Entities.Patients;
using HMS.Domain.Entities.Pharmacy;
using HMS.Domain.Entities.Staff;
using HMS.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq.Expressions;


namespace HMS.Infrastructure.Persistence
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>, IApplicationDbContext 
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
       : base(options)
        {
        }

        // Hospital structure
        public DbSet<Department> Departments => Set<Department>();
        public DbSet<Ward> Wards => Set<Ward>();
        public DbSet<Room> Rooms => Set<Room>();
        public DbSet<Bed> Beds => Set<Bed>();

        // Staff
        public DbSet<Doctor> Doctors => Set<Doctor>();
        public DbSet<Nurse> Nurses => Set<Nurse>();
        public DbSet<Pharmacist> Pharmacists => Set<Pharmacist>();
        public DbSet<LabTechnician> LabTechnicians => Set<LabTechnician>();
        public DbSet<Receptionist> Receptionists => Set<Receptionist>();
        public DbSet<Accountant> Accountants => Set<Accountant>();

        // Patients
        public DbSet<Patient> Patients => Set<Patient>();
        public DbSet<Admission> Admissions => Set<Admission>();

        // Clinical
        public DbSet<Appointment> Appointments => Set<Appointment>();
        public DbSet<MedicalRecord> MedicalRecords => Set<MedicalRecord>();
        public DbSet<Diagnosis> Diagnoses => Set<Diagnosis>();
        public DbSet<VitalSign> VitalSigns => Set<VitalSign>();

        // Pharmacy
        public DbSet<Medication> Medications => Set<Medication>();
        public DbSet<Prescription> Prescriptions => Set<Prescription>();
        public DbSet<PrescriptionItem> PrescriptionItems => Set<PrescriptionItem>();

        // Laboratory
        public DbSet<LabRequest> LabRequests => Set<LabRequest>();
        public DbSet<LabResult> LabResults => Set<LabResult>();

        // Billing
        public DbSet<Invoice> Invoices => Set<Invoice>();
        public DbSet<InvoiceItem> InvoiceItems => Set<InvoiceItem>();
        public DbSet<Payment> Payments => Set<Payment>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            // Must run first: creates the Identity tables
            base.OnModelCreating(builder);

            RenameIdentityTables(builder);

            // Picks up every IEntityTypeConfiguration<T> in Persistence/Configurations
            builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

            ApplySoftDeleteQueryFilter(builder);
        }

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            // Every money column becomes decimal(18,2) unless a configuration says otherwise
            configurationBuilder.Properties<decimal>().HavePrecision(18, 2);
        }

        /// <summary>
        /// Replaces the default "AspNetUsers", "AspNetRoles"... names with cleaner ones.
        /// </summary>
        private static void RenameIdentityTables(ModelBuilder builder)
        {
            builder.Entity<ApplicationUser>(b =>
            {
                b.ToTable("Users");
                b.Property(u => u.FirstName).HasMaxLength(100);
                b.Property(u => u.LastName).HasMaxLength(100);
            });

            builder.Entity<ApplicationRole>(b =>
            {
                b.ToTable("Roles");
                b.Property(r => r.Description).HasMaxLength(250);
            });

            builder.Entity<IdentityUserRole<Guid>>().ToTable("UserRoles");
            builder.Entity<IdentityUserClaim<Guid>>().ToTable("UserClaims");
            builder.Entity<IdentityUserLogin<Guid>>().ToTable("UserLogins");
            builder.Entity<IdentityRoleClaim<Guid>>().ToTable("RoleClaims");
            builder.Entity<IdentityUserToken<Guid>>().ToTable("UserTokens");
        }

        /// <summary>
        /// Adds WHERE IsDeleted = 0 to every query on a BaseEntity.
        /// Use .IgnoreQueryFilters() when you really need deleted rows (audits, restore).
        /// </summary>
        private static void ApplySoftDeleteQueryFilter(ModelBuilder builder)
        {
            var softDeletableTypes = builder.Model.GetEntityTypes()
                .Where(t => typeof(BaseEntity).IsAssignableFrom(t.ClrType))
                .Select(t => t.ClrType)
                .ToList();

            foreach (var clrType in softDeletableTypes)
            {
                var parameter = Expression.Parameter(clrType, "e");
                var isDeleted = Expression.Property(parameter, nameof(BaseEntity.IsDeleted));
                var filter = Expression.Lambda(Expression.Not(isDeleted), parameter);

                builder.Entity(clrType).HasQueryFilter(filter);
            }
        }
    }
}
