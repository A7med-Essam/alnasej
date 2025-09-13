using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.Administration.TblPagesFields
{
    public class TblPagesFieldsDto
    {
        public int Id { get; set; }
        public int Headid { get; set; }
        public string TextName { get; set; }
        public string TextNameAr { get; set; }
        public string TextNameCode { get; set; }
        public string TypeObject { get; set; }
        public int Status { get; set; }
        public string RadLabelNameCode { get; set; }
    }
}
