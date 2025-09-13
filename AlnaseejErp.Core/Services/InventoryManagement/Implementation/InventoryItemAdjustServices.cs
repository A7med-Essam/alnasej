using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AlnaseejErp.Shared.UnitOfWork;
using AutoMapper;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Core.Services.InventoryManagement.Abstraction;
using AlnaseejErp.Domain.DTOs.InventoryManagement;
using AlnaseejErp.Domain.Abstraction.InventoryManagement;
using AlnaseejErp.Domain.Abstraction.Administration;
using AlnaseejErp.Domain.Abstraction.ProductManagement;
using AlnaseejErp.Shared.Helpers;
using AlnaseejErp.Shared.Enum;
using Microsoft.AspNetCore.Http;

namespace AlnaseejErp.Core.Services.InventoryManagement
{
    public class InventoryItemAdjustmentServices : IInventoryItemAdjustmentServices
    {
        private readonly IItemRepository _itemRepository;
        private readonly IItemsStoresRepository _itemsStoresRepository ;


        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public InventoryItemAdjustmentServices(IItemRepository itemRepository
            ,IItemsStoresRepository itemsStoresRepository
            , IMapper mapper, IUnitOfWork uow)
        {
            _itemRepository = itemRepository;
            _itemsStoresRepository = itemsStoresRepository;
            _mapper = mapper;
            _uow = uow;
        }

        public async Task<bool> SaveInventoryItemAdjustment(InventoryItemAdjustmentDto inventoryItemAdjustmentDto)
        {
            try
            {
                var itemStore = _itemsStoresRepository.GetAll(x => x.FId == inventoryItemAdjustmentDto.StoreItemId).FirstOrDefault();
                if (itemStore == null)
                {
                    //TODO : Log exception 
                    throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.ZeroQuantitiy);
                }
                itemStore.FQuantity = inventoryItemAdjustmentDto.CurrQuantitiy;

                await _itemsStoresRepository.UpdateAsync(itemStore);
                var result = _uow.SaveChange();
                return result > 0;

            }
            catch (Exception ex)
            {
                if (ex is BusinessException businessException)
                    throw;
                throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Failed);
            }
        }
        public async Task<InventoryItemAdjustmentDto> SearchInventoryItem(int branchId, int storeId, int subStoreId, long ItemId)
        {
            try
            {
                var itemsStore = await _itemsStoresRepository.GetAsync(i => i.FBranchId == branchId && i.FStoreId == storeId && i.FSubStoreId == subStoreId && i.FItemId == ItemId);
                if(itemsStore==null)
                {
                    //TODO : Log exception 
                    throw new BusinessException(StatusCodes.Status400BadRequest,ErrorMessages.ZeroQuantitiy);
                }
                InventoryItemAdjustmentDto inventoryItemAdjustmentDto = new()
                {
                    CurrQuantitiy = itemsStore.FQuantity,
                    StoreItemId = itemsStore.FId
                };
                return inventoryItemAdjustmentDto;

            }

            catch (Exception ex)
            {
                if (ex is BusinessException businessException)
                    throw;
                throw new BusinessException(StatusCodes.Status400BadRequest,ErrorMessages.Failed);
            }
        }


    }
}
