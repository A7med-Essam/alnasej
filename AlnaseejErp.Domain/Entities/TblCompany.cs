using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblCompany
    {
        public int FId { get; set; }
        public string FName { get; set; }
        public string FNameA { get; set; }
        public string FAddress { get; set; }
        public string FAddressA { get; set; }
        public string FTelephoneNo1 { get; set; }
        public string FTelephoneNo2 { get; set; }
        public string FTelephoneNo3 { get; set; }
        public string Fax { get; set; }
        public string Description { get; set; }
        public byte[] Logo1 { get; set; }
        public byte[] Logo2 { get; set; }
        public string CommercialRegisterNo { get; set; }
        public string CardImportNo { get; set; }
        public string CardExportNo { get; set; }
        public string UniqueNo { get; set; }
        public string WebSite { get; set; }
        public string Email { get; set; }
        public string FacebookPage { get; set; }
        public string YoutubeChannel { get; set; }
        public string InstagramPage { get; set; }
        public string TwitterAccount { get; set; }
        public string SnapChatAccount { get; set; }
        public bool Active { get; set; }
        public bool IsDeleted { get; set; }
        public int Reseller { get; set; }
        public int CompanyType { get; set; }
        public bool Serwal { get; set; }
        public bool Sedary { get; set; }
        public bool MeasurementsType { get; set; }
        public string XmlPath { get; set; }
        public int Red { get; set; }
        public int Green { get; set; }
        public int Blue { get; set; }
    }
}
