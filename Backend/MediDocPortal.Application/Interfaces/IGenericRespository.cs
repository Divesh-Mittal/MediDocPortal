namespace MediDocPortal.Application.Interfaces
{
    public interface IGenericRepository<T> where T : class
    {
        public Task<bool> CreateAsync(T Entity);
        public Task<bool> UpdateAsync(T Entity);
        public Task<bool> DeleteAsync(T entity);
        public Task<IEnumerable<T>> GetAllAsync(Func<IQueryable<T>, IQueryable<T>>? queryShaper = null);
        public Task<T> GetByIdAsync(int id, Func<IQueryable<T>, IQueryable<T>>? queryShaper =null);
    }
}
