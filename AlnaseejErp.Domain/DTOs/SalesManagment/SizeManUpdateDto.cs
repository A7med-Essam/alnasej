using AlnaseejErp.Domain.DTOs.ProductionManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SalesManagment
{
    public class SizeManUpdateDto
    {
        public SizeManUpdateDto()
        {
            Models = new List<TblTransoutDtlForSizesDto>();
        }
        public long SalesOrderId { get; set; }
        public string SalesorederDesc { get; set; }
        public string CustomerName { get; set; }
        public string CustomerNameA { get; set; }
        public int CustomerId { get; set; }
        public List<TblTransoutDtlForSizesDto> Models { get; set; }
        
    }

    public class TblTransoutDtlForSizesDto
    {
        public TblTransoutDtlForSizesDto()
        {
            ThobeSizes = new List<TransOutManListItemDto>();
            SedarySizes = new List<TransOutManListItemDto>();
            SerwalSizes=new List<TransOutManListItemDto>();
        }
        public long FId { get; set; }
        public string FabricFName { get; set; }
        public string FabricFNameA { get; set; }
        public long FItemId { get; set; }
        public float FQuantity { get; set; }
        public string ItemDesc { get; set; }
        public long? ClothID { get; set; }
        public string ClothName { get; set; }
        public string ClothNameA { get; set; }
        public List<TransOutManListItemDto> ThobeSizes { get; set; }
        public List<TransOutManListItemDto> SedarySizes { get; set; }
        public List<TransOutManListItemDto> SerwalSizes { get; set; }
    }
}
