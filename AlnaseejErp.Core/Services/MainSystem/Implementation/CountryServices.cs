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
     public class CountryServices: ICountryServices
    {
        private readonly ICountryRepository _countryRepository;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        public CountryServices( ICountryRepository countryRepository,IUnitOfWork uow ,IMapper mapper )
        {
            _countryRepository = countryRepository;
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<bool> CreateCountry(CountryDto countryDto)
        {
            var countryEntity = _mapper.Map<Country>(countryDto);
            await _countryRepository.AddAsync(countryEntity);
            return await _uow.SaveChangeAsync() > 0;
        }

        public async Task<bool> DeleteCountry(int id)
        {
            var countryEntity = await _countryRepository.GetAsync(a => a.Id == id && !a.IsDeleted);
            countryEntity.IsDeleted = true;
            await _countryRepository.UpdateAsync(countryEntity);
            return await _uow.SaveChangeAsync() > 0;
        }


        public async Task<PaginationObject<CountryDto>> GetAll(int pageNum, int pagSize)
        {
            var res = (await _countryRepository.GetAllAsync(a => !a.IsDeleted)).OrderByDescending(x => x.Id).ProjectTo<CountryDto>(_mapper.ConfigurationProvider);
            return Shared.Helpers.PaginationHelper.Create(res, pageNum, pagSize);
        }

        public async Task<CountryDto> GetById(int id)
        {
            var countryEntity = await _countryRepository.GetAsync(a => a.Id == id  && !a.IsDeleted);
            if (countryEntity == null)
                return null;
            return _mapper.Map<CountryDto>(countryEntity);
        }

        public async Task<bool> UpdateCountry(CountryDto countryDto)
        {
            var countryEntity = await _countryRepository.GetAsync(a => a.Id == countryDto.Id  && !a.IsDeleted);
            if (countryEntity == null)
                return false;
            countryEntity = _mapper.Map<Country>(countryDto);
            await _countryRepository.UpdateAsync(countryEntity);
            return await _uow.SaveChangeAsync() > 0;
        }
    }
}
