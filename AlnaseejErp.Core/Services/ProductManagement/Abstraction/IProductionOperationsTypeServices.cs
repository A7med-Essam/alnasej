using AlnaseejErp.Domain.DTOs.ProductManagement;
using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.ProductManagement.Abstraction
{
    public interface IProductionOperationsTypeServices
    {
        Task<PaginationObject<ProductionOperationsTypeDto>> GetAll(int pageNum, int pagSize);
        PaginationObject<ProductionOperationsTypeDto> GetAllFilterd(ProductionOperationsTypeSearchDto itemSearchDto, int pageNum, int pagSize);
        //Task<PaginationObject<ProductionOperationsTypeDto>> GetByGroupID(long GroupID, int pageNum, int pageSize);
        Task<ProductionOperationsTypeDto> GetById(int id);
        Task<bool> Create(ProductionOperationsTypeDto dto);
        Task<bool> Update(ProductionOperationsTypeDto dto);
        Task<bool> Delete(int id);
    }
}
