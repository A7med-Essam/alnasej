using AlnaseejErp.Domain.DTOs.ProductManagement;
using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.ProductManagement.Abstraction
{
    public interface IManCostServices
    {
        Task<PaginationObject<ManCostDto>> GetAll(int pageNum, int pagSize);
        PaginationObject<ManCostDto> GetAllFilterd( int pageNum, int pagSize);
        Task<ManCostCreateDto> GetById(int id);
        Task<bool> Create(ManCostCreateDto dto);
        Task<bool> Update(ManCostCreateDto dto);
        Task<bool> Delete(int id);
    }
}
