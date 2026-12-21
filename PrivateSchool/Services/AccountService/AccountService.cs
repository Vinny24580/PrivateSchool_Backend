using Dapper;
using PrivateSchool.Data;
using PrivateSchool.DTO.Account;
using PrivateSchool.Helper;
using PrivateSchool.Models;
using PrivateSchool.Models.Response;
using System.Collections.Generic;
using System.Data;
using System.Reflection;
using static PrivateSchool.Helper.CommonHelper;

namespace PrivateSchool.Services.AccountService
{
    public class AccountService : IAccountService
    {
        private readonly IDapperConnection _dapperConnection;
        private readonly IConfiguration _configuration;
        public AccountService(IDapperConnection dapperConnection,IConfiguration configuration)
        {
            _dapperConnection = dapperConnection;
            _configuration= configuration;
        }

        #region Common 
        public async Task<EmailTemplateModel> GetEmailTemplate(int templateCode, string templateType)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@TemplateCode", templateCode, DbType.Int32);
            parameters.Add("@TemplateType", templateType, DbType.String);
            var result = await _dapperConnection.GetAsync<EmailTemplateModel>(
                  "dbo.SP_GetEmailTemplate",
                    parameters,
                  commandType: CommandType.StoredProcedure);

            return result;
        }
        public async Task<string> InsertEmailLogAsync(string MailTo, string MailFrom, string MailSubject, string MailBody, int EmailType, bool IsProcessed, string ServerResponse, int StatusCode)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@MailTo", MailTo, DbType.String);
            parameters.Add("@MailFrom", MailFrom, DbType.String);
            parameters.Add("@MailSubject", MailSubject, DbType.String);
            parameters.Add("@MailBody", MailBody, DbType.String);
            parameters.Add("@EmailType", EmailType, DbType.Int32);
            parameters.Add("@IsProcessed", IsProcessed, DbType.Boolean);
            parameters.Add("@ServerResponse", ServerResponse, DbType.String);
            parameters.Add("@StatusCode", StatusCode, DbType.Int32);
            var result = await _dapperConnection.InsertAsync<ExcuteInsertUpdate>(
            "dbo.sp_SaveEmailLogs",
            parameters,
            commandType: CommandType.StoredProcedure);
            return result.Result;
        }
        public async Task<string> UpdateEmailResponseAsync(long Id,string Body,string Subject, bool IsProcessed, string ServerResponse, int StatusCode)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Id", Id, DbType.Int64);
            parameters.Add("@IsProcessed", IsProcessed, DbType.Boolean);
            parameters.Add("@ServerResponse", ServerResponse, DbType.String);
            parameters.Add("@Body", Body, DbType.String);
            parameters.Add("@Subject", Subject, DbType.String);
            parameters.Add("@StatusCode", StatusCode, DbType.Int32);
            var result = await _dapperConnection.UpdateAsync<ExcuteInsertUpdate>(
             "dbo.sp_UpdateEmailRepsonse",
             parameters,
             commandType: CommandType.StoredProcedure);
            return result.Result;
        }
        public async Task<string> InsertSMSLogAsync(string PhoneTo, int SmsType, string Message, int TID, bool IsProcessed, string ServerResponse, int StatusCode)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@PhoneTo", PhoneTo, DbType.String);
            parameters.Add("@Message", Message, DbType.String);
            parameters.Add("@TempId", TID, DbType.Int32);
            parameters.Add("@SmsType", SmsType, DbType.Int32);
            parameters.Add("@IsProcessed", IsProcessed, DbType.Boolean);
            parameters.Add("@ServerResponse", ServerResponse, DbType.String);
            parameters.Add("@StatusCode", StatusCode, DbType.Int32);
            var result = await _dapperConnection.InsertAsync<ExcuteInsertUpdate>(
             "dbo.sp_SaveSMSLogs",
             parameters,
             commandType: CommandType.StoredProcedure);
            return result.Result;
        }
        public async Task<string> InsertOTPLogAsync(OTP model)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@PhoneTo", model.PhoneTo, DbType.String);
            parameters.Add("@OtpType", model.OtpType, DbType.Int32);
            parameters.Add("@OtpCode", model.OtpCode, DbType.String);
            parameters.Add("@GeneratedOn", model.GeneratedOn, DbType.DateTime);
            parameters.Add("@ValidUpTo", model.ValidUpTo, DbType.DateTime);
            parameters.Add("@IsProcessed", model.IsProcessed, DbType.Boolean);
            parameters.Add("@StatusCode", model.StatusCode, DbType.Int32);
            parameters.Add("@ServerResponse", model.ServerResponse, DbType.String);
            parameters.Add("@TempId", model.TempId, DbType.Int64);
            parameters.Add("@UserId", model.UserId, DbType.Int64);
            var result = await _dapperConnection.InsertAsync<ExcuteInsertUpdate>(
            "dbo.sp_SaveOTPLogs",
            parameters,
            commandType: CommandType.StoredProcedure);
            return result.Result;
        }
        #endregion
        #region Signup School
        public async Task<UserRegisterResponse> RegisterUserAsync(UserRegisterDTO model)
        {
            // Generate random 6 digit password
            Random rand = new Random();
            string numberNumber = rand.Next(1000000).ToString("D6");

            // Generate MD5
            string MD5 = CalculateMD5Hash(numberNumber);
            // Generate Salt and Hash
            PasswordHashSalt Hash_Salt = GeneratePasswordHash(MD5);

            string UserName = model.FirstName.ToLower().Replace(" ", "") + model.MobileNo1.Substring(5);

            var parameters = new DynamicParameters();
            parameters.Add("@FirstName", model.FirstName, DbType.String);
            parameters.Add("@MiddleName", model.MiddleName, DbType.String);
            parameters.Add("@LastName", model.LastName, DbType.String);
            parameters.Add("@MobileNo1", model.MobileNo1, DbType.String);
            parameters.Add("@MobileNo2", model.MobileNo2, DbType.String);
            parameters.Add("@EmailId", model.EmailId, DbType.String);
            parameters.Add("@AddressLine1", model.AddressLine1, DbType.String);
            parameters.Add("@AddressLine2", model.AddressLine2, DbType.String);
            parameters.Add("@AddressLine3", model.AddressLine3, DbType.String);
            parameters.Add("@StateLGDCode", model.StateLGDCode, DbType.Int32);
            parameters.Add("@DistrictLGDCode", model.DistrictLGDCode, DbType.Int32);
           // parameters.Add("@UserImage", model.UserImage);
            parameters.Add("@UserName", UserName, DbType.String);
            parameters.Add("@IsExistSchoolCategory", model.IsExistSchoolCategory,DbType.Boolean);
            parameters.Add("@PasswordHash", Hash_Salt.Hash, DbType.String);
            parameters.Add("@PasswordSalt", Hash_Salt.Salt, DbType.String);
            parameters.Add("@EmailAlert", (int)EMAIL_TYPE.Alert, DbType.Int32);
            parameters.Add("@EmailStatusCode", (int)EMAIL_StatusCodes.New, DbType.Int32);
            parameters.Add("@MailFrom", _configuration["EmailSettings:EMAIL_SMTP_NETWORK_USERNAME"], DbType.String);
            parameters.Add( "@EmailQueueId", dbType: DbType.Int64, direction: ParameterDirection.Output);
            var result = await _dapperConnection.InsertAsync<ExcuteInsertUpdate>(
               "dbo.sp_SchoolUserRegister",
               parameters,
               commandType: CommandType.StoredProcedure);
            long emailQueueId = parameters.Get<long>("@EmailQueueId");
            return new UserRegisterResponse
            {
                UserName = UserName,
                Password = numberNumber,
                Result = result.Result,
                EmailQueueId= emailQueueId
            };

        }
        public async Task<bool> CheckUserDuplicateAsync(CheckDuplicateModelRequest model)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Type", model.Type, DbType.String);
            parameters.Add("@Value", model.Value, DbType.String);
            var result = await _dapperConnection.GetAsync<bool>(
                 "dbo.SP_CheckUserDuplicate",
                   parameters,
                 commandType: CommandType.StoredProcedure);

            return result;
        }
        

        #endregion
        #region Login
        public async Task<OTP> VaildateOtpAsync(LoginOtp model)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@MobileNo1", model.Mobile, DbType.String);
            parameters.Add("@UserId", model.UserId, DbType.Int64);
            parameters.Add("@OTPCode", model.OTPCode, DbType.String);
            var result = await _dapperConnection.GetAsync<OTP>(
                 "dbo.SP_ValidateOTP",
                   parameters,
                 commandType: CommandType.StoredProcedure);

            return result;
        }
        public async Task<PasswordHashSalt> ValidateUserAsync(string UserName)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@UserName", UserName, DbType.String);
            var result = await _dapperConnection.GetAsync<PasswordHashSalt>(
              "dbo.SP_ValidateUser",
                parameters,
              commandType: CommandType.StoredProcedure);

            return result;
        }
        public async Task<string> SaveLoginLogsAsync(UserLoginLogs model)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@UserId", model.UserId, DbType.Int64);
            parameters.Add("@UserName", model.UserName, DbType.String);
            parameters.Add("@RoleName", model.RoleName, DbType.String);
            parameters.Add("@LoginTime", model.LoginTime, DbType.DateTime2);
            parameters.Add("@SessionId", model.SessionId, DbType.String);
            parameters.Add("@IPAddress", model.IPAddress, DbType.String);
            parameters.Add("@UserAgent", model.UserAgent, DbType.String);
            var result = await _dapperConnection.InsertAsync<ExcuteInsertUpdate>(
              "dbo.usp_InsertLoginLog",
                parameters,
              commandType: CommandType.StoredProcedure);

            return result.Result;
        }
        public async Task<UserProfileResponse> GetUserDetailsAsync(string UserName)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@UserName", UserName, DbType.String);
            var result = await _dapperConnection.GetAsync<UserProfileResponse>(
                "dbo.SP_GetUserDetails",
                  parameters,
                commandType: CommandType.StoredProcedure);

            return result;
        }
        public async Task<string> ResetPasswordAsync(long userid, string randomNumber)
        {
            // Generate MD5
            string MD5 = CalculateMD5Hash(randomNumber);
            // Generate Salt and Hash
            PasswordHashSalt Hash_Salt = GeneratePasswordHash(MD5);
            var parameters = new DynamicParameters();
            parameters.Add("@UserId", userid, DbType.Int64);
            parameters.Add("@PasswordHash", Hash_Salt.Hash, DbType.String);
            parameters.Add("@PasswordSalt", Hash_Salt.Salt, DbType.String);
            var result = await _dapperConnection.UpdateAsync<ExcuteInsertUpdate>(
               "dbo.SP_UpdatePassword",
                 parameters,
               commandType: CommandType.StoredProcedure);

            return result.Result;
        }
        public async Task<int> GetUserIdAsync(string TokenNumber)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@TokenNumber", TokenNumber, DbType.String);
            var result = await _dapperConnection.GetAsync<int>(
              "dbo.SP_GetUser_UserId",
                parameters,
              commandType: CommandType.StoredProcedure);

            return result;
        }
        public async Task<UserProfileResponse> GetUserDetailsWithUserIdAsync(long userid)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@userid", userid, DbType.Int32);
            var result = await _dapperConnection.GetAsync<UserProfileResponse>(
              "dbo.SP_GetUserDetailsBehalfUserId",
                parameters,
              commandType: CommandType.StoredProcedure);

            return result;
        }

        public async Task<bool> LogoutAsync(string sessionId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@SessionId", sessionId, DbType.String);
            var result = await _dapperConnection.ExecuteAsync(
              "dbo.usp_UpdateLogoutLog",
                parameters,
              commandType: CommandType.StoredProcedure);

            return result>0;
        }
        public async Task<string> RevokeTokenAsync(string TokenId, string expiry)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@TokenId", TokenId, DbType.String);
            parameters.Add("@ExpiryDate",DateTimeOffset.FromUnixTimeSeconds(
                    Convert.ToInt64(expiry)).UtcDateTime,DbType.DateTime2);
            var result = await this._dapperConnection.InsertAsync<ExcuteInsertUpdate>(
                "sp_RevokeJWTToken",
                parameters,
                commandType: CommandType.StoredProcedure
            );
            return result.Result;
        }

        #endregion
    }
}
