using CleanArch.Core.Bases;
using CleanArch.Data.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanArch.Core.Features.Student_s.Commands.Models
{
    public class EditStudentCommand : IRequest<Response<Student>>
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int DepartmentId { get; set; }
    }
}
