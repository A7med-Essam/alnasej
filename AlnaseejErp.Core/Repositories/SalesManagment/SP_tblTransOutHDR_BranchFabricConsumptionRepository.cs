using AlnaseejErp.Domain.Abstraction.SalesManagment;
using AlnaseejErp.Domain.DTOs.SalesManagment.SalesOrder;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.DTOs.SP.SalesManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Repositories.SalesManagment
{
    public class SP_tblTransOutHDR_BranchFabricConsumptionRepository : ISP_tblTransOutHDR_BranchFabricConsumptionRepository
    {
        private readonly ERP_TestContext _context;
        public SP_tblTransOutHDR_BranchFabricConsumptionRepository(ERP_TestContext context)
        {
            _context = context;
        }

        public IEnumerable<SP_tblTransOutHDR_BranchFabricConsumptionDto> GetBranchFabricConsumption(int BranchID, int StoreID, DateTime DateFrom, DateTime DateTo)
        {
            try
            {
                object[] parameters = {BranchID ,StoreID , DateFrom.ToString("yyyy-MM-dd"), DateTo.ToString("yyyy-MM-dd")};

                var SpResult = "[dbo].[SP_tblTransOutHDR_BranchFabricConsumption] {0},{1},{2},{3}";
                var result = _context.SP_tblTransOutHDR_BranchFabricConsumptionDtos
                                .FromSqlRaw<SP_tblTransOutHDR_BranchFabricConsumptionDto>(SpResult, parameters).ToList();

                return result;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        
        
    }
}
