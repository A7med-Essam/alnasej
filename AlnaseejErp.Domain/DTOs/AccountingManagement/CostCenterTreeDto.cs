using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.AccountingManagement
{
   public class CostCenterTreeDto
    {
        public int ID { get; set; }
        public int ParentID { get; set; }
        public string EnglishName { get; set; }
        public string ArabicName { get; set; }

    }
}
