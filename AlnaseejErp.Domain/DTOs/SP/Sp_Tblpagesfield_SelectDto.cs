using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SP
{
   public class Sp_Tblpagesfield_SelectDto
    {

        public int id { get; set; }
        public int? Headid { get; set; }
        public string textName { get; set; }
        public string textNamea { get; set; }
        public string textNameCode { get; set; }
        public string typeObject { get; set; }
        public int? Status { get; set; }
        public string radLabelNameCode { get; set; }
    }
}
