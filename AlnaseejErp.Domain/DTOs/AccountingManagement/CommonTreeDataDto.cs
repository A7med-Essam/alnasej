using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.AccountingManagement
{
   public class CommonTreeDataDto
    {
        public long ID { get; set; }
        public long ParentID { get; set; }
        public string Name { get; set; }
    }
}
