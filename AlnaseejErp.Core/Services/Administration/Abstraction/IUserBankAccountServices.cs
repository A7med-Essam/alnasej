using AlnaseejErp.Domain.DTOs.Administration.UserBankAccounts;
using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.Administration.Abstraction
{
    public interface IUserBankAccountServices
    {
        Task<PaginationObject<UserBankAccountDto>> GetAll(int pageNum, int pageSize);
        Task<PaginationObject<UserBankAccountDto>> GetByUserId(int userID , int pageNum, int pageSize);
        Task<bool> SaveUserBankAccount(List<UserBankAccountDto> userBankAccountCollection);
    }
}
