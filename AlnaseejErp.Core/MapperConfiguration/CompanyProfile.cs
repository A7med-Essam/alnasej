
using AlnaseejErp.Domain.DTOs;
using AlnaseejErp.Domain.DTOs.MainSystem;
using AlnaseejErp.Domain.Entities;

namespace AlnaseejErp.Core.MapperConfiguration
{
    public partial class MapperConfig
    {
        public void CompanyProfile()
        {
           CreateMap<Company, CompanyDto>().ReverseMap();


        }
    }
}
