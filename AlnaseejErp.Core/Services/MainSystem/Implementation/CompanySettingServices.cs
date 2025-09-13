using AlnaseejErp.Core.Services.MainSystem.Abstraction;
using AlnaseejErp.Domain.Abstraction.MainSystem;
using AlnaseejErp.Domain.DTOs.MainSystem;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.UnitOfWork;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.MainSystem.Implementation
{
    public class CompanySettingServices : ICompanySettingServices
    {
        private readonly ICompanySettingRepository _companySettingRepository;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public CompanySettingServices(ICompanySettingRepository companySettingRepository, IUnitOfWork uow, IMapper mapper)
        {
            _companySettingRepository = companySettingRepository;
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<bool> CreateCompanySetting(CompanySettingDto companySettingDto)
        {
            var companySettingEntity = _mapper.Map<CompanySetting>(companySettingDto);
            if (companySettingEntity.Id == 0)
                await _companySettingRepository.AddAsync(companySettingEntity);
            else
                await _companySettingRepository.UpdateAsync(companySettingEntity);
            return await _uow.SaveChangeAsync() > 0;
        }
    }
}
