using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Domain.DTOs.MainSystem;
using AlnaseejErp.Shared.DTOs;

namespace AlnaseejErp.Core.Services.MainSystem.Abstraction
{
    public interface IBranchesServices
    {

        Task<bool> Create(BranchesDto branchesDto );
        Task<bool> Update(BranchesDto branchesDto);
        Task<BranchesDto> GetById(int id);
        Task<PaginationObject<BranchesDto>> GetAll(int pageNum, int pagSize);
        Task<bool> Delete(int Id);

    }
}
