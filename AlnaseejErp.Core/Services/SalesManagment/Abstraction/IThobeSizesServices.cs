
using AlnaseejErp.Domain.DTOs.SalesManagment;
using AlnaseejErp.Shared.DTOs;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.SalesManagment.Abstraction
{
    public interface IThobeSizesServices
    {
        Task<PaginationObject<ThobeSizeDto>> GetAllThobeSizes(int pageNum, int pageSize);
        Task<ThobeSizeDto> GetThobeSizeByID(int id);

        Task<bool> UpdateThobeSizes(ThobeSizeDto thobeSizeDto);

    }
}
