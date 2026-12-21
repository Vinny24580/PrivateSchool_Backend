using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PrivateSchool.DTO.Account;
using PrivateSchool.Services.CommonService;

namespace PrivateSchool.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommonController : ControllerBase
    {
        private readonly ILogger _logger;
        private readonly ICommonService _commonService;
        public CommonController(ILogger<CommonController> logger, ICommonService commonService)
        {
            _commonService = commonService;
            _logger = logger;
        }
        [HttpGet("GetStates")]
        public async Task<IActionResult> GetStates()
        {
            try
            {
                var result = await _commonService.GetStatesAsync();
                return StatusCode(200, new { status = true, response = result });
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error in get states");
                return StatusCode(500, new { status = false, message = "Server Error", response = new { msg = ex.Message } });
            }
        }
        [HttpGet("GetDistrict")]
        public async Task<IActionResult> GetDistrict(int StateLGDCode)
        {
            try
            {
                var result = await _commonService.GetDistrictAsync(StateLGDCode);
                return StatusCode(200, new { status = true, response = result });
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error in get district");
                return StatusCode(500, new { status = false, message = "Server Error", response = new { msg = ex.Message } });
            }
        }


    }
}
