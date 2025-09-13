using AlnaseejErp.Domain.DTOs.ProductManagement;
using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.ProductManagement.Abstraction
{
    public interface IProductionOperationServices
    {
        Task<PaginationObject<ProductionOperationDto>> GetAll(int pageNum, int pagSize);
        PaginationObject<ProductionOperationDto> GetAllFilterd(ProductionOperationSearchDto itemSearchDto, int pageNum, int pagSize);
        //Task<PaginationObject<ProductionOperationDto>> GetByGroupID(long GroupID, int pageNum, int pageSize);
        Task<ProductionOperationCreateDto> GetById(int id);
        Task<bool> Create(ProductionOperationCreateDto dto);
        Task<bool> Update(ProductionOperationCreateDto dto);
        Task<bool> Delete(int id);
    }
}
