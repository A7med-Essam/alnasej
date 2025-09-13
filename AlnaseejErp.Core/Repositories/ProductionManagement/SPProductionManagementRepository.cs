using AlnaseejErp.Domain.Abstraction.ProductionManagement;
using AlnaseejErp.Domain.DTOs.ProductionManagement.ProductionOrders;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.DTOs.SP.PrintProductionOrder;
using AlnaseejErp.Domain.DTOs.SP.ProductionManagement;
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
    public class SPProductionManagementRepository : ISPProductionManagementRepository
    {
        private readonly ERP_TestContext _context;
        public SPProductionManagementRepository(ERP_TestContext context)
        {
            _context = context;
        }

        public IEnumerable<SP_GetNewProductionDto> GetNewProductionOrders(int pageNum, int pageSize)
        {
            try
            {
                object[] parameters = {};

                var storedName = "[dbo].[SP_GetNewProduction]";
                var result = _context.SP_GetNewProductionDtos
                                .FromSqlRaw<SP_GetNewProductionDto>(storedName, parameters).ToList();
                return result;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<BodyMeasurementFitType> GetAllBodyMeasurementFitTypes()
        {
            try
            {
                object[] parameters = { };

                var storedName = "[dbo].[SP_BodyMeasurementFitTypes_SelectAll]";
                var result = _context.BodyMeasurementFitTypes
                                .FromSqlRaw<BodyMeasurementFitType>(storedName, parameters).ToList();

                return new List<BodyMeasurementFitType>(result);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<ThobeLengthLevelType> ThobeLengthLevelTypes()
        {
            try
            {
                object[] parameters = { };

                var storedName = "[dbo].[SP_ThobeLengthLevelTypes_SelectAll]";
                var result = _context.ThobeLengthLevelTypes
                                .FromSqlRaw<ThobeLengthLevelType>(storedName, parameters).ToList();

                return new List<ThobeLengthLevelType>(result);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public SP_OrderInfoDto GetOrderInfo(long fId)
        {
            try
            {
                object[] parameters = { fId };
                var storedName = "[dbo].[SP_GetOrderInfo] {0}";
                var customerInfo = _context.SP_OrderInfoDtos
                                .FromSqlRaw<SP_OrderInfoDto>(storedName, parameters).AsEnumerable().FirstOrDefault();
                
                return customerInfo;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<SP_GetCustomerSizesBySalesOrderIdDto> GetCustomerSizesBySalesOrderId(long salesOrderId)
        {
            try
            {
                object[] parameters = { salesOrderId };
                var storedName = "[dbo].[SP_GetCustomerSizesBySalesOrderId] {0}";
                var customerSizes = _context.SP_GetCustomerSizesBySalesOrderIdDtos
                                .FromSqlRaw<SP_GetCustomerSizesBySalesOrderIdDto>(storedName, parameters).ToList();

                return customerSizes;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<SP_ManOrderRecieveDto> GetManOrderRecieves(int toBranchID, int storeFinish)
        {
            try
            {
                object[] parameters = { 
                    toBranchID, 
                    storeFinish 
                };
                var storedName = "[dbo].[SP_GetManOrderRecieve] {0},{1}";
                var manOrderReceives = _context.SP_ManOrderRecieveDtos
                                .FromSqlRaw<SP_ManOrderRecieveDto>(storedName, parameters).AsEnumerable().ToList();

                return manOrderReceives;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}
