using AlnaseejErp.Domain.Abstraction.ProductionManagement;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.DTOs.SP.PrintProductionOrder;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Repositories.ProductionManagement
{
    public class SPProductionReportsRepository : ISPProductionReportsRepository
    {
        private readonly ERP_TestContext _context;
        public SPProductionReportsRepository(ERP_TestContext context)
        {
            _context = context;
        }

        public IEnumerable<Sp_ProductionWorkerSearchDto> GetProductionworkerByCatId(int CatId)
        {
            try
            {
                object[] parameters = { CatId };

                var SpResult = "[dbo].[SP_ProductionWorkers_SelectByCategoryID] {0} ";
                var result = _context.Sp_ProductionWorkerSearchDtos
                                .FromSqlRaw<Sp_ProductionWorkerSearchDto>(SpResult, parameters).ToList();

                //return new PaginationObject<Sp_ProductionWorkerSearchDto>(result, result.Count());
                return result;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public IEnumerable<Sp_ProductionWorkerOrderDto> GetProductionworkerOrder(int WorkrerId, DateTime Datefrom , DateTime Dateto)
        {
            try
            {
                //DateTime? dt1 = Datefrom;
                //DateTime? dt2 = Dateto;
                object[] parameters = { WorkrerId, Datefrom.ToString("yyyy-MM-dd"),Dateto.ToString("yyyy-MM-dd") };
            

                var SpResult = "[dbo].[SP_ProductionWorkers_OrdersByWorkerID] {0},{1},{2} ";
                var result = _context.Sp_ProductionWorkerOrderDtos
                                .FromSqlRaw<Sp_ProductionWorkerOrderDto>(SpResult, parameters).ToList();

                return result;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public IEnumerable<Sp_ProductionOrderCostDto> GetProductionWorkerOrderCost(int BranchId, DateTime Datefrom, DateTime Dateto, bool CustomerDelivery)
        {
            try
            {
                object[] parameters = { BranchId, Datefrom.ToString("yyyy-MM-dd"), Dateto.ToString("yyyy-MM-dd"), CustomerDelivery };

                var SpResult = "[dbo].[SP_tblTransOutHDR_SalesorderCost] {0},{1},{2},{3} ";
                var result = _context.Sp_ProductionOrderCostDtos
                                .FromSqlRaw<Sp_ProductionOrderCostDto>(SpResult, parameters).ToList();

                return result;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public IEnumerable<Sp_ProductionWorkerOrderTotalDto> GetProductionWorkerOrderTotal(int WorkrerId, DateTime Datefrom, DateTime Dateto, decimal WorkerPieceCost)
        {
            try
            {
                object[] parameters = { WorkrerId, Datefrom.ToString("yyyy-MM-dd"), Dateto.ToString("yyyy-MM-dd"), WorkerPieceCost };

                var SpResult = "[dbo].[SP_ProductionWorkers_OrderTotalsByWorkerID] {0},{1},{2},{3} ";
                var result = _context.Sp_ProductionWorkerOrderTotalDtos
                                .FromSqlRaw<Sp_ProductionWorkerOrderTotalDto>(SpResult, parameters).ToList();

                return result;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}
