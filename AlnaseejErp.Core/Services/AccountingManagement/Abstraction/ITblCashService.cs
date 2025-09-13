using AlnaseejErp.Domain.DTOs.AccountingManagement;
using AlnaseejErp.Shared.DTOs;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.AccountingManagement.Abstraction
{
    public interface ITblCashService
    {
        public Task<PaginationObject<TblCashDto>> GetAll(int pageNum, int pagSize);
        public Task<bool> Insert(TblCashDto obj);
        public Task<bool> Update(TblCashDto obj);
        public Task<bool> Delete(int id);
    }
}
