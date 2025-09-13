using AlnaseejErp.Domain.DTOs.AccountingManagement;
using AlnaseejErp.Domain.Entities;

namespace AlnaseejErp.Core.MapperConfiguration
{
    public partial class MapperConfig
    {
        public void TblJournalProfile()
        {
            CreateMap<TblJournalHdr, TblJournalHdrDto>().ReverseMap();
            CreateMap<TblJournalDtl, TblJournalDtlDto>().ReverseMap();
            CreateMap<TblJournalDtlCostingCenter, TblJournalDtlCostingCenterDto>().ReverseMap();
        }
    }
}
