using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewFinancialbudgetByDtl
    {
        public int TermId { get; set; }
        public string TermName { get; set; }
        public string TermNameA { get; set; }
        public long AccId { get; set; }
        public string AccName { get; set; }
        public string AccNameA { get; set; }
        public int? FYear { get; set; }
        public int? FMonth { get; set; }
        public int FState { get; set; }
        public decimal? Jan { get; set; }
        public decimal? Feb { get; set; }
        public decimal? Mars { get; set; }
        public decimal? Abril { get; set; }
        public decimal? May { get; set; }
        public decimal? Jun { get; set; }
        public decimal? July { get; set; }
        public decimal? Aug { get; set; }
        public decimal? Sep { get; set; }
        public decimal? Oct { get; set; }
        public decimal? Nov { get; set; }
        public decimal? Decm { get; set; }
    }
}
