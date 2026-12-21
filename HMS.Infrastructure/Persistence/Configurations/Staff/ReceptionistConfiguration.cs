using HMS.Domain.Entities.Staff;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMS.Infrastructure.Persistence.Configurations.Staff
{
    public class ReceptionistConfiguration : StaffMemberConfiguration<Receptionist>
    {
        protected override string TableName => "Receptionists";
    }
}
