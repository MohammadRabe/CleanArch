using CleanArch.Core.Bases;
using CleanArch.Data.Localization;
using CleanArch.Service.Abstract;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanArch.Core.Features.Department_s.Queries.Handlers
{
    public class DepartmentHandler : ResponseHandler
    {
        protected readonly IDepartmentService _departmentService;
        public DepartmentHandler(IDepartmentService deptService, IStringLocalizer<SharedResource> localizer) : base(localizer)
        {
            _departmentService = deptService;
        }
    }
}
