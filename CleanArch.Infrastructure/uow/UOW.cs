using CleanArch.Infrastructure.Abstraction;
using CleanArch.Infrastructure.Data;
using CleanArch.Infrastructure.Models;
using CleanArch.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanArch.Infrastructure.uow
{
    public class UOW : IUOW
    {
        private readonly ApplicationDbContext _context;

        public IStudentRepository StudentRepository { get; }
        public IDepartmentRepository DepartmentRepository { get; }
        public UOW(ApplicationDbContext context)
        {
            _context = context;
            StudentRepository = new StudentRepository(_context);
            DepartmentRepository = new DepartmentRepository(_context);
        }

        public void Dispose()
        {
            _context.Dispose();
        }

        public async Task<bool> SaveAsync()
        {
            await _context.SaveChangesAsync();
            return true;
            
        }
    }
}
