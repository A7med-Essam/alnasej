using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SP.PrintProductionOrder
{
    [Keyless]
    public class SP_GetNewProductionDto
    {
        public long JobID { get; set; }
        public long SalesOrderNo { get; set; }
        public int ManOrderTypeID { get; set; }
        public string FName { get; set; }
        public string FNameA { get; set; }
        public int Lomar { get; set; }
        public DateTime FDate { get; set; }
        public DateTime ValidUntil { get; set; }
        public string ManOrderType { get; set; }
        public string ManStatus { get; set; }
        public bool XmlPrint { get; set; }
        public int FCustId { get; set; }
        public string CustomerName { get; set; }
    }
}
