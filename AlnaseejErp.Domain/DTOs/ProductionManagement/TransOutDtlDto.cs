using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.ProductionManagement
{
    public class TransOutDtlDto
    {
        public int FTransId { get; set; }
        public long FItemId { get; set; }
        public int Seq { get; set; }
        public int FUnitId { get; set; }
        public int FeatureId { get; set; }
        public string BatchNo { get; set; }
        public int FParentItem { get; set; }
        public DateTime FExpDate { get; set; }
        public int InvoiceOrder { get; set; }
        public int BomSerial { get; set; }
        public int ModelId { get; set; }
        public float FQuantity { get; set; }
        public float FRest { get; set; }
        public float FRate { get; set; }
        public float FPrice { get; set; }
        public string ModelDesc { get; set; }
        public string ItemDesc { get; set; }
        public string ItemDescAr { get; set; }
        public string ThobeDescription { get; set; }
        public long FabricId { get; set; }
        public float FabricQty { get; set; }
        public float FabricPrice { get; set; }
        public int? Websize { get; set; }
        public long FRow { get; set; }
        public int XmlCount { get; set; }
        public float UrgentValue { get; set; }
        public float FDisc { get; set; }
        public float FDiscVal { get; set; }
        public float FItemTax { get; set; }
        public float FItemTaxValue { get; set; }
        public int FParentUnit { get; set; }
        public int? TaskedBefore { get; set; }
        public bool Brova { get; set; }
        public bool OfferId { get; set; }
        public int FUserId { get; set; }
        public int CostCenterId { get; set; }
        public float FLastQuant { get; set; }
        public float Previous { get; set; }
        public float Remain { get; set; }
        public float Required { get; set; }
        public float QuantityUsed { get; set; }
        public float QuantityRemain { get; set; }
        public float QuantityUsedActual { get; set; }
        public float QuantityReturned { get; set; }
        public double Returnquantity { get; set; }
        public float CostRate { get; set; }
        public float NewCostRate { get; set; }
        public float LastCostRate { get; set; }
        public float LastNewCostRate { get; set; }
        public double Lomardisc { get; set; }
        public bool IssuedBefore { get; set; }
        public int RepairInvoiceOrder { get; set; }
        public double Repairmainprice { get; set; }
        public long Manrawmaterial { get; set; }
        public double Others { get; set; }
        public double Manrawmaterialquant { get; set; }
        public int Nomaterialsales { get; set; }
        public decimal CostValue { get; set; }
    }
}
