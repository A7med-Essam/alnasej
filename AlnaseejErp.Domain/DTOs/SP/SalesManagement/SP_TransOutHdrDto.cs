using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SP.SalesManagement
{
    public class SP_TransOutHdrDto
    {
        [Key]
        public int FId { get; set; }
        public int FBranchId { get; set; }
        public int ToBranch { get; set; }
        public int OfferId { get; set; }
        public int ItemOfferId { get; set; }
        public int SpecialOfferId { get; set; }
        public int FStoreIn { get; set; }
        public int FSubStoreIn { get; set; }
        public int FStoreOut { get; set; }
        public int FSubStoreOut { get; set; }
        public int StatusId { get; set; }
        public int ManStatusId { get; set; }
        public int FCustId { get; set; }
        public int FSupId { get; set; }
        public int AgentId { get; set; }
        public int FUserId { get; set; }
        public int SizeManId { get; set; }
        public DateTime FDate { get; set; }
        public DateTime ValidUntil { get; set; }
        public bool FPosted { get; set; }
        public string FDesc { get; set; }
        public int FType { get; set; }
        public float FInvValue { get; set; }
        public float FValue { get; set; }
        public float UrgentValue { get; set; }
        public float DiscPercent { get; set; }
        public float DiscValue { get; set; }
        public float TaxPercent { get; set; }
        public float TaxValue { get; set; }
        public int InvoiceId { get; set; }
        public DateTime InvoiceDate { get; set; }
        public int InvoiceSerial { get; set; }
        public int Lomar { get; set; }
        public bool XmlPrint { get; set; }
        public int DeliveryServiceId { get; set; }
        public decimal DeliveryServiceValue { get; set; }
        public decimal LaundryServiceValue { get; set; }
        public int ManOrderTypeId { get; set; }
        public int SubType { get; set; }
        public int ManualSalesOrderNo { get; set; }
        public string InvoiceDesc { get; set; }
        public string InvoiceBankName { get; set; }
        public int CostCenterId { get; set; }
        public float FCommerceTax { get; set; }
        public float AgentValue { get; set; }
        public int SalesOrderNo { get; set; }
        public bool TransferedToInvoice { get; set; }
        public float ValidFor { get; set; }
        public string TransIssuCode { get; set; }
        public DateTime TransIssuDate1 { get; set; }
        public DateTime TransIssuDate2 { get; set; }
        public int TransIssuType { get; set; }
        public int TransIssuClass { get; set; }
        public int TransIssuCategorie { get; set; }
        public int TransIssuGroup { get; set; }
        public int CostCenterChild { get; set; }
        public bool FPostedOrder { get; set; }
        public string DiscountItem { get; set; }
        public int TypeId { get; set; }
        public int DemandSectionId { get; set; }
        public int CityId { get; set; }
        public int DocIssueCode { get; set; }
        public string DeliveryTerms { get; set; }
        public bool FDeleted { get; set; }
        public bool CustLimitAllowed { get; set; }
        public DateTime TransDate { get; set; }
        public int CashId { get; set; }
        public string AccountNo { get; set; }
        public long SalesOrderStatus { get; set; }
        public int ManOrderId { get; set; }
        public int SponserId { get; set; }
        public bool OutMaterial { get; set; }
        public int FPriceType { get; set; }
        public bool IssuedBefore { get; set; }
        public DateTime TimeIn { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public string KmIn { get; set; }
        public string PlateNumber { get; set; }
        public string Color { get; set; }
        public string FYear { get; set; }
        public string Vin { get; set; }
        public string LicenceNo { get; set; }
        public string MotorNo { get; set; }
        public string FEngDesc { get; set; }
        public DateTime DateOut { get; set; }
        public DateTime TimeOut { get; set; }
        public int ServiceId { get; set; }
        public bool Approved { get; set; }
        public bool Delivered { get; set; }
        public int CarId { get; set; }
        public DateTime ExpectedDate { get; set; }
        public int EmpId { get; set; }
        public bool Washing { get; set; }
        public int FBranchIdinvoice { get; set; }
        public int DiscSms { get; set; }
        public int PrePaidId { get; set; }
        public bool TheSameOfferItem { get; set; }
        public int UserDocId { get; set; }
        public string DeliveryPlace { get; set; }
        public string DeliveryTime { get; set; }
        public string PaymentType { get; set; }
        public bool Tax { get; set; }
        public string IssueNumber { get; set; }
        public string CustRequest { get; set; }
        public int JobOrderId { get; set; }
        public int ReasonId { get; set; }
        public float LabourCost { get; set; }
        public float MaterialCost { get; set; }
        public float? ProfitValue { get; set; }
        public int Lomaroffer { get; set; }
        public int Lomarofferorderid { get; set; }
        public int Repairid { get; set; }
        public bool LomarRp { get; set; }
        public int Manbranch { get; set; }
        public string CaptainName { get; set; }
        public int CaptainComm { get; set; }
        public float SubContractor { get; set; }
        public int JournalId { get; set; }
        public int? Brovaid { get; set; }
        public int RepairMainId { get; set; }
        public int Repairjoborderid { get; set; }
        public int Repairstatus { get; set; }
        public int Repairdelivery { get; set; }
        public int Manrepairout { get; set; }
        public int ProductionOperationsTypeId { get; set; }
        public int HoldingId { get; set; }
        public int CompanyId { get; set; }
        public int DepartmentId { get; set; }
        public long PurchaseOrder { get; set; }
        public DateTime? PostedDate { get; set; }
        public int PostedUser { get; set; }
        public DateTime? RequestedDeliveryDate { get; set; }
        public int PurchaseInvoiceNo { get; set; }
        public int ReturnPurchaseInvoiceNo { get; set; }
        // alias  props
        public int COUNT { get; set; }
        public Single TotalValue { get; set; }
        public int TotalPaid { get; set; }
        public string deliverybranch { get; set; }
        public int storestatus { get; set; }
        public int customerdelivered { get; set; }
        public int manorderhdrstatus { get; set; }



    }

    public class SP_GetOrderHdrDto
    {
        public int? brovaid { get; set; }
        public int SubType { get; set; }
        public int Lomar { get; set; }
        public int RepairMainId { get; set; }
        public DateTime fDate { get; set; }
        public int StatusID { get; set; }
        public int manStatusID { get; set; }
        public bool OutMaterial { get; set; }
        public int manbranch { get; set; }
        public DateTime ValidUntil { get; set; }
        public int ManOrderTypeID { get; set; }
        public int Repairid { get; set; }
        public int Lomaroffer { get; set; }
        public int Lomarofferorderid { get; set; }
        public int fBranchID { get; set; }
        public int fCustID { get; set; }
        public string fNameA { get; set; }
        public float fDisc { get; set; }
        public string fName { get; set; }
        [Key]
        public int fID { get; set; }
        public int AgentID { get; set; }
        public int CashId { get; set; }
        public string fDesc { get; set; }
        public bool fPosted { get; set; }
        public int? COUNT { get; set; }
        public float DiscPercent { get; set; }
        public float DiscValue { get; set; }
        public float TaxPercent { get; set; }
        public float TaxValue { get; set; }
        public float fInvValue { get; set; }
        public float fValue { get; set; }
        public double TotalValue { get; set; }
        public double? TotalPaid { get; set; }
        public int deliverybranch { get; set; }
        public int storestatus { get; set; }
        public int customerdelivered { get; set; }
        public int manorderhdrstatus { get; set; }
        public string fMobile { get; set; }
        public int ManualSalesOrderNo { get; set; }
    }




}
