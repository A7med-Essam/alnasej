using System;
using System.Collections.Generic;

namespace AlnaseejErp.Domain.DTOs.AccountingManagement
{
    public class FinancialPeriodHdrDto
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public int Year { get; set; }
        public int Count { get; set; }
        public DateTime PeriodStart { get; set; }
        public DateTime PeriodEnd { get; set; }
        public string Description { get; set; }
        public bool IsDeleted { get; set; }
        public bool Posted { get; set; }
        public bool Locked { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedUser { get; set; }
        public DateTime ModifiedDate { get; set; }
        public int ModifiedUser { get; set; }
        public DateTime PostedDate { get; set; }
        public int PostedUser { get; set; }

        public List<FinancialPeriodDtlDto> financialPeriodDtlDtos { get; set; }

    }
}
