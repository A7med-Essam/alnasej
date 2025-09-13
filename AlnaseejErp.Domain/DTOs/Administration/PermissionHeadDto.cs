using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.Administration
{
    public class PermissionHeadDto
    {
        public int Headid { get; set; }
        public string Headname { get; set; }
        public string Headnamea { get; set; }
        public int? Headparentid { get; set; }
        public string Headurl { get; set; }
        public int? Statusid { get; set; }
        public string Sname { get; set; }
        public bool IsChecked { get; set; }

    }
}
