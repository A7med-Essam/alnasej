using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Core.Services.MainSystem.Abstraction;
using AlnaseejErp.Domain.Abstraction.MainSystem;
using AlnaseejErp.Domain.DTOs.MainSystem;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.UnitOfWork;
using AutoMapper;

namespace AlnaseejErp.Core.Services.MainSystem.Implementation
{
    public class DepartmentServices: IDepartmentServices
    {
        private readonly ISPMainSystemRepository _spMainSystemRepository;
        private readonly IDepartmentRepository _departmentRepository;

        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        public DepartmentServices(ISPMainSystemRepository spMainSystemRepository, IUnitOfWork uow, IMapper mapper ,IDepartmentRepository departmentRepository)
        {
            _spMainSystemRepository = spMainSystemRepository;
            _departmentRepository = departmentRepository;
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<bool> CreateDepartment(DepartmentDto departmentDto)
        {
            var departmentEntity = _mapper.Map<HrDepartment>(departmentDto);
            await _departmentRepository.AddAsync(departmentEntity);
            return await _uow.SaveChangeAsync() > 0;
        }

        public async Task<bool> DeleteDepartment(int id)
        {
            var departmentEntity = await _departmentRepository.GetAsync(a => a.Id == id  && !a.IsDeleted);
            departmentEntity.IsDeleted = true;
            await _departmentRepository.UpdateAsync(departmentEntity);
            return await _uow.SaveChangeAsync() > 0;
        }

        public async Task<PaginationObject<SP_HrDepartmentsDto>> GetAllDepartments(int pageId, int take)
        {
            return await _spMainSystemRepository.GetAllDepartments(pageId, take);
        }

        public async Task<DepartmentDto> GetDepartmentById(int id)
        {
            var departmentEntity = await _departmentRepository.GetAsync(a => a.Id == id  && !a.IsDeleted);
            if (departmentEntity == null)
                return null;
            return _mapper.Map<DepartmentDto>(departmentEntity);
        }

        public async Task<bool> UpdateDepartment(DepartmentDto departmentDto)
        {
            var departmentEntity = await _departmentRepository.GetAsync(a => a.Id == departmentDto.Id  && !a.IsDeleted);
            if (departmentEntity == null)
                return false;
            departmentEntity = _mapper.Map<HrDepartment>(departmentDto);
            await _departmentRepository.UpdateAsync(departmentEntity);
            return await _uow.SaveChangeAsync() > 0;
        }
    }
}
