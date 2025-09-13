using AlnaseejErp.Core.Services.ProductManagement.Abstraction;
using AlnaseejErp.Domain.Abstraction.ProductManagement;
using AlnaseejErp.Domain.DTOs.ProductManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.UnitOfWork;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.ProductManagement.Implementation
{
    public class ItemServiceses : IItemServices
    {
        #region Private Properties
        private readonly IItemRepository _itemRepository;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        #endregion Private Properties

        #region CTORS
        public ItemServiceses(IItemRepository itemRepository, IMapper mapper, IUnitOfWork uow)
        {
            _itemRepository = itemRepository;
            _mapper = mapper;
            _uow = uow;
        }
        #endregion CTORS

        #region Utilities
        public void ItemFilter(ref IQueryable<TblItem> tblItems, ItemSearchDto iSrchDto)
        {
            //code Filter
            if (iSrchDto.ItemCodeEqual != 0)
            {
                tblItems = tblItems.Where(a => a.FId == iSrchDto.ItemCodeEqual);
            }
            else if (iSrchDto.ItemCodeGreaterThan != 0)
            {
                tblItems = tblItems.Where(a => a.FId > iSrchDto.ItemCodeEqual);

            }
            else if (iSrchDto.ItemCodeSmallerThan < long.MaxValue && iSrchDto.ItemCodeSmallerThan > 0)
            {
                tblItems = tblItems.Where(a => a.FId < iSrchDto.ItemCodeEqual);
            }

            //Describtion Filter
            if (iSrchDto.ItemDescribtionEqual != "")
            {
                tblItems = tblItems.Where(a => a.FDescription == iSrchDto.ItemDescribtionEqual);

            }
            else if (iSrchDto.ItemDescribtionContain != "")
            {
                tblItems = tblItems.Where(a => a.FDescription.Contains(iSrchDto.ItemDescribtionContain));

            }
            else if (iSrchDto.ItemDescribtionEmpty == "Empty")
            {
                tblItems = tblItems.Where(a => a.FDescription == "" || a.FDescription == null);

            }
            //Name Filter
            if (iSrchDto.ItemNameEqual != "")
            {
                tblItems = tblItems.Where(a => a.FName == iSrchDto.ItemNameEqual);

            }
            else if (iSrchDto.ItemNameContain != "")
            {
                tblItems = tblItems.Where(a => a.FName.Contains(iSrchDto.ItemNameContain));

            }
            else if (iSrchDto.ItemNameEmpty == "Empty")
            {
                tblItems = tblItems.Where(a => a.FName == "" || a.FName == null);

            }
            //Unit Type Filter
            if (iSrchDto.ItemunitEqual != "")
            {
                tblItems = tblItems.Where(a => a.FUnitType == iSrchDto.ItemunitEqual);

            }
            else if (iSrchDto.ItemunitContain != "")
            {
                tblItems = tblItems.Where(a => a.FUnitType.Contains(iSrchDto.ItemunitContain));

            }
            else if (iSrchDto.ItemunitEmpty != "")
            {
                tblItems = tblItems.Where(a => a.FUnitType == "Empty");

            }
            // priceL filter
            if (iSrchDto.ItemLargPriceEqual != 0)
            {
                tblItems = tblItems.Where(a => a.FUnitPriceL == iSrchDto.ItemLargPriceEqual);
            }
            else if (iSrchDto.ItemLargPriceGreaterThan != 0)
            {
                tblItems = tblItems.Where(a => a.FUnitPriceL > iSrchDto.ItemLargPriceGreaterThan);

            }
            else if (iSrchDto.ItemLargPriceSmallerThan < Decimal.MaxValue && iSrchDto.ItemLargPriceSmallerThan > 0)
            {
                tblItems = tblItems.Where(a => a.FUnitPriceL < iSrchDto.ItemLargPriceSmallerThan);
            }
            // priceM filter
            if (iSrchDto.ItemMediumPriceEqual != 0)
            {
                tblItems = tblItems.Where(a => a.FUnitPriceM == iSrchDto.ItemMediumPriceEqual);
            }
            else if (iSrchDto.ItemMediumPriceGreaterThan != 0)
            {
                tblItems = tblItems.Where(a => a.FUnitPriceM > iSrchDto.ItemMediumPriceGreaterThan);

            }
            else if (iSrchDto.ItemMediumPriceSmallerThan < Decimal.MaxValue && iSrchDto.ItemMediumPriceSmallerThan > 0)
            {
                tblItems = tblItems.Where(a => a.FUnitPriceM < iSrchDto.ItemMediumPriceSmallerThan);
            }
            //XXX Small Price filter
            if (iSrchDto.ItemXXXSmallPriceEqual != 0)
            {
                tblItems = tblItems.Where(a => a.FUnitPriceXxs == iSrchDto.ItemXXXSmallPriceEqual);
            }
            else if (iSrchDto.ItemXXXSmallPriceGreaterThan != 0)
            {
                tblItems = tblItems.Where(a => a.FUnitPriceXxs > iSrchDto.ItemXXXSmallPriceEqual);

            }
            else if (iSrchDto.ItemXXXSmallPriceSmallerThan < Decimal.MaxValue && iSrchDto.ItemXXXSmallPriceSmallerThan > 0)
            {
                tblItems = tblItems.Where(a => a.FUnitPriceXxs < iSrchDto.ItemXXXSmallPriceSmallerThan);
            }
            //XX Small Price
            if (iSrchDto.ItemXXSmallPriceEqual != 0)
            {
                tblItems = tblItems.Where(a => a.FUnitPriceXxs == iSrchDto.ItemXXSmallPriceEqual);
            }
            else if (iSrchDto.ItemXXSmallPriceGreaterThan != 0)
            {
                tblItems = tblItems.Where(a => a.FUnitPriceXxs > iSrchDto.ItemXXSmallPriceGreaterThan);

            }
            else if (iSrchDto.ItemXXSmallPriceSmallerThan < Decimal.MaxValue && iSrchDto.ItemXXSmallPriceSmallerThan > 0)
            {
                tblItems = tblItems.Where(a => a.FUnitPriceXxs < iSrchDto.ItemXXSmallPriceSmallerThan);
            }
            //x ItemSmallestPrice  filter
            if (iSrchDto.ItemSmallestPriceEqaul != 0)
            {
                tblItems = tblItems.Where(a => a.FUnitPriceXs == iSrchDto.ItemSmallestPriceEqaul);
            }
            else if (iSrchDto.ItemXXSmallPriceGreaterThan != 0)
            {
                tblItems = tblItems.Where(a => a.FUnitPriceXs > iSrchDto.ItemSmallestPriceGreaterThan);

            }
            else if (iSrchDto.ItemXXSmallPriceSmallerThan < Decimal.MaxValue && iSrchDto.ItemXXSmallPriceSmallerThan > 0)
            {
                tblItems = tblItems.Where(a => a.FUnitPriceXs < iSrchDto.ItemXXSmallPriceSmallerThan);
            }
            //save Limit 
            if (iSrchDto.SaveLimitEqual != 0)
            {
                tblItems = tblItems.Where(a => a.Safety == iSrchDto.SaveLimitSallerThan);
            }
            else if (iSrchDto.SaveLimitGreaterThan != 0)
            {
                tblItems = tblItems.Where(a => a.Safety > iSrchDto.SaveLimitGreaterThan);

            }
            else if (iSrchDto.SaveLimitSallerThan < float.MaxValue && iSrchDto.SaveLimitSallerThan > 0)
            {
                tblItems = tblItems.Where(a => a.Safety < iSrchDto.SaveLimitSallerThan);
            }

            //ReorderPoint
            if (iSrchDto.ReorderPointEqual != 0)
            {
                tblItems = tblItems.Where(a => a.FReOrderPoint == iSrchDto.ReorderPointEqual);
            }
            else if (iSrchDto.ReorderPointGreaterThan != 0)
            {
                tblItems = tblItems.Where(a => a.FReOrderPoint > iSrchDto.ReorderPointGreaterThan);

            }
            else if (iSrchDto.ReorderPointSmallerThan < float.MaxValue && iSrchDto.ReorderPointSmallerThan > 0)
            {
                tblItems = tblItems.Where(a => a.FReOrderPoint < iSrchDto.ReorderPointSmallerThan);
            }
            //FabricWidth
            if (iSrchDto.FabricWidthEqaul != 0)
            {
                tblItems = tblItems.Where(a => a.FReOrderPoint == iSrchDto.FabricWidthEqaul);
            }
            else if (iSrchDto.FabricWidthGreaterThan != 0)
            {
                tblItems = tblItems.Where(a => a.FReOrderPoint > iSrchDto.FabricWidthGreaterThan);

            }
            else if (iSrchDto.FabricWidthSmallerThan < Decimal.MaxValue && iSrchDto.FabricWidthSmallerThan > 0)
            {
                tblItems = tblItems.Where(a => a.FReOrderPoint < iSrchDto.FabricWidthSmallerThan);
            }

        }

        #endregion Utilities

        #region Public Methods
        public async Task<bool> CreateItem(TblItemDto itemDto)
        {
            var ItemEntity = _mapper.Map<TblItem>(itemDto);
            await _itemRepository.AddAsync(ItemEntity);
            var result = await _uow.SaveChangeAsync();
            return result > 0;
        }

        public async Task<bool> DeleteItem(long ItemId)
        {
            var ItemEntity = await _itemRepository.GetAsync(a => a.FId == ItemId);
            if (ItemEntity == null)
                return false;
            ItemEntity.FDeleted = true;
            await _itemRepository.UpdateAsync(ItemEntity);
            var result = await _uow.SaveChangeAsync();
            return result > 0;
        }

        public async Task<PaginationObject<TblItemDto>> GetAllItems(int pageNum, int pagSize)
        {
            int Skip = (pageNum - 1) * pagSize;
            var ItemsList =( await _itemRepository.GetAllAsync()).OrderByDescending(x=>x.FId).ProjectTo<TblItemDto>(_mapper.ConfigurationProvider);
            return Shared.Helpers.PaginationHelper.Create(ItemsList, pageNum, pagSize);
        }

        public async Task<PaginationObject<TblItemDto>> GetAllItemsFilterd(ItemSearchDto iSrchDto, int pageNum, int pagSize)
        {
            int Skip = (pageNum - 1) * pagSize;
            var ItemsList = await _itemRepository.GetAllAsync();
            if (ItemsList == null)
                return null;
            if (iSrchDto != null)
                ItemFilter(ref ItemsList, iSrchDto);
            var res =ItemsList.OrderByDescending(x => x.FId).ProjectTo<TblItemDto>(_mapper.ConfigurationProvider);
            return Shared.Helpers.PaginationHelper.Create(res, pageNum, pagSize);

        }

        public async Task<PaginationObject<TblItemDto>> GetItemsByGroupID(long GroupID, int pageNum, int pageSize)
        {
            int Skip = (pageNum - 1) * pageSize;
            var ItemsList = (await _itemRepository.GetAllAsync(i => i.FGroupId.HasValue && i.FGroupId.Value == GroupID && i.FDeleted.HasValue && !i.FDeleted.Value))
                .OrderByDescending(x=>x.FId).ProjectTo<TblItemDto>(_mapper.ConfigurationProvider);
            return Shared.Helpers.PaginationHelper.Create(ItemsList, pageNum, pageSize);
        }

        public async Task<TblItemDto> GetItemById(long itmeID)
        {
            var ItemEntity = await _itemRepository.GetAsync(a => a.FId == itmeID);
            if (ItemEntity == null)
                return null;
            var ItemEntityDto = _mapper.Map<TblItemDto>(ItemEntity);
            return ItemEntityDto;
        }

        public async Task<bool> UpdateItem(TblItemDto itemDto)
        {
            var ItemEntity = await _itemRepository.GetAsync(a => a.FId == itemDto.FId);
            if (ItemEntity == null)
                return false;
            ItemEntity = _mapper.Map<TblItem>(itemDto);
            await _itemRepository.UpdateAsync(ItemEntity);
            var result = await _uow.SaveChangeAsync();
            return result > 0;

        }

        public IEnumerable<CommonSimpleDTO> Search(string txt)
        {
            return _itemRepository.GetAll(x => (x.FName.Contains(txt) || x.FId.ToString().Contains(txt)) && x.FDeleted == false && !String.IsNullOrEmpty(txt)).ProjectTo<CommonSimpleDTO>(_mapper.ConfigurationProvider);
        }
        #endregion Public Methods
    }
}
