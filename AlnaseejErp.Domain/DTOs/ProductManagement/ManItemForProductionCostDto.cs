using AlnaseejErp.Domain.Entities;
using System;
using System.Collections.Generic;

namespace AlnaseejErp.Domain.DTOs.ProductManagement
{
    public class ManItemForProductionCostDto
    {
        public int ModelId { get; set; }
        public int CostId { get; set; }
        public float FValue { get; set; }
        public bool IsDeleted { get; set; }
    }

    public class ManItemForProductionCostDtoEqualityComparer : IEqualityComparer<ManItemForProductionCostDto>
    {
        public bool Equals(ManItemForProductionCostDto x, ManItemForProductionCostDto y)
        {
            return x.ModelId == y.ModelId &&
                   x.CostId == y.CostId;
        }

        public int GetHashCode(ManItemForProductionCostDto obj)
        {
            return unchecked(obj.ModelId.GetHashCode() * 17 + obj.CostId.GetHashCode());
        }
    }
}