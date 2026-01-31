using Microsoft.EntityFrameworkCore;
using StudentMath.Application.Interfaces;
using StudentMath.Infrastructure.Data;

namespace StudentMath.Infrastructure.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly StudentMathDbContext _context;
        protected readonly DbSet<T> _dbSet;

        public GenericRepository(StudentMathDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        public virtual async Task<T?> GetByIdAsync(int id) => await _dbSet.FindAsync(id);

        public virtual async Task<IEnumerable<T>> GetAllAsync() => await _dbSet.ToListAsync();

        public virtual async Task AddAsync(T entity) => await _dbSet.AddAsync(entity);

        public virtual void Update(T entity) => _dbSet.Update(entity);

        public virtual void Remove(T entity) => _dbSet.Remove(entity);

        public virtual async Task SaveChangesAsync() => await _context.SaveChangesAsync();

        public virtual IQueryable<T> Query() => _dbSet.AsQueryable();

        public virtual async Task AddRangeAsync(List<T> entities)
        {
            await _dbSet.AddRangeAsync(entities);
        }
    }
}
