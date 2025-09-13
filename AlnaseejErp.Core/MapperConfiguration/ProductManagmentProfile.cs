
using AlnaseejErp.Domain.DTOs.ProductionManagement.ProductionOrders;
using AlnaseejErp.Domain.DTOs.ProductManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;
using System;
using System.Linq;

namespace AlnaseejErp.Core.MapperConfiguration
{
    public partial class MapperConfig
    {
        public void ProductManagmentProfile()
        {
            
            CreateMap<TblCollarOption, TblCollarOptionsDto>().ReverseMap();
            CreateMap<TblHashwaOption, TblHashwaOptionsDto>().ReverseMap();

            CreateMap<ButtonOption, TblButtonOptionsDto>().ReverseMap();
            CreateMap<KabakOption, TblKabakOptionsDto>().ReverseMap();
            CreateMap<SidePocketOption, TblSidePocketOptionsDto>().ReverseMap();
            CreateMap<SleeveJabzourOption, TblSleeveJabzourOptionsDto>().ReverseMap();

            CreateMap<TaktakOption, TblTaktakOptionsDto>().ReverseMap();
            CreateMap<TblPocketOption, TblPocketOptionsDto>().ReverseMap();
            CreateMap<TblSleeveOption, TblSleeveOptionsDto>().ReverseMap();
            CreateMap<TblZarzoorOption, TblZarzoorOptionsDto>().ReverseMap();
            CreateMap<ThobeAccessory, ThobeAccessoryDto>().ReverseMap();
            
            CreateMap<ManItemforProductionDtlCost, ManItemForProductionCostDto>().ReverseMap();

            CreateMap<ManItemForProductionCostDto, ManCostDto>()
                .ForMember(dest => dest.CostId, opt => opt.MapFrom(src => src.CostId));
            
            CreateMap<ManItemforProductionDtlCost, ManItemForProductionCostDto>().ReverseMap();
            CreateMap<ManCost, CommonSimpleDTO>().ForMember(des => des.Id, ops => ops.MapFrom(src => src.CostId))
               .ForMember(des => des.Name, ops => ops.MapFrom(src => src.FNameA));

            CreateMap<ProductionLine, CommonSimpleDTO>().ForMember(des => des.Id, ops => ops.MapFrom(src => src.Id))
                          .ForMember(des => des.Name, ops => ops.MapFrom(src => src.ArabicName));

            CreateMap<ManItemForProductionHdr ,ManItemForProductionHdrupdateDto > ().ReverseMap();
            

            CreateMap<TblCollarOption, CommonSimpleDTO>().ForMember(des => des.Id, ops => ops.MapFrom(src => src.FId))
               .ForMember(des => des.Name, ops => ops.MapFrom(src => src.Options));
            CreateMap<TblHashwaOption, CommonSimpleDTO>().ForMember(des => des.Id, ops => ops.MapFrom(src => src.FId))
                           .ForMember(des => des.Name, ops => ops.MapFrom(src => src.DescOption));
            CreateMap<ButtonOption, CommonSimpleDTO>().ForMember(des => des.Id, ops => ops.MapFrom(src => src.Id))
                           .ForMember(des => des.Name, ops => ops.MapFrom(src => src.ArabicName));
            CreateMap<KabakOption, CommonSimpleDTO>().ForMember(des => des.Id, ops => ops.MapFrom(src => src.Id))
                                       .ForMember(des => des.Name, ops => ops.MapFrom(src => src.ArabicName));
            CreateMap<SidePocketOption, CommonSimpleDTO>().ForMember(des => des.Id, ops => ops.MapFrom(src => src.Id))
                                       .ForMember(des => des.Name, ops => ops.MapFrom(src => src.ArabicName));
            CreateMap<SleeveJabzourOption, CommonSimpleDTO>().ForMember(des => des.Id, ops => ops.MapFrom(src => src.Id))
                                       .ForMember(des => des.Name, ops => ops.MapFrom(src => src.ArabicName));


            CreateMap<TaktakOption, CommonSimpleDTO>().ForMember(des => des.Id, ops => ops.MapFrom(src => src.Id))
              .ForMember(des => des.Name, ops => ops.MapFrom(src => src.ArabicName));
            CreateMap<TblPocketOption, CommonSimpleDTO>().ForMember(des => des.Id, ops => ops.MapFrom(src => src.FId))
              .ForMember(des => des.Name, ops => ops.MapFrom(src => src.DescOption));
            CreateMap<TblSleeveOption, CommonSimpleDTO>().ForMember(des => des.Id, ops => ops.MapFrom(src => src.FId))
              .ForMember(des => des.Name, ops => ops.MapFrom(src => src.DescOption));
            CreateMap<TblZarzoorOption, CommonSimpleDTO>().ForMember(des => des.Id, ops => ops.MapFrom(src => src.FId))
              .ForMember(des => des.Name, ops => ops.MapFrom(src => src.DescOption));
            CreateMap<ThobeAccessory, CommonSimpleDTO>().ForMember(des => des.Id, ops => ops.MapFrom(src => src.Id))
              .ForMember(des => des.Name, ops => ops.MapFrom(src => src.ArabicName));


            //CreateMap<TblItem, CommonSimpleDTO>().ForMember(des => des.Id, ops => ops.MapFrom(src => src.FId))
            //  .ForMember(des => des.Name, ops => ops.MapFrom(src => src.FNameA));
            CreateMap<TblTatreezOption, CommonSimpleDTO>().ForMember(des => des.Id, ops => ops.MapFrom(src => src.FId))
              .ForMember(des => des.Name, ops => ops.MapFrom(src => src.DescOption));

            CreateMap<TblModelType, TblModelTypeDto>().ReverseMap();
            CreateMap<TblModelType, CommonSimpleDTO>().ForMember(des => des.Id, ops => ops.MapFrom(src => src.Id))
            .ForMember(des => des.Name, ops => ops.MapFrom(src => src.NameA));
            CreateMap<TblModelTypeDetail, TblModelTypeDetailDto>().ReverseMap();
            CreateMap<TblModelTypeDetail, TblModelTypeDetailForCreatDto>().ReverseMap();
           

            CreateMap<ProductionOperationsType, CommonSimpleDTO>()
                              .ForMember(destination => destination.Name,
               opts => opts.MapFrom(source => source.ArabicName))
        ;
            CreateMap<ProductionOperationsType, ProductionOperationsTypeDto>().ReverseMap();
            CreateMap<ProductionSetting, ProductionSettingCreateDto>().ReverseMap();
            CreateMap<ProductionSetting, ProductionSettingDto>()
                      .ForMember(destination => destination.BranchName,
               opts => opts.MapFrom(source => source.Branch.FNameA))
                      .ForMember(destination => destination.OperationName,
               opts => opts.MapFrom(source => source.Operation.ArabicName))
                      .ForMember(destination => destination.StoreFinishName,
               opts => opts.MapFrom(source => source.StoreFinishNavigation.FNameA))
                      .ForMember(destination => destination.StoreInName,
               opts => opts.MapFrom(source => source.StoreInNavigation.FNameA))
                       .ForMember(destination => destination.StoreOutName,
               opts => opts.MapFrom(source => source.StoreOutNavigation.FNameA));
            CreateMap<ProductionWorker, ProductionWorkerDto>()
              .ForMember(destination => destination.WorkerName,
           opts => opts.MapFrom(source => source.Worker.FNameA));
            CreateMap<ProductionLine, ProductionLineDto>().ReverseMap();
            CreateMap<ProductionWorker, ProductionWorkerCreateDto>().ReverseMap();
            CreateMap<ProductionOperationWorker, ProductionOperationWorkerDto>()
                            .ForMember(destination => destination.WorkerName,
               opts => opts.MapFrom(source => source.Worker.FNameA))
            .ForMember(destination => destination.ProductionOperationName,
               opts => opts.MapFrom(source => source.ProductionOperation.ArabicName));
            CreateMap<ProductionOperationWorker, ProductionOperationWorkerCreateDto>()
                
                
                .ReverseMap();

            CreateMap<ProductionWorkersOrder, ProductionWorkerOrderEditDto>().ReverseMap();
            CreateMap<ProductionWorkerCategory, ProductionWorkerCategoryDto>().ReverseMap();

            CreateMap<ProductionWorkerCategory, CommonSimpleDTO>()
                .ForMember(destination => destination.Name,
               opts => opts.MapFrom(source => source.EnglishName))
            .ForMember(destination => destination.Id,
               opts => opts.MapFrom(source => source.Id));

            CreateMap<ProductionOperation, CommonSimpleDTO>()
                  .ForMember(destination => destination.Name,
               opts => opts.MapFrom(source => source.ArabicName))
                  .ForMember(destination => destination.Id,
               opts => opts.MapFrom(source => source.Id));

            CreateMap<ProductionOperation, ProductionOperationDto>()
                      .ForMember(destination => destination.ProductionLineName,
               opts => opts.MapFrom(source => source.ProductionLine.ArabicName));
            CreateMap<ProductionOperation, ProductionOperationCreateDto>().ReverseMap();
            CreateMap<ProductionOperation, CommonSimpleDTO>().ForMember(des => des.Id, ops => ops.MapFrom(src => src.Id))
                .ForMember(des => des.Name, ops => ops.MapFrom(src => src.ArabicName));
            CreateMap<TblModelTypeDetail, CommonSimpleDTO>()
                .ForMember(des => des.Id, ops => ops.MapFrom(src => src.Id))
                .ForMember(des => des.Name, ops => ops.MapFrom(src => src.NameA))
                .ForMember(des => des.Url, ops => ops.MapFrom(src => src.ImageUrl))
                .ForMember(des => des.ParentId, ops => ops.MapFrom(src => src.ModelTypeId));
            CreateMap<ManCost, ManCostCreateDto>().ReverseMap();
            CreateMap<ManCost, ManCostDto>()
                .ForMember(destination => destination.AccountName,
               opts => opts.MapFrom(source => source.Account.ArabicName));
            CreateMap<TblModelType, ModelTypelDto>()
                   .ForMember(destination => destination.Name,
               opts => opts.MapFrom(source => source.NameA))

                   .ForMember(destination => destination.DetailList,
               opts => opts.MapFrom(source => source.TblModelTypeDetails));


            CreateMap<TblModelTypeDetail, CommonSimpleDTO>()
                   .ForMember(destination => destination.Name,
               opts => opts.MapFrom(source => source.NameA))
                   .ForMember(destination => destination.Id,
               opts => opts.MapFrom(source => Convert.ToInt64((source.Id))))
                   .ForMember(destination => destination.ParentId,
               opts => opts.MapFrom(source => source.ModelTypeId));

            CreateMap<TblTransOutDtl, TransOutDto>().ReverseMap();
            
           CreateMap<ManOrderHdrReceive, ManorderHdrReceiveDto>().ReverseMap();
           CreateMap<ManOrderHdrReceive, ManorderHdrReceiveCreateDto>().ReverseMap();

        }
    }
}
