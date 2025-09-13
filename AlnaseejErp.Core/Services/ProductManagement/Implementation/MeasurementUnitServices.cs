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
    public class MeasurementUnitServices : IMeasurementUnitServices
    {
        private readonly IMeasurementUnitRepository _measurementUnitRepository;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public MeasurementUnitServices(IMeasurementUnitRepository measurementUnitRepository, IMapper mapper, IUnitOfWork uow)
        {
            _measurementUnitRepository = measurementUnitRepository;
            _mapper = mapper;
            _uow = uow;
        }

        public async Task<PaginationObject<TblSlsUnitDto>> GetAllMeasurementUnits(int pageNum , int pagSize)
        {
            try
            {
                var list = ( await _measurementUnitRepository.GetAllAsync(u => !u.IsDeleted))
                    .OrderByDescending(x=>x.FId).ProjectTo< TblSlsUnitDto>(_mapper.ConfigurationProvider);
                return Shared.Helpers.PaginationHelper.Create(list, pageNum, pagSize);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<TblSlsUnitDto> GetMeasurementUnitById(int measurementUnitID)
        {
            try
            {
                var measurementUnitEntity = await _measurementUnitRepository.GetAsync(a => a.FId == measurementUnitID);
                if (measurementUnitEntity == null)
                    return null;
                return _mapper.Map<TblSlsUnitDto>(measurementUnitEntity);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<bool> CreateMeasurementUnit(TblSlsUnitDto measurementUnitDto)
        {
            var measurementUnitEntity = _mapper.Map<TblSlsUnit>(measurementUnitDto);
            await _measurementUnitRepository.AddAsync(measurementUnitEntity);
            var result = await _uow.SaveChangeAsync();
            return result > 0;
        }

        public async Task<bool> UpdateMeasurementUnit(TblSlsUnitDto measurementUnitDto)
        {
            var measurementUnitEntity = await _measurementUnitRepository.GetAsync(a => a.FId == measurementUnitDto.FId);
            if (measurementUnitEntity == null)
                return false;
            measurementUnitEntity = _mapper.Map<TblSlsUnit>(measurementUnitDto);
            await _measurementUnitRepository.UpdateAsync(measurementUnitEntity);
            var result = await _uow.SaveChangeAsync();
            return result > 0;
        }

        public async Task<bool> DeleteMeasurementUnit(int measurementUnitID)
        {
            var measurementUnitEntity = await _measurementUnitRepository.GetAsync(a => a.FId == measurementUnitID);
            if (measurementUnitEntity == null)
                return false;
            measurementUnitEntity.IsDeleted = true;
            await _measurementUnitRepository.UpdateAsync(measurementUnitEntity);
            var result = await _uow.SaveChangeAsync();
            return result > 0;
        }
    }
}
