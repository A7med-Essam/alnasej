using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ViewbldGenerateInvoice
    {
        public int BuyerTenant { get; set; }
        public int CustId { get; set; }
        public int FBuildingId { get; set; }
        public int FUnitId { get; set; }
        public int ContractId { get; set; }
        public int InstId { get; set; }
        public string FName { get; set; }
        public DateTime FDate { get; set; }
        public decimal? FVal { get; set; }
        public decimal? FRemain { get; set; }
        public bool Invoiced { get; set; }
        public string FType { get; set; }
    }
}
