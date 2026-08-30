using CleanArch.Infrastructure.Abstraction;
using CleanArch.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace CleanArch.Infrastructure.Repositories
{
    public abstract class BaseRepository<T> : IRepository<T>
        where T : class
    {
        private readonly ApplicationDbContext _context;

        public BaseRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public T Add(T entity)
        {
            _context.Add(entity);
            return entity;
        }

        public IDbContextTransaction BeginTransaction()
        {
            return _context.Database.BeginTransaction();
        }

        public bool Delete(int id)
        {
            var entity = _context.Set<T>().Find(id) ?? null;
            if (entity == null) return false;
            _context.Set<T>().Remove(entity);
            return true;
        }

        public T Edit(T entity)
        {
            _context.Update(entity);
            return entity;
        }

        public IQueryable<T> GetAll() 
            => _context.Set<T>().AsNoTracking();


        public async Task<T?> GetById(int id) => await _context.Set<T>().FindAsync(id) ?? null;

        public void IncludeTo(T entity, Expression<Func<T, object?>> includeExpression)
        {
            if (includeExpression != null)
            {
                _context.Entry(entity).Reference(includeExpression).Load();
            }
        }
    }
}
