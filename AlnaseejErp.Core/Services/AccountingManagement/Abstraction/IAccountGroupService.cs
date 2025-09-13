using AlnaseejErp.Domain.DTOs.AccountingManagement;
using AlnaseejErp.Shared.DTOs;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.AccountingManagement.Abstraction
{
    public interface IAccountGroupService
    {
        public Task<PaginationObject<AccountGroupDto>> Getlist(int pageNum, int pagSize);
        public Task<bool> Insert(AccountGroupDto objAccountGroup);

        public Task<bool> Update(AccountGroupDto objAccountGroup);
        public Task<bool> Delete(int id);
        public Task<AccountGroupDto> SelectByPK(int Id);


    }
}
