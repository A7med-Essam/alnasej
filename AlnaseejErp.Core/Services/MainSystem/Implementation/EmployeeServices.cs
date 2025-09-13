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
  public class EmployeeServices: IEmployeeServices
    {
        private readonly ISPMainSystemRepository _spMainSystemRepository;
        private readonly IEmployeeRepository _employeeRepository;

        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        public EmployeeServices(ISPMainSystemRepository spMainSystemRepository, IUnitOfWork uow, IMapper mapper, IEmployeeRepository employeeRepository)
        {
            _spMainSystemRepository = spMainSystemRepository;
            _employeeRepository = employeeRepository;
            _uow = uow;
            _mapper = mapper;
        }
        public async Task<bool> CreateEmployee(EmployeeDto employeeDto)
        {
            try
            {
                var employeeEntity = _mapper.Map<TblEmployee>(employeeDto);
                await _employeeRepository.AddAsync(employeeEntity);
                return await _uow.SaveChangeAsync() > 0;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
   
        }

        public async Task<bool> DeleteEmployee(int id)
        {
            var employeeEntity = await _employeeRepository.GetAsync(a => a.FId == id && !a.FDeleted.Value);
            if (employeeEntity == null)
                return false;
            employeeEntity.FDeleted = true;
            await _employeeRepository.UpdateAsync(employeeEntity);
            return await _uow.SaveChangeAsync() > 0;
        }

        public async Task<PaginationObject<SP_GetTblEmployeesDto>> GetAllEmployees(int pageId, int take)
        {
            return await _spMainSystemRepository.GetAllEmployees(pageId, take);
        }

        public async Task<EmployeeDto> GetEmployeeById(int id)
        {
            var employeeEntity = await _employeeRepository.GetAsync(a => a.FId == id  && !a.FDeleted.Value);
            if (employeeEntity == null)
                return null;
            return _mapper.Map<EmployeeDto>(employeeEntity);
        }

        public async Task<bool> UpdateEmployee(EmployeeDto employeeDto)
        {
            var employeeEntity = await _employeeRepository.GetAsync(a => a.FId == employeeDto.FId &&  !a.FDeleted.Value);
            if (employeeEntity == null)
                return false;
            employeeEntity = _mapper.Map<TblEmployee>(employeeDto);
            await _employeeRepository.UpdateAsync(employeeEntity);
            return await _uow.SaveChangeAsync() > 0;
        }
    }
}
