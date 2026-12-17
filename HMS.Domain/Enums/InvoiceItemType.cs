using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMS.Domain.Enums
{
    public enum InvoiceItemType
    {
        Consultation = 1,
        Medication = 2,
        LabTest = 3,
        Admission = 4,
        Procedure = 5,
        Other = 6
    }
}
