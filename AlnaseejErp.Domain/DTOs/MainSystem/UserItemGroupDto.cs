using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.MainSystem
{
    public class UserItemGroupDto
    {
        public int UigId { get; set; }
        public string UigName { get; set; }
        public string UigSms { get; set; }
        public string UigSmsAd { get; set; }
        public string UigSmsDtl { get; set; }
        public string DeliveryMessage { get; set; }
        public bool UigSmsActiv { get; set; }
        public string UigImgS { get; set; }
        public string UigImgM { get; set; }
        public long? SalesAccountId { get; set; }
        public long? CostAccountId { get; set; }
        public long? DiscountAccountId { get; set; }
        public long? ReturnAccountId { get; set; }
        public long? RepairAccouuntId { get; set; }
        public long? RepairCcostAccountId { get; set; }
        public long? RepairDiscountAccountId { get; set; }
        public long? CustomerAccountId { get; set; }
        public long? VataccountId { get; set; }
        public bool IsDeleted { get; set; }
    }
}
