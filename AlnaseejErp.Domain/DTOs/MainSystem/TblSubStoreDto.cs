using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.MainSystem
{
  public  class TblSubStoreDto
    {
        public int FSubStoreCode { get; set; }
        public string FSubStoreName { get; set; }
        public string FSubStoreNameA { get; set; }
        public int FBranchCode { get; set; }
        public int FStoreCode { get; set; }
        public string FDescription { get; set; }
        public bool FDeleted { get; set; }
        public DateTime FRepDate { get; set; }
        public int FBranchId { get; set; }
        public bool FReplicated { get; set; }
        public bool FTransed { get; set; }
        public bool IsSystem { get; set; }
    }
}
