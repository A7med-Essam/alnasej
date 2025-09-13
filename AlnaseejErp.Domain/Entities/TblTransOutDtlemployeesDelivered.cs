using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblTransOutDtlemployeesDelivered
    {
        public int Id { get; set; }
        public int TransId { get; set; }
        public int CompanyId { get; set; }
        public int DeliveryId { get; set; }
        public DateTime DeliveredDate { get; set; }
        public string DeliveryNote { get; set; }
        public string EmployeeId { get; set; }
        public int PantDeliveredQuantity { get; set; }
        public int ShirtDeliveredQuantity { get; set; }
        public int JacketDeliveredQuantity { get; set; }
        public int CoverallDeliveredQuantity { get; set; }
        public int VestDeliveredQuantity { get; set; }
    }
}
