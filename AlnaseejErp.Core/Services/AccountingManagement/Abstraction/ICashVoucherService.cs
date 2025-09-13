using AlnaseejErp.Domain.DTOs.AccountingManagement;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.AccountingManagement.Abstraction
{
    public interface ICashVoucherService
    {
        public Task<bool> InsertCashVoucher(TblJournalHdrDto obj);
    }
}
