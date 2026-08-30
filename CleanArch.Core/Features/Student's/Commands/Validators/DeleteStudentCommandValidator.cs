using CleanArch.Core.Features.Student_s.Commands.Models;
using CleanArch.Service.Abstract;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanArch.Core.Features.Student_s.Commands.Validators
{
    public class DeleteStudentCommandValidator : AbstractValidator<DeleteStudentCommand>
    {
        protected readonly IStudentService _stdService;
        
        public DeleteStudentCommandValidator(IStudentService stdService)
        {
            _stdService = stdService;


            RuleFor(student => student.Id)
                .NotEmpty().WithMessage("No id was sent")
                .MustAsync(async (id, cancellationToken) =>
                {
                    var student = await _stdService.GetStudentById(id,null);
                    return student != null;
                })
                .WithMessage("Student does not exist");
        }
        }
}
