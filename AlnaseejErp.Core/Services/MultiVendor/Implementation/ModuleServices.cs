using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Core.Services.MultiVendor.Abstraction;
using AlnaseejErp.Domain.DTOs.MultiVendor;
using AlnaseejErp.Domain.MultiVendorEntities;
using AlnaseejErp.Shared.DTOs;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Services.MultiVendor.Implementation
{
    public class ModuleServices : IModuleServices
    {
        private readonly IMapper _mapper;
        private readonly MultiVendorContext _context;
        public ModuleServices(MultiVendorContext context, IMapper mapper)
        {
            _mapper = mapper;
            _context = context;

        }

        public async Task<List<ModuleDto>> GetAllModules()
        {
            try
            {
                return _mapper.Map<List<ModuleDto>>(_context.Modules.ToList());
            }
            catch (Exception e)
            {
                return new List<ModuleDto>();
            }

        }
        public async Task<List<CommonSimpleDTO>> GetListOfValues()
        {
            try
            {
                return _mapper.Map<List<CommonSimpleDTO>>(_context.Modules.ToList());
            }
            catch (Exception e)
            {
                return new List<CommonSimpleDTO>();
            }

        }
    }
}