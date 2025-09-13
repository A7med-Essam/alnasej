using AlnaseejErp.Core.Services.Administration.Abstraction;
using AlnaseejErp.Domain.Abstraction.Administration;
using AlnaseejErp.Domain.DTOs.Administration.Users;
using AlnaseejErp.Domain.DTOs.SP.Users;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Domain.MultiVendorEntities;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.Enum;
using AlnaseejErp.Shared.Helpers;
using AlnaseejErp.Shared.UnitOfWork;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.Administration.Implementation
{
    public class UsersService : IUsersService
    {
        private readonly ISPAdministrationRepository _administrationRepository;
        private readonly IUsersRepository _usersRepository;
        private readonly IUserPrivilegeRepository _userPrivilegeRepository;
        private readonly MultiVendorContext _context;
        private readonly IUnitOfWork _uow;
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;
        private const string SecurityKey = "ComplexKeyHere_12121";

        public UsersService(ISPAdministrationRepository sPAdministrationRepository, IUsersRepository userRepository, IMapper mapper, IUnitOfWork uow, IUserPrivilegeRepository privilegeRepository, MultiVendorContext context, IConfiguration configuration)
        {
            _administrationRepository = sPAdministrationRepository;
            _usersRepository = userRepository;
            _mapper = mapper;
            _userPrivilegeRepository = privilegeRepository;
            _context = context;
            _configuration = configuration;
            _uow = uow;
        }

        //This method is used to convert the plain text to Encrypted/Un-Readable Text format.
        public static string EncryptPlainTextToCipherText(string PlainText)
        {
            // Getting the bytes of Input String.
            byte[] toEncryptedArray = UTF8Encoding.UTF8.GetBytes(PlainText);

            MD5CryptoServiceProvider objMD5CryptoService = new MD5CryptoServiceProvider();
            //Gettting the bytes from the Security Key and Passing it to compute the Corresponding Hash Value.
            byte[] securityKeyArray = objMD5CryptoService.ComputeHash(UTF8Encoding.UTF8.GetBytes(SecurityKey));
            //De-allocatinng the memory after doing the Job.
            objMD5CryptoService.Clear();

            var objTripleDESCryptoService = new TripleDESCryptoServiceProvider();
            //Assigning the Security key to the TripleDES Service Provider.
            objTripleDESCryptoService.Key = securityKeyArray;
            //Mode of the Crypto service is Electronic Code Book.
            objTripleDESCryptoService.Mode = CipherMode.ECB;
            //Padding Mode is PKCS7 if there is any extra byte is added.
            objTripleDESCryptoService.Padding = PaddingMode.PKCS7;


            var objCrytpoTransform = objTripleDESCryptoService.CreateEncryptor();
            //Transform the bytes array to resultArray
            byte[] resultArray = objCrytpoTransform.TransformFinalBlock(toEncryptedArray, 0, toEncryptedArray.Length);
            objTripleDESCryptoService.Clear();
            return Convert.ToBase64String(resultArray, 0, resultArray.Length);
        }

        //This method is used to convert the Encrypted/Un-Readable Text back to readable  format.
        public static string DecryptCipherTextToPlainText(string CipherText)
        {
            byte[] toEncryptArray = Convert.FromBase64String(CipherText);
            MD5CryptoServiceProvider objMD5CryptoService = new MD5CryptoServiceProvider();

            //Gettting the bytes from the Security Key and Passing it to compute the Corresponding Hash Value.
            byte[] securityKeyArray = objMD5CryptoService.ComputeHash(UTF8Encoding.UTF8.GetBytes(SecurityKey));
            objMD5CryptoService.Clear();

            var objTripleDESCryptoService = new TripleDESCryptoServiceProvider();
            //Assigning the Security key to the TripleDES Service Provider.
            objTripleDESCryptoService.Key = securityKeyArray;
            //Mode of the Crypto service is Electronic Code Book.
            objTripleDESCryptoService.Mode = CipherMode.ECB;
            //Padding Mode is PKCS7 if there is any extra byte is added.
            objTripleDESCryptoService.Padding = PaddingMode.PKCS7;

            var objCrytpoTransform = objTripleDESCryptoService.CreateDecryptor();
            //Transform the bytes array to resultArray
            byte[] resultArray = objCrytpoTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length);
            objTripleDESCryptoService.Clear();

            //Convert and return the decrypted data/byte into string format.
            return UTF8Encoding.UTF8.GetString(resultArray);
        }

        public string EncryptPassword(string UserName, string Password)
        {
            string functionReturnValue = null;
            try
            {
                int I = 0;
                string C1 = null;
                string C2 = null;
                string C3 = "";
                int X = 0;
                UserName = Strings.UCase(UserName);
                for (I = 1; I <= Strings.Len(Password); I++)
                {
                    C1 = Strings.Mid(Password, I, 1);

                    if (I % Strings.Len(UserName) == 0)
                    {
                        X = Strings.Len(UserName);
                    }
                    else
                    {
                        X = I % Strings.Len(UserName);
                    }
                    C2 = Strings.Mid(UserName, X, 1);
                    C3 = C3 + Strings.Chr(Strings.Asc(C1) ^ Strings.Asc(C2));
                }
                functionReturnValue = C3;
            }
            catch (Exception ex)
            {
                throw new NotImplementedException(ex.ToString());
            }
            return functionReturnValue;
        }

        public PaginationObject<Sp_UserDto> GetAllUsers(Sp_UsersSelectParamsDto searchParams, int pageNum, int PageSize)
        {
            try
            {
                return _administrationRepository.GetUsers(searchParams, pageNum, PageSize);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<TblUserDto> GetById(int UserID)
        {
            try
            {
                var userEntity = await _usersRepository.GetAsync(a => a.Userid == UserID);
                if (userEntity == null)
                    return null;
                return _mapper.Map<TblUserDto>(userEntity);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<bool> CreateUser(TblUserDto userDto)
        {
            var userEntity = _mapper.Map<Tbluser>(userDto);
            userEntity.Password = EncryptPassword(userEntity.Username, userEntity.Password);
            await _usersRepository.AddAsync(userEntity);
            var result = await _uow.SaveChangeAsync();
            return result > 0;
        }

        public async Task<bool> UpdateUser(TblUserDto userDto)
        {
            var userEntity = await _usersRepository.GetAsync(a => a.Userid == userDto.Userid);
            if (userEntity == null)
                return false;
            userEntity = _mapper.Map<Tbluser>(userDto);
            userEntity.Password = EncryptPassword(userEntity.Username, userEntity.Password);
            await _usersRepository.UpdateAsync(userEntity);
            var result = await _uow.SaveChangeAsync();
            return result > 0;
        }

        public async Task<bool> DeleteUser(int UserID)
        {
            var userEntity = await _usersRepository.GetAsync(a => a.Userid == UserID);
            if (userEntity == null)
                return false;
            userEntity.IsDeleted = true;
            await _usersRepository.UpdateAsync(userEntity);
            var result = await _uow.SaveChangeAsync();
            return result > 0;
        }

        public async Task<bool> ChangeLanguage(int userID, Shared.Enum.Language language)
        {
            try
            {
                var userEntity = await _usersRepository.GetAsync(a => a.Userid == userID);
                if (userEntity == null)
                    throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Error_Updating);
                userEntity.Lang = (int)language;
                await _usersRepository.UpdateAsync(userEntity);
                var result = await _uow.SaveChangeAsync();
                return result > 0;
            }
            catch (Exception ex)
            {
                if (ex is BusinessException)
                    throw;
                // TO DO : Log Error 
                throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Error_Updating);

            }
        }

        public Task<bool> ChangePassword(ChangePaswordDto changePasswordDto, UserInfoDTO userInfoDTO)
        {

            try
            {
                var tbluser = _usersRepository.Get(a => a.Userid == userInfoDTO.Userid);
                string oldpassword = EncryptPassword(tbluser.Username.Trim(), tbluser.Password.Trim());
                if (oldpassword != changePasswordDto.Password.Trim())
                {
                    throw new BusinessException(StatusCodes.Status200OK, ErrorMessages.Invalid_Data);
                }
                string newpassword = EncryptPassword(tbluser.Username.Trim(), changePasswordDto.NewPassword.Trim());
                tbluser.Password = newpassword;
                var userEntity = _usersRepository.Update(tbluser);
                _uow.SaveChange();
                return Task.FromResult(true);
            }
            catch (Exception ex)
            {
                if (ex is BusinessException)
                    throw;
                // TO DO : Log Error 
                throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Error_Updating);
            }

        }

        public async Task<LoggedUserInfoDTO> GetUserInfo(int loggedUserid)
        {
            try
            {
                var userEntity = _mapper.Map<LoggedUserInfoDTO>(await _usersRepository.GetAsync(u => u.Userid == loggedUserid));
                userEntity.UserPrivilegePage = _mapper.Map<List<UserPrivilegePageDto>>(await _userPrivilegeRepository.GetAllAsync(u => u.UserId == loggedUserid));
                //userEntity.UserModules = (from M in _context.Modules
                //    join MV in _context.MultiVendorModules on M.Id equals MV.ModuleId
                //    join V in _context.Vendors on MV.VendorId equals V.Id
                //    where !MV.IsDelete.Value && V.ConfigurationId == Guid.Parse(_configuration["ConfigurationId"])
                //    select new { M.ModuleCode }).Select(a => a.ModuleCode).ToList();
                return userEntity;
            }
            catch (Exception e)
            {
                return new LoggedUserInfoDTO();
            }

        }
    }
}
