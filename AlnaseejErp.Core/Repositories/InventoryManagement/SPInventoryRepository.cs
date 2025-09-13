using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Domain.Abstraction.InventoryManagement;
using AlnaseejErp.Domain.Abstraction.MainSystem;
using AlnaseejErp.Domain.DTOs;
using AlnaseejErp.Domain.DTOs.InventoryManagement.Count;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.DTOs.SP.InventoryCount;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.InventoryManagement
{
    public class SPInventoryRepository : ISPInventoryRepository
    {
        private readonly ERP_TestContext _context;

        public SPInventoryRepository(ERP_TestContext context)
        {
            _context = context;
        }

        public async Task<List<Sp_ShowInventoryCountDto>> ShowInventoryCount(int branchId, int storeID, int subStoreId)
        {
            try
            {
                var result = _context.Set<Sp_ShowInventoryCountDto>().FromSqlRaw("SP_tblInventoryDtl_SelectByInventory {0},{1},{2} ", branchId, storeID, subStoreId).AsEnumerable()
                    .ToList();
                return result;
            }
            catch (Exception ex)
            {

                return null;
            }
        }

        public async Task<List<SP_InventoryHdrDto>> SearchInventoryCount( object[] paramters)
        {
            try
            {
                var result = _context.Set<SP_InventoryHdrDto>().FromSqlRaw("SP_tblInventoryHdr_SelectAll @InvID={0},@BranchID={1},@StoreID={2},@Description={4},@Posted ={5},@NotPosted={6},@TopX={15} ", paramters).AsEnumerable()
                    .ToList();
                return result;
            }
            catch (Exception ex)
            {

                return null;
            }
        }

        public async Task<List<SP_TransferHdrDto>> SearchTransferHdr(string stored ,object[] paramters)
        {
            try
            {
                var result = _context.Set<SP_TransferHdrDto>().FromSqlRaw(stored, paramters).AsEnumerable()
                    .ToList();
                return result;
            }
            catch (Exception ex)
            {

                return null;
            }
        }


        public async Task<SP_TransferHdrDto> GetTransferHdrById(object[] paramters)
        {
            try
            {
                var result = _context.Set<SP_TransferHdrDto>().FromSqlRaw("SP_tblTransferHDR_SelectByPK {0}", paramters).AsEnumerable();
                return result.FirstOrDefault();
            }
            catch (Exception ex)
            {

                return null;
            }
        }
    }
}
