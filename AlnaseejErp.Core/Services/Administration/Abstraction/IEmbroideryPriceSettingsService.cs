using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.Administration.Abstraction
{
    public interface IEmbroideryPriceSettingsService
    {
      
        public Task<bool> Insert(EmbroideryPriceSettingsDto objEmbroideryPriceSettingsBO);

        public Task<bool> Update(EmbroideryPriceSettingsDto objEmbroideryPriceSettingsBO);
        public Task<bool> Delete(int  id);

     
        public Task<EmbroideryPriceSettingsDto> SelectByPK(int Id);


        public Task< PaginationObject<EmbroideryPriceSettingsDto>> SelectMultipleByPK(string ID, int pageNum, int pagSize);


        public Task<PaginationObject<EmbroideryPriceSettingsDto>> SelectAll(int pageNum, int pagSize);

    }
}
