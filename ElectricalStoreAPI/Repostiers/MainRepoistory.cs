using ElectricalStoreAPI.Data;
using ElectricalStoreAPI.Repostiers.Base;
using Microsoft.EntityFrameworkCore;

namespace ElectricalStoreAPI.Repostiers
{
    public class MainRepoistory<T> : IMainRepoistory<T> where T : class
    {

        private readonly AppDbContext _context;
        private readonly DbSet<T> _dbSet;
        public MainRepoistory( AppDbContext context )
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }


        public async Task<IEnumerable<T>> GetAllAsync() => await _dbSet.ToListAsync();

        public async Task<T> GetByIdAsync( int id ) => await _dbSet.FindAsync(id) ?? throw new KeyNotFoundException($"Entity with id {id} not found.");


        public async Task<T> AddAsync( T entity )
        {
            await _dbSet.AddAsync(entity);
            return entity;
        }

        public async Task<T> UpdateAsync( int id, T entity )
        {
            var existingEntity = await GetByIdAsync(id);
            if (existingEntity == null)
            {
                throw new KeyNotFoundException($"Entity with id {id} not found.");
            }

            _context.Entry(existingEntity).CurrentValues.SetValues(entity);
            return existingEntity;
        }

        public async Task<bool> DeleteAsync( int id )
        {
            var entity =  await GetByIdAsync(id);
            if (entity == null)
            {
                throw new KeyNotFoundException($"Entity with id {id} not found.");
            }

            _dbSet.Remove(entity);
            return true;
        }

       

       

       
    }
}
