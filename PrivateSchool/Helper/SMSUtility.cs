using PrivateSchool.Models;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace PrivateSchool.Helper
{
    public class SMSUtility
    {
        public static EmailSMSResponse SMS_Single(string MobileNo, string Msg, int TempId, IConfiguration configuration)
        {
            EmailSMSResponse ResStatus = new EmailSMSResponse();
            try
            {
                string username = configuration["SmsSettings:SMS_API_USERNAME"];
                string password = configuration["SmsSettings:SMS_API_PASSWORD"];
                string senderid = configuration["SmsSettings:SMS_API_SENDER_ID"];
                string secureKey = configuration["SmsSettings:SMS_API_SECURITY_KEY"];
                //string templateid = "";
                string templateid = configuration[$"DLTTemplates:{TempId}"];

                if (string.IsNullOrWhiteSpace(templateid))
                {
                    throw new Exception($"DLT Template ID not configured for TempId: {TempId}");
                }
                //if (TempId == 1)
                //{ templateid = "1407162624590585202"; }
                //else if (TempId == 18)
                //{ templateid = "1407162624648134532"; }
                //else if (TempId == 3)
                //{ templateid = "1407162624642389592"; }
                //else if (TempId == 19)
                //{ templateid = "1407162624636450515"; }
                //else if (TempId == 17)
                //{ templateid = "1407162624631829223"; }
                //else if (TempId == 16)
                //{ templateid = "1407162624628942459"; }
                //else if (TempId == 11)
                //{ templateid = "1407162624625980451"; }
                //else if (TempId == 20)
                //{ templateid = "1407162624622890731"; }
                //else if (TempId == 8)
                //{ templateid = "1407162624619780692"; }
                //else if (TempId == 7)
                //{ templateid = "1407175030960131608"; }        /// given me by Rangi ji on 19 june 2025
                //else if (TempId == 6)
                //{ templateid = "1407162624613357988"; }
                //else if (TempId == 21)
                //{ templateid = "1407162624609228489"; }
                //else if (TempId == 14)
                //{ templateid = "1407162624593464107"; }
                //else if (TempId == 22)
                //{ templateid = "1407162624577799919"; }
                //else if (TempId == 23)
                //{ templateid = "1407162624651005838"; }
                //else if (TempId == 24)
                //{ templateid = "1007420409411714683"; }    //////Add and copy                

                string ApiUrl = configuration["SmsSettings:SMS_API_URL"];
                Stream dataStream;
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(ApiUrl);
                request.ProtocolVersion = HttpVersion.Version10;
                request.KeepAlive = false;
                request.ServicePoint.ConnectionLimit = 1;
                request.UserAgent = "Mozilla/4.0 (compatible; MSIE 5.0; Windows 98; DigExt)";
                request.Method = "POST";
                string encryptedPassword = encryptedPasswod(password);
                string NewsecureKey = hashGenerator(username.Trim(), senderid.Trim(), Msg.Trim(), secureKey.Trim());
                string smsservicetype = "singlemsg";
                string query = "username=" + HttpUtility.UrlEncode(username.Trim()) + "&password=" + HttpUtility.UrlEncode(encryptedPassword) + "&smsservicetype=" + HttpUtility.UrlEncode(smsservicetype) + "&content=" + HttpUtility.UrlEncode(Msg.Trim()) + "&mobileno=" + HttpUtility.UrlEncode(MobileNo) + "&senderid=" + HttpUtility.UrlEncode(senderid.Trim()) + "&key=" + HttpUtility.UrlEncode(NewsecureKey.Trim()) + "&templateid=" + HttpUtility.UrlEncode(templateid.Trim());
                Byte[] byteArray = Encoding.ASCII.GetBytes(query);
                request.ContentType = "application/x-www-form-urlencoded";
                request.ContentLength = byteArray.Length;
                dataStream = request.GetRequestStream();
                dataStream.Write(byteArray, 0, byteArray.Length);
                dataStream.Close();
                WebResponse response = request.GetResponse();
                HttpWebResponse Status = (HttpWebResponse)response;
                dataStream = response.GetResponseStream();
                StreamReader reader = new StreamReader(dataStream);
                string responseFromServer = reader.ReadToEnd();
                reader.Close();
                dataStream.Close();
                response.Close();

                ResStatus.StatusCode = 1;
                ResStatus.ServerResponse = responseFromServer;

                return ResStatus;

            }
            catch (Exception ex)
            {

                ResStatus.StatusCode = 3;
                ResStatus.ServerResponse = ex.Message;
                return ResStatus;
            }
        }
        
        protected static string encryptedPasswod(string password)
        {
            byte[] encPwd = Encoding.UTF8.GetBytes(password);
            HashAlgorithm sha1 = HashAlgorithm.Create("SHA1");
            byte[] pp = sha1.ComputeHash(encPwd);
            StringBuilder sb = new StringBuilder();
            foreach (var item in pp)
            {
                sb.Append(item.ToString("x2"));
            }
            return sb.ToString();
        }
        protected static String hashGenerator(String Username, String sender_id, String message, String secure_key)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(Username).Append(sender_id).Append(message).Append(secure_key);
            byte[] genkey = Encoding.UTF8.GetBytes(sb.ToString());
            //static byte[] pwd = new byte[encPwd.Length];
            HashAlgorithm sha1 = HashAlgorithm.Create("SHA512");
            byte[] sec_key = sha1.ComputeHash(genkey);
            StringBuilder sb1 = new StringBuilder();
            for (int i = 0; i < sec_key.Length; i++)
            {
                sb1.Append(sec_key[i].ToString("x2"));
            }
            return sb1.ToString();
        }
    }
}
