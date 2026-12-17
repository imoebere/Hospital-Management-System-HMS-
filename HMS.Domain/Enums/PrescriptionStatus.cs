using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMS.Domain.Enums
{
    public enum PrescriptionStatus
    {
        Pending = 1,
        PartiallyDispensed = 2,
        Dispensed = 3,
        Cancelled = 4
    }
}
