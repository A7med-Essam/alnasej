using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.AccountingManagement
{
  public  class TblJournalTypeDto
    {
        public int Id { get; set; }
        public string EnglishName { get; set; }
        public string ArabicName { get; set; }
        public int? ParentId { get; set; }
        public byte SerType { get; set; }
        public int Serial { get; set; }
        public bool Active { get; set; }
        public bool IsDeleted { get; set; }
    }
}
