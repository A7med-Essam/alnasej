using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.AccountingManagement.ListOfValues.Abstraction
{
  public   interface IAccountingListOfValuesServices
    {
        Task<List<CommonSimpleDTO>> GetAccountAnalysisTypeOfValues(AlnaseejErp.Shared.Enum.Language lang);
        Task<List<CommonSimpleDTO>> GetAccountCloseTypeOfValues(AlnaseejErp.Shared.Enum.Language lang);
        Task<List<CommonSimpleDTO>> GetAccountGroupOfValues(AlnaseejErp.Shared.Enum.Language lang);
        Task<List<CommonSimpleDTO>> GetAccountTypeOfValues(AlnaseejErp.Shared.Enum.Language lang);
        Task<List<CommonSimpleDTO>> GetCostCenterOfValues(AlnaseejErp.Shared.Enum.Language lang);
        Task<List<CommonSimpleDTO>> GetJurnalType(AlnaseejErp.Shared.Enum.Language lang);
        Task<List<CommonSimpleWithParentDTO>> GetAccSystem(AlnaseejErp.Shared.Enum.Language lang);
        Task<List<CommonSimpleDTO>> GetAccount(AlnaseejErp.Shared.Enum.Language lang);

    }
}
