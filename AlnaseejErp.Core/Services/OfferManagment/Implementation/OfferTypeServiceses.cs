using AlnaseejErp.Core.Services.OfferManagement.Abstraction;
using AlnaseejErp.Domain.Abstraction.OfferManagment;
using AlnaseejErp.Domain.Abstraction.ProductManagement;
using AlnaseejErp.Domain.DTOs.OfferManagment;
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
    public class OfferTypeServices : IOfferTypeServices
    {
        private readonly IOfferTypeRepository _offerTypeRepository;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public OfferTypeServices(IOfferTypeRepository offerTypeRepository, IMapper mapper, IUnitOfWork uow)
        {
            _offerTypeRepository = offerTypeRepository;
            _mapper = mapper;
            _uow = uow;
        }


        
       
       public async Task <PaginationObject<OfferTypeDto>> GetAllOfferType(int pageNum, int pageSize)
        {
            var OfferTypeList = (await _offerTypeRepository.GetAllAsync()).OrderByDescending(x=>x.Id).ProjectTo<OfferTypeDto>(_mapper.ConfigurationProvider);

            return Shared.Helpers.PaginationHelper.Create(OfferTypeList, pageNum, pageSize);

        }
    }
}
