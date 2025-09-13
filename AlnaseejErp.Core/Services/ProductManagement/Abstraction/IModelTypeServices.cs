using AlnaseejErp.Domain.DTOs.ProductManagement;
using AlnaseejErp.Shared.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.ProductManagement.Abstraction
{
    public interface IModelTypeServices
    {
        Task<PaginationObject<TblModelTypeDto>> GetModelType(int pageNum, int pagSize);
        Task<TblModelTypeDto> GetModelTypeById(int ID);
        Task<bool> CreateModelType(TblModelTypeDto TblModelTypeDto);
        Task<bool> UpdateModelType(TblModelTypeDto TblModelTypeDto);
        Task<bool> DeleteModelType(int ID);
        IEnumerable<ModelTypelDto> GetList();
    }
}
