using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using CleanArch.Data.Entities;
using CleanArch.Core.Bases;
using CleanArch.Data.Dtos;
namespace CleanArch.Core.Features.Student_s.Queries.Models
{
    public class GetAllStudentsQuery : IRequest<Response<List<GetStudentByIdDto>>>
    {
    }
}
