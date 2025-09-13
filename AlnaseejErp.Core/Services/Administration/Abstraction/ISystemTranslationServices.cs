using System.Collections.Generic;
using System.Threading.Tasks;
using AlnaseejErp.Domain.DTOs.Administration.TblPagesFields;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Shared.DTOs;

namespace AlnaseejErp.Core.Services.Administration.Abstraction
{
    public interface ISystemTranslationServices
    {
        Task<PaginationObject<Sp_Tblpagesfield_SelectDto>> GetTblPagesField(TblPagesFieldsDto pagesFieldsDto,
            int pageId, int take);
        Task<TblPagesFieldsDto> GetPagesFieldById(int id);
        Task<bool> UpdatePagesField(TblPagesFieldsDto pagesFieldsDto);
        Task<bool> CreatePagesField(TblPagesFieldsDto pagesFieldsDto);
        Task<List<PagesFieldsDto>> GetListPagesFieldByLabelNameCode(List<string> Codes);
    }
}