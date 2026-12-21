using HMS.Domain.Common;
using HMS.Domain.Entities.Billing;
using System;

namespace HMS.Domain.Entities.Staff
{
    public class Accountant : StaffMember
    {
        public ICollection<Payment> PaymentsReceived { get; set; } = new List<Payment>();
    }
}
