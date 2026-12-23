using HMS.Application.Common.Models;
using HMS.Application.Features.Departments.Dtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMS.Application.Features.Departments.Queries.GetDepartments
{
    public sealed record GetDepartmentsQuery(
     string? Search = null,
     bool IncludeInactive = false) : IRequest<Result<IReadOnlyList<DepartmentDto>>>;
}
