using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SalesManagment.SalesOrder
{
    public class SalesOrderPostDto
    {
        [Range(1, long.MaxValue, ErrorMessage = "Please enter a value bigger than {1}")]
        public long SalesOrderNo { get; set; }

    }
}
