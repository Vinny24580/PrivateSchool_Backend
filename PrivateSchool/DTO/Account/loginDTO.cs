using System.ComponentModel.DataAnnotations;

namespace PrivateSchool.DTO.Account
{
    public class loginDto
    {
        public string UserName { get; set; }
        public string Password { get; set; }
        public string CaptchaTxt { get; set; }
        public string CaptchaId { get; set; }
    }
    public class LoginOtp
    {
        public long UserId { get; set; }
        public string Mobile { get; set; }
        public string Email { get; set; }

        [Required(ErrorMessage = "Please enter OTP..!")]
        public string OTPCode { get; set; }
        public string SessionId { get; set; }
    }

    public class ForgotPasswordModel
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "User name is required..!")]
        public string UserName { get; set; }
        public string CaptchaTxt { get; set; }
        public string CaptchaId { get; set; }
    }
    public class ForgotUsernameModel
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "Token Number is required..!")]
        public string TokenNumber { get; set; }
        public string CaptchaTxt { get; set; }
        public string CaptchaId { get; set; }
    }
    public class UserLoginLogs
    {
     
        public long UserId { get; set; }
        public string UserName { get; set; }
        public string RoleName { get; set; }
        public DateTime LoginTime { get; set; }

        public DateTime? LogoutTime { get; set; }
        public string SessionId { get; set; }
        public string IPAddress { get; set; }
        public string UserAgent { get; set; }

        public bool IsActive { get; set; }
        
    }
}
