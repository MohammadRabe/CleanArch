using CleanArch.Core.Features.Student_s.Commands.Models;
using CleanArch.Service.Abstract;
using FluentValidation;

namespace CleanArch.Core.Features.Student_s.Commands.Validators
{
    public class EditStudentCommandValidator : AbstractValidator<EditStudentCommand>
    {
        protected readonly IStudentService _stdService;
        public EditStudentCommandValidator(IStudentService stdService)
        {
            _stdService = stdService;

            RuleFor(student => student.Id)
                .NotEmpty().WithMessage("No id was sent");

            RuleFor(student => student.Name)
                .NotEmpty().WithMessage("Student name is required.")
                .Must(name => name.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries).Length >= 2)
                .WithMessage("Student name must include first and last names.");

            RuleFor(student => student.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("A valid email address is required.")
                .MustAsync(async (model,email, cancellationToken) => await _stdService.IsEmailUniqueExcludeSelf(email,model.Id)).WithMessage("Email must be unique.");

            RuleFor(student => student.DepartmentId)
                .GreaterThan(0).WithMessage("A valid department is required.");
        }
    }
}
