using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
namespace AlnaseejErp.Shared.UnitOfWork
{
    public class UnitOfWork<TContext> : IUnitOfWork where TContext : DbContext
    {
        public DbContext Context { get; }
        private IServiceProvider _serviceProvider { get; set; }
        private Dictionary<Type, object> _repositories;

        public UnitOfWork(DbContext dbContext, IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
            Context = dbContext;
        }

        public void Dispose()
        {
            Context.Dispose();
        }
        public void RollbackTransaction()
        {
            if (Context.Database.CurrentTransaction != null)
                Context.Database.RollbackTransaction();
        }
        public TRepository GetRepository<TRepository>() where TRepository : IRepository
        {
            if (_repositories == null)
                _repositories = new Dictionary<Type, object>();

            var type = typeof(TRepository);

            if (!_repositories.ContainsKey(type))
                _repositories[type] = _serviceProvider.GetService(typeof(TRepository));

            return (TRepository)_repositories[type];
        }

        public int SaveChange()
        {
            return Context.SaveChanges();
        }

        public async Task<int> SaveChangeAsync()
        {
            try
            {
                return await Context.SaveChangesAsync();
            }
            catch (Exception e)
            {
                throw e;
            }
        }
    }
}
