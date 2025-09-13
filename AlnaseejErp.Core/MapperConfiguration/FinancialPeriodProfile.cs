using AlnaseejErp.Domain.DTOs.AccountingManagement;
using AlnaseejErp.Domain.Entities;

namespace AlnaseejErp.Core.MapperConfiguration
{
    public partial class MapperConfig
    {
        public void FinancialPeriodProfile()
        {
            CreateMap<FinancialPeriodDtl, FinancialPeriodDtlDto>().ReverseMap();
            CreateMap<FinancialPeriodHdr, FinancialPeriodHdrDto>().ReverseMap();
        }
    }
}
