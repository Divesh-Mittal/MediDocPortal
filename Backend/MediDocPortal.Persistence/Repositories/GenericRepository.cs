using MediDocPortal.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MediDocPortal.Persistence.Repositories
{
    internal class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        private readonly MediDocPortalDbContext _context;
        private readonly DbSet<T> _dbSet;

        public GenericRepository(MediDocPortalDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        public async Task<bool> CreateAsync(T entity)
        {
            var add = await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
            if (add != null)
                return true;
            return false;
        }

        public async Task<IEnumerable<T>> GetAllAsync(Func<IQueryable<T>, IQueryable<T>>? queryShaper)
        {
            IQueryable<T> query = _dbSet;
            if (queryShaper != null)
            {
                query = queryShaper(query);
            }
            return await query.ToListAsync();
        }

        public async Task<T> GetByIdAsync(int id, Func<IQueryable<T>, IQueryable<T>>? queryShaper)
        {
            IQueryable<T> query = _dbSet;
            if (queryShaper != null)
            {
                query = queryShaper(query);
            }
            return await query.FirstOrDefaultAsync(x => EF.Property<int>(x, "Id") == id);
        }

        public async Task<bool> UpdateAsync(T entity)
        {
            var add = _dbSet.Update(entity);
            await _context.SaveChangesAsync();
            if (add != null)
                return true;
            return false;
        }
        public async Task<bool> DeleteAsync(T entity)
        {
            _dbSet.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
