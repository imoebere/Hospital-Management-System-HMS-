using FluentValidation;
using HMS.Application.Features.Departments.Commands.UpdateDepartment;
using System;


namespace HMS.Application.Features.Departments.Validators
{
    public sealed class UpdateDepartmentCommandValidator : AbstractValidator<UpdateDepartmentCommand>
    {
        public UpdateDepartmentCommandValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty();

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
