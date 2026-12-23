using PrivateSchool.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PrivateSchool.DTO.Form1
{
    public class Form1GeneralDetailsDto
    {
        public long? AppId { get; set; }
        
        [Required(ErrorMessage = "Please select application type..!")]
        public int PriSchoolEstbType { get; set; }
        [StringLength(100)]
        [Required(ErrorMessage = "Please enter school name..!")]
        public string NameOfSchool { get; set; }

        [Required(ErrorMessage = "Please select stage..!")]
        public int Stage { get; set; }

        [Required(ErrorMessage = "Please select class range..!")]
        public int ClassRangeId { get; set; }

        [StringLength(100)]
        [Required(ErrorMessage = "Please select stream..!")]
        public string? Streams { get; set; }

        [Required(ErrorMessage = "Please Select..!")]
        public int ProvisionalRecoGrantBy { get; set; }

        [StringLength(50)]
        public string? ProvisionalRecoOrderNo { get; set; }

        [StringLength(30)]
        public string? ProvisionalRecoOrderDate { get; set; }

        [StringLength(100, ErrorMessage = "Maximum length 100 characters..!")]
        [Required(ErrorMessage = "Please enter CD Block..!")]
        public string CdBlock { get; set; }

        [StringLength(100, ErrorMessage = "Maximum length 100 characters..!")]
        [Required(ErrorMessage = "Please enter Assembaly contituency..!")]
        public string AssembConstituency { get; set; }

        [StringLength(12)]
        [RegularExpression(@"^([0-9]{10})$", ErrorMessage = "Please enter valid mobile no. ..!")]
        [Required(ErrorMessage = "Please enter mobile no. ..!")]
        public string Mobile { get; set; }

        [StringLength(12)]
        [DataType(DataType.PhoneNumber)]
        [RegularExpression(@"^\(?([0-9]{3})\)?[-. ]?([0-9]{3})[-. ]?([0-9]{4})$", ErrorMessage = "Entered phone format is not valid.")]
        public string? TeleNum { get; set; }

        [StringLength(100)]
        [Required(ErrorMessage = "Please enter emaill address..!")]
        [DataType(DataType.EmailAddress, ErrorMessage = "Please enter valid email address..!")]
        public string Email { get; set; }

        [StringLength(500, ErrorMessage = "Maximum length 500 characters..!")]
        [Required(ErrorMessage = "Please enter address..!")]
        public string Address { get; set; }

        [StringLength(200, ErrorMessage = "Maximum length 200 characters..!")]
        public string? SectorMohalla { get; set; }


        [StringLength(200, ErrorMessage = "Maximum length 200 characters..!")]
        [Required(ErrorMessage = "Please enter City/Town/Village..!")]
        public string CityTownVillage { get; set; }

        [Required(ErrorMessage = "Please select..!")]
        public int AreaType { get; set; }

        [StringLength(20, ErrorMessage = "Maximum length 20 characters..!")]
        public string? AreaPlotNo { get; set; }


        [Required(ErrorMessage = "Please select district..!")]
        public int DistrictLgdId { get; set; }

        // CurriculumDetail

        [Required(ErrorMessage = "Please select type of school..!")]
        public int TypeOfSchool { get; set; }

        [Required(ErrorMessage = "Please enter no. of students..!")]
        [Range(minimum: 1, maximum: 50000, ErrorMessage = "Please enter valid number")]
        public int NoOfStudents { get; set; }

        [Required(ErrorMessage = "Please select curriculum type..!")]
        public int CurriType_Class_1_8 { get; set; }

        [Required(ErrorMessage = "Please select curriculum type..!")]
        public int CurriType_Class_9_10 { get; set; }

        [Required(ErrorMessage = "Please select curriculum type..!")]
        public int CurriType_Class_9_12 { get; set; }

        [Required(ErrorMessage = "Please select curriculum type..!")]
        public int CurriType_Class_1_12 { get; set; }

        [Required(ErrorMessage = "Please select curriculum type..!")]
        public int CurriType_Class_1_10 { get; set; }

        [Required(ErrorMessage = "Please select Affiliating board..!")]
        public int AffiliatingBoard { get; set; }

        [Required(ErrorMessage = "Please select medium of instruction..!")]
        public int Moi { get; set; }

        [Required(ErrorMessage = "Please select DayOrResidential")]
        public int IsSchoolDayOrResidential { get; set; }
        [Required(ErrorMessage = "Please select School Under Minority")]
        public int IsSchoolUnderMinority { get; set; }
    }
    public class RemoveCommitteeMemberDto
    {
        [Required]
        public long AppId { get; set; }

        [Required]
        public long PSMgmtCommListId { get; set; }
    }
}
