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
using AutoMapper.QueryableExtensions;

namespace AlnaseejErp.Core.Services.SalesManagement.Implementation
{
    public class SedaryMeasurementsServiceses : ISedaryMeasurementsServices
    {
        private readonly IManItemPropertyRepository _SedaryMeasurementsRepository;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public SedaryMeasurementsServiceses(IManItemPropertyRepository sedaryMeasurementsRepository, IMapper mapper, IUnitOfWork uow)
        {
            _SedaryMeasurementsRepository = sedaryMeasurementsRepository;
            _mapper = mapper;
            _uow = uow;
        }

        public async Task<PaginationObject<SedaryMeasurementsDto>> GetAllSedaryMeasurements(int pageNum, int pageSize)
        {
            var SedaryMeasurementsList = (await _SedaryMeasurementsRepository.GetAllAsync(s => s.SizeTypeId == 8 && s.Active && s.IsDeleted == false))
                .OrderByDescending(x=>x.PropertyId).ProjectTo<SedaryMeasurementsDto>(_mapper.ConfigurationProvider);
            return Shared.Helpers.PaginationHelper.Create(SedaryMeasurementsList, pageNum, pageSize);
        }

        public async Task<SedaryMeasurementsForUpdateDto> GetSedaryMeasurementsByID(int id)
        {
            var SedaryMeasurementsEntity = await _SedaryMeasurementsRepository.GetAsync(u => u.PropertyId == id && !u.IsDeleted && u.Active&& u.SizeTypeId == 8);
            if (SedaryMeasurementsEntity == null)
                return null;
            return _mapper.Map<SedaryMeasurementsForUpdateDto>(SedaryMeasurementsEntity);
        }

        public async Task<bool> UpdateSedaryMeasurements(SedaryMeasurementsForUpdateDto sedaryMeasurementsForUpdateDto)
        {
            var SedaryMeasurementsEntity = await _SedaryMeasurementsRepository.GetAsync(u => u.PropertyId == sedaryMeasurementsForUpdateDto.PropertyId && !u.IsDeleted && u.Active &&u.SizeTypeId == 8);
            if (SedaryMeasurementsEntity == null)
                return false;

            SedaryMeasurementsEntity = _mapper.Map(sedaryMeasurementsForUpdateDto, SedaryMeasurementsEntity);
            await _SedaryMeasurementsRepository.UpdateAsync(SedaryMeasurementsEntity);
            return await _uow.SaveChangeAsync() > 0;
        }

        
    }
}
