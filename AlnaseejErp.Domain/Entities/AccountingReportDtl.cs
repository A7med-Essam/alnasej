using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class AccountingReportDtl
    {
        public int HdrId { get; set; }
        public int Id { get; set; }
        public string EnglishName { get; set; }
        public string ArabicName { get; set; }
        public int AccountTypeId { get; set; }
        public string AccountIds { get; set; }
        public bool Active { get; set; }
        public bool IsDeleted { get; set; }
    }
}
