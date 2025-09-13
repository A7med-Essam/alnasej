using AlnaseejErp.Domain.DTOs.ProductManagement;
using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.ProductManagement.Abstraction
{
    public interface IProductionSettingServices
    {
        Task<PaginationObject<ProductionSettingDto>> GetAll(int pageNum, int pagSize);
        PaginationObject<ProductionSettingDto> GetAllFilterd(ProductionSettingSearchDto searchDto, int pageNum, int pagSize);
        Task<ProductionSettingCreateDto> GetById(int id);
        Task<bool> Create(ProductionSettingCreateDto dto);
        Task<bool> Update(ProductionSettingCreateDto dto);
        Task<bool> Delete(int id);
    }
}
