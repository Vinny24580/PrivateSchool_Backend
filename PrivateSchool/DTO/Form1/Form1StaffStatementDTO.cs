using System.ComponentModel.DataAnnotations;

namespace PrivateSchool.DTO.Form1
{
    public class Form1StaffStatementDTO
    {
        public long AppId { get; set; }

        [Required(ErrorMessage = "Please select..!")]
        public bool IsPayScaleAsAppendixA { get; set; }

        [Required(ErrorMessage = "Please select..!")]
        public bool IsRuleUnder162 { get; set; }

        [Required(ErrorMessage = "Please enter values..!")]
        [Range(minimum: 0, maximum: 1000000, ErrorMessage = "Please enter valid value..!")]
        public decimal PayHeadOfInsti { get; set; }

        [Required(ErrorMessage = "Please enter values..!")]
        [Range(minimum: 0, maximum: 1000000, ErrorMessage = "Please enter valid value..!")]
        public decimal PayLecturer { get; set; }

        [Required(ErrorMessage = "Please enter values..!")]
        [Range(minimum: 0, maximum: 1000000, ErrorMessage = "Please enter valid value..!")]
        public decimal PayMaster { get; set; }

        [Required(ErrorMessage = "Please enter values..!")]
        [Range(minimum: 0, maximum: 1000000, ErrorMessage = "Please enter valid value..!")]
        public decimal PayTeacher { get; set; }

        [Required(ErrorMessage = "Please enter values..!")]
        [Range(minimum: 0, maximum: 1000000, ErrorMessage = "Please enter valid value..!")]
        public decimal PayNonTeach { get; set; }
    }
    public class Form1StaffDetailsDTO
    {
        public long AppId { get; set; }

        [Required]
        public string StaffName { get; set; } = string.Empty;

        [Required]
        public string DateOfBirth { get; set; } = string.Empty;

        [Required]
        public int Gender { get; set; }

        [Required]
        public string Qualification { get; set; } = string.Empty;

        [Required]
        public string Designation { get; set; } = string.Empty;

        [Required]
        public string Subject { get; set; } = string.Empty;

        [Required]
        [Range(minimum: 0, maximum: 1000000, ErrorMessage = "Please enter valid value..!")]
        public decimal Salary { get; set; }

        [Required]
        [Range(minimum: 1, maximum: 5, ErrorMessage = "Please enter valid value..!")]
        public int StaffType { get; set; }
    }
    public class RemoveStaffDetailsDto
    {
        [Required]
        public long AppId { get; set; }

        [Required]
        public long PSStaffStatementId { get; set; }
    }
}
