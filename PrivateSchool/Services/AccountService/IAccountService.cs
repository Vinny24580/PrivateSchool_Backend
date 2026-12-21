using PrivateSchool.DTO.Account;
using PrivateSchool.Models;
using static PrivateSchool.Helper.CommonHelper;

namespace PrivateSchool.Services.AccountService
{
    public interface IAccountService
    {
        #region Common 
        Task<EmailTemplateModel> GetEmailTemplate(int templateCode,string templateType);
        Task<string> InsertEmailLogAsync(string MailTo, string MailFrom, string MailSubject, string MailBody,int EmailType, bool IsProcessed,string ServerResponse,int StatusCode);
        Task<string> UpdateEmailResponseAsync(long Id, string Body, string Subject, bool IsProcessed,string ServerResponse,int StatusCode);
        Task<string> InsertSMSLogAsync(string PhoneTo, int SmsType, string Message, int TID, bool IsProcessed, string ServerResponse, int StatusCode);
        Task<string> InsertOTPLogAsync(OTP model);
        #endregion

        #region Signup School
        Task<UserRegisterResponse> RegisterUserAsync(UserRegisterDTO model);
        Task<bool> CheckUserDuplicateAsync(CheckDuplicateModelRequest model);


        #endregion
        #region Login
        Task<OTP> VaildateOtpAsync(LoginOtp model);
        Task<PasswordHashSalt> ValidateUserAsync(string UserName);
        Task<string> SaveLoginLogsAsync(UserLoginLogs model);
        Task<UserProfileResponse> GetUserDetailsAsync(string UserName);
        Task<string> ResetPasswordAsync(long userid,string randomNumber);
        Task<int> GetUserIdAsync(string TokenNumber);
        Task<UserProfileResponse> GetUserDetailsWithUserIdAsync(long userid);
        Task<bool> LogoutAsync(string sessionId);
        Task<string> RevokeTokenAsync(string TokenId, string expiry);
        //Task<LoginResponseModel> LoginAsync(loginDto model,string ipAddress, string userAgent,string sessionId);
        #endregion
    }
}
