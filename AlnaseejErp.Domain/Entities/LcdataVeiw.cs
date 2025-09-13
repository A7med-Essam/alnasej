using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class LcdataVeiw
    {
        public long CreditId { get; set; }
        public string CreditNumber { get; set; }
        public DateTime? CreditDate { get; set; }
        public int? CreditBankId { get; set; }
        public string FName { get; set; }
        public string FNameA { get; set; }
        public string CreditAccountId { get; set; }
        public int? CreditCurrencyId { get; set; }
        public string FCurName { get; set; }
        public string FCurNameA { get; set; }
        public float? CreditRate { get; set; }
        public long CreditAccountNumber { get; set; }
        public string CreditDescription { get; set; }
        public float? CreditAmount { get; set; }
        public float? CreditCoverage { get; set; }
        public float? CreditPercent { get; set; }
        public int? CreditSupplierId { get; set; }
        public string SupplierName { get; set; }
        public string SupplierNameA { get; set; }
        public int? CreditType { get; set; }
        public string ItemName { get; set; }
        public string ItemNameA { get; set; }
        public int? CreditMethod { get; set; }
        public string LcmethodName { get; set; }
        public string LcmethodNameA { get; set; }
        public int? CreditDuran { get; set; }
        public string LcduranName { get; set; }
        public string LcduranNameA { get; set; }
        public DateTime? CreditFromDate { get; set; }
        public DateTime? CreditToDate { get; set; }
        public DateTime? CreditDateOfExp { get; set; }
        public string CreditPlaceOfExp { get; set; }
        public DateTime? CreditLastDateShip { get; set; }
        public int? CreditShipmentType { get; set; }
        public string ShipmentName { get; set; }
        public string ShipmentNameA { get; set; }
        public int? CreditDeliveryTerms { get; set; }
        public string LcdeliveryTermName { get; set; }
        public string LcdeliveryTermNameA { get; set; }
        public int? CreditPaymentTerm { get; set; }
        public string LcpaymentTermName { get; set; }
        public string LcpaymentTermNameA { get; set; }
        public string CreditShipPlace { get; set; }
        public string CreditRecievePlace { get; set; }
        public int? CreditPartialShip { get; set; }
        public string LcpartialShipmentName { get; set; }
        public string LcpartialShipmentNameA { get; set; }
        public int? CreditCanTransmit { get; set; }
        public string CanTransmitName { get; set; }
        public string CanTransmitNameA { get; set; }
        public string CreditItemDesc { get; set; }
        public string StatusName { get; set; }
        public string StatusNameA { get; set; }
        public int? CreditStatus { get; set; }
        public int FBranchId { get; set; }
    }
}
