using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.DTOs.SP.PrintProductionOrder;
using AlnaseejErp.Shared.DTOs;
using System.Collections.Generic;

namespace AlnaseejErp.Domain.Abstraction.ProductionManagement
{
    public interface ISPUpdateItemStoreRepository
    {
        void UpdateItemStore(long ItemID, int StoreID, int SubStoreID, int fBranchCode, int? FeatureID, decimal quant);
    }
}
