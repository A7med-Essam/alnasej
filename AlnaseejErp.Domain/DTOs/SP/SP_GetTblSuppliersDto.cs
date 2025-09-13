using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SP
{
   public class SP_GetTblSuppliersDto
    {
        [Key]
        public int fID { get; set; }
        public string fName { get; set; }
        public string fNameA { get; set; }
        public string UserCode { get; set; }
        public string VatNo { get; set; }
        public string fMobile { get; set; }
        public string fEMail { get; set; }
        public string fAddress { get; set; }
        public string fDescription { get; set; }
        public bool? Active { get; set; }
        public bool? fDeleted { get; set; }
        public DateTime? fRepDate { get; set; }
        public float? FuelCreditLimit { get; set; }
        public string fTelephone { get; set; }
        public string fCity { get; set; }
        public string fZipCode { get; set; }
        public int? fFrieghtType { get; set; }
        public string fFrieghtCo { get; set; }
        public string fPaymentPeriod { get; set; }
        public int? fPaymentType { get; set; }
        public decimal? fStartBalance { get; set; }
        public int? fBranchID { get; set; }
        public bool? fReplicated { get; set; }
        public bool? fInvTransed { get; set; }
        public int? OpnBlncCurr { get; set; }
        public int? SuppTypeID { get; set; }
        public int? SuppClassID { get; set; }
        public int? SuppGroupID { get; set; }
        public int? SuppActivityID { get; set; }
        public int? MaxCrdtTime { get; set; }
        public string CountryID { get; set; }
        public string CityID { get; set; }
        public string CntNameA { get; set; }
        public string CntName { get; set; }
        public string cntJob { get; set; }
        public string cntPhone { get; set; }
        public string cntExt { get; set; }
        public string cntEmail { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public int? fOpenBlanceType { get; set; }
        public string fPhone2 { get; set; }
        public string fPhone3 { get; set; }
        public string fFax { get; set; }
        public string fWebSite { get; set; }
        public int? fAllowLimit { get; set; }
        public long? EarnedDiscountAccount { get; set; }
        public float? MaxLC { get; set; }
        public float? MaxLG { get; set; }
        public int? MainSupplierID { get; set; }
        public int? PriceTypeID { get; set; }
        public int? UIG_ID { get; set; }
        public string AccountArabicName { get; set; }
        public string AccountEnglishName { get; set; }
    }
}
