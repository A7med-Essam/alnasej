using AlnaseejErp.Domain.Abstraction.ProductionManagement;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.DTOs.SP.PrintProductionOrder;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Repositories.ProductionManagement
{
    public class SPUpdateItemStoreRepository : ISPUpdateItemStoreRepository
    {
        private readonly ERP_TestContext _context;
        public SPUpdateItemStoreRepository(ERP_TestContext context)
        {
            _context = context;
        }

        

        public void UpdateItemStore( long ItemID , int StoreID , int SubStoreID ,int fBranchCode ,int? FeatureID , decimal quant )
        {
            try
            {
                object[] parameters = { ItemID , StoreID, SubStoreID, fBranchCode, FeatureID , quant };

                var storedName = "[dbo].[UpdateItemStore] {0},{1},{2},{3},{4},{5}";
                var result = _context.Database.ExecuteSqlRaw(storedName, parameters);
                
            }
            catch (Exception ex)
            {
            }
        }
    }
}
