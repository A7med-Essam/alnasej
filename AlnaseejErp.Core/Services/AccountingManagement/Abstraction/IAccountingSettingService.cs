using AlnaseejErp.Domain.DTOs;
using AlnaseejErp.Domain.DTOs.AccountingManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.AccountingManagement.Abstraction
{
   public interface IAccountingSettingService
    {
        Task<AccountingSettingDto> GetGLSettings(int Id);
        Task<bool> Update(AccountingSettingDto gLSettings);

    }
}
