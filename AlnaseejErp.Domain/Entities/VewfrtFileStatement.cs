using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewfrtFileStatement
    {
        public int DocCode { get; set; }
        public int TransCode { get; set; }
        public float Dept { get; set; }
        public float Credit { get; set; }
        public string EnglishName { get; set; }
        public string Arabicname { get; set; }
        public DateTime DocDate { get; set; }
    }
}
