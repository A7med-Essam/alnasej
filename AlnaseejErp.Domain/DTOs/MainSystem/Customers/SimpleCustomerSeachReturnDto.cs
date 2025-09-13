using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.MainSystem.Customers
{
  public  class SimpleCustomerSeachReturnDto
    {
        public int FId { get; set; }
        public string FName { get; set; }
        public string FNameA { get; set; }
        public string FMobile { get; set; }
        public string FAddress { get; set; }
        public float FDisc { get; set; }
        public string FEmailAdd { get; set; }
        public DateTime FStartDate { get; set; }
        public DateTime FRepDate { get; set; }

    }
}
