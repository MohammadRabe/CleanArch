using CleanArch.Infrastructure.Abstraction;
using CleanArch.Infrastructure.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanArch.Infrastructure.uow
{
    public interface IUOW : IDisposable
    {
        IStudentRepository StudentRepository { get; }
        IDepartmentRepository DepartmentRepository { get; }
        Task<bool> SaveAsync();
    }
}
