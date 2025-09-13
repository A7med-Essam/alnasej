using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class Tblpagesfield
    {
        public int Id { get; set; }
        public int? Headid { get; set; }
        public string Textname { get; set; }
        public string Textnamea { get; set; }
        public string Textnamecode { get; set; }
        public string Typeobject { get; set; }
        public int? Status { get; set; }
        public string Radlabelnamecode { get; set; }
    }
}
