namespace CleanArch.Service.Abstract
{
    public interface IService<T>
    {
        void IncludeTo(T entity, System.Linq.Expressions.Expression<Func<T, object?>> includeExpression);
    }
}