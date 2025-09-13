using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SalesManagment.SalesOrder
{
    public class SalesOrderDetailModelTypeDtlDto
    {
        public long Id { get; set; }
        public long TransDtlId { get; set; }
        public int ModelTypeDtlid { get; set; }
    }
}