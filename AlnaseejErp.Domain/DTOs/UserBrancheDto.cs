using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs
{
    public  class UserBrancheDto
    {
        public int FId { get; set; }
        public int UserId { get; set; }
        public int BranchId { get; set; }
        public bool Bind { get; set; }
    }
}
