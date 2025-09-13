using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Domain.Abstraction;
using AlnaseejErp.Domain.Abstraction.InventoryManagement;
using AlnaseejErp.Domain.Abstraction.MainSystem;
using AlnaseejErp.Domain.DTOs;
using AlnaseejErp.Domain.DTOs.InventoryManagement.Count;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Shared.UnitOfWork
{
    public class GenericSPRepository<T> : IGenericSPRepository<T> where T : class
    {
        private DbContext _dbContext;
        private DbSet<T> _dbSet;

        public GenericSPRepository(DbContext context)
        {
            _dbContext = context;
            _dbSet = _dbContext.Set<T>();

        }
        public void Dispose()
        {
            _dbContext.Dispose();
        }
        public async Task<IEnumerable<T>> GetAsync(string procedureName,  object[] prarameters)
        {
            try
            {
                var result = _dbSet.FromSqlRaw(procedureName, prarameters).AsEnumerable();

                return result;
            }
            catch (Exception ex)
            {

                return null;
            }
        }



    }
}
