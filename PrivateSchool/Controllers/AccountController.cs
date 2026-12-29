using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using NLog.Layouts;
using PrivateSchool.DTO.Account;
using PrivateSchool.Helper;
using PrivateSchool.Models;
using PrivateSchool.Services.AccountService;
using PrivateSchool.Services.CaptchaService;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Text;
using System.Text.RegularExpressions;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace PrivateSchool.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class AccountController : ControllerBase
    {
        private readonly ILogger _logger;
        private readonly IConfiguration _configuration;
        private readonly IAccountService _accountService;
        private readonly ICaptchaService _captchaService;
        public AccountController(ICaptchaService captchaService,IAccountService accountService, ILogger<AccountController> logger, IConfiguration configuration)
        {
            _logger = logger;
            _accountService = accountService;
            _configuration = configuration;
            _captchaService= captchaService;
        }
        [HttpPost("Login")]
        public async Task<IActionResult> Login(loginDto model)
        {
            try
            {
                //if (!string.IsNullOrEmpty(model.CaptchaId) && !string.IsNullOrEmpty(model.CaptchaTxt))
                //{
                //    if (!_captchaService.Verify(model.CaptchaId, model.CaptchaTxt))
                //        return StatusCode(404, new { status = false, message = "Invalid Captcha", response = new { } });
                //}
                var result = await _accountService.ValidateUserAsync(model.UserName);
                if (result != null)
                {
                    string MD5 = CommonHelper.CalculateMD5Hash(model.Password);
                    bool IsValidUser = CommonHelper.AreEqual(MD5.ToLower(), result.Hash, result.Salt);
                    if (IsValidUser)
                    {
                        var UserDetail = await _accountService.GetUserDetailsAsync(model.UserName);
                        if (UserDetail != null)
                        {
                            bool IsProfileCheckOnLogin = Convert.ToBoolean(_configuration["IsProfileCheckOnLogin"]);
                            if (IsProfileCheckOnLogin)
                            {
                                Regex regex = new Regex(@"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$");
                                Match match = regex.Match(UserDetail.EmailId);
                                if (UserDetail.MobileNo1.Length != 10 || UserDetail.MobileNo1.Trim() == "0000000000" || UserDetail.MobileNo1.Trim() == null || UserDetail.EmailId.Length == 0 || UserDetail.EmailId.Trim() == "test@test.com" || UserDetail.EmailId.Trim() == null || match.Success == false)
                                {
                                    return StatusCode(200, new { status = true,  response =new { IsInCompleteProfile = true, RoleName = UserDetail.RoleName, UserId = UserDetail.UserId } });
                                }
                            }
                            string ip_address = HttpContext.Request.HttpContext.Connection.RemoteIpAddress.ToString();
                            string user_agent = HttpContext.Request.Headers.UserAgent.ToString();
                            //Insert Login Logs
                            var loginLog = new UserLoginLogs
                            {
                                UserId = UserDetail.UserId,
                                UserName = UserDetail.FirstName,
                                RoleName = UserDetail.RoleName,
                                LoginTime = DateTime.Now,
                                SessionId = Guid.NewGuid().ToString(),
                                IPAddress = ip_address,
                                UserAgent = user_agent
                            };
                            await _accountService.SaveLoginLogsAsync(loginLog);
                            bool IsOtpBasedLoginEnabled = Convert.ToBoolean(_configuration["IsOtpBasedLoginEnabled"]);
                            if (IsOtpBasedLoginEnabled)
                            {
                                //redirect LoginViaOtp
                                bool Otp_Status = await SendLoginOtp(UserDetail.MobileNo1, UserDetail.EmailId,UserDetail.UserId);
                                if (Otp_Status)
                                {
                                    UserDetail.SessionId = loginLog.SessionId;
                                    return StatusCode(200, new { status = true, response = UserDetail, OtpBasedLogin= IsOtpBasedLoginEnabled, IsInCompleteProfile = false });
                                }
                                else
                                {
                                    return StatusCode(400, new { status = false, response = "Failed Sent OTP.." });
                                }
                            }
                            else
                            {
                                //redirect PortalGateway
                                var authSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(this._configuration["JWT:Secret"]));
                                var claims = new List<Claim>
                                {
                                    new Claim(
                                        ClaimTypes.NameIdentifier,
                                        Convert.ToString(UserDetail.UserId)
                                    ),

                                    new Claim(
                                        ClaimTypes.Name,
                                        UserDetail.FirstName ?? ""
                                    ),

                                    new Claim(
                                        ClaimTypes.Role,
                                        UserDetail.RoleName ?? ""
                                    ),
                                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                                    new Claim("SessionId", loginLog.SessionId)
                                };
                                var token = new JwtSecurityToken(
                                       issuer: this._configuration["JWT:ValidIssuer"],
                                       audience: this._configuration["JWT:ValidAudience"],
                                       expires: DateTime.Now.AddHours(1),
                                       claims: claims,
                                       signingCredentials: new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256)
                                );
                                UserDetail.SessionId = loginLog.SessionId;

                                return StatusCode(200, new {status = true, response =new { Token = new JwtSecurityTokenHandler().WriteToken(token), UserDetails = UserDetail , IsValidate = true, OtpBasedLogin = IsOtpBasedLoginEnabled, IsInCompleteProfile = false }  });

                            }
                            
                        }
                        else
                        {
                            return StatusCode(400, new { status = false, response = "Invalid username or password" });
                        }
                    }
                    else
                    {
                        return StatusCode(400, new { status = false, response = "Invalid username or password" });
                    }
                }
                return StatusCode(400, new { status = false, response = "Invalid username or password" });
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error in login");
                return StatusCode(500, new { status = false, message = "Server Error", response = new { msg = ex.Message } });
            }
        }

        private async Task<bool> SendLoginOtp(string MobileNo1, string EmailId,long UserId)
        {
            try
            {
                bool otpStatus = false;
                string OTPSendingMedium = _configuration["OTPSendingMedium"];
                int OTP_EXPIRE_MINUTE = Convert.ToInt32(_configuration["OTP_EXPIRE_MINUTE"]);
                // Generate 4-digit OTP
                string OtpCode = new Random().Next(1000, 9999).ToString("D4");
                string EncryptOtpCode = CommonHelper.Encrypt(OtpCode);
                if (!string.IsNullOrEmpty(MobileNo1))
                {
                    EmailTemplateModel template = await _accountService.GetEmailTemplate((int)EMAIL_template.OTP_TEMPLATE_LOGIN, "SMS");
                    if (template != null)
                    {
                        string MailBody = template.Body;
                        int TempId = 22;
                        MailBody = MailBody.Replace("{OTP_TEXT}", OtpCode ?? "");
                        EmailSMSResponse mailResponse = SMSUtility.SMS_Single(MobileNo1, MailBody, TempId, _configuration);
                        int MailStatusCode = mailResponse.StatusCode == 1 ? (int)SMS_StatusCodes.Sent : (int)SMS_StatusCodes.Error;
                        OTP otp = new OTP()
                        {
                            PhoneTo = MobileNo1,
                            OtpType = (int)OTP_TYPE.Login,
                            OtpCode = EncryptOtpCode,
                            GeneratedOn = DateTime.Now,
                            ValidUpTo = DateTime.Now.AddMinutes(OTP_EXPIRE_MINUTE),
                            IsProcessed = true,
                            StatusCode = (int)OTP_StatusCodes.New,
                            ServerResponse = mailResponse.ServerResponse,
                            TempId= 22,
                            UserId= UserId
                        };
                        await _accountService.InsertOTPLogAsync(otp);
                        otpStatus = true;
                    }

                }

                if (OTPSendingMedium == "E")
                {
                    if (!string.IsNullOrEmpty(EmailId))
                    {
                        EmailTemplateModel template = await _accountService.GetEmailTemplate((int)EMAIL_template.Login_OTP_TEMPLATE, "Email");
                        if (template != null)
                        {
                            string MailBody = template.Body;
                            MailBody = MailBody.Replace("{OTP_TEXT}", OtpCode ?? "");
                            EmailSMSResponse mailResponse = EmailUtility.EMAIL_Single(_configuration["EmailSettings:EMAIL_SMTP_NETWORK_USERNAME"], EmailId, template.Subject, MailBody, _configuration);
                            int MailStatusCode = mailResponse.StatusCode == 1 ? (int)EMAIL_StatusCodes.Sent : (int)EMAIL_StatusCodes.Error;
                            await _accountService.InsertEmailLogAsync(EmailId, _configuration["EmailSettings:EMAIL_SMTP_NETWORK_USERNAME"], template.Subject, MailBody, (int)EMAIL_TYPE.Alert, true, mailResponse.ServerResponse, MailStatusCode);
                            otpStatus = true;
                        }

                    }
                }
                return otpStatus;
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error while sending Login OTP");
                return false;
            }


        }

        [HttpPost("LoginViaOtp")]
        public async Task<IActionResult> LoginViaOtp(LoginOtp model)
        {
            try
            {
                var dbOtp = await _accountService.VaildateOtpAsync(model);
                if (dbOtp == null)
                {
                    return StatusCode(400, new { status = false, response = "No OTP Found for this mobile number", IsValidate = false });
                }
                if (dbOtp.ValidUpTo <= DateTime.Now)
                {
                    return StatusCode(400, new { status = false, response = "OTP Expired. Please try again..!", IsValidate = false });
                }
                string decryptedOtp = CommonHelper.Decrypt(dbOtp.OtpCode);
                if (decryptedOtp == model.OTPCode)
                {
                    var userDetail = await _accountService.GetUserDetailsWithUserIdAsync(model.UserId);
                    var authSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(this._configuration["JWT:Secret"]));
                    var claims = new List<Claim>
                    {
                        new Claim(
                            ClaimTypes.NameIdentifier,
                            Convert.ToString(userDetail.UserId)
                        ),

                        new Claim(
                            ClaimTypes.Name,
                            userDetail.FirstName ?? ""
                        ),

                        new Claim(
                            ClaimTypes.Role,
                            userDetail.RoleName ?? ""
                        ),
                        new Claim("SessionId", model.SessionId),
                        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
                    };
                    var token = new JwtSecurityToken(
                           issuer: this._configuration["JWT:ValidIssuer"],
                           audience: this._configuration["JWT:ValidAudience"],
                           expires: DateTime.Now.AddHours(1),
                           claims: claims,
                           signingCredentials: new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256)
                    );
                    return StatusCode(200, new { status = true, response = new { Token = new JwtSecurityTokenHandler().WriteToken(token), UserDetails = userDetail, IsValidate = true } });
                   
                }
                return StatusCode(400, new { status = false, response = "Invaild. Please try again..!", IsValidate = false });

            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error in login via otp");
                return StatusCode(500, new { status = false, message = "Server Error", response = new { msg = ex.Message } });
            }
        }


        [HttpPost("SchoolUserRegister")]
        public async Task<IActionResult> SchoolUserRegister(UserRegisterDTO model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errorMessage = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .FirstOrDefault();

                    return StatusCode(400, new
                    {
                        status = false,
                        response = errorMessage
                    });
                }
                if (!string.IsNullOrEmpty(model.CaptchaId) && !string.IsNullOrEmpty(model.CaptchaTxt))
                {
                    if (!_captchaService.Verify(model.CaptchaId, model.CaptchaTxt))
                        return StatusCode(404, new { status = false, message = "Invalid Captcha", response = new { } });
                }
                if (!ModelState.IsValid)
                {
                    return StatusCode(400, new { status = false, response = "Fill required field!" });
                }
                UserRegisterResponse result = await _accountService.RegisterUserAsync(model);
                if (result.Result == "Success")
                {
                    EmailTemplateModel template = await _accountService.GetEmailTemplate((int)EMAIL_template.User_Register, "Email");
                    if (template == null)
                    {
                        _logger.LogError("Email template not found for User Registration");
                        return StatusCode(200, new
                        {
                            status = true,
                            response = "Registration successful, but email template not found."
                        });
                    }
                    string MailBody = template.Body;

                    MailBody = MailBody.Replace("{FirstName}", model.FirstName ?? "");
                    MailBody = MailBody.Replace("{UserName}", result.UserName ?? "");
                    MailBody = MailBody.Replace("{Password}", result.Password ?? "");
                    EmailSMSResponse mailResponse = EmailUtility.EMAIL_Single(_configuration["EmailSettings:EMAIL_SMTP_NETWORK_USERNAME"], model.EmailId, template.Subject, MailBody, _configuration);
                    int MailStatusCode = mailResponse.StatusCode == 1 ? (int)EMAIL_StatusCodes.Sent : (int)EMAIL_StatusCodes.Error;
                    await _accountService.UpdateEmailResponseAsync(result.EmailQueueId, MailBody, template.Subject,true, mailResponse.ServerResponse, MailStatusCode);
                    return StatusCode(200, new { status = true, response = result.Result });
                }

                return StatusCode(400, new { status = false, response = result.Result });
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error in school user register");
                return StatusCode(500, new { status = false, message = "Server Error", response = new { msg = ex.Message } });
            }
        }
        [HttpPost("CheckUserDuplicate")]
        public async Task<IActionResult> CheckUserDuplicate(CheckDuplicateModelRequest model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return StatusCode(400, new { status = false, response = "Fill required field!" });
                }
                bool isDuplicate = await _accountService.CheckUserDuplicateAsync(model);
                return StatusCode(200, new { status = true, response = isDuplicate });
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error in Check User Duplicate");
                return StatusCode(500, new { status = false, message = "Server Error", response = new { msg = ex.Message } });
            }
        }
        [HttpPost("ForgetPassword")]
        public async Task<IActionResult> ForgetPassword(ForgotPasswordModel model)
        {
            try
            {
                if (!string.IsNullOrEmpty(model.CaptchaId) && !string.IsNullOrEmpty(model.CaptchaTxt))
                {
                    if (!_captchaService.Verify(model.CaptchaId, model.CaptchaTxt))
                        return StatusCode(404, new { status = false, message = "Invalid Captcha", response = new { } });
                }
                UserProfileResponse profile = await _accountService.GetUserDetailsAsync(model.UserName);
                if (profile != null)
                {
                    // Generate random 6 digit password
                    Random rand = new Random();
                    string randomNumber = rand.Next(1000000).ToString("D6");
                    var result = await _accountService.ResetPasswordAsync(profile.UserId, randomNumber);
                    if (result == "Success")
                    {
                        string OTPSendingMedium = _configuration["OTPSendingMedium"];
                        if (OTPSendingMedium == "M")
                        {
                            EmailTemplateModel template = await _accountService.GetEmailTemplate((int)EMAIL_template.SMS_Forgot_Password, "SMS");
                            if (template == null)
                            {
                                _logger.LogError("Forgot template not found");
                                return StatusCode(200, new
                                {
                                    status = true,
                                    response = "Forgot Password, but sms template not found."
                                });
                            }
                            string MailBody = template.Body;
                            int TempId = 1;
                            MailBody = MailBody.Replace("{Password}", randomNumber ?? "");
                            EmailSMSResponse mailResponse = SMSUtility.SMS_Single(profile.MobileNo1, MailBody, TempId, _configuration);
                            int MailStatusCode = mailResponse.StatusCode == 1 ? (int)SMS_StatusCodes.Sent : (int)SMS_StatusCodes.Error;
                            await _accountService.InsertSMSLogAsync(profile.MobileNo1, (int)SMS_TYPE.Alert, MailBody, TempId, true, mailResponse.ServerResponse, MailStatusCode);
                        }
                        else
                        {
                            EmailTemplateModel template = await _accountService.GetEmailTemplate((int)EMAIL_template.Email_Forgot_Password, "Email");
                            if (template == null)
                            {
                                _logger.LogError("Forgot template not found");
                                return StatusCode(200, new
                                {
                                    status = true,
                                    response = "Forgot Password, but email template not found."
                                });
                            }
                            string MailBody = template.Body;
                            MailBody = MailBody.Replace("{Password}", randomNumber ?? "");
                            EmailSMSResponse mailResponse = EmailUtility.EMAIL_Single(_configuration["EmailSettings:EMAIL_SMTP_NETWORK_USERNAME"], profile.EmailId, template.Subject, MailBody, _configuration);
                            int MailStatusCode = mailResponse.StatusCode == 1 ? (int)EMAIL_StatusCodes.Sent : (int)EMAIL_StatusCodes.Error;
                            await _accountService.InsertEmailLogAsync(profile.EmailId, _configuration["EmailSettings:EMAIL_SMTP_NETWORK_USERNAME"], template.Subject, MailBody, (int)EMAIL_TYPE.Alert, true, mailResponse.ServerResponse, MailStatusCode);
                        }
                        return StatusCode(200, new { status = true, response = result });
                    }
                    return StatusCode(400, new { status = false, response = result });
                }
                else
                {
                    return StatusCode(400, new { status = false, response = "Username not exists..!" });
                }
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error in forget password");
                return StatusCode(500, new { status = false, message = "Server Error", response = new { msg = ex.Message } });
            }
        }
        [HttpPost("ForgetUserName")]
        public async Task<IActionResult> ForgetUserName(ForgotUsernameModel model)
        {
            try
            {
                if (!string.IsNullOrEmpty(model.CaptchaId) && !string.IsNullOrEmpty(model.CaptchaTxt))
                {
                    if (!_captchaService.Verify(model.CaptchaId, model.CaptchaTxt))
                        return StatusCode(404, new { status = false, message = "Invalid Captcha", response = new { } });
                }
                int userid = await _accountService.GetUserIdAsync(model.TokenNumber);
                if (userid != 0)
                {
                    UserProfileResponse profile = await _accountService.GetUserDetailsWithUserIdAsync(userid);
                    string OTPSendingMedium = _configuration["OTPSendingMedium"];
                    if (OTPSendingMedium == "M")
                    {
                        EmailTemplateModel template = await _accountService.GetEmailTemplate((int)EMAIL_template.SMS_Forgot_Username, "SMS");
                        if (template == null)
                        {
                            _logger.LogError("Forgot Username template not found");
                            return StatusCode(200, new
                            {
                                status = true,
                                response = "Forgot Username, but Forgot Username sms template not found."
                            });
                        }
                        string MailBody = template.Body;
                        int TempId = 24;
                        MailBody = MailBody.Replace("{username}", profile.UserName ?? "");
                        EmailSMSResponse mailResponse = SMSUtility.SMS_Single(profile.MobileNo1, MailBody, TempId, _configuration);
                        int MailStatusCode = mailResponse.StatusCode == 1 ? (int)SMS_StatusCodes.Sent : (int)SMS_StatusCodes.Error;
                        await _accountService.InsertSMSLogAsync(profile.MobileNo1, (int)SMS_TYPE.Alert, MailBody, TempId, true, mailResponse.ServerResponse, MailStatusCode);
                    }
                    else
                    {
                        EmailTemplateModel template = await _accountService.GetEmailTemplate((int)EMAIL_template.Email_Forgot_Username, "Email");
                        if (template == null)
                        {
                            _logger.LogError("Forgot username template not found");
                            return StatusCode(200, new
                            {
                                status = true,
                                response = "Forgot username, but forgot username email template not found."
                            });
                        }
                        string MailBody = template.Body;
                        MailBody = MailBody.Replace("{username}", profile.UserName ?? "");
                        EmailSMSResponse mailResponse = EmailUtility.EMAIL_Single(_configuration["EmailSettings:EMAIL_SMTP_NETWORK_USERNAME"], profile.EmailId, template.Subject, MailBody, _configuration);
                        int MailStatusCode = mailResponse.StatusCode == 1 ? (int)EMAIL_StatusCodes.Sent : (int)EMAIL_StatusCodes.Error;
                        await _accountService.InsertEmailLogAsync(profile.EmailId, _configuration["EmailSettings:EMAIL_SMTP_NETWORK_USERNAME"], template.Subject, MailBody, (int)EMAIL_TYPE.Alert, true, mailResponse.ServerResponse, MailStatusCode);
                    }
                    return StatusCode(200, new { status = true, response = "Success" });
                }
                else
                {
                    return StatusCode(400, new { status = false, response = "Application number not exists..!" });
                }
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error in forget username");
                return StatusCode(500, new { status = false, message = "Server Error", response = new { msg = ex.Message } });
            }
        }

        [Authorize]
        [HttpPost("Logout")]
        public async Task<IActionResult> Logout()
        {
            try
            {
                ClaimsIdentity identity = User.Identity as ClaimsIdentity;
                var userId = identity?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var sessionId = identity?.FindFirst("SessionId")?.Value;
                string tokenId = identity?.FindFirst(JwtRegisteredClaimNames.Jti)?.Value;
                string expiry = identity?.FindFirst(JwtRegisteredClaimNames.Exp)?.Value;
                if (string.IsNullOrEmpty(userId) ||
                    string.IsNullOrEmpty(sessionId) ||
                        string.IsNullOrEmpty(tokenId) ||
                      string.IsNullOrEmpty(expiry))
                {
                    return Unauthorized(new
                    {
                        status = false,
                        message = "Invalid token"
                    });
                }
                // Revoke JWT Token
                await _accountService.RevokeTokenAsync(tokenId,expiry);

                // login logs logout time update
                bool result = await _accountService.LogoutAsync(sessionId);
                if (result)
                {
                    return StatusCode(200, new { status = true, response = "Logout Successfully" });
                  
                }
                return StatusCode(400, new { status = false, response = "Logout Failed or Already Logged Out" });
               
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = false,
                    message = "Something went wrong"
                });
            }
        }
    }
}
