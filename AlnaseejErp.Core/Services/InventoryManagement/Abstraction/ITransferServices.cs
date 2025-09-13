using AlnaseejErp.Domain.DTOs.InventoryManagement.GoodReceived;
using AlnaseejErp.Domain.DTOs.InventoryManagement.GoodTransfer;
using AlnaseejErp.Domain.DTOs.InventoryManagement.Transfer;
using AlnaseejErp.Domain.DTOs.InventoryManagement.WithdrawRawMaterial;
using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.InventoryManagement.Abstraction
{
    public interface ITransferServices
    {
        Task<PaginationObject<TransferHdrDto>> SearchGoodTransfers(SearchGoodTransferDto searchGoodTransferDto, int pageNum, int pageSize);
        Task<TransferHdrDto> CreateGoodTransfer(GoodTransferDto goodTransferDto);
        Task<TransferHdrDto> UpdateGoodTransfer(GoodTransferDto goodTransferDto);
        Task<bool> PostGoodTransfer(int fId, int userId, int branchId, int language);
        Task<PrintGoodTransferDto> PrintGoodTransfer(int transferHdrID, int language);
        Task<bool> Delete(int transferHrdID);
        Task<TransferHdrDto> GetById(int transferHdrID);
        Task<PaginationObject<TransferHdrDto>> SearchWithdrawRawMaterials(SearchWithdrawRawMaterialsDto searchWithdrawRawMaterialsDto, int pageNum, int pageSize);
        Task<TransferHdrDto> CreateWithdrawRawMaterial(WithdrawRawMaterialDto withdrawRawMaterialDto, int userId);
        Task<TransferHdrDto> UpdateWithdrawRawMaterial(WithdrawRawMaterialDto withdrawRawMaterialDto, int userId);
        Task<bool> PostWithdrawRawMaterial(int fID, int userId, int branchId);
        Task<PrintWithdrawRawMaterialDto> PrintWithdrawRawMaterial(int transferHdrID, int language);
        Task UpdateItemStore(long itemID, int storeID, int subStoreID, int fBranchCode, int featureID, float fQuantity);
    }
}
