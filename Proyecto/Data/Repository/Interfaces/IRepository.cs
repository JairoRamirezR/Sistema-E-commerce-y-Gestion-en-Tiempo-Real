using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Proyecto.Data.Repository.Interfaces
{
    public interface IRepository<T> where T : class
    {
        void Add(T entity);

        T Get(Expression<Func<T, bool>> filter, string? includeProperties = null);

        IEnumerable<T> GetAll(Expression<Func<T, bool>>? filter = null, string? includeProperties = null);

        void Remove(T entity);

        void RemoveRange(IEnumerable<T> entities);

        Task<T> GetAsync(Expression<Func<T, bool>> filter, string? includeProperties = null);

        Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>>? filter = null, Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null, string? includeProperties = null);
    }
}
