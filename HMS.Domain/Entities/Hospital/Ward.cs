using HMS.Domain.Common;
using HMS.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMS.Domain.Entities.Hospital
{
    public class Ward : BaseEntity
    {
        public string Name { get; set; } = string.Empty;

        public WardType WardType { get; set; }

        public int FloorNumber { get; set; }

        public Guid DepartmentId { get; set; }

        public Department Department { get; set; } = null!;

        public ICollection<Room> Rooms { get; set; } = new List<Room>();
    }
}
