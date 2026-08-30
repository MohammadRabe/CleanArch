using CleanArch.Infrastructure.uow;
using CleanArch.Service.Abstract;
using System.Linq.Expressions;

namespace CleanArch.Service.StudentServices
{
    public abstract class BaseService<T> : IService<T>
    {
        protected readonly IUOW _uow;

        public BaseService(IUOW uow) 
        {
            _uow = uow;
        }

        public abstract void IncludeTo(T entity, Expression<Func<T, object?>> includeExpression);
    }
}