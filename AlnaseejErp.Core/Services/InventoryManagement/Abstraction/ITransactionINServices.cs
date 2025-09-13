using AlnaseejErp.Domain.DTOs;
using AlnaseejErp.Domain.DTOs.InventoryManagement;
using AlnaseejErp.Domain.DTOs.InventoryManagement.TransIN;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.InventoryManagement.Abstraction
{
    public interface ITransINServices
    {
        Task<TransINHdrDto> SaveTransIN(TransINHdrUpdateDto transactionINDto);
        Task<TransINHdrDto> AddTransInDtl(TransInDtlUpdateDto transactionINDto, int type);
        Task<ReturnFloatingPointNumberDto> GetConversionRate(int unitID);
        Task<bool> PostTransIn(int transInId , UserInfoDTO userInfo);
        Task<TransINSummaryDto> GetSummary(int transInId);
        Task<bool> UpdateTransIN(TransINHdrUpdateDto transactionINDto);
        Task<bool> DeleteTransIN(int transInId, int type);
        Task<bool> DeleteTransInDtl(int serial);
        Task<PaginationObject<SP_TransInHdrDto>> SearchTransIn(InventorySearchDto transInSearchDto, int PgeNum, int PageSize);
        Task<TransINHdrDto> GetTransInById(int TransId);
        Task<PrintStockOpeningBalanceDto> PrintStockOpeningBalance(int transactionINId, int language);
        Task<PrintInvoiceDto> PrintInvoice(int transactionINId, int transInType, int language);
    }
}
