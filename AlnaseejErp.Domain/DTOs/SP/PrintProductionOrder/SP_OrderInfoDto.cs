using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SP.PrintProductionOrder
{
    [Keyless]
    public class SP_OrderInfoDto
    {
        public string CustomerName { get; set; }
        public string CustomerMobile { get; set; }
        public string UIG_IMG_M { get; set; }
        public string BranchPhone { get; set; }
        public float InvoiceValue { get; set; }
        public double PaidValue { get; set; }
        public string OrderStatus { get; set; }
        public int CustomerId { get; set; }
        public long FID { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime DeliverDate { get; set; }
        public string BranchNameEn { get; set; }
        public string BranchNameAr { get; set; }
        public string Description { get; set; }
        public long JobId { get; set; }
        public string DeliveryNameEn { get; set; }
        public string DeliveryNameAr { get; set; }
        public int StatusId { get; set; }
        public int ManStatusId { get; set; }
        public string SalesManName { get; set; }
        public string SizeManName { get; set; }
    }
}
