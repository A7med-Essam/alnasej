using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs
{
    public class ReturnFloatingPointNumberDto
    {
        [Key]
        public double Value { get; set; }
    }
}
