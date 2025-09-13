using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Domain.DTOs.Administration;
using AlnaseejErp.Domain.DTOs;
using AlnaseejErp.Domain.DTOs.MainSystem;

namespace AlnaseejErp.Core.Services.Administration.Abstraction
{
    public interface IUserBranchesServices
    {
    
        Task<List<Sp_UserBranchesDto>> GetUserBranchesById(int UserId);
        Task <bool> Save(List<UserBrancheDto> UserBranches);
        Task<List<TblUsersBranchDto>> Get_Binded_Branches_By_UserId(int UserID);
        Task<TblUsersBranchDto> Getbranche();
        Task<int> Changebranche(int brnacheID,int UserID);
    }
}
