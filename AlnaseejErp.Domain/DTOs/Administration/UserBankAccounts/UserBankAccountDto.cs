using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.Administration.UserBankAccounts
{
    public class UserBankAccountDto
    {
        public int FId { get; set; }
        public int UserId { get; set; }
        public string BanckAccountId { get; set; }
        public bool Bind { get; set; }
    }
}
