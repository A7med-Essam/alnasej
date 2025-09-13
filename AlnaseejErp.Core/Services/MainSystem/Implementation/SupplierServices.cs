using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Core.Services.MainSystem.Abstraction;
using AlnaseejErp.Domain.Abstraction.MainSystem;
using AlnaseejErp.Domain.DTOs.MainSystem;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.UnitOfWork;
using AutoMapper;

namespace AlnaseejErp.Core.Services.MainSystem.Implementation
{
    public class SupplierServices : ISupplierServices
    {
        private readonly ISPMainSystemRepository _spMainSystemRepository;
        private readonly ISupplierRepository _supplierRepository;

        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        public SupplierServices(ISPMainSystemRepository spMainSystemRepository, IUnitOfWork uow, IMapper mapper ,ISupplierRepository supplierRepository)
        {
            _spMainSystemRepository = spMainSystemRepository;
            _supplierRepository = supplierRepository;
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<bool> CreateSupplier(SupplierDto supplierDto)
        {
            var supplierEntity = _mapper.Map<TblSupplier>(supplierDto);
            await _supplierRepository.AddAsync(supplierEntity);
            return await _uow.SaveChangeAsync() > 0;
        }

        public async Task<bool> DeleteSupplier(int id)
        {
            var supplierEntity = await _supplierRepository.GetAsync(a => a.FId == id  );
            if (supplierEntity == null)
                return false;
            _supplierRepository.Remove(supplierEntity);
            return await _uow.SaveChangeAsync() > 0;
        }

        public async Task<PaginationObject<SP_GetTblSuppliersDto>> GetAllSuppliers(int pageId, int take)
        {
            return await _spMainSystemRepository.GetAllSuppliers(pageId, take);
        }

        public async Task<SupplierDto> GetSupplierById(int id)
        {
            var supplierEntity = await _supplierRepository.GetAsync(a => a.FId == id  && !a.FDeleted.Value);
            if (supplierEntity == null)
                return null;
            return _mapper.Map<SupplierDto>(supplierEntity);
        }

        public async Task<bool> UpdateSupplier(SupplierDto supplierDto)
        {
            var supplierEntity = await _supplierRepository.GetAsync(a => a.FId == supplierDto.fID  );
            if (supplierEntity == null)
                return false;
            supplierEntity = _mapper.Map<TblSupplier>(supplierDto);
            await _supplierRepository.UpdateAsync(supplierEntity);
            return await _uow.SaveChangeAsync() > 0;
        }
    }
}
