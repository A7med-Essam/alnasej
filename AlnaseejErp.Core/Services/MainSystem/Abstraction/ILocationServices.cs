using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Domain.DTOs.MainSystem;
using AlnaseejErp.Shared.DTOs;

namespace AlnaseejErp.Core.Services.MainSystem.Abstraction
{
    public interface ILocationServices
    { 
        Task<bool> Create(TblSubStoreDto tblSubStoreDto,int warehouse);
        Task<bool> Update(TblSubStoreDto tblSubStoreDto);
        Task<bool> Delete(int id);
        Task<TblSubStoreDto> GetById(int id);
        Task<PaginationObject<TblSubStoreDto>> GetAll( int pageNum, int pagSize);

    }
}
