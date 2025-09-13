using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SalesManagment.SalesOrder
{
    public class manItemForProductionDTO
    {
        public int  HdrID { get; set; }
        public long ItemID { get; set; }
        public long ItemIDDTL { get; set; }
        public int FeatureID { get; set; }
        public float? fquantity { get; set; }
        public int UnitID { get; set; }



    }
}
