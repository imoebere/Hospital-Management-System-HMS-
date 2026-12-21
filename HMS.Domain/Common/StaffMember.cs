using HMS.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMS.Domain.Common
{
    public abstract class StaffMember : BaseEntity
    {
        public Guid UserId { get; set; }

        public string StaffNumber { get; set; } = string.Empty;

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public DateTime HireDate { get; set; }

        public EmploymentStatus EmploymentStatus { get; set; } = EmploymentStatus.Active;

        public string FullName => $"{FirstName} {LastName}";
    }
}
