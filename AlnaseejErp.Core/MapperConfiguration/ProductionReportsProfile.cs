
using AlnaseejErp.Domain.DTOs.ProductionManagement;
using AlnaseejErp.Domain.DTOs.ProductionManagement.ProductionOrders;
using AlnaseejErp.Domain.DTOs.ProductManagement;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;

namespace AlnaseejErp.Core.MapperConfiguration
{
    public partial class MapperConfig
    {
        public void ProductionReportsProfile()
        {
           CreateMap<ProductionWorker, WorkerwithCategoryReturnDto> ();
            CreateMap<ProductionWorkerCategory, CommonSimpleDTO>()
                .ForMember(des => des.Id, ops => ops.MapFrom(src => src.Id))
                .ForMember(des => des.Name, ops => ops.MapFrom(src => src.ArabicName));
            //  CreateMap<SP_ProductionWorkers_SelectByCategoryID, Sp_ProductionWorkerSearchDto >().ReverseMap();
            CreateMap<TblEmployee, CommonSimpleDTO>().ForMember(des => des.Id, ops => ops.MapFrom(src => src.FId))
                .ForMember(des => des.Name, ops => ops.MapFrom(src => src.FNameA));
            CreateMap<ManOrderHdrReceive, ManorderHdrReceiveDto>();
        }
    }
}
