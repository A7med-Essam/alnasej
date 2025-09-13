using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs
{
    public class SP_UserSettingsDto
    {
        [Key]
        public int CustomStoreID { get; set; }
        public int CustomSubStoreID { get; set; }
        public int fBranchID { get; set; }
        public int  CashID { get; set; }
        public int ReadyStoreID { get; set; }
        public int ReadySubStoreID { get; set; }
        public int ShowRoomStoreID { get; set; }
        public int ShowRoomSubStoreID { get; set; }
        public int RepairStoreID { get; set; }
        public int RepairSubStoreID { get; set; }
        public int ReturnStoreID { get; set; }
        public int ReturnSubStoreID { get; set; }
        public int RawStoreID { get; set; }
        public int RawSubStoreID { get; set; }
        public string CustomStoreAccount { get; set; }
        public string ReadyStoreAccount { get; set; }
        public string ShowStoreAccount { get; set; }
        public string RepairStoreAccount { get; set; }
        public string ReturnStoreAccount { get; set; }
        public string RawStoreAccount { get; set; }
        public long CostCenterID { get; set; }
        public string PayAccount { get; set; }
        public long SalesAccountID { get; set; }
        public  long VATAccountID { get; set; }
        public long DiscountAccountID { get; set; }
        public long CustomerAccountID { get; set; }
        public string UIG_SMS { get; set; }
        public bool UIG_SMS_ACTIV { get; set; }
        public string DeliveryMessage { get; set; }
    }
}