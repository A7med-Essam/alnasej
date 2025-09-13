using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SP.SalesManagement
{
    public class SP_SearchManItemProrertyDto
    {
        public bool IsDeleted { get; set; }
        //public bool SearchIsDeleted { get; set; }
        //public bool SearchSizeTypeID { get; set; }
        public int SizeTypeID { get; set; }
    }
}
