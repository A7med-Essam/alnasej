
using AlnaseejErp.Domain.DTOs.SalesManagment;
using AlnaseejErp.Shared.DTOs;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.SalesManagment.Abstraction
{
    public interface ISalesOrderTypesServices
    {
        Task<PaginationObject<SalesOrderTypesDto>> GetAllSalesOrderType(int pageNum, int pageSize);
        Task<bool> CreateSalesOrderTypes(SalesOrderTypesDto salesOrderTypesDto);
        Task<bool> UpdateSalesOrderTypes(SalesOrderTypesDto salesOrderTypesDto);
        Task<SalesOrderTypesDto> GetSalesOrderTypeById(int salesOrederTypeId);
    }
}
