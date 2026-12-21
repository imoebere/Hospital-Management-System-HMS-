using HMS.Domain.Common;
using HMS.Domain.Entities.Hospital;
using HMS.Domain.Entities.Medical;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMS.Domain.Entities.Staff
{
    public class Nurse : StaffMember
    {
        public string LicenseNumber { get; set; } = string.Empty;

        public Guid DepartmentId { get; set; }

        public Department Department { get; set; } = null!;

        public ICollection<VitalSign> VitalSignsRecorded { get; set; } = new List<VitalSign>();
    }
}
