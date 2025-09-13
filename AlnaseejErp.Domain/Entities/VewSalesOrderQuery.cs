using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewSalesOrderQuery
    {
        public int SellOrderId { get; set; }
        public int SellStatus { get; set; }
        public string SellOrderDate { get; set; }
        public int Ftype { get; set; }
        public int CustId { get; set; }
        public long ItemCode { get; set; }
        public bool Fpost { get; set; }
        public int EmpCode { get; set; }
        public float FInvValue { get; set; }
        public string FDesc { get; set; }
        public float? FLastQuant { get; set; }
        public int BranchCode { get; set; }
        public double? SumStockQuantity { get; set; }
        public long SalesOrderStatus { get; set; }
    }
}
