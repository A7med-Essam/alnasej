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
    public class ItemTypeServices : IItemTypeServices
    {
        private readonly IItemTypeRepository _itemTypeRepository;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public ItemTypeServices(IItemTypeRepository itemTypeRepository, IMapper mapper, IUnitOfWork uow)
        {
            _itemTypeRepository = itemTypeRepository;
            _mapper = mapper;
            _uow = uow;
        }


        public async Task<PaginationObject<TblItemsTypeDto>> GetAllItemsType(int pageNum, int pagSize)
        {

            var res = (await _itemTypeRepository.GetAllAsync()).OrderByDescending(x=>x.Fid).ProjectTo<TblItemsTypeDto>(_mapper.ConfigurationProvider);
            return Shared.Helpers.PaginationHelper.Create(res, pageNum, pagSize);

        }


    }
}
