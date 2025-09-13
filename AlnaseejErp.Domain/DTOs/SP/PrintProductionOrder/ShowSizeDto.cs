using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SP.PrintProductionOrder
{
    public class ShowSizeDto
    {
        public ShowSizeDto()
        {
            OrderItems = new List<OrderItemDto>();
            CustomerSizes = new List<SP_GetCustomerSizesBySalesOrderIdDto>();
        }

        public SP_OrderInfoDto OrderInfo { get; set; }
        public List<SP_GetCustomerSizesBySalesOrderIdDto> CustomerSizes { get; set; }
        public List<OrderItemDto> OrderItems { get; set; }
    }
}
