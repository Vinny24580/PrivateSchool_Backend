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
}
