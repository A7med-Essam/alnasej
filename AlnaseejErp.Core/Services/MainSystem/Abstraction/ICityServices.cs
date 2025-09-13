using AlnaseejErp.Domain.DTOs.MainSystem;
using AlnaseejErp.Domain.DTOs.MainSystem.Cities;
using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.MainSystem.Abstraction
{
    public interface ICityServices
    {
        Task<PaginationObject<CityModelDto>> GetAllCities(int pageNum, int pagSize);
        Task<CityModelDto> GetCityById(int cityId);
        Task<bool> CreateCity(CityDto cityDto);
        Task<bool> UpdateCity(CityDto cityDto);
        Task<bool> DeleteCity(int cityId);
    }
}
