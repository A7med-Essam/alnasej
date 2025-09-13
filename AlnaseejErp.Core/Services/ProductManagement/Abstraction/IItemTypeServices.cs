using AlnaseejErp.Domain.DTOs.ProductManagement;
using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.ProductManagement.Abstraction
{
    public interface IItemTypeServices
    {
        Task<PaginationObject<TblItemsTypeDto>> GetAllItemsType(int pageNum, int pagSize);
       
    }
}
