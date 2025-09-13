using AlnaseejErp.Domain.DTOs.MainSystem;
using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.MainSystem.Abstraction
{
    public interface ICompanyServices
    {
        Task<bool> Save(CompanyDto companyyDto);
        Task<CompanyDto> Get();
    }
}
