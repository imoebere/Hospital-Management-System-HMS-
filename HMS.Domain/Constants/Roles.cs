using System;
using System.Collections.Generic;


namespace HMS.Domain.Constants
{
    /// <summary>
    /// Role names used for ASP.NET Core Identity and [Authorize(Roles = ...)].
    /// Kept in Domain so every layer can reference them without magic strings.
    /// </summary>
    public static class Roles
    {
        public const string Admin = "Admin";
        public const string Doctor = "Doctor";
        public const string Nurse = "Nurse";
        public const string Pharmacist = "Pharmacist";
        public const string LabTechnician = "LabTechnician";
        public const string Receptionist = "Receptionist";
        public const string Accountant = "Accountant";
        public const string Patient = "Patient";

        public static readonly IReadOnlyList<string> All = new[]
        {
        Admin, Doctor, Nurse, Pharmacist, LabTechnician, Receptionist, Accountant, Patient
    };
    }
}
