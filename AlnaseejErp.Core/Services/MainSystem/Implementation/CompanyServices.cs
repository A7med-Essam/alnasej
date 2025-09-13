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

namespace AlnaseejErp.Core.Services.MainSystem.Implementation
{
    public class CompanyServices : ICompanyServices
    {
        private readonly ICompanyRepository _companyRepository;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        public CompanyServices(ICompanyRepository companyRepository, IUnitOfWork uow, IMapper mapper)
        {
            _companyRepository = companyRepository;
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<bool> Save(CompanyDto companyDto)
        {
            var companyEntity = _mapper.Map<Company>(companyDto);
            await _companyRepository.UpdateAsync(companyEntity);
            return await _uow.SaveChangeAsync() > 0;
        }

        public async Task<CompanyDto> Get()
        {
            var Entity =await _companyRepository.GetAsync(x => x.Id > 0);
            if (Entity == null)
                return null;

            return _mapper.Map<CompanyDto>(Entity);
        }      
    }
}