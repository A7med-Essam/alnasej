using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Domain.DTOs.ProductManagement.Model;
using AlnaseejErp.Domain.DTOs.SP;

namespace AlnaseejErp.Domain.Abstraction.ProductManagement
{
    public interface ISpProductManagementRepository
    {
        Task<List<SP_ManItemForProductionHdrDto>> GetAllModel();
        List<ProductionManItemDtlComponentDto> GetModelDetailComponents(int modelID);
    }
}