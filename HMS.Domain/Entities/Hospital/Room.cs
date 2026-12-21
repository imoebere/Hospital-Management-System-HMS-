using HMS.Domain.Common;
using HMS.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMS.Domain.Entities.Hospital
{
    public class Room : BaseEntity
    {
        public string RoomNumber { get; set; } = string.Empty;

        public RoomType RoomType { get; set; }

        public decimal DailyRate { get; set; }

        public Guid WardId { get; set; }

        public Ward Ward { get; set; } = null!;

        public ICollection<Bed> Beds { get; set; } = new List<Bed>();
    }
}
