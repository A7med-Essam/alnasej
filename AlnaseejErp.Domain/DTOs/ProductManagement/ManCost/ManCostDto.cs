using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.ProductManagement
{
   public class ManCostDto
    {

        public int CostId { get; set; }
        public string FNameA { get; set; }
        public string FName { get; set; }
        public long AccountId { get; set; }
        public string AccountName { get; set; }
        public string FDesc { get; set; }
        public bool Active { get; set; }

    }
}
