using AlnaseejErp.Domain.DTOs.Administration.UserBankAccounts;
using AlnaseejErp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.MapperConfiguration
{
    public partial class MapperConfig
    {
        public void UserBankAccountProfile()
        {
            CreateMap<UserBankAccount, UserBankAccountDto>().ReverseMap();
        }
    }
}
