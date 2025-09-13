using AlnaseejErp.Domain.DTOs.AccountingManagement;
using AlnaseejErp.Domain.Entities;

namespace AlnaseejErp.Core.MapperConfiguration
{
    public partial class MapperConfig
    {
        public void CashProfile()
        {
            CreateMap<TblCash, TblCashDto>().ReverseMap();
        }
    }
}
