using AlnaseejErp.Core.Services.MainSystem.Abstraction;
using AlnaseejErp.Domain.Abstraction.MainSystem;
using AlnaseejErp.Domain.DTOs.MainSystem;
using AlnaseejErp.Domain.DTOs.MainSystem.Cities;
using AlnaseejErp.Domain.DTOs.MainSystem.States;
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
    public class StateServices : IStateServices
    {
        private readonly IStateRepository _stateRepository;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public StateServices(IStateRepository stateRepository, IMapper mapper, IUnitOfWork uow)
        {
            _stateRepository = stateRepository;
            _mapper = mapper;
            _uow = uow;
        }

        public async Task<PaginationObject<StateModelDto>> GetAllStates(int pageNum, int pagSize)
        {
            try
            {
                int Skip = (pageNum - 1) * pagSize;
                var res = (await _stateRepository.GetListIncludesAsync(f => !f.IsDeleted, s => s.Country)).AsQueryable()
                    .OrderByDescending(x=>x.Id)
                    .ProjectTo<StateModelDto>(_mapper.ConfigurationProvider)
                    ;
                return Shared.Helpers.PaginationHelper.Create(res, pageNum, pagSize);

            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<StateDto> GetStateById(int stateID)
        {
            try
            {
                var stateEntity = await _stateRepository.GetAsync(a => a.Id == stateID);
                if (stateEntity == null)
                    return null;
                return _mapper.Map<StateDto>(stateEntity);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<bool> CreateState(StateDto stateDto)
        {
            var stateEntity = _mapper.Map<State>(stateDto);
            await _stateRepository.AddAsync(stateEntity);
            var result = await _uow.SaveChangeAsync();
            return result > 0;
        }

        public async Task<bool> UpdateState(StateDto stateDto)
        {
            var stateEntity = await _stateRepository.GetAsync(a => a.Id == stateDto.Id);
            if (stateEntity == null)
                return false;
            stateEntity = _mapper.Map<State>(stateDto);
            await _stateRepository.UpdateAsync(stateEntity);
            var result = await _uow.SaveChangeAsync();
            return result > 0;
        }

        public async Task<bool> DeleteState(int stateID)
        {
            var stateEntity = await _stateRepository.GetAsync(a => a.Id == stateID);
            if (stateEntity == null)
                return false;
            stateEntity.IsDeleted = true;
            await _stateRepository.UpdateAsync(stateEntity);
            var result = await _uow.SaveChangeAsync();
            return result > 0;
        }
    }
}
