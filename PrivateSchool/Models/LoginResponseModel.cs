namespace PrivateSchool.Models
{
    public class LoginResponseModel
    {
        public bool Status { get; set; }
        public string Message { get; set; }

        public bool RequiresOtp { get; set; }
        public bool RequiresProfileCompletion { get; set; }

        public string AccessToken { get; set; }
        public int ExpiresIn { get; set; }

        public LoginUserModel User { get; set; }
    }
    public class LoginUserModel
    {
        public int UserId { get; set; }
        public Guid UserGuid { get; set; }

        public string UserName { get; set; }
        public string FirstName { get; set; }

        public int RoleId { get; set; }
        public string RoleName { get; set; }
        public string RoleDesc { get; set; }

        public int? DepartmentId { get; set; }
        public string DepartmentName { get; set; }

        public string StateLGDCode { get; set; }
        public string DistrictLGDCode { get; set; }

        public string EmailId { get; set; }
        public string MobileNo1 { get; set; }
    }
}
