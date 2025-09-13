using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class Tblmail
    {
        public int Id { get; set; }
        public string Mailfrom { get; set; }
        public string Mailto { get; set; }
        public string Mailbody { get; set; }
        public DateTime? FDate { get; set; }
        public int? Status { get; set; }
        public int? Mailuser { get; set; }
        public string Subject { get; set; }
        public string Mailname { get; set; }
        public string Mailcc { get; set; }
    }
}
