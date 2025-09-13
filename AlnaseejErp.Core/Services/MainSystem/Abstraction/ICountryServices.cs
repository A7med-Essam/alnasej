using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Domain.DTOs.MainSystem;
using AlnaseejErp.Shared.DTOs;

namespace AlnaseejErp.Core.Services.MainSystem.Abstraction
{
    public interface ICountryServices
    { 
        Task<bool> CreateCountry(CountryDto countryDto);
        Task<bool> UpdateCountry(CountryDto countryDto);
        Task<bool> DeleteCountry(int id);
        Task<CountryDto> GetById(int id);
        Task<PaginationObject<CountryDto>> GetAll( int pageNum, int pagSize);

    }
}
