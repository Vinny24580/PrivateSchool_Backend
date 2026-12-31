using System.ComponentModel.DataAnnotations;

namespace PrivateSchool
{
    public enum EMAIL_TYPE
    {
        Alert = 1
    }
    public enum SMS_TYPE
    {
        Alert = 1
    }

    public enum EMAIL_StatusCodes
    {
        New = 0,
        Sent = 1,
        Error = 2,
    }
    public enum SMS_StatusCodes
    {
        New = 0,
        Sent = 1,
        Error = 2,
    }
    public enum EMAIL_template
    {
        User_Register=1,
        SMS_Forgot_Password = 2,
        Email_Forgot_Password = 3,
        Email_Forgot_Username=4,
        SMS_Forgot_Username=5,
        OTP_TEMPLATE_LOGIN=6,
        OTP_TEMPLATE_ALERT=7,
        Login_OTP_TEMPLATE=8
    }
    public enum OTP_TYPE
    {
        Login = 1,
        Alert = 2
    }
    public enum OTP_StatusCodes
    {
        New = 0,
        Sent = 1,
        Expired = 2,
        Error = 3,
    }
    public enum ExtendedYesNoEnum
    {
        [Display(Name = "Yes")]
        Yes = 1,

        [Display(Name = "No")]
        No = 0,

        [Display(Name = "-N.A-")]
        NA = 2
    }
    public enum AppFormId
    {
        Form1=1
    }
    public enum SchoolStream
    {
        Arts=1,
        Commerce=2,
        Science=3
    }

    public enum StaffType
    {
        ActualStaff = 1,
        ProposedStaff = 2
    }
    public enum StaffGender
    {
        Male=1,
        Female=2
    }
    public enum FeeType
    {
        ActualStudent = 1,
        ProposedStudent = 2
    }
}
