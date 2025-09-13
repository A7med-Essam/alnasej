using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SP
{
    public class SP_HrDepartmentsDto
    {
        public int ID { get; set; }
        public string EnglishName { get; set; }
        public string ArabicName { get; set; }
        public string Description { get; set; }
        public int BranchID { get; set; }
        public bool Active { get; set; }
        public bool IsDeleted { get; set; }
        public string BrancheName { get; set; }
        public string BrancheNameA { get; set; }
    }
}
