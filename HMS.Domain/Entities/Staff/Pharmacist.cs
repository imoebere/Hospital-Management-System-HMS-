using HMS.Domain.Common;
using HMS.Domain.Entities.Pharmacy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMS.Domain.Entities.Staff
{
    public class Pharmacist : StaffMember
    {
        public string LicenseNumber { get; set; } = string.Empty;

        public ICollection<Prescription> DispensedPrescriptions { get; set; } = new List<Prescription>();
    }
}
