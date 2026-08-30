using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace CleanArch.Infrastructure.Abstraction
{
    public interface IRepository<T>
    {
        IQueryable<T> GetAll();
        void IncludeTo(T entity, Expression<Func<T, object?>> includeExpression);
        IDbContextTransaction BeginTransaction();
        Task<T?> GetById(int id);
        T Add(T entity);
        T Edit(T entity);
        bool Delete(int id);
    }
}
