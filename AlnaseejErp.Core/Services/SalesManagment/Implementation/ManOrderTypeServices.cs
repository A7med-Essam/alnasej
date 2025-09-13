using AlnaseejErp.Core.Services.SalesManagment.Abstraction;
using AlnaseejErp.Domain.Abstraction.SalesManagment;
using AlnaseejErp.Domain.DTOs.SalesManagment.ManOrderType;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.SalesManagment.Implementation
{
    public class ManOrderTypeServices : IManOrderTypeServices
    {
        private readonly IManOrderTypeRepository _manOrderTypeRepository;
        private readonly IMapper _mapper;
        public ManOrderTypeServices(IManOrderTypeRepository manOrderTypeRepository, IMapper mapper)
        {
            _manOrderTypeRepository = manOrderTypeRepository;
            _mapper = mapper;
        }

        public async Task<ManOrderTypeDto> GetManOrderTypeById(int typeId)
        {
            try
            {
                var manOrderType = await _manOrderTypeRepository.GetAsync(m => m.TypeId == typeId);
                return _mapper.Map<ManOrderTypeDto>(manOrderType);
            }
            catch(Exception ex)
            {
                return null;
            }
        }
    }
}
