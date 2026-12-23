using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMS.Application.Features.Departments.Dtos
{
    public sealed record DepartmentDto(
      Guid Id,
      string Name,
      string Code,
      string Description,
      bool IsActive,
      int DoctorCount,
      int NurseCount,
      int WardCount,
      DateTime CreatedAt);
}
