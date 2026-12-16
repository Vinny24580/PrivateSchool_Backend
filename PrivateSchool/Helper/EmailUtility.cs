using PrivateSchool.Models;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace PrivateSchool.Helper
{
    public class EmailUtility
    {
       
        public static EmailSMSResponse EMAIL_Single(string MailFrom, string MailTo, string MailSubject, string MailBody, IConfiguration configuration)
        {
            EmailSMSResponse ResStatus = new EmailSMSResponse();
            try
            {

                MailMessage message = new MailMessage();
                SmtpClient smtp = new SmtpClient();
                message.From = new MailAddress(MailFrom);
                message.To.Add(new MailAddress(MailTo));
                message.Subject = MailSubject;
                message.IsBodyHtml = true; //to make message body as html  
                message.Body = MailBody;

                smtp.Port = 587;
                smtp.Host = "smtp.gmail.com"; //for gmail host  

                smtp.EnableSsl = true;
                smtp.UseDefaultCredentials = false;
                smtp.Credentials = new NetworkCredential(
                         configuration["EmailSettings:EMAIL_SMTP_NETWORK_USERNAME"],
                         configuration["EmailSettings:EMAIL_SMTP_NETWORK_PASSWORD"]
                     );
                smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                smtp.Send(message);

                ResStatus.StatusCode = 1;
                ResStatus.ServerResponse = "Mail Sent";
                return ResStatus;

            }
            catch (Exception ex)
            {
                ResStatus.StatusCode = 2;
                ResStatus.ServerResponse = ex.Message;
                return ResStatus;
            }
        }
        
    }
}
