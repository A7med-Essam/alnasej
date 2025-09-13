using AlnaseejErp.Domain.DTOs.AccountingManagement;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.AccountingManagement.Abstraction
{
    public interface ICashReceiptService
    {
        public Task<bool> InsertCashReceipt(TblJournalHdrDto obj);
    }
}
