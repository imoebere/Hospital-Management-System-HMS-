using HMS.Application.Common.Interfaces;
using HMS.Application.Common.Models;
using HMS.Application.Features.Departments.Commands.CreateDepartment;
using HMS.Application.Features.Departments.Dtos;
using HMS.Domain.Entities.Hospital;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMS.Application.Features.Departments.CommandHandlers.CreateDepartment
{
    public sealed class CreateDepartmentCommandHandler : IRequestHandler<CreateDepartmentCommand, Result<DepartmentDto>>
    {
        private readonly IApplicationDbContext _context;

        public CreateDepartmentCommandHandler(IApplicationDbContext context)
        {
            _context = context;
        }
        // ... the body stays exactly the same ...
        public async Task<Result<DepartmentDto>> Handle(CreateDepartmentCommand request, CancellationToken cancellationToken)
        {
            // 1. Normalise input: " card " becomes "CARD"
            var name = request.Name.Trim();
            var code = request.Code.Trim().ToUpperInvariant();

            // 2. Business rule: name must be unique.
            //    IgnoreQueryFilters() includes soft-deleted rows, because the
            //    database unique index still contains them.
            var nameTaken = await _context.Departments
                .IgnoreQueryFilters()
                .AnyAsync(d => d.Name == name, cancellationToken);

            if (nameTaken)
                return DepartmentErrors.DuplicateName(name);

            // 3. Business rule: code must be unique
            var codeTaken = await _context.Departments
                .IgnoreQueryFilters()
                .AnyAsync(d => d.Code == code, cancellationToken);

            if (codeTaken)
                return DepartmentErrors.DuplicateCode(code);

            // 4. Create and save
            var department = new Department
            {
                Name = name,
                Code = code,
                Description = request.Description?.Trim() ?? string.Empty,
                IsActive = true
            };

            _context.Departments.Add(department);
            await _context.SaveChangesAsync(cancellationToken);   // the interceptor sets CreatedAt

            // 5. Return the DTO, which converts implicitly to Result<DepartmentDto>
            return department.ToDto();

        }
    }
}
