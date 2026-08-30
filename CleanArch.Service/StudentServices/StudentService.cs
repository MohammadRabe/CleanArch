using CleanArch.Infrastructure.Abstraction;
using CleanArch.Infrastructure.uow;
using CleanArch.Service.Abstract;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Mapster;
using CleanArch.Data.Entities;
using CleanArch.Infrastructure.Models;
using CleanArch.Data.Dtos;
using CleanArch.Data.Helpers;

namespace CleanArch.Service.StudentServices
{
    public class StudentService : BaseService<Student>, IStudentService
    {

        public StudentService(IUOW uow) : base(uow)
        { }

        public async Task<DbMessageModel<Student>> CreateStudent(Student student)
        {
            var created = _uow.StudentRepository.Add(student);
            try
            {
                await _uow.SaveAsync();
                return new(true) { Data = created };
            }
            catch(Exception ex)
            {
                return new(false) { Errors = ex.Message};
            }

        }

        public async Task<List<GetStudentByIdDto>> GetAllStudents(List<Expression<Func<Student,object>>> includes)
        {
            var query = _uow.StudentRepository.GetAll();
            query = includes.Aggregate(query,(prev,current) => prev.Include(current));
            return await query.ProjectToType<GetStudentByIdDto>().ToListAsync();

        }

        public async Task<GetStudentByIdDto?> GetStudentById(int id, List<Expression<Func<Student, object>>>? includes)
        {
            var query = _uow.StudentRepository.GetAll();
            if (includes?.Any() ?? false)
                query = includes.Aggregate(query, (current, include) => current.Include(include));
            return (await query.FirstOrDefaultAsync(s => s.Id == id))?.Adapt<GetStudentByIdDto>();
        }
        public async Task<DbMessageModel<Student>> EditStudentAsync(Student student)
        {
            _uow.StudentRepository.Edit(student);
            try
            {
                await _uow.SaveAsync();
                return new(true) { Data=student};
            }
            catch(Exception ex)
            {
                return new(true) { Errors= ex.Message };
            }
        }

        public async Task<DbMessageModel<string>> DeleteStudentAsync(int id)
        {
            _uow.StudentRepository.Delete(id);
            var transaction = _uow.StudentRepository.BeginTransaction();
            try
            {

                await _uow.SaveAsync();

                // Do some stuff with the deletion
                //
                //

                await transaction.CommitAsync();
                return new(true) { Data ="student deleted successfully"};
            }
            catch(Exception ex)
            {
                await transaction.RollbackAsync();
                return new(false) { Errors=ex.Message};
            }
        }

        public async Task<bool> IsEmailUnique(string email)
        {
            var student = await _uow.StudentRepository.GetAll().FirstOrDefaultAsync(s => s.Email == email);
            return student == null;
        }
        public override void IncludeTo(Student entity, Expression<Func<Student, object?>> includeExpression)
        {
            _uow.StudentRepository.IncludeTo(entity,includeExpression);
        }




        public async Task<bool> IsEmailUniqueExcludeSelf(string email, int id)
        {
            return ! await _uow.StudentRepository.GetAll().AnyAsync(std => std.Email.Equals(email) && std.Id != id);
        }

        public IQueryable<Student> GetAllStudentsAsQueryable()
        => _uow.StudentRepository.GetAll();

        public Expression<Func<Student, object>> GetOrderingProperty(StudentOrdering parameter)
        {
            return parameter switch
            {
                StudentOrdering.StdId => std => std.Id,
                StudentOrdering.StdName => std => std
                .Localize(std.FirstNameAr,std.LastNameEn) + " " + std.Localize(std.FirstNameAr,std.FirstNameEn),
                StudentOrdering.StdDepartment => std => std.Localize(std.Department.NameAr,std.Department.NameEn),
                _ => std => std.Id
            };
        }
    }
}
