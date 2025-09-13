using AlnaseejErp.Domain.DTOs.OfferManagment;
using AlnaseejErp.Domain.DTOs.ProductManagement;
using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.OfferManagement.Abstraction
{
    public interface IOfferTypeServices
    {
        Task<PaginationObject<OfferTypeDto>> GetAllOfferType(int pageNum, int pageSize);
       
    }
}
