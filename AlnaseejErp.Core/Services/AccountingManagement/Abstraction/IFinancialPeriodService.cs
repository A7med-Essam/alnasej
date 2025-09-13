using AlnaseejErp.Domain.DTOs.AccountingManagement;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.AccountingManagement.Abstraction
{
    public interface IFinancialPeriodService
    {
        public Task<bool> Insert(FinancialPeriodHdrDto obj);

    }
}
