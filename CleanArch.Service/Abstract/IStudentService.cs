using CleanArch.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using CleanArch.Infrastructure.Models;
using CleanArch.Data.Dtos;
using CleanArch.Data.Helpers;

namespace CleanArch.Service.Abstract
{
    public interface IStudentService :IService<Student>
    {
        Task<List<GetStudentByIdDto>> GetAllStudents(List<Expression<Func<Student,object>>> includes);
        IQueryable<Student> GetAllStudentsAsQueryable();
        Task<GetStudentByIdDto?> GetStudentById(int id, List<Expression<Func<Student, object>>>? includes);
        Task<DbMessageModel<Student>> CreateStudent(Student student);

        Task<DbMessageModel<Student>> EditStudentAsync(Student student);
        Task<DbMessageModel<string>> DeleteStudentAsync(int id);
        Expression<Func<Student, object>> GetOrderingProperty(StudentOrdering parameter);
        Task<bool> IsEmailUnique(string email);
        Task<bool> IsEmailUniqueExcludeSelf(string email, int id);
    }
}
