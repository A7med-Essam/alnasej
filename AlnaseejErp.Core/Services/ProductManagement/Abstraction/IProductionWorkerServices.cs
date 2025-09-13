using AlnaseejErp.Domain.DTOs.ProductManagement;
using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.ProductManagement.Abstraction
{
    public interface IProductionWorkerServices
    {
        Task<PaginationObject<ProductionWorkerDto>> GetAll(int pageNum, int pagSize);
        PaginationObject<ProductionWorkerDto> GetAllFilterd(ProductionWorkerSearchDto itemSearchDto, int pageNum, int pagSize);
        //Task<PaginationObject<ProductionWorkerDto>> GetByGroupID(long GroupID, int pageNum, int pageSize);
        Task<ProductionWorkerCreateDto> GetById(int id);
        Task<string> Create(ProductionWorkerCreateDto dto);
        Task<bool> Update(ProductionWorkerCreateDto dto);
        Task<bool> Delete(int id);
    }
}
