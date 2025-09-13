
using AlnaseejErp.Core.Services.SalesReports.Abstraction;

using AlnaseejErp.Domain.Abstraction.SalesManagment;
using AlnaseejErp.Domain.DTOs.SalesManagment.SalesOrder.Reports;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.DTOs.SP.SalesManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.Helpers.DateTimeOperation;
using AlnaseejErp.Shared.UnitOfWork;
using AutoMapper;
using System;
using System.Linq;

namespace AlnaseejErp.Core.Services.SalesReports.Implementation
{
    public class GroupSummaryServices : IGroupSummaryServices
    {    
        private readonly ISP_tblTransOutHDR_GroupSummaryRepository _sP_TblTransOutHDR_GroupSummaryRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _uow;   

        public GroupSummaryServices(IMapper mapper, IUnitOfWork uow , ISP_tblTransOutHDR_GroupSummaryRepository sP_TblTransOutHDR_GroupSummaryRepository)
        {
            _sP_TblTransOutHDR_GroupSummaryRepository = sP_TblTransOutHDR_GroupSummaryRepository;
            _mapper = mapper;
            _uow = uow;       
        }

        public PaginationObject<SP_tblTransOutHDR_GroupSummaryDto> GetGroupSummary(GroupSummaryReportDto groupSummaryReportDto, int pageNum, int pageSize)
        {

            var res = _sP_TblTransOutHDR_GroupSummaryRepository.GroupSummary(groupSummaryReportDto).AsQueryable();
            return Shared.Helpers.PaginationHelper.Create(res, pageNum, pageSize);
        }
    }   
}

