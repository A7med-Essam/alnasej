using AlnaseejErp.Core.Services.AccountingManagement.Abstraction;
using AlnaseejErp.Domain.Abstraction.AccountingManagement;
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
    public class TblJournalTypeService : ITblJournalTypeService
    {


        #region constractor
        private readonly ITblJournalTypeRepository _tblJournalTypeRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _uow;
        public TblJournalTypeService(
           ITblJournalTypeRepository tblJournalTypeRepository,
            IMapper mapper,
            IUnitOfWork uow

            )
        {
            _tblJournalTypeRepository = tblJournalTypeRepository;
            _mapper = mapper;
            _uow = uow;
        }


        #endregion
        public async Task<bool> Delete(long id)
        {
            var entity = await _tblJournalTypeRepository.GetAsync(a => a.FId == id);
            if (entity == null)
                return false;
            entity.IsDeleted = true;
            await _tblJournalTypeRepository.UpdateAsync(entity);
            var result = await _uow.SaveChangeAsync();
            return result > 0;
        }

        public async Task<PaginationObject<TblJournalTypeDto>> Getlist(int pageNum, int pagSize)
        {
            var skip = (pageNum - 1) * pagSize;
            var tblJournalTypList = await _tblJournalTypeRepository.GetAllAsync(a => !a.IsDeleted);
            var tblJournalTypPage = tblJournalTypList.Skip(skip).Take(pagSize).ToList();
            var count = tblJournalTypList.Count();
            int totalPage = count / pagSize;
            if (totalPage % pagSize > 0)
            {
                totalPage++;
            }
            var result = new PaginationObject<TblJournalTypeDto>(
                _mapper.Map<List<TblJournalTypeDto>>(tblJournalTypPage),
              count, pageNum, totalPage
                );
            return result;
        }

        public async Task<bool> Insert(TblJournalTypeDto objTbl)
        {
            var entity = _mapper.Map<TblJournalType>(objTbl);
            await _tblJournalTypeRepository.AddAsync(entity);
            var result = await _uow.SaveChangeAsync();
            return result > 0;
        }

        public async Task<TblJournalTypeDto> SelectByPK(long Id)
        {
            var entity = await _tblJournalTypeRepository.GetAsync(a => a.FId== Id);
            var result = _mapper.Map<TblJournalTypeDto>(entity);
            return result;
        }

        public async Task<bool> Update(TblJournalTypeDto objTbl)
        {
            var entity = _mapper.Map<TblJournalType>(objTbl);
            await _tblJournalTypeRepository.UpdateAsync(entity);
            var result = await _uow.SaveChangeAsync();
            return result > 0;
        }
    }
}
