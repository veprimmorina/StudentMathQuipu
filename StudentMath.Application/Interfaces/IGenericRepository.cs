using StudentMath.Domain.Entities;

namespace StudentMath.Application.Interfaces
{
    public interface IGenericRepository<T> where T : class
    {
        Task<T?> GetByIdAsync(int id);
        Task<IEnumerable<T>> GetAllAsync();
        Task AddAsync(T entity);
        void Update(T entity);
        void Remove(T entity);
        Task SaveChangesAsync();
        IQueryable<T> Query();
        Task AddRangeAsync(List<T> entities);
    }
}
