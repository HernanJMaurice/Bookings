using System.Linq.Expressions;

namespace Bookings.Domain.Abstractions
{
    public abstract class Specification<T>
    {
        public abstract Expression<Func<T, bool>> ToExpression();

        public bool IsSatisfiedBy(T entity) => ToExpression().Compile()(entity);
    }
}
