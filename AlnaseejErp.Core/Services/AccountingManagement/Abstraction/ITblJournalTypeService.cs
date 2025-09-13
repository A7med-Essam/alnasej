using AlnaseejErp.Domain.DTOs.AccountingManagement;
using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.AccountingManagement.Abstraction
{
   public interface ITblJournalTypeService
    {
        public Task<bool> Insert(TblJournalTypeDto objTbl);

        public Task<bool> Update(TblJournalTypeDto objTbl);
        public Task<bool> Delete(long id);


        public Task<TblJournalTypeDto> SelectByPK(long Id);

        public Task<PaginationObject<TblJournalTypeDto>> Getlist(int pageNum, int pagSize);
    }
}
