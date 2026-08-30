using CleanArch.Core.Features.Student_s.Queries.Models;
using CleanArch.Core.Specifications;
using CleanArch.Core.Wrappers;
using CleanArch.Data.Dtos;
using CleanArch.Data.Entities;
using CleanArch.Data.Localization;
using CleanArch.Service.Abstract;
using Mapster;
using MediatR;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace CleanArch.Core.Features.Student_s.Queries.Handlers
{
    public class GetStudentsPagedListHandler : StudentHandler,IRequestHandler<GetStudentsPagedQuery, PagedList<GetStudentsPagenatedDto>>
    {
        public GetStudentsPagedListHandler(IStudentService studentService, IStringLocalizer<SharedResource> localizer) : base(studentService, localizer)
        {
        }

        public async Task<PagedList<GetStudentsPagenatedDto>> Handle(GetStudentsPagedQuery request, CancellationToken cancellationToken)
        {
            Expression<Func<Student,object>> orderByExpression = _studentService.GetOrderingProperty(request.OrderBy);
            var specification = new Specification<Student>
                (
                std => (std.FirstNameEn+' '+std.LastNameEn).Contains(request.Search??"")
                , request.Order
                ,request.Desc
                ,orderByExpression
                , new() { std=>std.Department});

            var query = _studentService.GetAllStudentsAsQueryable();
            query = query.BuildSpecification(specification);
            var mapped = query.ProjectToType<GetStudentsPagenatedDto>();
            var pagedList = await mapped.ToPagedList(request.PageNumber, request.PageSize);
            pagedList.Meta = pagedList?.Data?.Count;
            return pagedList;
        }
    }
}
