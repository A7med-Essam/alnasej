using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Text.Json.Serialization;

namespace AlnaseejErp.Domain.DTOs.ProductManagement
{
    public class ItemSearchDto
    {
        //code
        public long ItemCodeEqual { get; set; }
        public long ItemCodeGreaterThan { get; set; }
        //[DefaultValue(long.MaxValue)]
        public long ItemCodeSmallerThan { get; set; } = long.MaxValue;
        //name
        public string ItemNameEqual { get; set; } 
        public string ItemNameContain { get; set; }
        public string ItemNameEmpty { get; set; } 
        // Describtion
        public string ItemDescribtionEqual { get; set; } 
        public string ItemDescribtionContain { get; set; } 
        public string ItemDescribtionEmpty { get; set; }
        //GroupName
        public string ItemGroupNameEqual { get; set; }
        public string ItemGroupNameContain { get; set; }
        public string ItemGroupNameEmpty { get; set; }
        //unit
        public string ItemunitEqual { get; set; }
        public string ItemunitContain { get; set; }
        public string ItemunitEmpty { get; set; }
        //ItemType
        public string ItemTypeEqual { get; set; }
        public string ItemTypeContain { get; set; }
        public string ItemTypeEmpty { get; set; }
        //XXX Small Price
        public decimal ItemXXXSmallPriceEqual { get; set; }
        public decimal ItemXXXSmallPriceGreaterThan { get; set; }
        public decimal ItemXXXSmallPriceSmallerThan { get; set; } = Decimal.MaxValue;
        //XX Small Price	
        public decimal ItemXXSmallPriceEqual { get; set; }
        public decimal ItemXXSmallPriceGreaterThan { get; set; }
        public decimal ItemXXSmallPriceSmallerThan { get; set; } = Decimal.MaxValue;
        //سعر الاصغر	
        public decimal ItemSmallestPriceEqaul { get; set; }
        public decimal ItemSmallestPriceGreaterThan { get; set; }
        public decimal ItemSmallestPriceSmallerThan { get; set; } = Decimal.MaxValue;
        //سعر الصغير	
        public decimal ItemSmallPriceEqaul { get; set; }
        public decimal ItemSmallPriceGreaterThan { get; set; }
        public decimal ItemSmallPriceSmallerThan { get; set; } = Decimal.MaxValue;
        //سعر الوسط	
        public decimal ItemMediumPriceEqual { get; set; }
        public decimal ItemMediumPriceGreaterThan { get; set; }
        public decimal ItemMediumPriceSmallerThan { get; set; } = Decimal.MaxValue;
        //سعر الكبير	
        public decimal ItemLargPriceEqual { get; set; }
        public decimal ItemLargPriceGreaterThan { get; set; }
        public decimal ItemLargPriceSmallerThan { get; set; } = Decimal.MaxValue;
        //حد الامان	
        public float SaveLimitEqual { get; set; }
        public float SaveLimitGreaterThan { get; set; }
        public float SaveLimitSallerThan { get; set; } = float.MaxValue;
        //نقطة اعادة الطلب	
        public int ReorderPointEqual { get; set; }
        public int ReorderPointGreaterThan { get; set; }
        public int ReorderPointSmallerThan { get; set; } = int.MaxValue;

        //مقاس عرض القماش	
        public decimal FabricWidthEqaul { get; set; }
        public decimal FabricWidthGreaterThan { get; set; }
        public decimal FabricWidthSmallerThan { get; set; } = Decimal.MaxValue;

    }
}
