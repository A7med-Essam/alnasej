using AlnaseejErp.Domain.DTOs.OfferMangment;
using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.OfferManagement.Abstraction
{
    public interface IGroupOfferServices
    {
        Task<PaginationObject<GroupOfferDto>> GetAllGroupOffer(int pageNum, int pagSize);
        Task<GroupOfferForCreatUpdateDto> GetGroupOfferById(int id);
        Task<bool> CreateGroupOffer(GroupOfferForCreatUpdateDto groupOfferForCreatUpdateDto);
        Task<bool> UpdateGroupOffer(GroupOfferForCreatUpdateDto groupOfferForCreatUpdateDto);
        Task<bool> DeleteGroupOffer(int id);




    }
}
