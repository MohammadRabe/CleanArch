using CleanArch.Data.Dtos.Department_s;
using CleanArch.Data.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanArch.Service.Abstract
{
    public interface IDepartmentService : IService<Department>
    {
        Task<GetDepartmentByIdDto?> GetDepratmentByIdAsync(int id);
    }
}
