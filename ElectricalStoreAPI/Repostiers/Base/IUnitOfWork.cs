namespace ElectricalStoreAPI.Repostiers.Base
{
    public interface IUnitOfWork : IDisposable
    {
        IMainRepoistory<T> Repository<T>() where T : class;
        Task<int> SaveChangesAsync();
    }
}
