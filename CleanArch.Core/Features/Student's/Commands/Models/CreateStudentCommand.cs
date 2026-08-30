using CleanArch.Core.Bases;
using CleanArch.Data.Dtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CleanArch.Core.Features.Student_s.Commands.Models
{
    public class CreateStudentCommand : IRequest<Response<GetStudentByIdDto>>
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int DepartmentId { get; set; }
    }
}
