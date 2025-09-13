using System;
using AlnaseejErp.Domain.Abstraction.SalesManagment;
using AlnaseejErp.Domain.DTOs.SalesManagment;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.UnitOfWork;
using AutoMapper;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AlnaseejErp.Core.Services.SalesManagment.Abstraction;
using AlnaseejErp.Shared.Enum;
using AlnaseejErp.Shared.Helpers;
using Microsoft.AspNetCore.Http;
using AutoMapper.QueryableExtensions;

namespace AlnaseejErp.Core.Services.SalesManagement.Implementation
{
    public class SerwalMeasurementsServices : ISerwalMeasurementsServices
    {
        private readonly IManItemPropertyRepository _SerwalMeasurementsRepository;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        public SerwalMeasurementsServices(IManItemPropertyRepository serwalMeasurementsRepository, IMapper mapper, IUnitOfWork uow)
        {
            _SerwalMeasurementsRepository = serwalMeasurementsRepository;
            _mapper = mapper;
            _uow = uow;
        }

        public async Task<PaginationObject<SerwalMeasurementsDto>> GetAllSerwalMeasurements(int pageNum, int pageSize)
        {
            var res = (await _SerwalMeasurementsRepository.GetAllAsync(s => s.SizeTypeId == (int)MeasurementTypesEnum.Serwal && s.Active && s.IsDeleted == false))
                .OrderByDescending(x => x.PropertyId).ProjectTo<SerwalMeasurementsDto>(_mapper.ConfigurationProvider);
            return Shared.Helpers.PaginationHelper.Create(res, pageNum, pageSize);
        }

        public async Task<SerwalMeasurementsForUpdateDto> GetSerwalByID(int id)
        {
            var SerwalMeasurementsEntity = await _SerwalMeasurementsRepository.GetAsync(u => u.PropertyId == id && !u.IsDeleted && u.Active && u.SizeTypeId == (int)MeasurementTypesEnum.Serwal);
            if (SerwalMeasurementsEntity == null)
                return null;
            return _mapper.Map<SerwalMeasurementsForUpdateDto>(SerwalMeasurementsEntity);
        }

        public async Task<bool> UpdateSerwalMeasurements(SerwalMeasurementsForUpdateDto SerwalMeasurementsForUpdateDto)
        {
            var SerwalMeasurementsEntity = await _SerwalMeasurementsRepository.GetAsync(u => u.PropertyId == SerwalMeasurementsForUpdateDto.PropertyId && !u.IsDeleted && u.Active && u.SizeTypeId == 7);
            if (SerwalMeasurementsEntity == null)
                return false;
            SerwalMeasurementsEntity = _mapper.Map(SerwalMeasurementsForUpdateDto, SerwalMeasurementsEntity);
            await _SerwalMeasurementsRepository.UpdateAsync(SerwalMeasurementsEntity);
            try
            {
                return await _uow.SaveChangeAsync() > 0;

            }
            catch (Exception e)
            {
                return false;
                throw;
            }
        }
    }
}