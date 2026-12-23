using HMS.Application.Common.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMS.Application.Features.Departments.Commands.SetDepartmentStatus
{
    public sealed record SetDepartmentStatusCommand(Guid Id, bool IsActive) : IRequest<Result>;
}
