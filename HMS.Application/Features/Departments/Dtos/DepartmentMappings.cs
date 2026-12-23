using HMS.Domain.Entities.Hospital;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMS.Application.Features.Departments.Dtos
{
    public static class DepartmentMappings
    {
        public static DepartmentDto ToDto(this Department department) => new(
            department.Id,
            department.Name,
            department.Code,
            department.Description,
            department.IsActive,
            department.Doctors.Count,
            department.Nurses.Count,
            department.Wards.Count,
            department.CreatedAt);
    }
}
