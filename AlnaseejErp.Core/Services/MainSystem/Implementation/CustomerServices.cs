using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Core.Services.MainSystem.Abstraction;
using AlnaseejErp.Domain.Abstraction.MainSystem;
using AlnaseejErp.Domain.DTOs.MainSystem;
using AlnaseejErp.Domain.DTOs.MainSystem.Customers;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.UnitOfWork;
using AutoMapper;
using AutoMapper.QueryableExtensions;

namespace AlnaseejErp.Core.Services.MainSystem.Implementation
{
    public class CustomerServices : ICustomerServices
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        public CustomerServices(ICustomerRepository customerRepository, IUnitOfWork uow, IMapper mapper)
        {
            _customerRepository = customerRepository;
            _uow = uow;
            _mapper = mapper;
        }


        public async Task<CustomerDto> Create(CustomerDto customerDto)
        {
            var CustomerEntity = _mapper.Map<TblCustomer>(customerDto);
            await _customerRepository.AddAsync(CustomerEntity);
            if (await _uow.SaveChangeAsync() > 0)
                return _mapper.Map<CustomerDto>(CustomerEntity);
            else 
                return null;
        }
        public async Task<PaginationObject<CustomerDto>> GetAll(int pageNum, int pagSize)
        {
            var res =( await _customerRepository.GetAllAsync()).OrderByDescending(x=>x.FId).ProjectTo<CustomerDto>(_mapper.ConfigurationProvider);
            return Shared.Helpers.PaginationHelper.Create(res, pageNum, pagSize);

        }
        public async Task<PaginationObject<CustomerDto>> GetAllFilterd(CustomerSearchDto custSrch, int pageNum, int pagSize)
        {
            int Skip = (pageNum - 1) * pagSize;
            var CustomerEntity = await _customerRepository.GetAllAsync();
            if (CustomerEntity == null)
            {
                return null;
            }
            if (custSrch.CustomerCodeEqual != 0)
                CustomerEntity = CustomerEntity.Where(a => a.UserCode == custSrch.CustomerCodeEqual.ToString());
            if (custSrch.CustomerCodeGreaterThan != 0)
                CustomerEntity = CustomerEntity.Where(a => int.Parse(a.UserCode) > custSrch.CustomerCodeEqual);
            if (custSrch.CustomerCodeGreaterThanOrEqual != 0)
                CustomerEntity = CustomerEntity.Where(a => int.Parse(a.UserCode) >= custSrch.CustomerCodeEqual);
            if (custSrch.CustomerCodeSmallerThan != int.MaxValue)
                CustomerEntity = CustomerEntity.Where(a => int.Parse(a.UserCode) < custSrch.CustomerCodeEqual);
            if (custSrch.CustomerCodeSmallerThanOrEqual != int.MaxValue)
                CustomerEntity = CustomerEntity.Where(a => int.Parse(a.UserCode) <= custSrch.CustomerCodeEqual);
            if (custSrch.CustomerCodeNotEqual != 0)
                CustomerEntity = CustomerEntity.Where(a => int.Parse(a.UserCode) != custSrch.CustomerCodeEqual);
            if (custSrch.CustomerCodeNotEqual != 0)
                CustomerEntity = CustomerEntity.Where(a => int.Parse(a.UserCode) != custSrch.CustomerCodeEqual);



            var CustomerList = CustomerEntity.OrderByDescending(a => a.FId).ProjectTo<CustomerDto>(_mapper.ConfigurationProvider);

            return Shared.Helpers.PaginationHelper.Create(CustomerList, pageNum, pagSize);

        }

        public async Task<CustomerDto> GetById(int id)
        {
            var CustomerEntity = await _customerRepository.GetAsync(a => a.FId == id);
            if (CustomerEntity == null)
                return null;
            return _mapper.Map<CustomerDto>(CustomerEntity);
        }
        public async Task<bool> Update(CustomerDto customerDto)
        {
            var CustomerEntity = await _customerRepository.GetAsync(a => a.FId == customerDto.FId);
            if (CustomerEntity == null)
                return false;
            var CustomerEntity2 = _mapper.Map<TblCustomer>(customerDto);
            await _customerRepository.UpdateAsync(CustomerEntity2);
            return await _uow.SaveChangeAsync() > 0;
        }
        public async Task<bool> Delete(int Id)
        {
            try
            {
                var customer = await _customerRepository.GetAsync(a => a.FId == Id);
                if (customer == null)
                    return false;
                _customerRepository.Remove(customer);
                return await _uow.SaveChangeAsync() > 0;

            }
            catch (Exception ex)
            {

                return false;
            }
        }

        public async Task<PaginationObject<SimpleCustomerSeachReturnDto>> SearchCustomer(SimpleCustomerSearchDto customerSearchDto, int pageNum, int pageSize)
        {
            int Skip = (pageNum - 1) * pageSize;
            if (customerSearchDto == null)
                return null;
            var res = _customerRepository.GetAll(c => !c.FDeleted
            && c.FId == (customerSearchDto.FId ??c.FId) 
            && c.FEmailAdd.Contains((customerSearchDto.FEmailAdd ?? c.FEmailAdd) )
            && c.FName.Contains((customerSearchDto.FName ?? c.FName))
            && c.FMobile.Contains((customerSearchDto.FMobile ?? c.FMobile))
            && c.OldSystemNo.Contains((customerSearchDto.OldSystemNo ?? c.OldSystemNo))
            )
                .OrderByDescending(a => a.FId)
                .ProjectTo<SimpleCustomerSeachReturnDto>(_mapper.ConfigurationProvider);
            //if (customerSearchDto.FId != null)
            //    customerEntities= customerEntities.Where(c => c.FId == customerSearchDto.FId);
            //if (customerSearchDto.FEmailAdd != null)
            //    customerEntities= customerEntities.Where(c => c.FEmailAdd.Contains(customerSearchDto.FEmailAdd));
            //if (customerSearchDto.FMobile != null)
            //    customerEntities= customerEntities.Where(c => c.FMobile.Contains(customerSearchDto.FMobile));
            //if (customerSearchDto.FName != null)
            //    customerEntities= customerEntities.Where(c => c.FName.Contains(customerSearchDto.FName));
            //if (customerSearchDto.OldSystemNo != null)
            //    customerEntities= customerEntities.Where(c => c.OldSystemNo == customerSearchDto.OldSystemNo);
            //customerEntities = customerEntities.Skip(Skip).Take(pageSize);

            return Shared.Helpers.PaginationHelper.Create(res, pageNum, pageSize);
        }
    }
}
