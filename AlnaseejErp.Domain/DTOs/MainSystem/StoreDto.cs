using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.MainSystem
{
  public  class StoreDto
    {
        public int FId { get; set; }
        public int FBranchId { get; set; }
        public string FName { get; set; }
        public string FNameA { get; set; }
        public string FDescription { get; set; }
        public bool FHallView { get; set; }
        public bool FDeleted { get; set; }
        public DateTime FRepDate { get; set; }
        public bool FReplicated { get; set; }
        public int FBranchCode { get; set; }
        public bool FPosted { get; set; }
        public bool FTransed { get; set; }
        public long AccId { get; set; }
        public string UserCode { get; set; }
        public int CostingType { get; set; }
        public int StoreTypeId { get; set; }

    }
}
