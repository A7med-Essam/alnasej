using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ViewbankAccountFacilityTransaction
    {
        public string FId { get; set; }
        public DateTime? FDate { get; set; }
        public float? FValue { get; set; }
        public int? FBankId { get; set; }
        public string FAccNo { get; set; }
        public int? FCurId { get; set; }
        public int BankAccountFacilityId { get; set; }
        public int TypeId { get; set; }
    }
}
