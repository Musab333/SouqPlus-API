using Application.Repositories;
using Infrastructure.Context;

namespace Infrastructure.Repositories
{
    public class GenericRrepository<T> : IGenericRrepository<T> where T : class
    {
        private readonly SouqPlusContext _dbContext;
        //private readonly DbSet<T> _dbSet;
        public GenericRrepository(SouqPlusContext dbContext)
        {
            _dbContext = dbContext;
            //_dbSet = _context.Set<T>();
        }
        public async Task<T> GetByIdAsync(int id)
        {
            return await _dbContext.Set<T>().FindAsync(id);
        }

        public IQueryable<T> GetAll()
        {
            return _dbContext.Set<T>().AsQueryable();
        }
        public async Task InsertAsync(T entity)
        {
            await _dbContext.Set<T>().AddAsync(entity);
        }

        public void Update(T entitiy)
        {
            _dbContext.Update(entitiy);
        }
        public void Delete(T entitiy)
        {
            _dbContext.Remove(entitiy);
        }


        public async Task<int> SaveChangesAsync()
        {
            return await _dbContext.SaveChangesAsync();
        }

    }
}
