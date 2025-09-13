using System;
using System.Threading.Tasks;

namespace AlnaseejErp.Shared.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        TRepository GetRepository<TRepository>() where TRepository : IRepository;
        void RollbackTransaction();
        int SaveChange();
        Task<int> SaveChangeAsync();
    }
}
