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
    public class SPReceiveProductionOrdersRepository : ISPReceiveProductionOrdersRepository
    {
        private readonly ERP_TestContext _context;
        public SPReceiveProductionOrdersRepository(ERP_TestContext context)
        {
            _context = context;
        }

        

        public IEnumerable<SP_GetmanOrderHdr_SelectToDeliverDto> GetRecieveProductioOrdersByBranchId(int BranchId)
        {
            try
            {
                object[] parameters = { BranchId };

                var storedName = "[dbo].[SP_manOrderHdr_SelectToDeliver] {0}";
                var result = _context.SP_GetmanOrderHdr_SelectToDeliverDtos
                                .FromSqlRaw<SP_GetmanOrderHdr_SelectToDeliverDto>(storedName, parameters).ToList();
                return result;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}
