using FluentValidation;
using HMS.Application.Features.Departments.Commands.CreateDepartment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMS.Application.Features.Departments.Validators
{
    public sealed class CreateDepartmentCommandValidator : AbstractValidator<CreateDepartmentCommand>
    {
        public CreateDepartmentCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Department name is required.")
                .MaximumLength(100);

            RuleFor(x => x.Code)
                .NotEmpty().WithMessage("Department code is required.")
                .MaximumLength(20)
                .Matches("^[A-Za-z0-9]+$").WithMessage("Code can contain only letters and numbers, e.g. CARD or ER1.");

            RuleFor(x => x.Description)
                .MaximumLength(500);
        }
    }
}
