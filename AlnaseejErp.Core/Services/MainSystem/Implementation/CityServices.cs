using AlnaseejErp.Core.Services.MainSystem.Abstraction;
using System;
using System.Threading.Tasks;
using AlnaseejErp.Domain.Abstraction.MainSystem;
using AlnaseejErp.Domain.DTOs.MainSystem;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.UnitOfWork;
using AutoMapper;
using System.Collections.Generic;
using System.Linq;
using AlnaseejErp.Domain.DTOs.MainSystem.Cities;
using System.Data.Entity;
using AutoMapper.QueryableExtensions;

namespace AlnaseejErp.Core.Services.MainSystem.Implementation
{
    public class CityServices : ICityServices
    {
        private readonly ICityRepository _cityRepository;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        public CityServices(ICityRepository cityRepository, IUnitOfWork uow, IMapper mapper)
        {
            _cityRepository = cityRepository;
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<bool> CreateCity(CityDto cityDto)
        {
            var cityEntity = _mapper.Map<City>(cityDto);
            await _cityRepository.AddAsync(cityEntity);
            return await _uow.SaveChangeAsync() > 0;
        }

        public async Task<PaginationObject<CityModelDto>> GetAllCities(int pageNum, int pagSize)
        {
            //int Skip = (pageNum - 1) * pagSize;
            var res = (await _cityRepository.GetAllIncludeAsync(c => c.State)).OrderByDescending(x=>x.Id).ProjectTo<CityModelDto>(_mapper.ConfigurationProvider);
            //cityEntity = cityEntity.Skip(Skip).Take(pagSize);
            //if (cityEntity == null)
            //    return null;

            //var cityList = _mapper.Map<List<CityModelDto>>(cityEntity.OrderByDescending(a => a.ArabicName).ToList());
            //return new PaginationObject<CityModelDto>(cityList, cityList.Count, pageNum, pageNum);
            return Shared.Helpers.PaginationHelper.Create(res, pageNum, pagSize);
        }
        
        public async Task<CityModelDto> GetCityById(int id)
        {
            var cityEntity = await _cityRepository.GetIncludesAsync(a => a.Id == id && !a.IsDeleted,b=>b.State);
            if (cityEntity == null)
                return null;
            return _mapper.Map<CityModelDto>(cityEntity);
        }

        public async Task<bool> UpdateCity(CityDto cityDto)
        {
            var cityEntity = await _cityRepository.GetAsync(a => a.Id == cityDto.Id && !a.IsDeleted);
            if (cityEntity == null)
                return false;
             cityEntity = _mapper.Map<City>(cityDto);
            await _cityRepository.UpdateAsync(cityEntity);
            return await _uow.SaveChangeAsync() > 0;
        }
        
        public async Task<bool> DeleteCity(int Id)
        {
            try
            {
                var city = await _cityRepository.GetAsync(a => a.Id == Id);
                if (city == null)
                    return false;
                city.IsDeleted = true;
                await _cityRepository.UpdateAsync(city);
                return await _uow.SaveChangeAsync() > 0;

            }
            catch (Exception ex)
            {

                throw;
            }
        }
    }
}
