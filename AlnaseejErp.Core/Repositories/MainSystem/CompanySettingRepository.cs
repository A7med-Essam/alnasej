using AlnaseejErp.Shared.UnitOfWork;
using AlnaseejErp.Domain.Abstraction.MainSystem;
using AlnaseejErp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.MainSystem
{
    public class CompanySettingRepository : Repository<CompanySetting>, ICompanySettingRepository
    {
        public CompanySettingRepository(DbContext context) : base(context)
        {
        }
    }
}
