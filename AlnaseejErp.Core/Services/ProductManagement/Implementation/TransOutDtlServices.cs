using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Core.Services.ProductManagement.Abstraction;
using AlnaseejErp.Domain.Abstraction.Administration;
using AlnaseejErp.Domain.Abstraction.ProductionManagement;
using AlnaseejErp.Domain.DTOs.ProductManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Services.ProductManagement.Implementation
{
    public class TransOutDtlServices : ITransOutDtlServices
    {
        private readonly ITransOutDtlRepository _transOutDtlRepository;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public void AddRange(List<TransOutDto> dtlList)
        {
            _transOutDtlRepository.AddRange(_mapper.Map< List<TblTransOutDtl>> (dtlList));
        }

    }
}
