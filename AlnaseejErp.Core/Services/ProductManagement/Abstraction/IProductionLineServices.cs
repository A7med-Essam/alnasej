using AlnaseejErp.Domain.DTOs.ProductManagement;
using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.ProductManagement.Abstraction
{
    public interface IProductionLineServices
    {
        Task<PaginationObject<ProductionLineDto>> GetAll(int pageNum, int pagSize);
        //PaginationObject<ProductionLineDto> GetAllFilterd(ProductionLineSearchDto itemSearchDto, int pageNum, int pagSize);
        //Task<PaginationObject<ProductionLineDto>> GetByGroupID(long GroupID, int pageNum, int pageSize);
        Task<ProductionLineDto> GetById(int id);
        Task<bool> Create(ProductionLineDto dto);
        Task<bool> Update(ProductionLineDto dto);
        Task<bool> Delete(int id);
    }
}
