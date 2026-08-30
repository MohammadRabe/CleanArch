using System;
using System.Collections.Generic;
using System.Text;

namespace CleanArch.Data.Dtos
{
    public class GetAllStudentsDto
    {
        public string FullName { get; set; } = string.Empty;
        public string DepartmentName { get; set; } = string.Empty;
    }
}
