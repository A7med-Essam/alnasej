using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SP
{
   public  class SP_ManItemForProductionHdrDto
    {
        [Key]
        public int HdrID { get; set; }
        public long ItemID { get; set; }
        public string ModelNameEn { get; set; }
        public string ModelNameAr { get; set; }
        public int UnitID { get; set; }
        public string UnitNameEn { get; set; }
        public string UnitNameAr { get; set; }
        public int FeatureID { get; set; }
        public string ModelDesc { get; set; }
        public string fExpDate { get; set; }
        public float fRate { get; set; }
        public string fDesc { get; set; }
        public DateTime fDate { get; set; }
        public bool fPosted { get; set; }
        public bool Selected { get; set; }
        public DateTime? fDateFrom { get; set; }
        public DateTime? fDateTo { get; set; }
        public bool? fActive { get; set; }
        public float? DiscountItem { get; set; }
        public int? UIG_ID { get; set; }
        public float fUnitPrice { get; set; }
        public string Link { get; set; }
        public bool fDeleted { get; set; }
        public float? PieceCost { get; set; }
        public bool Saudi { get; set; }
        public int CutterItemNo { get; set; }
        public int PlotterItemNo { get; set; }
        public int LineID { get; set; }
    }
}
