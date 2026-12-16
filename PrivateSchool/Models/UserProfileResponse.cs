namespace PrivateSchool.Models
{
    public class UserProfileResponse
    {
        public long UserId { get; set; }
        public Guid UserGuid { get; set; }
        public string RoleName { get; set; }
        public string RoleDesc { get; set; }
        public string UserName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string MobileNo1 { get; set; }
        public string MobileNo2 { get; set; }
        public string EmailId { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string AddressLine3 { get; set; }
        public string DepartmentName { get; set; }
        public long DepartmentId { get; set; }
        public long RoleId { get; set; }
        public int StateLGDCode { get; set; }
        public int DistrictLGDCode { get; set; }
        public bool IsEnabled { get; set; }
        public bool IsExistSchoolCategory { get; set; }
        public string? IPAddress { get; set; }
        public string? MACAddress { get; set; }
        public string? SessionId { get; set; }

    }
}
