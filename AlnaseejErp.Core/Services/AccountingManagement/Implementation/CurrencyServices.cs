using AlnaseejErp.Core.Services.AccountingManagement.Abstraction;
using AlnaseejErp.Domain.Abstraction.AccountingManagement;
using AlnaseejErp.Domain.Abstraction.MainSystem;
using AlnaseejErp.Domain.DTOs.AccountingManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.UnitOfWork;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.AccountingManagement.Implementation
{
    public class CurrencyServices : ICurrencyServices
    {

        #region constractor
        private readonly ICurrencyRepository _repository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _uow;
        public CurrencyServices(
           ICurrencyRepository repository,
            IMapper mapper,
            IUnitOfWork uow

            )
        {
            _repository = repository;
            _mapper = mapper;
            _uow = uow;
        }


        #endregion
        public async Task<bool> Delete(int id)
        {
            var entity = await _repository.GetAsync(a => a.FCurCode == id);
            if (entity == null)
                return false;

            entity.FDeleted = true;
            await _repository.UpdateAsync(entity);

            var result = await _uow.SaveChangeAsync();
            return result > 0;
        }

        public async Task<PaginationObject<CurrencyDto>> Getlist(int pageNum, int pagSize)
        {
            var skip = (pageNum - 1) * pagSize;
            var objList = await _repository.GetAllAsync(a => !a.FDeleted.Value);
            var accountGroupPage = objList.Skip(skip).Take(pagSize).ToList();
            var count = objList.Count();
            int totalPage = count / pagSize;
            if (totalPage % pagSize > 0)
            {
                totalPage++;
            }
            var result = new PaginationObject<CurrencyDto>(
                _mapper.Map<List<CurrencyDto>>(accountGroupPage),
              count, pageNum, totalPage
                );
            return result;

        }

        public async Task<bool> Insert(CurrencyDto objentity)
        {
            var entity = _mapper.Map<TblCurrency>(objentity);
            await _repository.AddAsync(entity);
            var result = await _uow.SaveChangeAsync();
            return result > 0;
        }

        public async Task<CurrencyDto> SelectByPK(int Id)
        {
            var entity = await _repository.GetAsync(a => a.FCurCode == Id);
            var result = _mapper.Map<CurrencyDto>(entity);
            return result;
        }

        public async Task<bool> Update(CurrencyDto objentity)
        {
            var entity = _mapper.Map<TblCurrency>(objentity);
            await _repository.UpdateAsync(entity);
            var result = await _uow.SaveChangeAsync();
            return result > 0;
        }
    }
}
