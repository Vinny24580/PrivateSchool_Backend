using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PrivateSchool.Services.CaptchaService;

namespace PrivateSchool.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CaptchaController : ControllerBase
    {
        private readonly ICaptchaService _captchaService;

        public CaptchaController(ICaptchaService captchaService)
        {
            _captchaService = captchaService;
        }
        [HttpGet]
        public IActionResult GetCaptcha()
        {
            var (captchaId, imageBytes) = _captchaService.Generate();
            var base64 = Convert.ToBase64String(imageBytes);
            return StatusCode(200, new
            {
                status = true,
                response = new
                {
                    captchaId,
                    image = $"data:image/png;base64,{base64}"
                }
            });
        }


        public record VerifyRequest(string CaptchaId, string Code);

        [HttpPost("verify")]
        public IActionResult Verify([FromBody] VerifyRequest request)
        {
            var isValid = _captchaService.Verify(request.CaptchaId, request.Code);

            if (!isValid)
                return StatusCode(400, new { status = false, message = "Invalid Captcha" });


            return StatusCode(200, new { status = true, message = "Success" });

        }
    }
}
