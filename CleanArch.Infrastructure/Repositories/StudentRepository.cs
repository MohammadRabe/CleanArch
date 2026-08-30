using CleanArch.Data.Entities;
using CleanArch.Infrastructure.Abstraction;
using CleanArch.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace CleanArch.Infrastructure.Repositories
{
    public class StudentRepository :BaseRepository<Student>, IStudentRepository
    {
        private readonly DbSet<Student> _students;

        public StudentRepository(ApplicationDbContext context) : base(context)
        {
            _students = context.Students;
        }

        public IQueryable<Student> GetAllStudents()
        {
            return  GetAll();
        }
    }
}
