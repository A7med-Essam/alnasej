using AlnaseejErp.Domain.DTOs.MainSystem;
using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.MainSystem.Abstraction
{
    public interface ISectionServices
    {
        Task<PaginationObject<SectionDto>> GetAllSections(int pageNum, int pagSize);
        Task<SectionDto> GetSectionById(int sectionID);
        Task<bool> CreateSection(SectionDto sectionDto);
        Task<bool> UpdateSection(SectionDto sectionDto);
        Task<bool> DeleteSection(int sectionID);
    }
}
