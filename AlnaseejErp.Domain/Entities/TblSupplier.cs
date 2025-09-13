using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblSupplier
    {
        public int FId { get; set; }
        public string FName { get; set; }
        public string FNameA { get; set; }
        public string UserCode { get; set; }
        public string VatNo { get; set; }
        public string FMobile { get; set; }
        public string FEmail { get; set; }
        public string FAddress { get; set; }
        public string FDescription { get; set; }
        public bool? Active { get; set; }
        public bool? FDeleted { get; set; }
        public DateTime? FRepDate { get; set; }
        public float? FuelCreditLimit { get; set; }
        public string FTelephone { get; set; }
        public string FCity { get; set; }
        public string FZipCode { get; set; }
        public int? FFrieghtType { get; set; }
        public string FFrieghtCo { get; set; }
        public string FPaymentPeriod { get; set; }
        public int? FPaymentType { get; set; }
        public decimal? FStartBalance { get; set; }
        public int? FBranchId { get; set; }
        public bool? FReplicated { get; set; }
        public bool? FInvTransed { get; set; }
        public int? OpnBlncCurr { get; set; }
        public int? SuppTypeId { get; set; }
        public int? SuppClassId { get; set; }
        public int? SuppGroupId { get; set; }
        public int? SuppActivityId { get; set; }
        public int? MaxCrdtTime { get; set; }
        public string CountryId { get; set; }
        public string CityId { get; set; }
        public string CntNameA { get; set; }
        public string CntName { get; set; }
        public string CntJob { get; set; }
        public string CntPhone { get; set; }
        public string CntExt { get; set; }
        public string CntEmail { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public int? FOpenBlanceType { get; set; }
        public string FPhone2 { get; set; }
        public string FPhone3 { get; set; }
        public string FFax { get; set; }
        public string FWebSite { get; set; }
        public int? FAllowLimit { get; set; }
        public long? EarnedDiscountAccount { get; set; }
        public float? MaxLc { get; set; }
        public float? MaxLg { get; set; }
        public int? MainSupplierId { get; set; }
        public int? PriceTypeId { get; set; }
        public int? UigId { get; set; }
    }
}
