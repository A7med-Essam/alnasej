using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SP
{
   public class SP_ManItemForProductionDtlModelComponents
    {
         [Key]
        public long Id { get; set; }
        public int HdrID { get; set; }

        public long ItemID { get; set; }
        public int Serial { get; set; }
        public string ItemNameEn { get; set; }
        public string ItemNameAr { get; set; }
        public int UnitID { get; set; }
        public int FeatureID { get; set; }
        public string fExpDate { get; set; }
        public int StepID { get; set; }
        public float fRate { get; set; }
        public string fDesc { get; set; }
        public string UnitNameEn { get; set; }
        public string UnitNameEr { get; set; }
        public bool fPosted { get; set; }
        public float StandardQ { get; set; }
        public float LostPercent { get; set; }
        public float? fQuantity { get; set; }
        public float? fLastQuanity { get; set; }
        public bool Selected { get; set; }
        public int? fitemtype { get; set; }
        public string TypeNameEn { get; set; }
        public string TypeNameAr { get; set; }
    }
}
