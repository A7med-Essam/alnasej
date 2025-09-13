using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class Company
    {
        public int Id { get; set; }
        public string EnglishName { get; set; }
        public string ArabicName { get; set; }
        public string EnglishAddress { get; set; }
        public string ArabicAddress { get; set; }
        public string TelephoneNo1 { get; set; }
        public string TelephoneNo2 { get; set; }
        public string TelephoneNo3 { get; set; }
        public string FaxNo { get; set; }
        public string Description { get; set; }
        public byte[] LargeLogo { get; set; }
        public byte[] SmallLogo { get; set; }
        public string CommercialRegisterNo { get; set; }
        public string CardImportNo { get; set; }
        public string CardExportNo { get; set; }
        public string UniqueNo { get; set; }
        public string TaxNo { get; set; }
        public string WebSite { get; set; }
        public string Email { get; set; }
        public string FacebookPage { get; set; }
        public string YoutubeChannel { get; set; }
        public string InstagramPage { get; set; }
        public string TwitterAccount { get; set; }
        public string SnapChatAccount { get; set; }
        public int Red { get; set; }
        public int Green { get; set; }
        public int Blue { get; set; }
        public int Reseller { get; set; }
        public int CompanyType { get; set; }
        public bool Cutter { get; set; }
        public bool Plotter { get; set; }
        public bool Thobe { get; set; }
        public bool Serwal { get; set; }
        public bool Sedary { get; set; }
        public bool Interline { get; set; }
        public byte MeasurementsType { get; set; }
        public string XmlPath { get; set; }
        public decimal BackWidth { get; set; }
        public int XsmallLength { get; set; }
        public int SmallLength { get; set; }
        public int MediumLength { get; set; }
        public bool SerwalXml { get; set; }
        public bool SedaryXml { get; set; }
        public string SalesorderNote { get; set; }
        public string InvoiceNote { get; set; } = "";
        public bool Active { get; set; }
        public bool IsDeleted { get; set; }
    }
}
