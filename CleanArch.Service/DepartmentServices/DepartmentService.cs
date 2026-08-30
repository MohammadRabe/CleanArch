using CleanArch.Data.Dtos.Department_s;
using CleanArch.Data.Entities;
using CleanArch.Infrastructure.uow;
using CleanArch.Service.Abstract;
using Mapster;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace CleanArch.Service.DepartmentServices
{
    public class DepartmentService : BaseService<Department>, IDepartmentService
    {
        public DepartmentService(IUOW uow) : base(uow)
        {
        }

        public async Task<GetDepartmentByIdDto?> GetDepratmentByIdAsync(int id)
        {
            return _uow.DepartmentRepository.GetAll()
                .Include(d => d.Instructors)
                .Include(d => d.Subjects)
                .FirstOrDefault(d => d.Id.Equals(id)).Adapt<GetDepartmentByIdDto>();
        }

        public override void IncludeTo(Department entity, Expression<Func<Department, object?>> includeExpression)
        {
            _uow.DepartmentRepository.IncludeTo(entity, includeExpression);
        }


    }
}
