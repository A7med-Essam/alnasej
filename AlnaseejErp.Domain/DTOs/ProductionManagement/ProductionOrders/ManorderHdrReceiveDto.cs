using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.ProductionManagement.ProductionOrders
{
    public class PrintManOrderReceiveDto
    {
        public PrintManOrderReceiveDto()
        {
            SalesOrders = new List<SalseOrderHdrForManorderHdrReceiveDto>();
        }

        public int Id { get; set; }
        public string UserName { get; set; }
        public string ReceiveDate { get; set; }
        public string ReceivedBy { get; set; }
        public List<SalseOrderHdrForManorderHdrReceiveDto> SalesOrders { get; set; }
    }

    public class ManorderHdrReceiveDto
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public int HdrId { get; set; }
        public string ReceiveDate { get; set; }
        public string ReceivedBy { get; set; }
        public bool Received { get; set; }
        public SalseOrderHdrForManorderHdrReceiveDto SalesOrderHdr { get; set; }
    }
    public class ManorderHdrUpdateReceiveDto
    {
        public int Id { get; set; }
        public int HdrId { get; set; }
        public string ReceivedBy { get; set; }
    }

    public class SalseOrderHdrForManorderHdrReceiveDto
    {
        public long  HdrId { get; set; }
        public string  BranchName { get; set; }
        public string CustomerName { get; set; }
        public float Quantity { get; set; }
        public string SalesOrderDate { get; set; }
        public string ReceiveDate { get; set; }
    }
}