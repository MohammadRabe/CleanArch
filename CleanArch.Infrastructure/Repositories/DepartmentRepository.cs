using CleanArch.Data.Entities;
using CleanArch.Infrastructure.Abstraction;
using CleanArch.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanArch.Infrastructure.Repositories
{
    public class DepartmentRepository : BaseRepository<Department>, IDepartmentRepository
    {
        public DepartmentRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
