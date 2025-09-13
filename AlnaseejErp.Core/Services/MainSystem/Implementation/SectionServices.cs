using AlnaseejErp.Core.Services.MainSystem.Abstraction;
using AlnaseejErp.Domain.Abstraction.MainSystem;
using AlnaseejErp.Domain.DTOs.MainSystem;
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

namespace AlnaseejErp.Core.Services.MainSystem.Implementation
{
    public class SectionServices : ISectionServices
    {
        private readonly ISectionRepository _sectionRepository;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public SectionServices(ISectionRepository sectionRepository, IMapper mapper, IUnitOfWork uow)
        {
            _sectionRepository = sectionRepository;
            _mapper = mapper;
            _uow = uow;
        }

        public async Task<PaginationObject<SectionDto>> GetAllSections(int pageNum, int pagSize)
        {
            try
            {
                var sectionEntity = (await _sectionRepository.GetAllAsync(f => !f.IsDeleted)).OrderByDescending(x=>x.Id)
                    .ProjectTo<SectionDto>(_mapper.ConfigurationProvider);
                return Shared.Helpers.PaginationHelper.Create(sectionEntity, pageNum, pagSize);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<SectionDto> GetSectionById(int sectionID)
        {
            try
            {
                var sectionEntity = await _sectionRepository.GetAsync(a => a.Id == sectionID);
                if (sectionEntity == null)
                    return null;
                return _mapper.Map<SectionDto>(sectionEntity);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<bool> CreateSection(SectionDto sectionDto)
        {
            var sectionEntity = _mapper.Map<HrSection>(sectionDto);
            await _sectionRepository.AddAsync(sectionEntity);
            var result = await _uow.SaveChangeAsync();
            return result > 0;
        }

        public async Task<bool> UpdateSection(SectionDto sectionDto)
        {
            var sectionEntity = await _sectionRepository.GetAsync(a => a.Id == sectionDto.Id);
            if (sectionEntity == null)
                return false;
            sectionEntity = _mapper.Map<HrSection>(sectionDto);
            await _sectionRepository.UpdateAsync(sectionEntity);
            var result = await _uow.SaveChangeAsync();
            return result > 0;
        }

        public async Task<bool> DeleteSection(int sectionID)
        {
            var sectionEntity = await _sectionRepository.GetAsync(a => a.Id == sectionID);
            if (sectionEntity == null)
                return false;
            sectionEntity.IsDeleted = true;
            await _sectionRepository.UpdateAsync(sectionEntity);
            var result = await _uow.SaveChangeAsync();
            return result > 0;
        }
    }
}
