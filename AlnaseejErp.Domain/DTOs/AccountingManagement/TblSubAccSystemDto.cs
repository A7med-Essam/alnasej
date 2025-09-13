using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.AccountingManagement
{
  public  class TblSubAccSystemDto
    {
        public int Id { get; set; }
        public int SubId { get; set; }
        public string EnglishName { get; set; }
        public string ArabicName { get; set; }
        public long AccountNo { get; set; }
    }
}
