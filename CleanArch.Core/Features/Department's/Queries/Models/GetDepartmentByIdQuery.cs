using CleanArch.Core.Bases;
using CleanArch.Data.Dtos.Department_s;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanArch.Core.Features.Department_s.Queries.Models
{
    public class GetDepartmentByIdQuery : IRequest<Response<GetDepartmentByIdDto>>
    {
        public int Id { get; set; }
        public int StudentPageNumber { get; set; }
        public int StudentPageSize { get; set; }
        public GetDepartmentByIdQuery(int id, int studentPageNumber, int studentPageSize)
        {
            Id = id;
            StudentPageNumber = studentPageNumber;
            StudentPageSize = studentPageSize;
        }

    }
}
