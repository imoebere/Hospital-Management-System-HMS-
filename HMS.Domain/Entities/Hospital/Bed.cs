using HMS.Domain.Common;
using HMS.Domain.Entities.Patients;
using HMS.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMS.Domain.Entities.Hospital
{
    public class Bed : BaseEntity
    {
        public string BedNumber { get; set; } = string.Empty;

        public BedStatus Status { get; set; } = BedStatus.Available;

        public Guid RoomId { get; set; }

        public Room Room { get; set; } = null!;

        public ICollection<Admission> Admissions { get; set; } = new List<Admission>();
    }
}
