using CleanArch.Core.Bases;
using CleanArch.Core.Features.Student_s.Queries.Models;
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

namespace CleanArch.Core.Features.Student_s.Queries.Handlers
{
    public class GetAllStudentsQueryHandler :StudentHandler, IRequestHandler<GetAllStudentsQuery, Response<List<GetStudentByIdDto>>>
    {

        public GetAllStudentsQueryHandler(IStudentService stdService, IStringLocalizer<SharedResource> localizer) : base(stdService, localizer)
        { 
        }

        public async Task<Response<List<GetStudentByIdDto>>> Handle(GetAllStudentsQuery request, CancellationToken cancellationToken)
        {
            var students = await _studentService.GetAllStudents(new() { std => std.Department});
            return  students.Count > 0 ? Success(students) : NoContent<List<GetStudentByIdDto>>(new() { "No students found" });
        }
    }
}
