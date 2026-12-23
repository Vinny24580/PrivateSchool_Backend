using System.ComponentModel.DataAnnotations;

namespace PrivateSchool.DTO.Form1
{
    public class Form1PartMgmtComm
    {
        public long? AppId { get; set; }

        [StringLength(100, ErrorMessage = "Maximum length 100 characters..!")]
        [Required(ErrorMessage = "Please enter authority name..!")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Please select..!")]
        public bool SchemeOfMgmt { get; set; }

        [StringLength(50, ErrorMessage = "Maximum length 50 characters..!")]
        public string? RegiNo { get; set; }

        [StringLength(100, ErrorMessage = "Maximum length 100 characters..!")]
        public string? RegiAuth { get; set; }

        [StringLength(30)]
        public string? RegiDate { get; set; }

        [Required(ErrorMessage = "Please select..!")]
        public bool IsCompoMgmtComm { get; set; }
        public int NoOfMember { get; set; }

        [Required(ErrorMessage = "Please select..!")]
        public bool IsSocityRunningAnywhereElse { get; set; }

        [Required(ErrorMessage = "Please enter details..!")]
        [StringLength(300)]
        public string DetailsSocityRunningAnywhereElse { get; set; }

        
    }
    public class MgmtCommitteeMemberDto
    {
        [Required]
        public long AppId { get; set; }
        [Required(ErrorMessage = "Please enter name.")]
        [StringLength(100)]
        public string Name { get; set; }

        [Range(1, 120, ErrorMessage = "Please enter valid age.")]
        public int Age { get; set; }

        [Required(ErrorMessage = "Please enter qualification.")]
        [StringLength(100)]
        public string Qualification { get; set; }

        [Required(ErrorMessage = "Please enter profession.")]
        [StringLength(100)]
        public string Profession { get; set; }

        [Required(ErrorMessage = "Please enter designation.")]
        [StringLength(100)]
        public string Designation { get; set; }
    }

   
}
