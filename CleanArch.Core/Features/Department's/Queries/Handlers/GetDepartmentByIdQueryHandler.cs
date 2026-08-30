using CleanArch.Core.Bases;
using CleanArch.Core.Features.Department_s.Queries.Models;
using CleanArch.Core.Wrappers;
using CleanArch.Data.Dtos;
using CleanArch.Data.Dtos.Department_s;
using CleanArch.Data.Localization;
using CleanArch.Service.Abstract;
using Mapster;
using MediatR;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanArch.Core.Features.Department_s.Queries.Handlers
{
    public class GetDepartmentByIdQueryHandler : DepartmentHandler, IRequestHandler<GetDepartmentByIdQuery, Response<GetDepartmentByIdDto>>
    {
        private readonly IStudentService _studentService;
        public GetDepartmentByIdQueryHandler(IDepartmentService deptService, IStringLocalizer<SharedResource> localizer, IStudentService studentService) : base(deptService, localizer)
        {
            _studentService = studentService;
        }

        public async Task<Response<GetDepartmentByIdDto>> Handle(GetDepartmentByIdQuery request, CancellationToken cancellationToken)
        {
            var response = await _departmentService.GetDepratmentByIdAsync(request.Id);
            if (response == null) return NotFound<GetDepartmentByIdDto>(null,new List<string> { _localizer[SharedResourcesKeys.NotFound] });
            var students = await 
                _studentService.GetAllStudentsAsQueryable()
                .Where(std => std.DepartmentId == request.Id)
                .ProjectToType<GetStudentByIdDto>()
                .ToPagedList(request.StudentPageNumber,request.StudentPageSize);
            response.StudentsList = students;
            return Success(response);
        }
    }
}
