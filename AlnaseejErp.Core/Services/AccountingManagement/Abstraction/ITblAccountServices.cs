using AlnaseejErp.Domain.DTOs.AccountingManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.AccountingManagement.Abstraction
{
  public  interface ITblAccountServices
    {
        public Task<bool> Insert(TblAccountDto objTblAccount);

        public Task<bool> Update(TblAccountDto objTblAccount);
        public Task<bool> Delete(long id);


        public Task<TblAccountDto> SelectByPK(long Id);

        public Task<List<CommonTreeDataDto>> SelecTblAccountTree(AlnaseejErp.Shared.Enum.Language language);
        public Task<long> GetIdByParentId(long parentId, int digit);
       
    }
}
