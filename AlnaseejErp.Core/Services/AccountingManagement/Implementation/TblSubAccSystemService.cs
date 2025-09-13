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
using System.Transactions;

namespace AlnaseejErp.Core.Services.AccountingManagement.Implementation
{
    public class TblSubAccSystemService : ITblSubAccSystemService
    {


        #region constractor
        private readonly ITblSubAccSystemRepository _tblSubAccSystemRepository;
        private readonly ITblAccSystemRepository _tblAccSystemRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _uow;
        public TblSubAccSystemService(
           ITblSubAccSystemRepository tblSubAccSystemRepository,
           ITblAccSystemRepository tblAccSystemRepository,
            IMapper mapper,
            IUnitOfWork uow

            )
        {
            _tblSubAccSystemRepository = tblSubAccSystemRepository;
            _tblAccSystemRepository = tblAccSystemRepository;
            _mapper = mapper;
            _uow = uow;
        }



        #endregion
        public async Task<PaginationObject<TblSubAccSystemDto>> Getlist(int accSystemId, int pageNum, int pagSize)
        {
            var skip = (pageNum - 1) * pagSize;
            var objsList = await _tblSubAccSystemRepository.GetAllAsync(a => a.FId==accSystemId);
            var objPage = objsList.Skip(skip).Take(pagSize).ToList();
            var count = objsList.Count();
            int totalPage = count / pagSize;
            if (totalPage % pagSize > 0)
            {
                totalPage++;
            }
            var result = new PaginationObject<TblSubAccSystemDto>(
                _mapper.Map<List<TblSubAccSystemDto>>(objPage),
              count, pageNum, totalPage
                );
            return result;
        }

        public async Task<TblSubAccSystemDto> SelectByPK(long Id)
        {
            var entity = await _tblSubAccSystemRepository.GetAsync(a => a.FId == Id);
            var result = _mapper.Map<TblSubAccSystemDto>(entity);
            return result;
        }

        public async Task<bool> Update(TblSubAccSystemDto objTbl)
        {
            var entity = _mapper.Map<TblSubAccSystem>(objTbl);
            await _tblSubAccSystemRepository.UpdateAsync(entity);
            var result = await _uow.SaveChangeAsync();
            return result > 0;
        }

        public async Task<bool> UpdateList(int accSystemId, int jurnalTypId, List<TblSubAccSystemDto> listToUpdate)
        {
            using (TransactionScope scop= new TransactionScope())
            {
                var accSystem = await _tblAccSystemRepository.GetAsync(a => a.FId == accSystemId);
                accSystem.JournalTypeId = jurnalTypId;
                var entity = _mapper.Map<List<TblSubAccSystem>>(listToUpdate);
                await _tblSubAccSystemRepository.UpdateRangeAsync(entity);
                var result = await _uow.SaveChangeAsync();

                scop.Complete();
                return result > 0;
            }

            
          
        }


    }
}
