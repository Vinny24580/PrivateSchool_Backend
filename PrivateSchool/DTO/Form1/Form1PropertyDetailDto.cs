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

    public class Form1BuildingDetailDto
    {
        public long AppId { get; set; }

        [Required(ErrorMessage = "Please select..!")]
        public bool IsPlanAttached { get; set; }


        [Required(ErrorMessage = "Please enter covered area..!")]
        [Range(minimum: 0, maximum: 100000, ErrorMessage = "Please enter valid value..!")]
        public decimal CoveredArea { get; set; }

        [Required(ErrorMessage = "Please enter ground coverage..!")]
        [Range(minimum: 0, maximum: 100000, ErrorMessage = "Please enter valid value..!")]
        public decimal GroundCoverage { get; set; }

        [Required(ErrorMessage = "Please enter coverage percentage..!")]
        [Range(minimum: 0, maximum: 100, ErrorMessage = "Please enter valid value..!")]
        public decimal CoveredPercentage { get; set; }

        [Required(ErrorMessage = "Please enter total covered area..!")]
        [Range(minimum: 0, maximum: 100000, ErrorMessage = "Please enter valid value..!")]
        public decimal TotalCoveredArea { get; set; }

        [Required(ErrorMessage = "Please enter FAR..!")]
        [StringLength(50, ErrorMessage = "Maximum length 50 characters..!")]
        public string FAR { get; set; }

        //RoomDetail
        [Required(ErrorMessage = "Please enter total rooms..!")]
        [Range(minimum: 0, maximum: 500, ErrorMessage = "Please enter valid value..!")]
        public int TotalRooms { get; set; }

        [Required(ErrorMessage = "Please enter no. of class rooms..!")]
        [Range(minimum: 0, maximum: 500, ErrorMessage = "Please enter valid value..!")]
        public int NoOfClassRooms { get; set; }

        //Verandah Detail

        [StringLength(50)]
        public string? SizeNewSchool { get; set; }

        [StringLength(50)]
        public string? SizeExistingSchool { get; set; }


        [Required(ErrorMessage = "Please select..!")]
        public bool IsStairsNewSchool { get; set; }

        [StringLength(50)]
        public string? StairSizeNewSchool { get; set; }

        [Required(ErrorMessage = "Please select..!")]
        public bool IsStairsExistingSchool { get; set; }

        [StringLength(50)]
        public string? StairSizeExistingSchool { get; set; }


        //Ramp Detail

        [Required(ErrorMessage = "Please select..!")]
        public bool IsRampNewSchool { get; set; }

        [StringLength(50)]
        public string? RampSizeNewSchool { get; set; }

        [Required(ErrorMessage = "Please select..!")]
        public bool IsRampExistingSchool { get; set; }

        [StringLength(50)]
        public string? RampSizeExistingSchool { get; set; }

        //Labortary
        [Required(ErrorMessage = "Please select..!")]
        public string Laboratory { get; set; }

        //DringkingWaterDetail
        [Required(ErrorMessage = "Please select..!")]
        public bool IsDirinkingWaterFacility { get; set; }

        [StringLength(100, ErrorMessage = "Maximum length 100 characters..!")]
        public string? ModeOfSupply { get; set; }

        //ToiletsDetails
        [Required(ErrorMessage = "Please select..!")]
        public bool IsSeparateToilets { get; set; }

        [Required(ErrorMessage = "Please enter values..!")]
        [Range(minimum: 0, maximum: 10000, ErrorMessage = "Please enter valid value..!")]
        public int NoOfToiletsGirls { get; set; }

        [Required(ErrorMessage = "Please enter values..!")]
        [Range(minimum: 0, maximum: 10000, ErrorMessage = "Please enter valid value..!")]
        public int NoOfToiletsBoys { get; set; }

        [Required(ErrorMessage = "Please select")]
        public int? IsLibraryProvision { get; set; }

        [Required(ErrorMessage ="Please enter value..!")]
        public int NoOfBooks { get; set; }

        [Required]
        public List<OtherRoomDto> OtherRooms { get; set; }
    }
    public class OtherRoomDto
    {
        [Required]
        [StringLength(100)]
        public string RoomType { get; set; }

        public bool Lentered { get; set; }

        public string? Length { get; set; }

        public string? Breadth { get; set; }

        public string? Height { get; set; }
    }

}
