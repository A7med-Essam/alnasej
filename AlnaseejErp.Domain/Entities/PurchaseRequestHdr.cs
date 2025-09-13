using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class PurchaseRequestHdr
    {
        public int RequestId { get; set; }
        public int BranchId { get; set; }
        public int DepartmentId { get; set; }
        public DateTime RequestDate { get; set; }
        public string RequestDescription { get; set; }
        public int StatusId { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedUser { get; set; }
        public DateTime ModifiedDate { get; set; }
        public int ModifiedUser { get; set; }
        public DateTime PostedDate { get; set; }
        public int PostedUser { get; set; }
        public bool Posted { get; set; }
    }
}
