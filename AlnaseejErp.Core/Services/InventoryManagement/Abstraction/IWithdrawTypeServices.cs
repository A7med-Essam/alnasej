using AlnaseejErp.Domain.DTOs.InventoryManagement.WithdrawTypes;
using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.InventoryManagement.Abstraction
{
    public interface IWithdrawTypeServices
    {
        Task<PaginationObject<WithdrawTypeDto>> GetAllWithdrawTypes(int pageNum, int pageSize);
        Task<WithdrawTypeDto> GetWithdrawTypeById(int withdrawTypeID);
        Task<bool> CreateWithdrawType(WithdrawTypeDto withdrawTypeDto);
        Task<bool> UpdateWithdrawType(WithdrawTypeDto withdrawTypeDto);
        Task<bool> DeleteWithdrawType(int withdrawTypeID);
    }
}
