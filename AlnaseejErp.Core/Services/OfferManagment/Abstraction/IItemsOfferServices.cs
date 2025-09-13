using AlnaseejErp.Domain.DTOs.OfferMangment;
using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.OfferManagement.Abstraction
{
    public interface IItemsOfferServices
    {
        Task<PaginationObject<ItemsOfferDto>> GetAllItemsOffer(int pageNum, int pagSize);
        Task<ItemsOfferCreatUpdateDto> GetItemsOfferById(int id);
        Task<bool> CreateItemsOffer(ItemsOfferCreatUpdateDto itemsOfferForCreatUpdateDto);
        Task<bool> UpdateItemsOffer(ItemsOfferCreatUpdateDto itemsOfferForCreatUpdateDto);
        Task<bool> DeleteItemsOffer(int id);
       

    }
}
