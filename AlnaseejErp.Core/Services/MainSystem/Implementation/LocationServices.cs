using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Core.Services.MainSystem.Abstraction;
using AlnaseejErp.Domain.Abstraction.MainSystem;
using AlnaseejErp.Domain.DTOs.MainSystem;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.UnitOfWork;
using AutoMapper;
using AutoMapper.QueryableExtensions;

namespace AlnaseejErp.Core.Services.MainSystem.Implementation
{
    public class LocationServices : ILocationServices
    {
        private readonly ILocationRepository _locationRepository;
        private readonly ISPMainSystemRepository _sPMainSystemRepository;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        public LocationServices(ILocationRepository locationRepository,ISPMainSystemRepository sPMainSystemRepository, IUnitOfWork uow, IMapper mapper)
        {
            _locationRepository = locationRepository;
            _sPMainSystemRepository = sPMainSystemRepository;
            _uow = uow;
            _mapper = mapper;
        }


        public async Task<bool> Create(TblSubStoreDto tblSubStoreDto,int StoreId)
        {
           
            object[] param = new object[] { };
            // get the max ID of substore which belong to selecetd warehouse or store  +1
            var maxID =await _sPMainSystemRepository.getmaxcustId(StoreId);
            if (maxID == 1)
            {
                tblSubStoreDto.FSubStoreCode = int.Parse(StoreId.ToString() + "0" + maxID);
            }
            else
            {
                tblSubStoreDto.FSubStoreCode = maxID;
            }
            var SubStoreEntity = _mapper.Map<TblSubStore>(tblSubStoreDto);
            await _locationRepository.AddAsync(SubStoreEntity);
            return await _uow.SaveChangeAsync() > 0;
        }
        public async Task<PaginationObject<TblSubStoreDto>> GetAll(int pageNum, int pagSize)
        {
            int Skip = (pageNum - 1) * pagSize;
            var SubStoreEntity = (await _locationRepository.GetAllAsync(l => !l.FDeleted)).OrderByDescending(x=>x.FSubStoreName).ProjectTo<TblSubStoreDto>(_mapper.ConfigurationProvider);
            return Shared.Helpers.PaginationHelper.Create(SubStoreEntity, pageNum, pagSize);
        }
        public async Task<TblSubStoreDto> GetById(int id)
        {
            var SubStoreEntity = await _locationRepository.GetAsync(a => a.FSubStoreCode == id);
            if (SubStoreEntity == null)
                return null;
            return _mapper.Map<TblSubStoreDto>(SubStoreEntity);
        }
        public async Task<bool> Update(TblSubStoreDto tblSubStoreDto)
        {
            var CustomerEntity = await _locationRepository.GetAsync(a => a.FSubStoreCode == tblSubStoreDto.FSubStoreCode);
            if (CustomerEntity == null)
                return false;
            var SubStoreEntity2 = _mapper.Map<TblSubStore>(tblSubStoreDto);
            await _locationRepository.UpdateAsync(SubStoreEntity2);
            return await _uow.SaveChangeAsync() > 0;
        }

        public async Task<bool> Delete(int Id)
        {
            try
            {
                var location = await _locationRepository.GetAsync(a => a.FSubStoreCode == Id);
                if (location == null)
                    return false;

                location.FDeleted = true;
                _locationRepository.Update(location);
                return await _uow.SaveChangeAsync() > 0;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
