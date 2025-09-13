using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace AlnaseejErp.Domain.DTOs.SP.SalesManagement
{
    public class SP_TransReturnDto
    {
        [Key]
        public int ReturnNo { get; set; }
        public DateTime TransDate { get; set; }
        public long ItemID { get; set; }
        public string ItemNameEN { get; set; }
        public string ItemNameAR { get; set; }
        public int UnitID { get; set; }
        public string UnitEnglishName { get; set; }
        public string UnitArabicName { get; set; }
        public int FeatureID { get; set; }
        public string FeatureEnglishName { get; set; }
        public string FeatureArabicName { get; set; }
        public float Quantity { get; set; }
        public float Price { get; set; }
        public float CostRate { get; set; }


    }
}
