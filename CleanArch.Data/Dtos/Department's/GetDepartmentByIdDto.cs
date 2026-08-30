using CleanArch.Core.Wrappers;
using System;
using System.Collections.Generic;
using System.Text;
namespace CleanArch.Data.Dtos.Department_s
{
    public class GetDepartmentByIdDto
    {
        public int Id { get; set; }
        public string NameEn { get; set; } = string.Empty;
        public PagedList<GetStudentByIdDto>? StudentsList { get; set; }
        public List<string>? SubjectsNames { get; set; }
        public List<string>? InstructorsNames { get; set; }
    }
}
