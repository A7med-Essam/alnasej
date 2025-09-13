using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Core.Services.MainSystem.Abstraction;
using AlnaseejErp.Domain.Abstraction.Administration;
using AlnaseejErp.Domain.Abstraction.MainSystem;
using AlnaseejErp.Domain.DTOs.MainSystem;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.UnitOfWork;
using AutoMapper;

namespace AlnaseejErp.Core.Services.MainSystem.Implementation
{
    public class StoreServices : IStoreServices
    {


        private readonly ISPMainSystemRepository _spMainSystemRepository;
        private readonly IStoreRepository _storeRepository;

        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        public StoreServices(ISPMainSystemRepository spMainSystemRepository, IUnitOfWork uow, IMapper mapper, IStoreRepository storeRepository)
        {
            _spMainSystemRepository = spMainSystemRepository;
            _storeRepository = storeRepository;
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<bool> CreateStore(StoreDto storeDto)
        {
            var storeEntity = _mapper.Map<TblStore>(storeDto);
            await _storeRepository.AddAsync(storeEntity);
            return await _uow.SaveChangeAsync() > 0;
        }

        public async Task<bool> DeleteStore(int id)
        {
            var storeEntity = await _storeRepository.GetAsync(a => a.FId == id && !a.FDeleted);
            storeEntity.FDeleted = true;
            await _storeRepository.UpdateAsync(storeEntity);
            return await _uow.SaveChangeAsync() > 0;
        }

        public async Task<PaginationObject<SP_GetTblStoresDto>> GetAllStores(int pageId, int take)
        {
            return await _spMainSystemRepository.GetAllStores(pageId, take);
        }

        public async Task<StoreDto> GetStoreById(int id)
        {
            var departmentEntity = await _storeRepository.GetAsync(a => a.FId == id && !a.FDeleted );
            if (departmentEntity == null)
                return null;
            return _mapper.Map<StoreDto>(departmentEntity);
        }

        public async Task<bool> UpdateStore(StoreDto storeDto)
        {
            var storeEntity = await _storeRepository.GetAsync(a => a.FId == storeDto.FId  && !a.FDeleted);
            if (storeEntity == null)
                return false;
            storeEntity = _mapper.Map<TblStore>(storeDto);
            await _storeRepository.UpdateAsync(storeEntity);
            return await _uow.SaveChangeAsync() > 0;
        }
    }
}
