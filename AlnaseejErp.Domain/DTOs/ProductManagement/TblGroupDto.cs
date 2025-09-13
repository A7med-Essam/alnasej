using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.ProductManagement
{
    public class TblGroupDto
    {
        public long FId { get; set; }
        public long? FParentGroup { get; set; }
        public string FName { get; set; }
        public string FNameA { get; set; }
        public string FDescription { get; set; }
        public bool? FHaveSub { get; set; }
        public bool? FDeleted { get; set; }
        public bool? FHaveItems { get; set; }
        public DateTime? FRepDate { get; set; }
        public int? FBranchId { get; set; }
        public bool? FReplicated { get; set; }
        public string FParent { get; set; }
        public string FParentA { get; set; }
        public long AccId { get; set; }
        public bool? AccFromParent { get; set; }
        public int? FLevel { get; set; }
        public string Childs { get; set; }
        public string UserCode { get; set; }
        public int? UigId { get; set; }
    }
}
