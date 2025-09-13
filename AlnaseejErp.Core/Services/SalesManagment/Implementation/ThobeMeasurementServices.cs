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
using AlnaseejErp.Domain.DTOs.SP.SalesManagement;
using AutoMapper.QueryableExtensions;

namespace AlnaseejErp.Core.Services.SalesManagement.Implementation
{
    public class ThobeMeasurementServices : IThobeMeasurementServices
    {
        private readonly ISPSalesManagementRepository _sPSalesManagementRepository;
        private readonly IManItemPropertyRepository _ThobeMeasurementsRepository;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public ThobeMeasurementServices(ISPSalesManagementRepository sPSalesManagementRepository,
            IManItemPropertyRepository thobeMeasurementsRepository,
            IMapper mapper, IUnitOfWork uow)
        {
            _sPSalesManagementRepository = sPSalesManagementRepository;
            _ThobeMeasurementsRepository = thobeMeasurementsRepository;
            _mapper = mapper;
            _uow = uow;
        }

        

        public async Task<PaginationObject<ThobeMeasurementsDto>> GetAllThobeMeasurements(int pageNum, int pageSize)
        {
            //int skip = (pageNum - 1) * pageSize;
            var sP_SearchManItemProrertyDto = new SP_SearchManItemProrertyDto
            {
                IsDeleted = false,
                SizeTypeID=6
            };
            var ThobeMeasurements = (await _sPSalesManagementRepository.SelectAllManItemProperty(sP_SearchManItemProrertyDto)).AsQueryable()
                .OrderByDescending(a => a.PropertyId)
                .ProjectTo<ThobeMeasurementsDto>(_mapper.ConfigurationProvider);
            return Shared.Helpers.PaginationHelper.Create(ThobeMeasurements, pageNum, pageSize); ;
        }

        public async Task<ThobeMeasurementsForUpdateDto> GetThobeByID(int id)
        {
            var ThobeMeasurementsEntity = await _ThobeMeasurementsRepository.GetAsync(u => u.PropertyId == id && !u.IsDeleted && u.Active&& u.SizeTypeId==6);
            if (ThobeMeasurementsEntity == null)
                return null;
            return _mapper.Map<ThobeMeasurementsForUpdateDto>(ThobeMeasurementsEntity);
        }


        public async Task<bool> UpdateThobeMeasurements(ThobeMeasurementsForUpdateDto ThobeMeasurementsForUpdateDto)
        {
            var ThobeMeasurementsEntity = await _ThobeMeasurementsRepository.GetAsync(u => u.PropertyId == ThobeMeasurementsForUpdateDto.PropertyId && !u.IsDeleted && u.Active&& u.SizeTypeId==6);
            if (ThobeMeasurementsEntity == null)
                return false;
            ThobeMeasurementsEntity = _mapper.Map(ThobeMeasurementsForUpdateDto,ThobeMeasurementsEntity);
            await _ThobeMeasurementsRepository.UpdateAsync(ThobeMeasurementsEntity);
            return await _uow.SaveChangeAsync() > 0;
        }


    }
}
