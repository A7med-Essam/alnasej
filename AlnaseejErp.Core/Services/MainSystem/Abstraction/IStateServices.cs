using AlnaseejErp.Domain.DTOs.MainSystem;
using AlnaseejErp.Domain.DTOs.MainSystem.States;
using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.MainSystem.Abstraction
{
    public interface IStateServices
    {
        Task<PaginationObject<StateModelDto>> GetAllStates(int pageNum, int pagSize);
        Task<StateDto> GetStateById(int stateID);
        Task<bool> CreateState(StateDto stateDto);
        Task<bool> UpdateState(StateDto stateDto);
        Task<bool> DeleteState(int stateID);
    }
}
