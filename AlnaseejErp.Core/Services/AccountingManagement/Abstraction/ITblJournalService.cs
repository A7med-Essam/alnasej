using AlnaseejErp.Domain.DTOs.AccountingManagement;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.AccountingManagement.Abstraction
{
    public interface ITblJournalService
    {
        public Task<bool> InsertJournal(TblJournalHdrDto obj);
    }
}
