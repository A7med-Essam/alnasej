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

namespace AlnaseejErp.Core.Services.SalesManagement.Implementation
{
    public class SizeManSearchDtlServiceses : ISizeManSearchDtlServices
    {
        private readonly ISizeManSearchDtlRepository _SizeManSearcDTLRepository;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public SizeManSearchDtlServiceses(ISizeManSearchDtlRepository SizeManSearchDTLRepository, IMapper mapper, IUnitOfWork uow)
        {
            _SizeManSearcDTLRepository = SizeManSearchDTLRepository;
            _mapper = mapper;
            _uow = uow;
        }


        public async Task<SizeManSearchDtlDto> GetsearchDataDtlById(int id)
        {
            var SearchOrderEntity = await _SizeManSearcDTLRepository.GetAsync(u => u.FTransId == id);
            if (SearchOrderEntity == null)
                return null;

            return _mapper.Map<SizeManSearchDtlDto>(SearchOrderEntity);
        }

        
    }
}
