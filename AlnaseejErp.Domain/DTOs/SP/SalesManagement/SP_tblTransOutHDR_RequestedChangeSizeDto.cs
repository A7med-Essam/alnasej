using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SP.SalesManagement
{
    public class SP_tblTransOutHDR_RequestedChangeSizeDto
    {
        [Key]
        public int SalesorderNo { get; set; }
        public int CustomerNo { get; set; }
        public string CustomerName { get; set; }
        public string MobileNo { get; set; }
        public DateTime fDate { get; set; }
        public DateTime ValidUntil { get; set; }
        
    }
}
