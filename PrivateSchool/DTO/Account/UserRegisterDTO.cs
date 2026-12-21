using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PrivateSchool.DTO.Account
{
    public class UserRegisterDTO
    {
        [Required(ErrorMessage = "First name is required..!")]
        [StringLength(maximumLength: 250, MinimumLength = 2, ErrorMessage = "First name length should be between 2 to 50")]
        [Display(Name = "First name")]
        public string FirstName { get; set; }

        [StringLength(maximumLength: 250, MinimumLength = 0, ErrorMessage = "Middle name length should be less than 50")]
        [Display(Name = "Middle name")]
        public string? MiddleName { get; set; }

        [Required(ErrorMessage = "Last name is required..!")]
        [StringLength(maximumLength: 250, MinimumLength = 2, ErrorMessage = "Last name length should be between 2 to 50")]
        [Display(Name = "Last name")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Primary mobile is required..!")]
        [StringLength(maximumLength: 10, MinimumLength = 10, ErrorMessage = "Mobile number length should be 10")]
        [Display(Name = "Primary mobile no.")]
        public string MobileNo1 { get; set; }

        [StringLength(maximumLength: 10, MinimumLength = 10, ErrorMessage = "Mobile number length should be 10")]
        [Display(Name = "Secondary mobile no.")]
        public string? MobileNo2 { get; set; }

        [Required(ErrorMessage = "Email id is required..!")]
        [DataType(DataType.EmailAddress)]
        [Display(Name = "Email id mobile no.")]
        public string EmailId { get; set; }

        [Required(ErrorMessage = "Address is required..!")]
        [StringLength(maximumLength: 500, MinimumLength = 1, ErrorMessage = "Address length should be between 1 to 500")]
        [Display(Name = "Address line 1")]
        public string AddressLine1 { get; set; }

        [StringLength(maximumLength: 500, MinimumLength = 0, ErrorMessage = "Address length should be between 1 to 500")]
        [Display(Name = "Address line 2")]
        public string? AddressLine2 { get; set; }

        [StringLength(maximumLength: 500, MinimumLength = 0, ErrorMessage = "Address length should be between 1 to 500")]
        [Display(Name = "Address line 3")]
        public string? AddressLine3 { get; set; }

        [Required(AllowEmptyStrings = false)]
        public int StateLGDCode { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Please select district..!")]
        public int DistrictLGDCode { get; set; }

        //public string UserImage { get; set; }

        [Required(ErrorMessage = "Select School Exit or Not !")]
        [Display(Name = "IsExistSchool :")]
        public bool IsExistSchoolCategory { get; set; }
        public string CaptchaTxt { get; set; }
        public string CaptchaId { get; set; }
    }
    public class UserRegisterResponse
    {
        public string UserName { get; set; }
        public string Password { get; set; }
        public string Result { get; set; }
        public long EmailQueueId { get; set; }
    }
    public class CheckDuplicateModelRequest
    {
        [Required(ErrorMessage = "Type is required..!")]
        public string Type { get; set; }

        [Required(ErrorMessage = "Value is required..!")]
        public string Value { get; set; }
    }
}
