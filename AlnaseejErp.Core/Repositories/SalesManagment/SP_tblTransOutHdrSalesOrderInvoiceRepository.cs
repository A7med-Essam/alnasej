using AlnaseejErp.Domain.Abstraction.SalesManagment;
using AlnaseejErp.Domain.DTOs.SalesManagment.SalesOrder;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.DTOs.SP.SalesManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Repositories.SalesManagment
{
    public class SP_tblTransOutHdrSalesOrderInvoiceRepository : ISp_tblTransOutHdrSalesOrderInvoiceRepository
    {
        private readonly ERP_TestContext _context;
        public SP_tblTransOutHdrSalesOrderInvoiceRepository(ERP_TestContext context)
        {
            _context = context;

        }

        public IEnumerable<Sp_tblTransOutHdr_SalesOrderInvoiceDto> GetSalesOrerInvoice(DateTime DateTo, DateTime DateFrom)
        {
            try
            {
                object[] parameters = {  DateFrom.ToString("yyyy-MM-dd"), DateTo.ToString("yyyy-MM-dd") };

                var SpResult = "[dbo].[SP_tblTransOutHDR_SalesorderInvoice] {0},{1}";
                var result = _context.Sp_tblTransOutHdr_SalesOrderInvoiceDtos
                                .FromSqlRaw<Sp_tblTransOutHdr_SalesOrderInvoiceDto>(SpResult, parameters).ToList();

                return result;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        
        }
    }

