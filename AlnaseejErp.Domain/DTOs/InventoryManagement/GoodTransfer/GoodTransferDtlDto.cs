using AutoMapper.Configuration.Annotations;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.InventoryManagement.Transfer
{
    public class GoodTransferDtlDto
    {
        public int FTransId { get; set; }

        [Required]
        public long FItemId { get; set; }

        [Required]
        public int FUnitId { get; set; }

        public int FeatureId { get; set; }

        [Required]
        public float FQuantity { get; set; }
    }
}
