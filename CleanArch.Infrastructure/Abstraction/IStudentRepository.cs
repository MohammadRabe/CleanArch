using CleanArch.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace CleanArch.Infrastructure.Abstraction
{
    public interface IStudentRepository : IRepository<Student>
    {
        IQueryable<Student> GetAllStudents();
    }
}
