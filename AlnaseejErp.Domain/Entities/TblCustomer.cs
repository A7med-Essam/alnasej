using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblCustomer
    {
        public TblCustomer()
        {
            TblSalesOrderHdrs = new HashSet<TblSalesOrderHdr>();
            TblTransOutHdrs = new HashSet<TblTransOutHdr>();
        }

        public int FId { get; set; }
        public string FName { get; set; }
        public string FNameA { get; set; }
        public string FAddress { get; set; }
        public string FTelephone { get; set; }
        public string FZipCode { get; set; }
        public string FCity { get; set; }
        public string FEmailAdd { get; set; }
        public bool FCustCredit { get; set; }
        public decimal FCreditLimit { get; set; }
        public string FNotes { get; set; }
        public DateTime FBirthDate { get; set; }
        public DateTime FStartDate { get; set; }
        public DateTime FRepDate { get; set; }
        public DateTime FNextDateD { get; set; }
        public int FBagNo { get; set; }
        public int FEmpCode { get; set; }
        public string FMemberNo { get; set; }
        public int FKind { get; set; }
        public string FNational { get; set; }
        public float FDisc { get; set; }
        public bool FDeleted { get; set; }
        public int FBranchId { get; set; }
        public bool FReplicated { get; set; }
        public decimal FStartBalance { get; set; }
        public string FMobile { get; set; }
        public bool FChild { get; set; }
        public bool FInvTransed { get; set; }
        public int FTypeId { get; set; }
        public int FCountryId { get; set; }
        public int FCityId { get; set; }
        public int FAreaId { get; set; }
        public int FDistId { get; set; }
        public int FGroupId { get; set; }
        public int FClassId { get; set; }
        public int FActivityId { get; set; }
        public string FTel2 { get; set; }
        public string FFax { get; set; }
        public bool FDisributed { get; set; }
        public bool? FClient { get; set; }
        public bool FCampaign { get; set; }
        public short CreditTime { get; set; }
        public int MaxCrdtTime { get; set; }
        public int OpnBlncCurr { get; set; }
        public int FOpenBalanceType { get; set; }
        public int FIdmaster { get; set; }
        public string UserCode { get; set; }
        public int FPriceType { get; set; }
        public long DstLevel1 { get; set; }
        public long DstLevel2 { get; set; }
        public long DstLevel3 { get; set; }
        public long DstLevel4 { get; set; }
        public long DstLevel5 { get; set; }
        public string BuildingNo { get; set; }
        public string FloorNo { get; set; }
        public string FlatNo { get; set; }
        public float CommPercent { get; set; }
        public int DstCustDef1 { get; set; }
        public int DstCustDef2 { get; set; }
        public int DstCustDef3 { get; set; }
        public int DstCustDef4 { get; set; }
        public int DstCustDef5 { get; set; }
        public int DstCustDef6 { get; set; }
        public int DstCustDef7 { get; set; }
        public int DstCustDef8 { get; set; }
        public int DstCustDef9 { get; set; }
        public string ShipAgent { get; set; }
        public string WebSite { get; set; }
        public float Lat { get; set; }
        public float Lon { get; set; }
        public string AnotherPhone { get; set; }
        public int FrtCompanyId { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public bool Smsalert { get; set; }
        public bool SmsNew { get; set; }
        public bool EndTreatment { get; set; }
        public int MainCustomerId { get; set; }
        public float MaxLc { get; set; }
        public float MaxLg { get; set; }
        public bool RentCustomer { get; set; }
        public int UigId { get; set; }
        public bool CustomerType { get; set; }
        public int HoldingId { get; set; }
        public int CompanyId { get; set; }
        public int DepartmentId { get; set; }
        public string EmployeeId { get; set; }
        public string PantSize { get; set; }
        public string ShirtSize { get; set; }
        public string JacketSize { get; set; }
        public string Title { get; set; }
        public string EmployeeType { get; set; }
        public string OldSystemNo { get; set; }

        public virtual ICollection<TblSalesOrderHdr> TblSalesOrderHdrs { get; set; }
        public virtual ICollection<TblTransOutHdr> TblTransOutHdrs { get; set; }
    }
}
