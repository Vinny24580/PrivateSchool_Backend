using System.ComponentModel.DataAnnotations;

namespace PrivateSchool.Models
{
    public class CommunicationResponseModel
    {
    }
    public class EmailSMSResponse
    {
        public int StatusCode { get; set; }
        public string ServerResponse { get; set; }
    }
    public class OTP
    {
        public string PhoneTo { get; set; }
        public string OtpCode { get; set; }
        public int OtpType { get; set; }
        public DateTime GeneratedOn { get; set; }
        public DateTime ValidUpTo { get; set; }
        public bool IsProcessed { get; set; }
        public int StatusCode { get; set; }
        public string ServerResponse { get; set; }
        public long TempId { get; set; }
        public long UserId { get; set; }
    }
}
