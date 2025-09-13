using AlnaseejErp.Core.Repositories.ProductManagement;
using AlnaseejErp.Core.Repositories.SalesManagment;
using AlnaseejErp.Core.Services.SalesManagment.Abstraction;
using AlnaseejErp.Core.Services.SalesReports.Abstraction;
using AlnaseejErp.Domain.Abstraction.Administration;
using AlnaseejErp.Domain.Abstraction.InventoryManagement;
using AlnaseejErp.Domain.Abstraction.MainSystem;
using AlnaseejErp.Domain.Abstraction.ProductionManagement;
using AlnaseejErp.Domain.Abstraction.ProductManagement;
using AlnaseejErp.Domain.Abstraction.SalesManagment;
using AlnaseejErp.Domain.DTOs.ProductionManagement;
using AlnaseejErp.Domain.DTOs.SalesManagment;
using AlnaseejErp.Domain.DTOs.SalesManagment.CashTrans;
using AlnaseejErp.Domain.DTOs.SalesManagment.SalesOrder;
using AlnaseejErp.Domain.DTOs.SP.SalesManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.Helpers.DateTimeOperation;
using AlnaseejErp.Shared.UnitOfWork;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.SalesReports.Implementation
{
    public class PriceSearchServices : IPriceSearchServices
    {
        private readonly IItemsRepository _itemsREpository;
        private readonly ITatreezeOptionsRepository _tatreezeOptionsRepository;
        private readonly IThobeModelOptionsRepository _ThobeModelOptionsRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _uow;


        public PriceSearchServices(IMapper mapper, IUnitOfWork uow, IItemsRepository itemsRepository, ITatreezeOptionsRepository tatreezeOptionsRepository, IThobeModelOptionsRepository thobeModelOptionsRepository)
        {
            _itemsREpository = itemsRepository;
            _tatreezeOptionsRepository = tatreezeOptionsRepository;
            _ThobeModelOptionsRepository = thobeModelOptionsRepository;
            _mapper = mapper;
            _uow = uow;

        }



        public async Task<SearchItemDto> GetPriceByItem(int ID)
        {
            var price = await _itemsREpository.GetAsync(p => p.FId == ID && p.FActive == true && p.FDeleted == false);
            if (price == null)
                return null;
            return _mapper.Map<SearchItemDto>(price);
        }

        public async Task<SearchTatreezeDto> GetPriceByTatreezeOptions(int ID)
        {
            var price = await _tatreezeOptionsRepository.GetAsync(p => p.FId == ID);
            if (price == null)
                return null;
            return _mapper.Map<SearchTatreezeDto>(price);
        }

        public async Task<SearchThobeModelDto> GetPriceByThobeModel(int ID)
        {
            var price = await _ThobeModelOptionsRepository.GetAsync(p => p.Id == ID && p.Active == true && p.IsDeleted == false);
            if (price == null)
                return null;
            return _mapper.Map<SearchThobeModelDto>(price);
        }

        public async Task<SearchItembyAccessorynoDto> GetPriceByAccessoryno(int ID)
        {
            var price = await _itemsREpository.GetAsync(i => i.FId == ID && i.FActive == true && i.FDeleted == false);
            if (price == null)
                return null;
            return _mapper.Map<SearchItembyAccessorynoDto>(price);
        }
    }





}

