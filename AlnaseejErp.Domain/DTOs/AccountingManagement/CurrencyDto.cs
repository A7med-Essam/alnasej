using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.AccountingManagement
{
  public  class CurrencyDto
    {
        public int FCurCode { get; set; }
        public string FCurName { get; set; }
        public string FCurNameA { get; set; }
        public decimal? FCurRate { get; set; }
        public bool? FCurStatus { get; set; }
        public bool? FDeleted { get; set; }
        public DateTime? FRepDate { get; set; }
        public int? FBranchId { get; set; }
        public bool? FReplicated { get; set; }
        public string FDigit { get; set; }
        public string FDigitA { get; set; }
    }
}
