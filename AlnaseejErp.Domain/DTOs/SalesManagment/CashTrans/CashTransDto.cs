using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SalesManagment.CashTrans
{
    public class CashTransDto
    {
        public int FId { get; set; }
        public decimal FValue { get; set; }
        public DateTime FDate { get; set; }
        public string FNote { get; set; }
    }
}