using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class CustomerCompany
    {
        public int Id { get; set; }
        public string EnglishName { get; set; }
        public string ArabicName { get; set; }
        public string Description { get; set; }
        public int HoldingCompanyId { get; set; }
        public string ChargePerson { get; set; }
        public string ChargePersonTitle { get; set; }
        public string ChargePersonEmail { get; set; }
        public string ChargePersonMobile { get; set; }
        public bool Active { get; set; }
        public bool IsDeleted { get; set; }
    }
}
