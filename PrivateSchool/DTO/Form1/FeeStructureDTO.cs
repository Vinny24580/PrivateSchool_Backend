using System.ComponentModel.DataAnnotations;

namespace PrivateSchool.DTO.Form1
{
    public class FeeStructureDTO
    {
        public long AppId { get; set; }

        [Required(ErrorMessage = "Please select..!")]
        public bool IsClassWiseFee { get; set; }

        [Required(ErrorMessage = "Please select..!")]
        public bool IsDisplayedOnNoticeBoard { get; set; }

        [Required(ErrorMessage = "Please select..!")]
        public bool IsIssueFeeReceipt { get; set; }

        [Required(ErrorMessage = "Please select..!")]
        public bool IsChargeAsRule { get; set; }
    }
    public class FeeDetailDTO
    {
        public long AppId { get; set; }

        [Required(ErrorMessage = "Please enter class name..!")]
        public string ClassName { get; set; } = string.Empty;

        public string? Stream { get; set; }

        [Required(ErrorMessage = "Please enter total strength..!")]
        public int TotalStrength { get; set; }

        [Required]
        public decimal AdmissionFeesPerStudent { get; set; }

        [Required]
        public decimal AnnualChargesPerStudent { get; set; }

        [Required]
        public decimal TuitionFeesPerStudent { get; set; }

        [Required]
        public decimal AnyOtherFeesPerStudent { get; set; }

        [Required]
        [Range(minimum: 1, maximum: 2, ErrorMessage = "Please enter valid value..!")]
        public int FeeType { get; set; }
    }
    public class RemoveFeeDetailsDto
    {
        [Required]
        public long AppId { get; set; }

        [Required]
        public long PSFeeDetailId { get; set; }
    }
}
