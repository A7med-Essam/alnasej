using AlnaseejErp.Domain.DTOs.AccountingManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.AccountingManagement
{
   public interface ICostCenterServices
    {
        public Task<bool> Insert(CostCenterDto objCostCenter);

        public Task<bool> Update(CostCenterDto objCostCenter);
        public Task<bool> Delete(long id);


        public Task<CostCenterDto> SelectByPK(long Id);

        public Task<List<CommonTreeDataDto>> SelectCostCenterTree(AlnaseejErp.Shared.Enum.Language lang);
       public Task<long> GetIdByParentId(long parentId, int digit);
        public Task<CostCenterDto> GetCostCenter(long Id);
    }
}
