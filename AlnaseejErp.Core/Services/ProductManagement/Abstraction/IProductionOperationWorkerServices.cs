using AlnaseejErp.Domain.DTOs.ProductManagement;
using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.ProductManagement.Abstraction
{
    public interface IProductionOperationWorkerServices
    {
        Task<PaginationObject<ProductionOperationWorkerDto>> GetAll(int pageNum, int pagSize);
        PaginationObject<ProductionOperationWorkerDto> GetAllFilterd(ProductionOperationWorkerSearchDto itemSearchDto, int pageNum, int pagSize);
        //Task<PaginationObject<ProductionWorkerDto>> GetByGroupID(long GroupID, int pageNum, int pageSize);
        Task<ProductionOperationWorkerCreateDto> GetById(int id);
        Task<string> Create(ProductionOperationWorkerCreateDto dto);
        Task<string> Update(ProductionOperationWorkerCreateDto dto);
        Task<bool> Delete(int id);
        Task<string> Update(List<ProductionWorkerEditDto> list);
    }
}
