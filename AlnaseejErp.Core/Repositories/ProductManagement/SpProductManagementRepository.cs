using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Domain.Abstraction.ProductManagement;
using AlnaseejErp.Domain.DTOs.ProductManagement.Model;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.ProductManagement
{
    public class SpProductManagementRepository : ISpProductManagementRepository
    {
        private readonly ERP_TestContext _context; 
        public SpProductManagementRepository(ERP_TestContext context)
        {
            _context = context;
        }

        public async Task<List<SP_ManItemForProductionHdrDto>> GetAllModel()
        {
            try
            {
                var StoredName = "SP_manItemForProductionHdr_SelectAllUIG";
                var PagesFieldsList =  _context.Set<SP_ManItemForProductionHdrDto>().FromSqlRaw<SP_ManItemForProductionHdrDto>(StoredName).AsEnumerable()
                    .Select(o => new SP_ManItemForProductionHdrDto()
                    {
                        HdrID = o.HdrID,
                        ItemID = o.ItemID,
                        ModelNameEn = o.ModelNameEn,
                        ModelNameAr = o.ModelNameAr,
                        UnitID = o.UnitID,
                        UnitNameEn = o.UnitNameEn,
                        UnitNameAr = o.UnitNameAr,
                        FeatureID = o.FeatureID,
                        ModelDesc = o.ModelDesc,
                        fExpDate = o.fExpDate,
                        fRate = o.fRate,
                        fDesc = o.fDesc,
                        fDate = o.fDate,
                        fPosted = o.fPosted,
                        Selected = o.Selected,
                        fDateFrom = o.fDateFrom,
                        fDateTo = o.fDateTo,
                        fActive = o.fActive,
                        DiscountItem = o.DiscountItem,
                        UIG_ID = o.UIG_ID,
                        fUnitPrice = o.fUnitPrice,
                        Link = o.Link,
                        fDeleted = o.fDeleted,
                        PieceCost = o.PieceCost,
                        Saudi = o.Saudi,
                        CutterItemNo = o.CutterItemNo,
                        PlotterItemNo = o.PlotterItemNo,
                        LineID = o.LineID,
                    }).ToList();
                return  PagesFieldsList;
            }
            catch (Exception e)
            {
                return null;
            }
        }

        public List<ProductionManItemDtlComponentDto> GetModelDetailComponents(int modelID)
        {
            try
            {
                object[] parameters = { modelID };
                var storedName = "SP_manItemForProductionDtl_ModelComponents {0}";
                var modelDetails = _context.SP_ManItemForProductionDtlModelComponents
                    .FromSqlRaw<SP_ManItemForProductionDtlModelComponents>(storedName, parameters)
                    .Select(x => new ProductionManItemDtlComponentDto() {
                        ItemId = x.ItemID,
                        ItemName = x.ItemNameEn,
                        ItemNameA = x.ItemNameAr,
                        FQuantity = x.fQuantity,
                        Selected = x.Selected
                    }).ToList();

                return modelDetails;
            }
            catch (Exception e)
            {
                return null;
            }
        }
    }
}