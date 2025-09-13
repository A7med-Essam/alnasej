using AlnaseejErp.Shared.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.ProductionManagement
{
    public class AutoCuttingModelDto
    {
        /*
        * plotter : 1
        * clutter : 2
        */
        [Required]
        public long ManOrderId { get; set; }
        [Required]
        public XmlTypeEnum XmlType { get; set; }
    }
}
