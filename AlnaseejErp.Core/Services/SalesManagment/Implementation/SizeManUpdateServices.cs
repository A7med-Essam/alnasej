using AlnaseejErp.Core.Services.SalesManagment.Abstraction;
using AlnaseejErp.Domain.Abstraction.ProductionManagement;
using AlnaseejErp.Domain.Abstraction.ProductManagement;
using AlnaseejErp.Domain.Abstraction.SalesManagment;
using AlnaseejErp.Domain.DTOs.ProductionManagement;
using AlnaseejErp.Domain.DTOs.SalesManagment;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.Enum;
using AlnaseejErp.Shared.Helpers;
using AlnaseejErp.Shared.UnitOfWork;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.SalesManagment.Implementation
{
    public class SizeManUpdateServices : ISizeManUpdateServices
    {
        #region Private Properties
        private readonly IItemRepository _itemRepository;
        private readonly ITransOutDtlRepository _transOutDtlRepository;
        private readonly ITransOutHdrRepository _transOutHdrRepository;
        private readonly ITransOutManRepository _transOutManRepository;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        #endregion

        #region CTORS
        public SizeManUpdateServices(IItemRepository itemRepository,
            ITransOutDtlRepository transOutDtlRepository,
            ITransOutHdrRepository transOutHdrRepository,
            ITransOutManRepository transOutManRepository,
             IMapper mapper, IUnitOfWork uow)
        {
            _itemRepository = itemRepository;
            _transOutDtlRepository = transOutDtlRepository;
            _transOutHdrRepository = transOutHdrRepository;
            _transOutManRepository = transOutManRepository;
            _mapper = mapper;
            _uow = uow;
        }
        #endregion

        #region Public Methods
        public async Task<SizeManUpdateDto> GetSalesOrderSizes(long salesOrderId)
        {
            try
            {
                SizeManUpdateDto sizeManUpdateDto = new SizeManUpdateDto();
                var salesOrder = _transOutHdrRepository.GetAll(s => s.FId == salesOrderId && s.Lomar == 33 && s.FDeleted == false).AsNoTracking()
                    .Include(hdr => hdr.TblTransOutDtls)
                        .ThenInclude(dtl => dtl.TblTransOutMen)
                            .ThenInclude(tm => tm.Property)
                    .Include(hdr => hdr.FCust)
                    .FirstOrDefault();

                if (salesOrder == null)
                    throw new BusinessException(StatusCodes.Status200OK, ErrorMessages.Error_NotFound_Order);

                var items = await _itemRepository.GetAll().ToListAsync();
                sizeManUpdateDto.SalesOrderId = salesOrder.FId;
                sizeManUpdateDto.SalesorederDesc = salesOrder.FDesc;
                sizeManUpdateDto.CustomerName = salesOrder.FCust?.FName;
                sizeManUpdateDto.CustomerNameA = salesOrder.FCust?.FNameA;
                sizeManUpdateDto.CustomerId = salesOrder.FCustId;
                foreach (var itemdtl in salesOrder.TblTransOutDtls)
                {
                    sizeManUpdateDto.Models.Add(new TblTransoutDtlForSizesDto()
                    {
                        FId = itemdtl.FId,
                        FabricFName = items.FirstOrDefault(i => i.FId == itemdtl.FItemId)?.FName,
                        FabricFNameA = items.FirstOrDefault(i => i.FId == itemdtl.FItemId)?.FName,
                        FItemId = items.FirstOrDefault(i => i.FId == itemdtl.FItemId).FId,
                        FQuantity = itemdtl.FQuantity,
                        ItemDesc = itemdtl.ItemDesc,
                        ClothID = items.FirstOrDefault(d => (d.Fitemtype == 3 || d.Fitemtype == 6 || d.Fitemtype == 6) && d.FActive == true && !d.FDeleted.Value)?.FId,
                        ClothName = items.FirstOrDefault(d => (d.Fitemtype == 3 || d.Fitemtype == 6 || d.Fitemtype == 6) && d.FActive == true && !d.FDeleted.Value)?.FName,
                        ClothNameA = items.FirstOrDefault(d => (d.Fitemtype == 3 || d.Fitemtype == 6 || d.Fitemtype == 6) && d.FActive == true && !d.FDeleted.Value)?.FNameA,
                        ThobeSizes = _mapper.Map<List<TransOutManListItemDto>>(itemdtl.TblTransOutMen.Where(tm => tm.Property.SizeTypeId == (int)MeasurementTypesEnum.Thobe)),
                        SerwalSizes = _mapper.Map<List<TransOutManListItemDto>>(itemdtl.TblTransOutMen.Where(tm => tm.Property.SizeTypeId == (int)MeasurementTypesEnum.Serwal)),
                        SedarySizes = _mapper.Map<List<TransOutManListItemDto>>(itemdtl.TblTransOutMen.Where(tm => tm.Property.SizeTypeId == (int)MeasurementTypesEnum.Sedary)),
                    });
                }

                return sizeManUpdateDto;
            }
            catch (Exception ex)
            {
                if (ex is BusinessException businessException)
                    throw;
                throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Error_While_Getting_Data);
            }
        }

        public async Task<SizeManUpdateDto> UpdateSalesOrderSizes(SizeManUpdateDto sizeManUpdateDto)
        {
            try
            {
                var salesOrder = _transOutHdrRepository.GetAll(s => s.FId == sizeManUpdateDto.SalesOrderId)
                    .Include(hdr => hdr.TblTransOutDtls)
                        .ThenInclude(dtl => dtl.TblTransOutMen)
                          .ThenInclude(tm => tm.Property).SingleOrDefault();
                if (salesOrder == null)
                {
                    throw new Exception(ErrorMessages.Error_NotFound_Order.ToString());
                }
                salesOrder.FDesc = sizeManUpdateDto.SalesorederDesc;
                salesOrder.Lomar = Convert.ToInt32(ProductionOrderActions.Print);
                foreach (var itemdtl in salesOrder.TblTransOutDtls)
                {
                    //change fabric  
                    itemdtl.FItemId = sizeManUpdateDto.Models.Single(dtl => dtl.FId == itemdtl.FId).FItemId;
                    //update Sizes 
                    List<TransOutManListItemDto> modelsizesDtos = new List<TransOutManListItemDto>();
                    modelsizesDtos = sizeManUpdateDto.Models.Select(model => model.ThobeSizes.Where(s => s.FTransDtlId == itemdtl.FId))
                       .Concat(sizeManUpdateDto.Models.Select(model => model.SedarySizes.Where(s => s.FTransDtlId == itemdtl.FId)))
                       .Concat(sizeManUpdateDto.Models.Select(model => model.SerwalSizes.Where(s => s.FTransDtlId == itemdtl.FId)))
                       .SelectMany(x => x).ToList();
                    //_mapper.Map(modelsizesDtos, itemdtl.TblTransOutMen);

                    int i = 0;
                    foreach (var item in modelsizesDtos)
                    {
                        itemdtl.TblTransOutMen.ElementAt(i).FValue = item.FValue;
                        i++;
                    }
                }
                var result = await _transOutHdrRepository.UpdateAsync(salesOrder);
                if (await _uow.SaveChangeAsync() > 0)
                {
                   return await GetSalesOrderSizes(sizeManUpdateDto.SalesOrderId);
                }
                //TODO : Add exception here 
                return null;
            }
            catch (Exception ex)
            {

                throw;
            }

        }
        #endregion
    }
}
