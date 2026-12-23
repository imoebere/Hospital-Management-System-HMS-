using HMS.Application.Common.Models;
using HMS.Application.Features.Departments.Dtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMS.Application.Features.Departments.Commands.CreateDepartment
{
    public sealed record CreateDepartmentCommand(
      string Name,
      string Code,
      string? Description) : IRequest<Result<DepartmentDto>>;
}
