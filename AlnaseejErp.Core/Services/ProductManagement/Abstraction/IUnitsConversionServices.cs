using AlnaseejErp.Domain.DTOs.ProductManagement;
using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.ProductManagement.Abstraction
{
    public interface IUnitsConversionServices
    {
        Task<PaginationObject<TblUnitsConversionDto>> GetAllIUnitsConversions(int pageNum, int pagSize);
        Task<TblUnitsConversionDto> GetUnitsConversionById(int itmeID);
        Task<bool> CreateUnitsConversion(TblUnitsConversionDto itemDto);
        Task<bool> UpdateUnitsConversion(TblUnitsConversionDto itemDto);
        Task<bool> DeleteUnitsConversion(int ItemId);
    }
}
