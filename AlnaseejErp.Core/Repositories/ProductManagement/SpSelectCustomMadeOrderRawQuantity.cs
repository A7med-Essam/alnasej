using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Domain.Abstraction.ProductManagement;
using AlnaseejErp.Domain.DTOs.ProductionManagement.ProductionOrders;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.ProductManagement
{
    public class SpSelectCustomMadeOrderRawQuantity : ISpSelectCustomMadeOrderRawQuantity
    {
        private readonly ERP_TestContext _context;
        public SpSelectCustomMadeOrderRawQuantity(ERP_TestContext context)
        {
            _context = context;
        }

        public List<CustomeMadeBomDto> GetCustomMadeBom( int salesOrderID,int? branchID,int? storeID, int? subStoreID)
        {

            try
            {
                object[] parameters = {  salesOrderID ,branchID,storeID,subStoreID};

                var StoredName = "[SP_tblTransOutBom_SelectCustomMadeOrderRawQuantity] {0},{1},{2}, {3}";
                var PagesFieldsList = _context.Set<CustomeMadeBomDto>().FromSqlRaw<CustomeMadeBomDto>(StoredName, parameters).ToList();
              
                return PagesFieldsList;
            }
            catch (Exception e)
            {
                return null;
            }
        }
    }
}
