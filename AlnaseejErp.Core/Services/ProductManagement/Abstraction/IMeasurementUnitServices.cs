using AlnaseejErp.Domain.DTOs.ProductManagement;
using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.ProductManagement.Abstraction
{
    public interface IMeasurementUnitServices
    {
        Task<PaginationObject<TblSlsUnitDto>> GetAllMeasurementUnits(int pageNum, int pagSize);
        Task<TblSlsUnitDto> GetMeasurementUnitById(int measurementUnitID);
        Task<bool> CreateMeasurementUnit(TblSlsUnitDto measurementUnitDto);
        Task<bool> UpdateMeasurementUnit(TblSlsUnitDto measurementUnitDto);
        Task<bool> DeleteMeasurementUnit(int measurementUnitID);
    }
}
