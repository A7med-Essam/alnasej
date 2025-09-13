using AlnaseejErp.Domain.DTOs.AccountingManagement;
using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.AccountingManagement.Abstraction
{
   public interface ITblSubAccSystemService
    {

       

        public Task<bool> Update(TblSubAccSystemDto objTbl);
      


        public Task<TblSubAccSystemDto> SelectByPK(long Id);

        public Task<PaginationObject<TblSubAccSystemDto>> Getlist(int accSystemId ,int pageNum, int pagSize);
        public Task<bool> UpdateList(int accSystemId, int jurnalTypId, List<TblSubAccSystemDto> listToUpdate);
    }
}
