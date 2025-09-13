using AlnaseejErp.Core.Services.AccountingManagement.Abstraction;
using AlnaseejErp.Domain.Abstraction.AccountingManagement;
using AlnaseejErp.Domain.DTOs.AccountingManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.UnitOfWork;
using AutoMapper;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.AccountingManagement.Implementation
{
    public class TblCashService : ITblCashService
    {

        #region constractor
        private readonly ITblCashRepository _tblCashRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _uow;
        public TblCashService(ITblCashRepository tblCashRepository, IMapper mapper, IUnitOfWork uow)
        {
            _tblCashRepository = tblCashRepository;
            _mapper = mapper;
            _uow = uow;
        }
        #endregion


        public async Task<bool> Delete(int id)
        {
            var entity = await _tblCashRepository.GetAsync(a => a.FId == id);
            if (entity == null)
                return false;

            entity.FDeleted = true;
            await _tblCashRepository.UpdateAsync(entity);

            var result = await _uow.SaveChangeAsync();
            return result > 0;

        }

        public async Task<PaginationObject<TblCashDto>> GetAll(int pageNum, int pagSize)
        {
            var skip = (pageNum - 1) * pagSize;
            var cashList = await _tblCashRepository.GetAllAsync(a => !a.FDeleted);
            var cashPage = cashList.Skip(skip).Take(pagSize).ToList();
            var count = cashList.Count();
            int totalPage = count / pagSize;
            if (totalPage % pagSize > 0)
            {
                totalPage++;
            }
            var result = new PaginationObject<TblCashDto>(
                _mapper.Map<List<TblCashDto>>(cashPage),
              count, pageNum, totalPage
                );
            return result;

        }

        public async Task<bool> Insert(TblCashDto obj)
        {
            var entity = _mapper.Map<TblCash>(obj);
            await _tblCashRepository.AddAsync(entity);
            var result = await _uow.SaveChangeAsync();
            return result > 0;
        }

        public async Task<bool> Update(TblCashDto obj)
        {
            var entity = _mapper.Map<TblCash>(obj);
            await _tblCashRepository.UpdateAsync(entity);
            var result = await _uow.SaveChangeAsync();
            return result > 0;
        }

    }
}
