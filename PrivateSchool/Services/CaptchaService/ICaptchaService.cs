namespace PrivateSchool.Services.CaptchaService
{
    public interface ICaptchaService
    {
        (string CaptchaId, byte[] ImagePng) Generate();
        bool Verify(string captchaId, string userInput);
    }
}
