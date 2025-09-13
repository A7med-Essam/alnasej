using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SP
{
     public class SP_GetTblStoresDto
    {
        [Key]
        public int fID { get; set; }
        public int fBranchID { get; set; }
        public string fName { get; set; }
        public string fNameA { get; set; }
        public string fDescription { get; set; }
        public bool fHallView { get; set; }
        public bool fDeleted { get; set; }
        public DateTime fRepDate { get; set; }
        public bool fReplicated { get; set; }
        public int fBranchCode { get; set; }
        public bool fPosted { get; set; }
        public bool fTransed { get; set; }
        public long AccID { get; set; }
        public string UserCode { get; set; }
        public int CostingType { get; set; }
        public int StoreTypeID { get; set; }
        public string BrancheName { get; set; }
        public string BrancheNameA { get; set; }
    }
}
