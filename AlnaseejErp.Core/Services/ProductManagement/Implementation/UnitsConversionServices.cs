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
    public class UnitsConversionServices : IUnitsConversionServices
    {
        #region Private Fields
        private readonly IUnitsConversionRepository _UnitsConversionRepository;
        private readonly IMeasurementUnitRepository _measurementUnitRepository;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        #endregion Private Properties

        #region CTORS
        public UnitsConversionServices(IUnitsConversionRepository iUnitsConversionRepository, IMeasurementUnitRepository measurementUnitRepository
            , IMapper mapper, IUnitOfWork uow)
        {
            _UnitsConversionRepository = iUnitsConversionRepository;
            _measurementUnitRepository = measurementUnitRepository;
            _mapper = mapper;
            _uow = uow;
        }

        public async Task<bool> CreateUnitsConversion(TblUnitsConversionDto unitsConversionDto)
        {
            try
            {


                var Entity = _mapper.Map<UnitsConversion>(unitsConversionDto);
                await _UnitsConversionRepository.AddAsync(Entity);
                var result = await _uow.SaveChangeAsync();
                return result > 0;
            }
            catch (Exception Ex)
            {

                throw;
            }
        }

        public async Task<bool> DeleteUnitsConversion(int Id)
        {
            try
            {


                var Entity = await _UnitsConversionRepository.GetAsync(a => a.Id == Id);
                if (Entity == null)
                    return false;
                Entity.IsDeleted = true;
                await _UnitsConversionRepository.UpdateAsync(Entity);
                var result = await _uow.SaveChangeAsync();
                return result > 0;
            }
            catch (Exception Ex)
            {

                throw;
            }
        }
        // Note there is no navigation property in  UnitsConversion Entitiy
        public async Task<Shared.DTOs.PaginationObject<TblUnitsConversionDto>> GetAllIUnitsConversions(int pageNum, int pagSize)
        {
            try
            {
                var UnitConversions =( await _UnitsConversionRepository.GetAllAsync(uc => !uc.IsDeleted))
                    .OrderByDescending(x=>x.Id)
                    .ProjectTo<TblUnitsConversionDto>(_mapper.ConfigurationProvider);
                var UnitConversionsDto = Shared.Helpers.PaginationHelper.Create(UnitConversions, pageNum, pagSize);
                foreach (var item in UnitConversionsDto.DataList)
                {
                    item.MeasurementUnitFromName = _measurementUnitRepository.Get(a => a.FId == item.MeasurementUnitFromId).FName;
                    item.MeasurementUnitFromNameA = _measurementUnitRepository.Get(a => a.FId == item.MeasurementUnitFromId).FNameA;
                    item.MeasurementUnitToName = _measurementUnitRepository.Get(a => a.FId == item.MeasurementUnitToId).FName;
                    item.MeasurementUnitToNameA = _measurementUnitRepository.Get(a => a.FId == item.MeasurementUnitToId).FNameA;
                }
                return UnitConversionsDto;

            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async Task<TblUnitsConversionDto> GetUnitsConversionById(int Id)
        {
            try
            {
                var UnitConversion = await _UnitsConversionRepository.GetAsync(uc => uc.Id == Id);
                if (UnitConversion == null)
                    return null;
                var UnitConversionDto = _mapper.Map<TblUnitsConversionDto>(UnitConversion);
                UnitConversionDto.MeasurementUnitFromName = _measurementUnitRepository.Get(m => m.FId == UnitConversionDto.MeasurementUnitFromId).FName;
                UnitConversionDto.MeasurementUnitFromNameA = _measurementUnitRepository.Get(m => m.FId == UnitConversionDto.MeasurementUnitFromId).FNameA;
                UnitConversionDto.MeasurementUnitToName = _measurementUnitRepository.Get(m => m.FId == UnitConversionDto.MeasurementUnitToId).FName;
                UnitConversionDto.MeasurementUnitToNameA = _measurementUnitRepository.Get(m => m.FId == UnitConversionDto.MeasurementUnitToId).FNameA;

                return UnitConversionDto;

            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<bool> UpdateUnitsConversion(TblUnitsConversionDto tblUnitsConversionDto)
        {
            try
            {


                var Entity = await _UnitsConversionRepository.GetAsync(a => a.Id == tblUnitsConversionDto.Id);
                if (Entity == null)
                    return false;
                Entity = _mapper.Map<UnitsConversion>(tblUnitsConversionDto);
                await _UnitsConversionRepository.UpdateAsync(Entity);
                var result = await _uow.SaveChangeAsync();
                return result > 0;
            }
            catch (Exception Ex)
            {

                throw;
            }
        }
        #endregion CTORS
    }
}
