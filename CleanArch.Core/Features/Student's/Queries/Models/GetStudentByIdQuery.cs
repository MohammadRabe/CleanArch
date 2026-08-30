using CleanArch.Core.Bases;
using CleanArch.Data.Dtos;
using CleanArch.Data.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace CleanArch.Core.Features.Student_s.Queries.Models
{
    public class GetStudentByIdQuery : IRequest<Response<GetStudentByIdDto>>
    {
        public int Id { get; set; }
        public List<Expression<Func<Student, object>>> Includes { get; set; } = new();

        public GetStudentByIdQuery(int id, List<Expression<Func<Student, object>>>? includes)
        {
            Id = id;
            Includes = includes ?? new List<Expression<Func<Student, object>>>();
        }
    }
}
