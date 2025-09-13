using AlnaseejErp.Domain.DTOs.ProductManagement;
using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.ProductManagement.Abstraction
{
    public interface IProductionWorkerCategoryServices
    {
        Task<PaginationObject<ProductionWorkerCategoryDto>> GetAll(int pageNum, int pagSize);
        //PaginationObject<ProductionWorkerCategoryDto> GetAllFilterd(ProductionWorkerCategorySearchDto itemSearchDto, int pageNum, int pagSize);
        //Task<PaginationObject<ProductionWorkerCategoryDto>> GetByGroupID(long GroupID, int pageNum, int pageSize);
        Task<ProductionWorkerCategoryDto> GetById(int id);
        Task<bool> Create(ProductionWorkerCategoryDto dto);
        Task<bool> Update(ProductionWorkerCategoryDto dto);
        Task<bool> Delete(int id);
    }
}
