using AlnaseejErp.Core.Services.Administration.Abstraction;
using AlnaseejErp.Domain.DTOs.Administration.UserGroups;
using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AlnaseejErp.Domain.Abstraction.Administration;
using AlnaseejErp.Shared.UnitOfWork;
using AutoMapper;
using AlnaseejErp.Domain.DTOs;
using AlnaseejErp.Domain.DTOs.Administration;
using AlnaseejErp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using AlnaseejErp.Domain.DTOs.MainSystem;

namespace AlnaseejErp.Core.Services.Administration.Implementation
{
    public class UserBranchesServices : IUserBranchesServices
    {
        private readonly IUserBranchesRepository _userBranchRepository;
        private readonly IUsersRepository _userRepository;

        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        private readonly ERP_TestContext _context;



        public UserBranchesServices(IUserBranchesRepository UserBrancheRepository,
            IUsersRepository usersRepository,
            IMapper mapper,
            IUnitOfWork uow,
            ERP_TestContext context)
        {
            _userBranchRepository = UserBrancheRepository;
            _userRepository = usersRepository;
            _mapper = mapper;
            _context = context;
            _uow = uow;
        }

        public async Task<List<Sp_UserBranchesDto>> GetUserBranchesById(int UserID)
        {
            try
            {

                object[] parameters = { UserID };
                string StoredName = "SP_UserBranches_GetByUserID {0}";
                return _context.BranchesDtos.FromSqlRaw<Sp_UserBranchesDto>(StoredName, parameters).AsEnumerable()
                    .Select(o => new Sp_UserBranchesDto()
                    {
                        UserId = o.UserId,
                        fID = o.fID,
                        Bind = o.Bind,
                        BranchId = o.BranchId,
                        BranchNameAr = o.BranchNameAr,
                        BranchNameEn = o.BranchNameEn
                    }).ToList();

            }
            catch (Exception ex)
            {
               return new List<Sp_UserBranchesDto>();
            }
        }
        public async Task<List<TblUsersBranchDto>> Get_Binded_Branches_By_UserId(int UserID)
        {
            try
            {

                string query ="SELECT tblBranches.fID, tblBranches.fName, tblBranches.fNameA FROM tblBranches INNER JOIN UserBranches ON UserBranches.BranchID = tblBranches.fID WHERE tblBranches.Active = 1 AND UserBranches.Bind = 1 AND UserBranches.UserID = " + UserID + " ";
                return _context.TblUsersBranchDto.FromSqlRaw<TblUsersBranchDto>(query).AsEnumerable()
                    .Select(o => new TblUsersBranchDto()
                    {
                        FId= o.FId,
                        FName = o.FName,
                        FNameA = o.FNameA,
                        
                    }).ToList();

            }
            catch (Exception ex)
            {
                throw new NotImplementedException(ex.ToString());
            }
        }


        public async Task<bool> Save(List<UserBrancheDto> userBranches)
        {
            try
            {
                var entity=    _mapper.Map<List<UserBranch>>(userBranches);
                 await  _userBranchRepository.UpdateRangeAsync(entity);
                return await _uow.SaveChangeAsync() > 0;
            }
            catch (Exception ex)
            {
                return false;
            }

        }

        public async Task<TblUsersBranchDto> Getbranche()
        {
            try
            {
            
            //todo get current user id =1
            var branche =  _context.TblBranches.FirstOrDefault(a => a.FId == 1);
            return   new TblUsersBranchDto
            {
                FId=branche.FId,
                FName=branche.FName,
                FNameA=branche.FNameA
            };// (branche == null ? branche : false);
            }
            catch (Exception)
            {

                throw new NotImplementedException();
            }
        }

        public Task<int> Changebranche(int brnacheID,int UserID)
        {
            try
            {
                var User = _userRepository.Get(a => a.Userid == UserID);
                User.BranchId = brnacheID;
                _userRepository.UpdateAsync(User);
                return _uow.SaveChangeAsync();
            }
            catch (Exception)
            {

                throw new NotImplementedException();
            }

        }
    }
}
