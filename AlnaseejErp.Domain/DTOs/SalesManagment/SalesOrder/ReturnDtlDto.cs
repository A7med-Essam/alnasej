using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SalesManagment.SalesOrder
{
    public class ReturnDtlDto
    {
        public long FTransId { get; set; }
        public long FItemId { get; set; }//
        public int FUnitId { get; set; }//
        public long BomSerial { get; set; } //
        public float FQuantity { get; set; }//
        public float FPrice { get; set; }//
        public int Nomaterialsales { get; set; }
        public decimal CostValue { get; set; }//
        public string ItemName { get; set; } //

        public float QuantityReturned { get; set; }
        public double Returnquantity { get; set; }

    }
}
