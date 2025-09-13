using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Core.Services.MultiVendor.Abstraction;
using AlnaseejErp.Domain.DTOs.MultiVendor;
using AlnaseejErp.Domain.MultiVendorEntities;
using AutoMapper;
using AutoMapper.Internal;

namespace AlnaseejErp.Core.Services.MultiVendor.Implementation
{
    public class VendorServices : IVendorServices
    {
        private readonly IMapper _mapper;
        private readonly MultiVendorContext _context;

        public VendorServices(MultiVendorContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<bool> CreateVendor(VendorDto  vendor)
        {
            try
            {
                var entity = _mapper.Map<Vendor>(vendor);
                entity.ConfigurationId= Guid.NewGuid();
                foreach (var itme in vendor.ModulesId)
                {
                    entity.MultiVendorModules.Add(new MultiVendorModule(){ModuleId = itme});
                }
                _context.Vendors.Add(entity);
                return await _context.SaveChangesAsync() > 0;
            }
            catch (Exception e)
            {
                return false;
            }
        }

        public async Task<List<MultiVendorModuleDto>> GetAllModulesByCustomerId(int customerId)
        {
            var date = _context.MultiVendorModules.Where(a => a.VendorId == customerId).Include(a => a.Module)
                .ToList();
            return _mapper.Map<List<MultiVendorModuleDto>>(date);
        }

        public async Task<VendorDto> GetVendorById(int id)
        {
            var date = (from V in _context.Vendors
                join M in _context.MultiVendorModules on V.Id equals M.VendorId
                        where V.IsDelete== false && V.Id==id
                select new {vendor = V, ModulesId = V.MultiVendorModules.Select(a => a.ModuleId)}).FirstOrDefault();
            var result = _mapper.Map<VendorDto>(date.vendor);
            result.ModulesId = date.ModulesId.ToList();
            return result;
        }

        public async Task<List<VendorDto>> GetAllVendor()
        {
            var date = _context.Vendors.Where(a => !a.IsDelete.Value);
            return _mapper.Map<List<VendorDto>>(date.ToList());
        }
        public async Task<bool> UpdateVendor(VendorDto vendor)
        {
            try
            {
                var old =_context.MultiVendorModules.Where(a => a.VendorId == vendor.Id).ToList();
                _context.MultiVendorModules.RemoveRange(old);

                var entity = _mapper.Map<Vendor>(vendor);
                foreach (var itme in vendor.ModulesId)
                {
                    entity.MultiVendorModules.Add(new MultiVendorModule() { ModuleId = itme });
                }
                _context.Update(entity);
                return await _context.SaveChangesAsync() > 0;
            }
            catch (Exception e)
            {
                return false;
            }
        }
    }
}