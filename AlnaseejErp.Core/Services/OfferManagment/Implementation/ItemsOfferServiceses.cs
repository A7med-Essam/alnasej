using AlnaseejErp.Core.Services.OfferManagement.Abstraction;
using AlnaseejErp.Domain.Abstraction.OfferManagment;
using AlnaseejErp.Domain.Abstraction.OfferMangment;
using AlnaseejErp.Domain.Abstraction.ProductManagement;
using AlnaseejErp.Domain.DTOs.OfferManagment;
using AlnaseejErp.Domain.DTOs.OfferMangment;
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

namespace AlnaseejErp.Core.Services.OfferManagement.Implementation
{
    public class ItemsOfferServiceses : IItemsOfferServices
    {
        private readonly IItemsOfferRepository _itemsOfferRepository;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public ItemsOfferServiceses(IItemsOfferRepository itemsOfferRepository, IMapper mapper, IUnitOfWork uow)
        {
            _itemsOfferRepository = itemsOfferRepository;
            _mapper = mapper;
            _uow = uow;
        }

        public async Task<PaginationObject<ItemsOfferDto>> GetAllItemsOffer(int pageNum, int pagSize)
        {
            int Skip = (pageNum - 1) * pagSize;
            var ItemsOfferEntity = (await  _itemsOfferRepository.GetAllAsync(x=> !x.IsDeleted))
                .OrderByDescending(x=>x.Id).ProjectTo<ItemsOfferDto>(_mapper.ConfigurationProvider) ;
            return Shared.Helpers.PaginationHelper.Create(ItemsOfferEntity, pageNum, pagSize);
        }

        public async Task<ItemsOfferCreatUpdateDto> GetItemsOfferById(int id)
        {
            var ItemsOfferEntity = await _itemsOfferRepository.GetAsync(u => u.Id == id && !u.IsDeleted);
            if (ItemsOfferEntity == null)
                return null;

            return _mapper.Map<ItemsOfferCreatUpdateDto>(ItemsOfferEntity);
        }
        public async Task<bool> CreateItemsOffer(ItemsOfferCreatUpdateDto itemsOfferForCreatUpdateDto)
        {
            var itemsOffer = _mapper.Map<ItemsOffer>(itemsOfferForCreatUpdateDto);
            await _itemsOfferRepository.AddAsync(itemsOffer);
            return await _uow.SaveChangeAsync() > 0;
        }
        public async Task<bool> UpdateItemsOffer(ItemsOfferCreatUpdateDto itemsOfferForCreatUpdateDto)
        {
            var ItemsOfferEntity = await _itemsOfferRepository.GetAsync(u => u.Id == itemsOfferForCreatUpdateDto.Id && !u.IsDeleted);
            if (ItemsOfferEntity == null)
                return false;

            ItemsOfferEntity = _mapper.Map<ItemsOffer>(itemsOfferForCreatUpdateDto);
            await _itemsOfferRepository.UpdateAsync(ItemsOfferEntity);
            return await _uow.SaveChangeAsync() > 0;
        }
        public async Task<bool> DeleteItemsOffer(int id)
        {
            var ItemsOfferEntity = await _itemsOfferRepository.GetAsync(u => u.Id == id && !u.IsDeleted);
            ItemsOfferEntity.IsDeleted = true;
            await _itemsOfferRepository.UpdateAsync(ItemsOfferEntity);
            return await _uow.SaveChangeAsync() > 0;
        }
       

        
    }
}
