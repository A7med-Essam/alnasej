using AlnaseejErp.Core.Services.AccountingManagement.Abstraction;
using AlnaseejErp.Domain.Abstraction.AccountingManagement;
using AlnaseejErp.Domain.DTOs.AccountingManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.Enum;
using AlnaseejErp.Shared.UnitOfWork;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Language = AlnaseejErp.Shared.Enum.Language;

namespace AlnaseejErp.Core.Services.AccountingManagement.Implementation
{
    public class TblAccountServices : ITblAccountServices
    {
        private readonly ITblAccountRepository _tblAccountRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _uow;
        public TblAccountServices(ITblAccountRepository tblAccountRepository,
             IMapper mapper,
            IUnitOfWork uow

            )
        {
            _tblAccountRepository = tblAccountRepository;
            _mapper = mapper;
            _uow = uow;
        }


        public async Task<bool> Delete(long id)
        {
            var entity = await _tblAccountRepository.GetAsync(a => a.Id == id);
            if (entity == null)
                return false;
            entity.IsDeleted = true;
            await _tblAccountRepository.UpdateAsync(entity);
            var result = await _uow.SaveChangeAsync();
            return result > 0;
        }

        public async Task<long> GetIdByParentId(long parentId, int digit)
        {
            var l = await _tblAccountRepository.GetAllAsync(a => a.ParentId == parentId);
            var maxid = l.Any() ? l.Max(a => a.Id) : 0;
            if (maxid == 0)
            {

                var one = "1";

                maxid = long.Parse(parentId.ToString() + one.ToString().PadLeft(digit, '0'));


            }
            else
                maxid += 1;

            return maxid;
        }

        public async Task<bool> Insert(TblAccountDto objTblAccount)
        {
            var entity = _mapper.Map<TblAccount>(objTblAccount);
            await _tblAccountRepository.AddAsync(entity);
            var result = await _uow.SaveChangeAsync();
            return result > 0;
        }

        public async Task<List<CommonTreeDataDto>> SelecTblAccountTree(Language language)
        {
            var listOfTblAccount = await _tblAccountRepository.GetAllAsync(a => a.IsDeleted == false);
            var result = listOfTblAccount.Select(a =>
                                   new CommonTreeDataDto
                                   {
                                       ID = a.Id,
                                       ParentID = a.ParentId??0,
                                       Name = language == Shared.Enum.Language.Ar ? a.ArabicName : a.EnglishName
                                   });
            return result.ToList();
        }

        public async Task<TblAccountDto> SelectByPK(long Id)
        {
            var entity = await _tblAccountRepository.GetAsync(a => a.Id == Id);
            var result = _mapper.Map<TblAccountDto>(entity);
            return result;
        }

       

        public async Task<bool> Update(TblAccountDto objTblAccount)
        {
            var entity = _mapper.Map<TblAccount>(objTblAccount);
            await _tblAccountRepository.UpdateAsync(entity);
            var result = await _uow.SaveChangeAsync();
            return result > 0;
        }
    }
}
