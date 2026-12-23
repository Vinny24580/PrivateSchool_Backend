using System.ComponentModel.DataAnnotations;

namespace PrivateSchool.DTO.Form1
{
    public class Form1LandDetailDto
    {
        public long AppId { get; set; }

        //Area Details
        [Required(ErrorMessage = "Please enter total area..!")]
        [Range(minimum: 0, maximum: 500000, ErrorMessage = "Invalid value..!")]
        public decimal TotalArea { get; set; }

        [Required(ErrorMessage = "Please select..!")]
        public bool IsPlayground { get; set; }

        [Required(ErrorMessage = "Please fill detail..!")]
        public decimal PlaygroundArea { get; set; }

        [Required(ErrorMessage = "Please fill detail..!")]
        public decimal PlaygroundDistance { get; set; }

        //Ownership Details
        [Required(ErrorMessage = "Please select..!")]
        public int OwnerType { get; set; }
        public string? OwnerName { get; set; }
        public bool IsOwnerhipDocAttached { get; set; }

        //LessorDetail
        
        public string? LessorName { get; set; }
        public string? Address1 { get; set; }
        public string? Address2 { get; set; }
        public string? Address3 { get; set; }

        public int Country { get; set; }
        public int LessorState { get; set; }
        public int LessorDistrict { get; set; }
        public string? LessorZipCode { get; set; }

        //LesseeDetail
       
        public string? LesseeName { get; set; }
        public bool IsAuhorized { get; set; }
        public bool IsResolutionAttached { get; set; }

        //LandLocationDetail
        [StringLength(1000, ErrorMessage = "Maximum length 1000 characters..!")]
        [Required(ErrorMessage = "Please enter khewat..!")]
        public string Khewat { get; set; }

        [StringLength(1000, ErrorMessage = "Maximum length 1000 characters..!")]
        [Required(ErrorMessage = "Please enter khasra..!")]
        public string KhasraNo { get; set; }

        [StringLength(1000, ErrorMessage = "Maximum length 1000 characters..!")]
        [Required(ErrorMessage = "Please enter killa no. ..!")]
        public string Killa { get; set; }

        [StringLength(100, ErrorMessage = "Maximum length 100 characters..!")]
        public string? PlotNo { get; set; }

        [Required(ErrorMessage = "Please select..!")]
        public bool IsOnePatch { get; set; }

        [Required(ErrorMessage = "Please enter patches..!")]
        [Range(minimum: 0, maximum: 100, ErrorMessage = "Please enter valid value..!")]
        public int NoOfPatch { get; set; }

        [Required(ErrorMessage = "Please select..!")]
        public bool IsSizraAttached { get; set; }

        [Required(ErrorMessage = "Please select..!")]
        public bool IsEaslyApproachable { get; set; }
    }


}
