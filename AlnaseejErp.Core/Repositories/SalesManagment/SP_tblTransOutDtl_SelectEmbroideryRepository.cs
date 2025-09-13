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
    public class SP_tblTransOutDtl_SelectEmbroideryRepository : ISp_tblTransOutDTL_SelectEmbroideryRepository
    {
        private readonly ERP_TestContext _context;
        public SP_tblTransOutDtl_SelectEmbroideryRepository(ERP_TestContext context)
        {
            _context = context;
        }

        public IEnumerable<Sp_tblTransOutDTL_SelectEmbroideryDto> SelectEmbroidery(int branchID, int UserID, DateTime DateTo, DateTime DateFrom)
        {
            try
            {
                object[] parameters = { branchID, UserID, DateFrom.ToString("yyyy-MM-dd"), DateTo.ToString("yyyy-MM-dd") };

                var SpResult = "[dbo].[SP_tblTransOutDTL_SelectEmbroidery] {0},{1},{2},{3} ";
                var result = _context.Sp_tblTransOutDTL_SelectEmbroideryDtos
                                .FromSqlRaw<Sp_tblTransOutDTL_SelectEmbroideryDto>(SpResult, parameters).AsEnumerable()
                                .Select(a => new Sp_tblTransOutDTL_SelectEmbroideryDto()
                                {
                                    fTransID = a.fTransID,
                                    fItemID = a.fItemID,
                                    FTatreezOptionID = a.FTatreezOptionID,
                                    fQuantity = a.fQuantity,
                                    ItemDesc = a.ItemDesc,
                                    ItemDescAr = a.ItemDescAr,
                                    ItemNameAR = a.ItemNameAR,
                                    ItemNameEN = a.ItemNameEN,
                                    ModelDesc = a.ModelDesc,
                                    DescOption = a.DescOption,
                                    Price = a.Price,
                                    Options = a.Options,
                                    TotalQuantity = a.TotalQuantity

                                })
                                .ToList();

                return result;
            }
            catch (Exception ex)
            {
                throw new NotImplementedException(ex.ToString());
            }
        }
    }
}
