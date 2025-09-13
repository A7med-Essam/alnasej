using AlnaseejErp.Domain.DTOs.SalesManagment;
using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.SalesManagment.Abstraction
{
    public interface IThobeMeasurementServices
    {
        Task<PaginationObject<ThobeMeasurementsDto>> GetAllThobeMeasurements(int pageNum, int pageSize);
        Task<bool> UpdateThobeMeasurements(ThobeMeasurementsForUpdateDto ThobeMeasurementsForUpdateDto);
        Task<ThobeMeasurementsForUpdateDto> GetThobeByID(int id);
    }
}
