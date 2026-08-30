using CleanArch.Core.Features.Student_s.Commands.Models;
using CleanArch.Data.Entities;
using CleanArch.Data.Localization;
using CleanArch.Service.Abstract;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace CleanArch.Core.Features.Student_s.Commands.Validators
{
    public class CreateStudentCommandValidator : AbstractValidator<CreateStudentCommand>
    {
        protected readonly IStudentService _stdService;
        private readonly IStringLocalizer<SharedResource> _localizer;
        public CreateStudentCommandValidator(IStudentService stdService, IStringLocalizer<SharedResource> localizer)
        {
            _stdService = stdService;
            _localizer = localizer;

            RuleFor(student => student.Name)
                .NotEmpty().WithMessage(_localizer[SharedResourcesKeys.Required])
                .Must(name => name.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries).Length >= 2)
                .WithMessage("Student name must include first and last names.");

            RuleFor(student => student.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("A valid email address is required.")
                .MustAsync(async (email, cancellationToken) => await _stdService.IsEmailUnique(email)).WithMessage("Email must be unique.");

            RuleFor(student => student.DepartmentId)
                .GreaterThan(0).WithMessage("A valid department is required.");
            _localizer = localizer;
        }
    }
}
