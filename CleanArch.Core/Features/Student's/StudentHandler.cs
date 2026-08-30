using CleanArch.Core.Bases;
using CleanArch.Data.Entities;
using CleanArch.Service.Abstract;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Text;
using CleanArch.Data.Localization;
namespace CleanArch.Core.Features.Student_s
{
    public class StudentHandler : ResponseHandler
    {
        protected readonly IStudentService _studentService;

        public StudentHandler(IStudentService studentService, IStringLocalizer<SharedResource> localizer):base(localizer)
        {
            _studentService = studentService;
        }
    }
}
