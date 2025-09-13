using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.MainSystem.Customers
{
    public class SimpleCustomerSearchDto
    {
        public int? FId { get; set; } = null;
        public string FName { get; set; } = null;
        public string OldSystemNo { get; set; } = null;
        public string FEmailAdd { get; set; } = null;
        public string FMobile { get; set; } = null;

    }
}
