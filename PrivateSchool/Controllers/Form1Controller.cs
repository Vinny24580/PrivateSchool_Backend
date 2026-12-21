
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PrivateSchool.Helper;
using PrivateSchool.Models;
using PrivateSchool.Services.Form1Service;

namespace PrivateSchool.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "CTZEN")]
    public class Form1Controller : ControllerBase
    {
        private readonly ILogger _logger;
        private readonly IConfiguration _configuration;
        private readonly IForm1Service _form1Service;
        public Form1Controller(ILogger<Form1Controller> logger, IConfiguration configuration, IForm1Service form1Service)
        {
            _logger = logger;
            _configuration = configuration;
            _form1Service = form1Service;
        }

        [HttpGet("GetApplicationType")]
        public async Task<IActionResult> GetApplicationType()
        {
            try
            {
                var result = await _form1Service.LoadDropdownAsync("applicationtype");
                return StatusCode(200, new { status = true, response = result });
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error in get application type");
                return StatusCode(500, new { status = false, message = "Server Error", response = new { msg = ex.Message } });
            }
        }
        [HttpGet("GetSchoolStages")]
        public async Task<IActionResult> GetSchoolStages()
        {
            try
            {
                var result = await _form1Service.LoadDropdownAsync("schoolstages");
                return StatusCode(200, new { status = true, response = result });
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error in get school stage");
                return StatusCode(500, new { status = false, message = "Server Error", response = new { msg = ex.Message } });
            }
        }
        [HttpGet("GetGrantAuthorities")]
        public async Task<IActionResult> GetGrantAuthorities()
        {
            try
            {
                var result = await _form1Service.LoadDropdownAsync("grantauthorities");
                return StatusCode(200, new { status = true, response = result });
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error in get grant authorities");
                return StatusCode(500, new { status = false, message = "Server Error", response = new { msg = ex.Message } });
            }
        }
        [HttpGet("GetSchoolType")]
        public async Task<IActionResult> GetSchoolType()
        {
            try
            {
                var result = await _form1Service.LoadDropdownAsync("schooltype");
                return StatusCode(200, new { status = true, response = result });
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error in get school type");
                return StatusCode(500, new { status = false, message = "Server Error", response = new { msg = ex.Message } });
            }
        }
        [HttpGet("GetAffiliatingBoards")]
        public async Task<IActionResult> GetAffiliatingBoards()
        {
            try
            {
                var result = await _form1Service.LoadDropdownAsync("affiliatingboards");
                return StatusCode(200, new { status = true, response = result });
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error in get affiliating boards");
                return StatusCode(500, new { status = false, message = "Server Error", response = new { msg = ex.Message } });
            }
        }
        [HttpGet("GetAreaType")]
        public async Task<IActionResult> GetAreaType()
        {
            try
            {
                var result = await _form1Service.LoadDropdownAsync("areatype");
                return StatusCode(200, new { status = true, response = result });
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error in get area type");
                return StatusCode(500, new { status = false, message = "Server Error", response = new { msg = ex.Message } });
            }
        }
        [HttpGet("GetMOI")]
        public async Task<IActionResult> GetMOI()
        {
            try
            {
                var result = await _form1Service.LoadDropdownAsync("moi");
                return StatusCode(200, new { status = true, response = result });
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error in get moi");
                return StatusCode(500, new { status = false, message = "Server Error", response = new { msg = ex.Message } });
            }
        }
        [HttpGet("GetSchoolResidentialDay")]
        public async Task<IActionResult> GetSchoolResidentialDay()
        {
            try
            {
                var result = await _form1Service.LoadDropdownAsync("schoolresidentialday");
                return StatusCode(200, new { status = true, response = result });
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error in get school residential day");
                return StatusCode(500, new { status = false, message = "Server Error", response = new { msg = ex.Message } });
            }
        }
        [HttpGet("GetClassRange")]
        public async Task<IActionResult> GetClassRange()
        {
            try
            {
                var result = await _form1Service.LoadDropdownAsync("classrange");
                return StatusCode(200, new { status = true, response = result });
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error in get class range");
                return StatusCode(500, new { status = false, message = "Server Error", response = new { msg = ex.Message } });
            }
        }
        [HttpGet("GetExtendedYesNo")]
        public async Task<IActionResult> GetExtendedYesNo()
        {
            try
            {
                var listItems = Enum.GetValues(typeof(ExtendedYesNoEnum))
                .Cast<ExtendedYesNoEnum>()
                .Select(x => new DrodownResponseModel
                {
                    Id = Convert.ToInt32(x),
                    Name = CommonHelper.GetDisplayName(x)
                }).ToList();
                return StatusCode(200, new { status = true, response = listItems });
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error in get extended yes no");
                return StatusCode(500, new { status = false, message = "Server Error", response = new { msg = ex.Message } });
            }
        }
        [HttpGet("GetForm1Heads")]
        public async Task<IActionResult> GetForm1Heads()
        {
            try
            {
                var result = await _form1Service.GetSideBarDataAsync((int)AppFormId.Form1);
                return StatusCode(200, new { status = true, response = result });
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error in get form 1 heads");
                return StatusCode(500, new { status = false, message = "Server Error", response = new { msg = ex.Message } });
            }
        }
    }
}
