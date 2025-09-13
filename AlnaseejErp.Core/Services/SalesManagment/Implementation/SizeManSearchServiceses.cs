using AlnaseejErp.Domain.Abstraction.SalesManagment;
using AlnaseejErp.Domain.DTOs.SalesManagment;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.UnitOfWork;
using AutoMapper;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AlnaseejErp.Core.Services.SalesManagment.Abstraction;
using AlnaseejErp.Domain.Abstraction.MainSystem;

namespace AlnaseejErp.Core.Services.SalesManagement.Implementation
{
    public class SizeManSearchServiceses : ISizeManSearchServices
    {
        private readonly ISizeManSearchRepository _SizeManSearchRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public SizeManSearchServiceses(ISizeManSearchRepository SizeManSearchRepository,
            ICustomerRepository customerRepository,
            IMapper mapper, IUnitOfWork uow)
        {
            _SizeManSearchRepository = SizeManSearchRepository;
            _customerRepository = customerRepository;
            _mapper = mapper;
            _uow = uow;
        }


        public async Task<SizeManSearchDto> GetsearchDataHeaderById(int id)
        {
            var SearchOrderEntity = await _SizeManSearchRepository.GetAsync(u => u.FId == id);
            if (SearchOrderEntity == null)
                return null;
            var result = _mapper.Map<SizeManSearchDto>(SearchOrderEntity);
            var customer =await _customerRepository.GetAsync(c => c.FId == SearchOrderEntity.FCustId);
            result.FName = customer != null ? customer.FName:null;
            result.FNameA= customer != null ? customer.FNameA:null;
            return result;
        }

        

        
    }
}
