using AlnaseejErp.Domain.Abstraction.ProductionManagement;
using AlnaseejErp.Domain.DTOs.ProductManagement;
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
    public class SP_ProductionWorkers_SelectByOrderIDRepository : ISP_ProductionWorkers_SelectByOrderIDRepository
    {
        private readonly ERP_TestContext _context;
        public SP_ProductionWorkers_SelectByOrderIDRepository(ERP_TestContext context)
        {
            _context = context;
        }

        

        public List<ProductionOrderWorkerDto> GetProductionOrderWorkers( int orderID )
        {
            try
            {
                object[] parameters = { orderID };

                var storedName = "[dbo].[SP_ProductionWorkers_SelectByOrderID] {0}";
                var result = _context.SP_ProductionWorkers_SelectByOrderIDDtos
                                .FromSqlRaw<ProductionOrderWorkerDto>(storedName, parameters).ToList();
                return result;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}
