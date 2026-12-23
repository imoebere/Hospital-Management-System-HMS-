using HMS.Application.Common.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMS.Application.Features.Departments.Commands.DeleteDepartment
{
    public sealed record DeleteDepartmentCommand(Guid Id) : IRequest<Result>;
}
