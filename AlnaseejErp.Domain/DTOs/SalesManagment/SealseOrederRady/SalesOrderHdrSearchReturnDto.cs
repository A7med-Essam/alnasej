using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SalesManagment.SealseOrederRady
{
   public class SalesOrderHdrSearchReturnDto
    {
        public int InvId { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string CustomerMobile { get; set; }
        public bool Posted { get; set; }
        public double Value { get; set; }
        public DateTime Date { get; set; }




    }
}
