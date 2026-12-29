using System.ComponentModel.DataAnnotations;

namespace PrivateSchool.DTO.Form1
{
    public class ClassRoomDetailsDTO
    {
        public long AppId { get; set; }

        public int Total_Rooms { get; set; }

        public bool Lentered { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Length is required.")]
        [RegularExpression(@".*\S.*", ErrorMessage = "Length cannot be empty or whitespace.")]
        public string Length { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Breadth is required.")]
        [RegularExpression(@".*\S.*", ErrorMessage = "Breadth cannot be empty or whitespace.")]
        public string Breadth { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Height is required.")]
        [RegularExpression(@".*\S.*", ErrorMessage = "Height cannot be empty or whitespace.")]
        public string Height { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Area_SqFt eachRoom is required.")]
        [RegularExpression(@".*\S.*", ErrorMessage = "Area_SqFt cannot be empty or whitespace.")]
        public string Area_SqFtEeachRoom { get; set; }

        public int NoOfStudentsToBeAdjustment { get; set; }

        public int TotalNoOfStudents { get; set; }
    }
    public class RemoveRoomDetailsDto
    {
        [Required]
        public long AppId { get; set; }

        [Required]
        public long PSClassRoomId { get; set; }
    }

}
