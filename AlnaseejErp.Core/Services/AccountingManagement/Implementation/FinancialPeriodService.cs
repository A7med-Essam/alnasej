using AlnaseejErp.Core.Services.AccountingManagement.Abstraction;
using AlnaseejErp.Domain.Abstraction.AccountingManagement;
using AlnaseejErp.Domain.DTOs.AccountingManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.Enum;
using AlnaseejErp.Shared.Helpers;
using AlnaseejErp.Shared.UnitOfWork;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.AccountingManagement.Implementation
{
    public class FinancialPeriodService : IFinancialPeriodService
    {

        #region constractor
        private readonly IFinancialPeriodHdrRepository _financialPeriodHdrRepository;
        private readonly IFinancialPeriodDtlRepository _financialPeriodDtlRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _uow;
        public FinancialPeriodService(
            IFinancialPeriodHdrRepository financialPeriodHdrRepository,
            IFinancialPeriodDtlRepository financialPeriodDtlRepository,
            IMapper mapper,
            IUnitOfWork uow
            )
        {
            _financialPeriodDtlRepository = financialPeriodDtlRepository;
            _financialPeriodHdrRepository = financialPeriodHdrRepository;
            _mapper = mapper;
            _uow = uow;
        }
        #endregion


        public async Task<bool> Insert(FinancialPeriodHdrDto obj)
        {
            if (obj.PeriodStart.Year > DateTime.Now.Year)
                throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Invalid_Data);

            var maxId = _financialPeriodHdrRepository.GetAll().Max(x => x.Id) + 1;
            obj.Id = maxId;
            var entity = _mapper.Map<FinancialPeriodHdr>(obj);
            var DtlEntities = _mapper.Map<List<FinancialPeriodDtl>>(obj.financialPeriodDtlDtos);

            foreach (var item in DtlEntities)
            {
                item.PeriodId = maxId;
                if (item.MonthTo.Year > DateTime.Now.Year || (item.MonthTo.Year == DateTime.Now.Year && item.MonthTo.Month > DateTime.Now.Month))
                {
                    throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Invalid_Data);
                }
            }

            await _financialPeriodHdrRepository.AddAsync(entity);
            await _financialPeriodDtlRepository.AddRangeAsync(DtlEntities);

            var result = await _uow.SaveChangeAsync();
            return result > 0;
        }



    }
}