using CleanArch.Core.Bases;
using CleanArch.Core.Features.Student_s.Queries.Models;
using CleanArch.Data.Dtos;
using CleanArch.Data.Localization;
using CleanArch.Service.Abstract;
using MediatR;
using Microsoft.Extensions.Localization;
using Microsoft.Identity.Client.NativeInterop;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanArch.Core.Features.Student_s.Queries.Handlers
{
    public class GetStudentByIdQueryHandler : StudentHandler, IRequestHandler<GetStudentByIdQuery, Response<GetStudentByIdDto>>
    {
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        public GetStudentByIdQueryHandler(IStudentService studentService, IStringLocalizer<SharedResource> stringLocalizer) : base(studentService,stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
        }

        public async Task<Response<GetStudentByIdDto>> Handle(GetStudentByIdQuery request, CancellationToken cancellationToken)
        {
            var student =  await _studentService.GetStudentById(request.Id,request.Includes);
            return student != null ? Success(student) : NotFound<GetStudentByIdDto>(null, new() { _stringLocalizer[SharedResourcesKeys.NotFound] });
        }
    }
}
