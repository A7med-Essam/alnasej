using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Domain.DTOs.MultiVendor;

namespace AlnaseejErp.Core.Services.MultiVendor.Abstraction
{
   public interface IVendorServices
    {
        Task<List<MultiVendorModuleDto>> GetAllModulesByCustomerId(int customerId);
        Task<VendorDto> GetVendorById(int id);
        Task<List<VendorDto>> GetAllVendor();
        Task<bool> CreateVendor(VendorDto vendor);
        Task<bool> UpdateVendor(VendorDto vendor);

    }
}
