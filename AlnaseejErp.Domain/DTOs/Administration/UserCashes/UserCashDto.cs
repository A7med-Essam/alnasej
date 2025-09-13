using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.Administration.UserCashes
{
    public class UserCashDto
    {
        public int FId { get; set; }
        public int UserId { get; set; }
        public int CashId { get; set; }
        public bool Bind { get; set; }
    }
}
