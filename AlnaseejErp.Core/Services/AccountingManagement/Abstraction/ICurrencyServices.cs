using AlnaseejErp.Domain.DTOs.AccountingManagement;
using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.AccountingManagement.Abstraction
{
   public interface ICurrencyServices
    {
        public Task<PaginationObject<CurrencyDto>> Getlist(int pageNum, int pagSize);
        public Task<bool> Insert(CurrencyDto objentity);

        public Task<bool> Update(CurrencyDto objentity);
        public Task<bool> Delete(int id);
        public Task<CurrencyDto> SelectByPK(int Id);
    }
}
