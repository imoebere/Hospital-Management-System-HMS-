using HMS.Application.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMS.Application.Features.Departments
{
    public static class DepartmentErrors
    {
        public static Error NotFound(Guid id) =>
            Error.NotFound("Department.NotFound", $"Department with id '{id}' was not found.");

        public static Error DuplicateName(string name) =>
            Error.Conflict("Department.DuplicateName", $"A department named '{name}' already exists.");

        public static Error DuplicateCode(string code) =>
            Error.Conflict("Department.DuplicateCode", $"A department with code '{code}' already exists.");

        public static Error HasActiveStaff =>
            Error.Conflict("Department.HasActiveStaff", "Department has active doctors or nurses and cannot be deactivated.");

        public static Error HasDependents =>
            Error.Conflict("Department.HasDependents", "Department has doctors, nurses or wards and cannot be deleted.");
    }
}
