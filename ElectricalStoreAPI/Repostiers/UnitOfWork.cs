using ElectricalStoreAPI.Data;
using ElectricalStoreAPI.Repostiers.Base;

namespace ElectricalStoreAPI.Repostiers
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly Dictionary<Type, object> _repositories = new();

        private readonly AppDbContext _context;
        public UnitOfWork( AppDbContext context )
        {
            _context = context;
        }

        public void Dispose()
        {
           _context.Dispose();
        }

        public IMainRepoistory<T> Repository<T>() where T : class
        {
            var type = typeof(T);

            if (!_repositories.ContainsKey(type))
            {
                var repositoryInstance = new MainRepoistory<T>(_context);
                _repositories[type] = repositoryInstance;
            }

            return (IMainRepoistory<T>)_repositories[type];
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
