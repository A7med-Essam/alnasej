using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class Tblbranchstoresetting
    {
        public int Id { get; set; }
        public int? Branchid { get; set; }
        public int? Customsid { get; set; }
        public int? Customssid { get; set; }
        public int? Readymadesid { get; set; }
        public int? Readymadessid { get; set; }
        public int? Cashid { get; set; }
        public int? Ccid { get; set; }
        public int? Kadilogin { get; set; }
        public int? Manbranchline { get; set; }
        public int? Manfactoryline { get; set; }
        public int? Manbranchstore { get; set; }
        public int? Manbranchsstore { get; set; }
        public int? Manfactorystore { get; set; }
        public int? Manfactorysstore { get; set; }
        public int? Manfactoryoperationstore { get; set; }
        public int? Manfactoryoperationsstore { get; set; }
        public long? Salesaccount { get; set; }
        public long? Saleacostaccount { get; set; }
        public long? Cobonaccount { get; set; }
        public long? Discountaccount { get; set; }
        public long? Storereadymadeaccount { get; set; }
        public long? Storecustomaccount { get; set; }
        public long? Customeraccount { get; set; }
        public int? Repairsid { get; set; }
        public int? Repairssid { get; set; }
        public long? Repairaccount { get; set; }
        public long? Repairacostaccount { get; set; }
        public long? Repairdiscountaccount { get; set; }
        public long? Storerepairaccount { get; set; }
        public int? Returnsid { get; set; }
        public int? Returnssid { get; set; }
        public int? Showroomsid { get; set; }
        public int? Showroomssid { get; set; }
        public string Usermail { get; set; }
        public string Usermailname { get; set; }
        public long? Returnaccount { get; set; }
        public long? Returnreadyaccount { get; set; }
        public double? Outmaterial { get; set; }
    }
}
