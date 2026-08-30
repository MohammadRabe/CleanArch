using CleanArch.Core.Bases;
using CleanArch.Core.Features.Student_s.Commands.Models;
using CleanArch.Data.Dtos;
using CleanArch.Data.Entities;
using CleanArch.Data.Localization;
using CleanArch.Service.Abstract;
using Mapster;
using MediatR;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanArch.Core.Features.Student_s.Commands.Handlers
{
    public class CreateStudentCommandHandler : StudentHandler, IRequestHandler<CreateStudentCommand, Response<GetStudentByIdDto>>
    {

        public CreateStudentCommandHandler(IStudentService studentService, IStringLocalizer<SharedResource> localizer) : base(studentService, localizer)
        {
        }

        public async Task<Response<GetStudentByIdDto>> Handle(CreateStudentCommand request, CancellationToken cancellationToken)
        {
            var result = await _studentService.CreateStudent(request.Adapt<Student>());
            if (!result.IsSuccess)
                return UnprocessableEntity<GetStudentByIdDto>(result.Errors?.Split(',').ToList());

            _studentService.IncludeTo(result.Data!, s => s.Department);
            return Created(result.Data?.Adapt<GetStudentByIdDto>());
        }
    }
}
