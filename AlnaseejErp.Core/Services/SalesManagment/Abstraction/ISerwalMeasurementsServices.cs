
using AlnaseejErp.Domain.DTOs.SalesManagment;
using AlnaseejErp.Shared.DTOs;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.SalesManagment.Abstraction
{
    public interface ISerwalMeasurementsServices
    {
        Task<PaginationObject<SerwalMeasurementsDto>> GetAllSerwalMeasurements(int pageNum, int pageSize);
        Task<SerwalMeasurementsForUpdateDto> GetSerwalByID(int id);
        Task<bool> UpdateSerwalMeasurements(SerwalMeasurementsForUpdateDto SerwalMeasurementsForUpdateDto);

    }
}
