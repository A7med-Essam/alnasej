using AlnaseejErp.Core.Services.OfferManagement.Abstraction;
using AlnaseejErp.Domain.Abstraction.OfferManagment;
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
    public class GroupOfferServiceses : IGroupOfferServices
    {
        private readonly IGroupOfferRepository _groupOfferRepository;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public GroupOfferServiceses(IGroupOfferRepository groupOfferRepository, IMapper mapper, IUnitOfWork uow)
        {
            _groupOfferRepository = groupOfferRepository;
            _mapper = mapper;
            _uow = uow;
        }

        public async Task<PaginationObject<GroupOfferDto>> GetAllGroupOffer(int pageNum, int pagSize)
        {
          

            var res = (await _groupOfferRepository.GetAllAsync(x => !x.IsDeleted)).OrderByDescending(a => a.Id).ProjectTo<GroupOfferDto>(_mapper.ConfigurationProvider);

            return Shared.Helpers.PaginationHelper.Create(res, pageNum, pagSize);

        }


        public async Task<GroupOfferForCreatUpdateDto> GetGroupOfferById(int id)
        {
            var GroupOfferEntity = await _groupOfferRepository.GetAsync(u => u.Id == id && !u.IsDeleted);
            if (GroupOfferEntity == null)
                return null;

            return _mapper.Map<GroupOfferForCreatUpdateDto>(GroupOfferEntity);
        }


        public async Task<bool> CreateGroupOffer(GroupOfferForCreatUpdateDto groupOfferForCreatupdateDto)
        {
            var GroupOffer = _mapper.Map<Offer>(groupOfferForCreatupdateDto);
            await _groupOfferRepository.AddAsync(GroupOffer);
            return await _uow.SaveChangeAsync() > 0;
        }

        public async Task<bool> UpdateGroupOffer(GroupOfferForCreatUpdateDto groupOfferForCreatUpdateDto)
        {
            var GroupOfferEntity = await _groupOfferRepository.GetAsync(u => u.Id == groupOfferForCreatUpdateDto.Id && !u.IsDeleted);
            if (GroupOfferEntity == null)
                return false;

            GroupOfferEntity = _mapper.Map<Offer>(groupOfferForCreatUpdateDto);
            await _groupOfferRepository.UpdateAsync(GroupOfferEntity);
            return await _uow.SaveChangeAsync() > 0;
        }

        public async Task<bool> DeleteGroupOffer(int id)
        {
             var GroupOfferEntity = await _groupOfferRepository.GetAsync(u => u.Id == id && !u.IsDeleted);
            GroupOfferEntity.IsDeleted = true;
            await _groupOfferRepository.UpdateAsync(GroupOfferEntity);
            return await _uow.SaveChangeAsync() > 0; 
        }

        

        
        
       

        
    }
}
