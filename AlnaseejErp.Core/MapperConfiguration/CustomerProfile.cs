
using AlnaseejErp.Domain.DTOs;
using AlnaseejErp.Domain.DTOs.MainSystem;
using AlnaseejErp.Domain.DTOs.MainSystem.Customers;
using AlnaseejErp.Domain.Entities;

namespace AlnaseejErp.Core.MapperConfiguration
{
    public partial class MapperConfig
    {
        public void CustomerProfile()
        {
           CreateMap<TblCustomer, CustomerDto>().ReverseMap();
           CreateMap<TblCustomer, SimpleCustomerSeachReturnDto>();

        }
    }
}
