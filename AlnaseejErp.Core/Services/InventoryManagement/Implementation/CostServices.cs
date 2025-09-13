using AlnaseejErp.Core.Services.InventoryManagement.Abstraction;
using AlnaseejErp.Domain.Abstraction.InventoryManagement;
using AlnaseejErp.Domain.DTOs.InventoryManagement.Cost;
using AlnaseejErp.Shared.UnitOfWork;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.InventoryManagement.Implementation
{
    public class CostServices : ICostServices
    {
        private readonly ICostRepository _costRepository;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public CostServices(ICostRepository costRepository
            , IMapper mapper, IUnitOfWork uow)
        {
            _costRepository = costRepository;
            _mapper = mapper;
            _uow = uow;
        }

        public async Task<float> GetCostRateByItemID(long itemID)
        {
            try
            {
                var cost = await _costRepository.GetAsync(c => c.FItemId == itemID && c.FActive);
                return cost != null ? cost.FCostRate : 0;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

    }
}
