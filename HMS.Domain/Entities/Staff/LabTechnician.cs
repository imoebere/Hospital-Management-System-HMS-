using HMS.Domain.Common;
using HMS.Domain.Entities.Laboratory;
using System;


namespace HMS.Domain.Entities.Staff
{
    public class LabTechnician : StaffMember
    {
        public string LicenseNumber { get; set; } = string.Empty;

        public ICollection<LabResult> LabResults { get; set; } = new List<LabResult>();
    }
}
