using HMS.Domain.Common;
using HMS.Domain.Entities.Staff;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace HMS.Domain.Entities.Hospital
{
    public class Department : BaseEntity
    {
        public string Name { get; set; } = string.Empty;

        public string Code { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();

        public ICollection<Nurse> Nurses { get; set; } = new List<Nurse>();

        public ICollection<Ward> Wards { get; set; } = new List<Ward>();
    }
}
