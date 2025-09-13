using AlnaseejErp.Domain.DTOs.ProductManagement;
using AlnaseejErp.Shared.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.ProductManagement.Abstraction
{
    public interface IModelTypeDetailServices
    {
        Task<PaginationObject<TblModelTypeDetailDto>> GetModelTypeDtl(int pageNum, int pagSize,int ModelTypeId);
        Task<TblModelTypeDetailDto> GetModelTypeDtlById(int ID);
        Task<bool> CreateModelTypeDtl(TblModelTypeDetailForCreatDto TblModelTypeDetailDto);
        Task<bool> UpdateModelTypeDtl(TblModelTypeDetailForCreatDto TblModelTypeDetailDto);
        Task<bool> DeleteModelTypeDtl(int ID);
    }
}
