using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblTransOutDtlemployee
    {
        public int Id { get; set; }
        public int TransId { get; set; }
        public string EmployeeId { get; set; }
        public string PrintedName { get; set; }
        public string PantSize { get; set; }
        public int PantQuantity { get; set; }
        public string ShirtSize { get; set; }
        public int ShirtQuantity { get; set; }
        public string JacketSize { get; set; }
        public int JacketQuantity { get; set; }
        public string CoverallSize { get; set; }
        public int CoverallQuantity { get; set; }
        public string VestSize { get; set; }
        public int VestQuantity { get; set; }
        public string Note { get; set; }
        public int CompanyId { get; set; }
        public int DeliveryId { get; set; }
        public DateTime DeliveredDate { get; set; }
        public int PantDeliveredQuantity { get; set; }
        public int ShirtDeliveredQuantity { get; set; }
        public int JacketDeliveredQuantity { get; set; }
        public int CoverallDeliveredQuantity { get; set; }
        public int VestDeliveredQuantity { get; set; }
    }
}
