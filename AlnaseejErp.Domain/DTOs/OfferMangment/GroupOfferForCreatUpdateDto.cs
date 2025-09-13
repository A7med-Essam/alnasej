using AlnaseejErp.Domain.DTOs.MainSystem;
using AlnaseejErp.Domain.DTOs.OfferManagment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.OfferMangment
{
   public  class GroupOfferForCreatUpdateDto
    {
        public int Id { get; set; }
        public string EnglishName { get; set; }
        public string ArabicName { get; set; }
        public string Description { get; set; }
        public string BranchIds { get; set; }
        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }
        public int OfferReasonId { get; set; }
        public int OfferTypeId { get; set; }
        public int OriginalQuantity { get; set; }
        public int OfferQuantity { get; set; }
        public float OfferTotalValue { get; set; }
        public float OfferPercent { get; set; }
        public string ModelGroupIds { get; set; }
        public string FabricGroupIds { get; set; }
        public bool SendMessage { get; set; }
        public string OfferMessage { get; set; }
        public string OfferPhoto { get; set; }
        public bool Active { get; set; }



    }
}
