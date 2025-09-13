using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Domain.DTOs.MainSystem;
using AlnaseejErp.Domain.DTOs.MainSystem.Customers;
using AlnaseejErp.Shared.DTOs;

namespace AlnaseejErp.Core.Services.MainSystem.Abstraction
{
    public interface ICustomerServices
    {
        Task<CustomerDto> Create(CustomerDto customerDto);
        Task<bool> Update(CustomerDto customerDto);
        Task<bool> Delete(int id);
        Task<CustomerDto> GetById(int id);
        Task<PaginationObject<CustomerDto>> GetAll( int pageNum, int pagSize);
        Task<PaginationObject<CustomerDto>> GetAllFilterd(CustomerSearchDto customerSearchDto,int pageNum, int pagSize);
        Task<PaginationObject<SimpleCustomerSeachReturnDto>> SearchCustomer(SimpleCustomerSearchDto customerSearchDto, int pageNum, int pageSize);
    }
}
