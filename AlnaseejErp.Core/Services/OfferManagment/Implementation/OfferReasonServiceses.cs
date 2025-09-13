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
    public class OfferReasonServices : IOfferReasonServices
    {
        private readonly IOfferReasonRepository _offerReasonRepository;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public OfferReasonServices(IOfferReasonRepository offerReasonRepository, IMapper mapper, IUnitOfWork uow)
        {
            _offerReasonRepository = offerReasonRepository;
            _mapper = mapper;
            _uow = uow;
        }

        public async Task<bool> CreateOfferReason(OfferReasonDto offerReasonDto)
        {
            var OfferReason = _mapper.Map<OfferReason>(offerReasonDto);
            await _offerReasonRepository.AddAsync(OfferReason);
            return await _uow.SaveChangeAsync() > 0;
        }

       

        public async Task<PaginationObject<OfferReasonDto>> GetAllOfferReason(int pageNum, int pagSize)
        {
            int Skip = (pageNum - 1) * pagSize;
            var OfferReasonEntity =(  await _offerReasonRepository.GetAllAsync( a=> !a.IsDeleted))
                .OrderByDescending(x=>x.Id).ProjectTo< OfferReasonDto>(_mapper.ConfigurationProvider);
            return Shared.Helpers.PaginationHelper.Create(OfferReasonEntity, pageNum, pagSize);

        }



        public async Task<OfferReasonDto> GetOfferReasonById(int id)
        {
            var OfferReasonEntity = await _offerReasonRepository.GetAsync(u => u.Id == id && !u.IsDeleted);
            if (OfferReasonEntity == null)
                return null;

            return _mapper.Map<OfferReasonDto>(OfferReasonEntity);
        }

        public async Task<bool> UpdateOfferReason(OfferReasonDto offerReasonDto)
        {
            var OfferReasonEntity = await _offerReasonRepository.GetAsync(u => u.Id == offerReasonDto.Id && !u.IsDeleted);
            if (OfferReasonEntity == null)
                return false;

            OfferReasonEntity = _mapper.Map<OfferReason>(offerReasonDto);
            await _offerReasonRepository.UpdateAsync(OfferReasonEntity);
            return await _uow.SaveChangeAsync() > 0;
        }
        public async Task<bool> DeleteOfferReason(int id)
        {
            var OfferReasonEntity = await _offerReasonRepository.GetAsync(u => u.Id == id && !u.IsDeleted);
            OfferReasonEntity.IsDeleted = true;
            await _offerReasonRepository.UpdateAsync(OfferReasonEntity);
            return await _uow.SaveChangeAsync() > 0;
        }
    }
}
