using AlnaseejErp.Domain.DTOs.OfferMangment;
using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.OfferManagement.Abstraction
{
    public interface IOfferReasonServices
    {
        Task<PaginationObject<OfferReasonDto>> GetAllOfferReason(int pageNum, int pagSize);
        Task<bool> CreateOfferReason(OfferReasonDto offerReasonDto);
        Task<OfferReasonDto> GetOfferReasonById(int id);
        Task<bool> UpdateOfferReason(OfferReasonDto offerReasonDto);
        Task<bool> DeleteOfferReason(int id);
       

    }
}
