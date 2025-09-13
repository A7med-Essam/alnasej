
using AlnaseejErp.Domain.DTOs.SalesManagment;
using AlnaseejErp.Shared.DTOs;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.SalesManagment.Abstraction
{
    public interface ISedaryMeasurementsServices
    {
        Task<PaginationObject<SedaryMeasurementsDto>> GetAllSedaryMeasurements(int pageNum, int pageSize);
        Task<SedaryMeasurementsForUpdateDto> GetSedaryMeasurementsByID(int id);

        Task<bool> UpdateSedaryMeasurements(SedaryMeasurementsForUpdateDto sedaryMeasurementsForUpdateDto);

    }
}
