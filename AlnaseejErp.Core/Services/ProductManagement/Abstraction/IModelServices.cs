
using System.Collections.Generic;
using System.Threading.Tasks;
using AlnaseejErp.Domain.DTOs.ProductManagement;
using AlnaseejErp.Domain.DTOs.ProductManagement.Model;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Shared.DTOs;

namespace AlnaseejErp.Core.Services.ProductManagement.Abstraction
{
    public interface IModelServices
    {
        Task<List<SP_ManItemForProductionHdrDto>> GetAllModel();
        Task<bool> UpdateActive(bool active, int hfHdrId);
        Task<bool> UpdateChkSaudi(bool saudi, int hfHdrId);
        Task<bool> CheckMain(int hfHdrId);
        // Task<bool> UpdateModelDetails(string ModelDesc, int hfHdrId);
        Task<bool> UpdateModelDetails(ProductionManItemDetailDto updateModelDetailDto);
        ProductionManItemDetailDto GetModelDetails(int modelID);
        List<ProductionManItemDtlComponentDto> GetModelDetailComponents(int modelID);
        Task<bool> AddManItem(ManItemForProductionDtlDto ManItemForProductionDtlDto);
        Task<bool> deleteManItem(int id);
        Task<List<ManItemForProductionCostDto>> GetAllProductionCost(int modelId);
        Task<bool> UpdateModelCost(List<ManItemForProductionCostDto> manItemForProductionCostDtos);
        Task<bool> AddProductionCost(ManItemForProductionCostDto ManItemCostForCreatDto);
        Task<bool> DeleteProductionCost(int id);
        Task<bool> UpdateProductionLine(ManItemForProductionHdrupdateDto manItemForProductionHdrupdateDto);
        Task<ManItemForProductionHdrDto> GetAllModelData(int HdrId);
    }
}