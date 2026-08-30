using System;
using System.Collections.Generic;
using System.Text;

namespace CleanArch.Data.Dtos
{
    public class GetStudentsPagenatedDto
    {
        public int Id { get; set; }
        public string? FullName { get; set; }
        public string? DepartmentName { get; set; }
    }
}
