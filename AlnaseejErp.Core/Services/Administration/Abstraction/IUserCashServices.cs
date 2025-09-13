using AlnaseejErp.Domain.DTOs.Administration.UserCashes;
using AlnaseejErp.Domain.DTOs.Administration.UserCashFields;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.Administration.Abstraction
{
    public interface IUserCashServices
    {
        Task<PaginationObject<UserCashDto>> GetAllUserCash(int pageNum , int pageSize);
        PaginationObject<Sp_UserCashDto> GetUserCashByUserId(int UserID, int pageNum , int pageSize );
        Task<bool> SaveUserCash(List<UserCashDto> userCashCollection);
    }
}
