
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PrivateSchool.DTO;
using PrivateSchool.DTO.Form1;
using PrivateSchool.Helper;
using PrivateSchool.Models;
using PrivateSchool.Services.Form1Service;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Reflection.Metadata;
using System.Security.Claims;

namespace PrivateSchool.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "CTZEN")]
    public class Form1Controller : ControllerBase
    {
        private readonly ILogger _logger;
        private readonly IWebHostEnvironment _environment;
        private readonly IConfiguration _configuration;
        private readonly IForm1Service _form1Service;
        public Form1Controller(IWebHostEnvironment environment, ILogger<Form1Controller> logger, IConfiguration configuration, IForm1Service form1Service)
        {
            _logger = logger;
            _configuration = configuration;
            _form1Service = form1Service;
            _environment = environment;
        }

        #region Common Form1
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
        public async Task<IActionResult> GetForm1Heads(long appId)
        {
            try
            {
                ClaimsIdentity identity = User.Identity as ClaimsIdentity;
                string UserId = identity.Claims.Where(c => c.Type == ClaimTypes.NameIdentifier).FirstOrDefault().Value;
                long.TryParse(UserId, out long parsedUserId);
                var result = await _form1Service.GetSideBarDataAsync((int)AppFormId.Form1, appId, parsedUserId);
                return StatusCode(200, new { status = true, response = result });
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error in get form 1 heads");
                return StatusCode(500, new { status = false, message = "Server Error", response = new { msg = ex.Message } });
            }
        }
        [HttpGet("GetOwnerType")]
        public async Task<IActionResult> GetOwnerType()
        {
            try
            {
                var result = await _form1Service.LoadDropdownAsync("ownertype");
                return StatusCode(200, new { status = true, response = result });
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error in get owner type");
                return StatusCode(500, new { status = false, message = "Server Error", response = new { msg = ex.Message } });
            }
        }
        [HttpGet("GetProvisionLaboratory")]
        public async Task<IActionResult> GetProvisionLaboratory()
        {
            try
            {
                var result = await _form1Service.LoadDropdownAsync("provlab");
                return StatusCode(200, new { status = true, response = result });
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error in get provision laboratory");
                return StatusCode(500, new { status = false, message = "Server Error", response = new { msg = ex.Message } });
            }
        }
        #endregion

        #region General Detail

        [HttpPost("SaveGeneralDetails")]
        public async Task<IActionResult> SaveGeneralDetails(Form1GeneralDetailsDto model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errorMessage = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .FirstOrDefault();

                    return StatusCode(400, new
                    {
                        status = false,
                        response = errorMessage
                    });
                }
                ClaimsIdentity identity = User.Identity as ClaimsIdentity;
                string UserId = identity.Claims.Where(c => c.Type == ClaimTypes.NameIdentifier).FirstOrDefault().Value;
                string ip_address = HttpContext.Request.HttpContext.Connection.RemoteIpAddress.ToString();
                var result = await _form1Service.SaveGeneralDetailsAsync(model, (int)AppFormId.Form1, Convert.ToInt64(UserId), ip_address);
                long appId = long.TryParse(result?.Result, out long id) ? id : 0;
                if (result?.Message == "Success")
                {
                    return StatusCode(200, new { status = true, response = new { AppId = appId, Message = result?.Message } });
                }
                return StatusCode(200, new { status = false, response = new { AppId = appId, Message = result?.Message } });
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error in save form 1 generalDetails");
                return StatusCode(500, new { status = false, message = "Server Error", response = new { msg = ex.Message } });
            }
        }

        [HttpGet("GetForm1SectionDetails")]
        public async Task<IActionResult> GetForm1SectionDetails(long AppId, string headCode)
        {
            try
            {
                ClaimsIdentity identity = User.Identity as ClaimsIdentity;
                string UserId = identity.Claims.Where(c => c.Type == ClaimTypes.NameIdentifier).FirstOrDefault().Value;
                var result = await _form1Service.GetForm1SectionDetailsAsync(AppId, (int)AppFormId.Form1, Convert.ToInt64(UserId), headCode);
                return StatusCode(200, new { status = true, response = result });
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error in get form 1 get general details");
                return StatusCode(500, new { status = false, message = "Server Error", response = new { msg = ex.Message } });
            }
        }



        #endregion

        #region Mgmt Committe

        [HttpPost("SaveManagingCommittee")]
        public async Task<IActionResult> SaveManagingCommittee(Form1PartMgmtComm model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errorMessage = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .FirstOrDefault();

                    return StatusCode(400, new
                    {
                        status = false,
                        response = errorMessage
                    });
                }
                ClaimsIdentity identity = User.Identity as ClaimsIdentity;
                string UserId = identity.Claims.Where(c => c.Type == ClaimTypes.NameIdentifier).FirstOrDefault().Value;
                string ip_address = HttpContext.Request.HttpContext.Connection.RemoteIpAddress.ToString();
                long.TryParse(UserId, out long parsedUserId);
                var result = await _form1Service.SaveMgmtCommitteeAsync(model, parsedUserId, ip_address);
                if (result == "Success")
                {
                    return StatusCode(200, new { status = true, response = result });
                }
                return StatusCode(200, new { status = false, response = result });
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error in save form 1 managing committee");
                return StatusCode(500, new { status = false, message = "Server Error", response = new { msg = ex.Message } });
            }
        }

        [HttpPost("SaveManagingCommitteeMember")]
        public async Task<IActionResult> SaveManagingCommitteeMember(MgmtCommitteeMemberDto model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errorMessage = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .FirstOrDefault();

                    return StatusCode(400, new
                    {
                        status = false,
                        response = errorMessage
                    });
                }
                ClaimsIdentity identity = User.Identity as ClaimsIdentity;
                string UserId = identity.Claims.Where(c => c.Type == ClaimTypes.NameIdentifier).FirstOrDefault().Value;
                string ip_address = HttpContext.Request.HttpContext.Connection.RemoteIpAddress.ToString();
                long.TryParse(UserId, out long parsedUserId);
                var result = await _form1Service.SaveMgmtCommitteeMembersAsync(model, (int)AppFormId.Form1, parsedUserId, ip_address);
                if (result == "Success")
                {
                    return StatusCode(200, new { status = true, response = result });
                }
                return StatusCode(200, new { status = false, response = result });
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error in save form 1 managing committee member");
                return StatusCode(500, new { status = false, message = "Server Error", response = new { msg = ex.Message } });
            }
        }
        [HttpGet("GetManagingCommitteeMembers")]
        public async Task<IActionResult> GetManagingCommitteeMembers(long AppId)
        {
            try
            {
                var result = await _form1Service.GetMgmtCommMemberAsync(AppId);
                return StatusCode(200, new { status = true, response = result });
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error in get form 1 managing committee member");
                return StatusCode(500, new { status = false, message = "Server Error", response = new { msg = ex.Message } });
            }
        }
        [HttpPost("RemoveManagingCommitteeMember")]
        public async Task<IActionResult> RemoveManagingCommitteeMember(RemoveCommitteeMemberDto model)
        {
            try
            {
                var result = await _form1Service.DeleteMgmtCommMember(model);
                if (result == "Success")
                {
                    return StatusCode(200, new { status = true, response = result });
                }
                return StatusCode(200, new { status = false, response = result });
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error in remove managing committee member");
                return StatusCode(500, new { status = false, message = "Server Error", response = new { msg = ex.Message } });
            }
        }
        #endregion

        #region Property Details

        [HttpPost("SaveLandDetails")]
        public async Task<IActionResult> SaveLandDetails(Form1LandDetailDto model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errorMessage = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .FirstOrDefault();

                    return StatusCode(400, new
                    {
                        status = false,
                        response = errorMessage
                    });
                }
                ClaimsIdentity identity = User.Identity as ClaimsIdentity;
                string UserId = identity.Claims.Where(c => c.Type == ClaimTypes.NameIdentifier).FirstOrDefault().Value;
                string ip_address = HttpContext.Request.HttpContext.Connection.RemoteIpAddress.ToString();
                long.TryParse(UserId, out long parsedUserId);
                var result = await _form1Service.SaveLandDetailsAsync(model, parsedUserId, ip_address);
                if (result == "Success")
                {
                    return StatusCode(200, new { status = true, response = result });
                }
                return StatusCode(200, new { status = false, response = result });
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error in save form 1 land Details");
                return StatusCode(500, new { status = false, message = "Server Error", response = new { msg = ex.Message } });
            }
        }
        [HttpPost("SaveBuildingDetails")]
        public async Task<IActionResult> SaveBuildingDetails(Form1BuildingDetailDto model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errorMessage = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .FirstOrDefault();

                    return StatusCode(400, new
                    {
                        status = false,
                        response = errorMessage
                    });
                }
                ClaimsIdentity identity = User.Identity as ClaimsIdentity;
                string UserId = identity.Claims.Where(c => c.Type == ClaimTypes.NameIdentifier).FirstOrDefault().Value;
                string ip_address = HttpContext.Request.HttpContext.Connection.RemoteIpAddress.ToString();
                long.TryParse(UserId, out long parsedUserId);
                var result = await _form1Service.SaveBuildingDetailsAsync(model, parsedUserId, ip_address);
                if (result == "Success")
                {
                    return StatusCode(200, new { status = true, response = result });
                }
                return StatusCode(200, new { status = false, response = result });
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error in save form 1 building Details");
                return StatusCode(500, new { status = false, message = "Server Error", response = new { msg = ex.Message } });
            }
        }
        #endregion
        #region Class Rooms Details
        [HttpPost("SaveClassRoomDetails")]
        public async Task<IActionResult> SaveClassRoomDetails(ClassRoomDetailsDTO model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errorMessage = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .FirstOrDefault();

                    return StatusCode(400, new
                    {
                        status = false,
                        response = errorMessage
                    });
                }
                ClaimsIdentity identity = User.Identity as ClaimsIdentity;
                string UserId = identity.Claims.Where(c => c.Type == ClaimTypes.NameIdentifier).FirstOrDefault().Value;
                string ip_address = HttpContext.Request.HttpContext.Connection.RemoteIpAddress.ToString();
                long.TryParse(UserId, out long parsedUserId);
                var result = await _form1Service.SaveClassRoomsAsync(model, parsedUserId, ip_address);
                if (result == "Success")
                {
                    return StatusCode(200, new { status = true, response = result });
                }
                return StatusCode(200, new { status = false, response = result });
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error in save form 1 class rooms Details");
                return StatusCode(500, new { status = false, message = "Server Error", response = new { msg = ex.Message } });
            }
        }
        [HttpPost("RemoveClassRoomDetail")]
        public async Task<IActionResult> RemoveClassRoomDetail(RemoveRoomDetailsDto model)
        {
            try
            {
                var result = await _form1Service.DeleteClassRoomsAsync(model);
                if (result == "Success")
                {
                    return StatusCode(200, new { status = true, response = result });
                }
                return StatusCode(200, new { status = false, response = result });
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error in remove class room detail");
                return StatusCode(500, new { status = false, message = "Server Error", response = new { msg = ex.Message } });
            }
        }
        #endregion

        #region Staff
        [HttpPost("SaveStaffStatement")]
        public async Task<IActionResult> SaveStaffStatement(Form1StaffStatementDTO model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errorMessage = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .FirstOrDefault();

                    return StatusCode(400, new
                    {
                        status = false,
                        response = errorMessage
                    });
                }
                ClaimsIdentity identity = User.Identity as ClaimsIdentity;
                string UserId = identity.Claims.Where(c => c.Type == ClaimTypes.NameIdentifier).FirstOrDefault().Value;
                string ip_address = HttpContext.Request.HttpContext.Connection.RemoteIpAddress.ToString();
                long.TryParse(UserId, out long parsedUserId);
                var result = await _form1Service.SaveStaffStatementAsync(model, parsedUserId, ip_address);
                if (result == "Success")
                {
                    return StatusCode(200, new { status = true, response = result });
                }
                return StatusCode(200, new { status = false, response = result });
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error in save form 1 staff statement");
                return StatusCode(500, new { status = false, message = "Server Error", response = new { msg = ex.Message } });
            }
        }
        [HttpPost("SaveStaffDetails")]
        public async Task<IActionResult> SaveStaffDetails(Form1StaffDetailsDTO model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errorMessage = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .FirstOrDefault();

                    return StatusCode(400, new
                    {
                        status = false,
                        response = errorMessage
                    });
                }
                ClaimsIdentity identity = User.Identity as ClaimsIdentity;
                string UserId = identity.Claims.Where(c => c.Type == ClaimTypes.NameIdentifier).FirstOrDefault().Value;
                string ip_address = HttpContext.Request.HttpContext.Connection.RemoteIpAddress.ToString();
                long.TryParse(UserId, out long parsedUserId);
                var result = await _form1Service.SaveStaffDetailsAsync(model, parsedUserId, ip_address);
                if (result == "Success")
                {
                    return StatusCode(200, new { status = true, response = result });
                }
                return StatusCode(200, new { status = false, response = result });
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error in save form 1 staff details");
                return StatusCode(500, new { status = false, message = "Server Error", response = new { msg = ex.Message } });
            }
        }
        [HttpPost("RemoveStaffDetail")]
        public async Task<IActionResult> RemoveStaffDetail(RemoveStaffDetailsDto model)
        {
            try
            {
                var result = await _form1Service.DeleteStaffDetailsAsync(model);
                if (result == "Success")
                {
                    return StatusCode(200, new { status = true, response = result });
                }
                return StatusCode(200, new { status = false, response = result });
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error in remove staff detail");
                return StatusCode(500, new { status = false, message = "Server Error", response = new { msg = ex.Message } });
            }
        }
        #endregion
        #region Fee Structure
        [HttpPost("SaveFeeStructure")]
        public async Task<IActionResult> SaveFeeStructure(FeeStructureDTO model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errorMessage = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .FirstOrDefault();

                    return StatusCode(400, new
                    {
                        status = false,
                        response = errorMessage
                    });
                }
                ClaimsIdentity identity = User.Identity as ClaimsIdentity;
                string UserId = identity.Claims.Where(c => c.Type == ClaimTypes.NameIdentifier).FirstOrDefault().Value;
                string ip_address = HttpContext.Request.HttpContext.Connection.RemoteIpAddress.ToString();
                long.TryParse(UserId, out long parsedUserId);
                var result = await _form1Service.SaveFeeStructureAsync(model, parsedUserId, ip_address);
                if (result == "Success")
                {
                    return StatusCode(200, new { status = true, response = result });
                }
                return StatusCode(200, new { status = false, response = result });
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error in save form 1 save fee structure");
                return StatusCode(500, new { status = false, message = "Server Error", response = new { msg = ex.Message } });
            }
        }
        [HttpPost("SaveFeeDetail")]
        public async Task<IActionResult> SaveFeeDetail(FeeDetailDTO model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errorMessage = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .FirstOrDefault();

                    return StatusCode(400, new
                    {
                        status = false,
                        response = errorMessage
                    });
                }
                ClaimsIdentity identity = User.Identity as ClaimsIdentity;
                string UserId = identity.Claims.Where(c => c.Type == ClaimTypes.NameIdentifier).FirstOrDefault().Value;
                string ip_address = HttpContext.Request.HttpContext.Connection.RemoteIpAddress.ToString();
                long.TryParse(UserId, out long parsedUserId);
                var result = await _form1Service.SaveFeeDetailsAsync(model, parsedUserId, ip_address);
                if (result == "Success")
                {
                    return StatusCode(200, new { status = true, response = result });
                }
                return StatusCode(200, new { status = false, response = result });
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error in save form 1 save fee detail");
                return StatusCode(500, new { status = false, message = "Server Error", response = new { msg = ex.Message } });
            }
        }
        [HttpPost("RemoveFeeDetail")]
        public async Task<IActionResult> RemoveFeeDetail(RemoveFeeDetailsDto model)
        {
            try
            {
                var result = await _form1Service.DeleteFeeDetailsAsync(model);
                if (result == "Success")
                {
                    return StatusCode(200, new { status = true, response = result });
                }
                return StatusCode(200, new { status = false, response = result });
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error in remove fee detail");
                return StatusCode(500, new { status = false, message = "Server Error", response = new { msg = ex.Message } });
            }
        }
        #endregion

        #region Enclosures
        [HttpGet("GetEnclosureDetails")]
        public async Task<IActionResult> GetEnclosureDetails(long appId)
        {
            try
            {
                ClaimsIdentity identity = User.Identity as ClaimsIdentity;
                string UserId = identity.Claims.Where(c => c.Type == ClaimTypes.NameIdentifier).FirstOrDefault().Value;
                long.TryParse(UserId, out long parsedUserId);
                var result = await _form1Service.GetEnclosureDetailsAsync(appId, parsedUserId);
                return StatusCode(200, new { status = true, response = result });
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error in get enclosure details");
                return StatusCode(500, new { status = false, message = "Server Error", response = new { msg = ex.Message } });
            }
        }
        [HttpPost("UploadEnclosure")]
        public async Task<IActionResult> UploadEnclosure([FromForm] EnclosureDocUploadDTO model)
        {
            string? createdFilePath = null;
            try
            {
                ClaimsIdentity identity = User.Identity as ClaimsIdentity;
                string UserId = identity.Claims.Where(c => c.Type == ClaimTypes.NameIdentifier).FirstOrDefault().Value;
                long.TryParse(UserId, out long parsedUserId);
                string encryptionType = _configuration["FileUploadSettings:FileUploadEncryptionType"] ?? "";
                var file = model.File;
                string fileType = Path.GetExtension(file.FileName).TrimStart('.').ToLowerInvariant();
                //  Validate extension
                string[] allowedExtensions =
                {"pdf", "png", "jpg", "jpeg" };
                if (!allowedExtensions.Contains(fileType))
                {
                    return StatusCode(400, new { status = false, response = "Only PDF, PNG, JPG and JPEG files are allowed." });
                }

                //  Maximum file size: 30 MB
                if (file.Length > 30 * 1024 * 1024)
                {
                    return StatusCode(400, new { status = false, response = "Maximum file size is 30 MB." });
                }

                string base64String = "-";
                string originalName = "";
                string updatedName = "";
                string filePath = "";

                bool isBase64 = encryptionType == "B64";

                //  B64 mode
                if (isBase64)
                {
                    using var ms = new MemoryStream();

                    await file.CopyToAsync(ms);

                    base64String = Convert.ToBase64String(ms.ToArray());
                }

                // 8. DRV mode
                else if (encryptionType == "DRV")
                {
                    string mainFolder = Path.Combine(_environment.ContentRootPath, "Content", "FormAttachenents");
                    string historyFolder = Path.Combine(_environment.ContentRootPath, "Content", "FormAttachenentsHistory");

                    Directory.CreateDirectory(mainFolder);
                    Directory.CreateDirectory(historyFolder);

                    // Same old naming convention
                    string fileName =
                        $"{model.AppId}_{model.DocumentId}.{fileType}";

                    originalName =
                        $"{model.FileKey}_{fileName}";

                    string mainFilePath = Path.Combine(
                        mainFolder,
                        fileName);

                    // First upload
                    if (!System.IO.File.Exists(mainFilePath))
                    {
                        filePath = mainFilePath;

                        updatedName = "-";
                    }
                    else
                    {
                        // Repeat upload: history folder
                        string randomNumber =CommonHelper.GenrateRandonNumber(5);

                        updatedName =
                            $"{model.AppId}_{model.DocumentId}_{randomNumber}.{fileType}";

                        filePath = Path.Combine(historyFolder, updatedName);
                    }

                    // CreateNew prevents overwriting existing files
                    using (var stream = new FileStream(
                        filePath,
                        FileMode.CreateNew,
                        FileAccess.Write))
                    {
                        createdFilePath = filePath;

                        await file.CopyToAsync(stream);
                    }
                }
                SaveEnclosureDTO obj = new SaveEnclosureDTO();
                obj.AppId = model.AppId;
                obj.DocumentId = model.DocumentId;
                obj.UserId = parsedUserId;
                obj.fileKey = model.FileKey;
                obj.docBase64 = base64String;
                obj.docExtn = fileType;
                obj.docType = fileType;
                obj.isBase64 = isBase64;
                obj.originalName = originalName;
                obj.updatedName = updatedName;
                obj.filePath = filePath;
                obj.AppFormId = (int)AppFormId.Form1;
                var result = await _form1Service.SaveEnclosureAsync(obj);
                if (result == "Success")
                {
                    return StatusCode(200, new { status = true, response = result });
                }
                return StatusCode(200, new { status = false, response = result });
            }
            catch (Exception ex)
            {
                // Remove newly created file on DB failure
                if (createdFilePath != null &&
                    System.IO.File.Exists(createdFilePath))
                {
                    System.IO.File.Delete(createdFilePath);
                }
                this._logger.LogError(ex, "Error in upload enclosure details");
                return StatusCode(500, new { status = false, message = "Server Error", response = new { msg = ex.Message } });
            }
        }

        [HttpGet("DownloadEnclosure")]
        public async Task<IActionResult> DownloadEnclosure(long appId,long documentId)
        {
            try
            {
                ClaimsIdentity identity = User.Identity as ClaimsIdentity;
                string UserId = identity.Claims.Where(c => c.Type == ClaimTypes.NameIdentifier).FirstOrDefault().Value;
                long.TryParse(UserId, out long parsedUserId);
                var result = await _form1Service.DownloadEnclosureAsync(appId, parsedUserId, documentId,(int)AppFormId.Form1);

                if (result == null)
                    return NotFound(new
                    {
                        status = false,
                        message = "Document not found."
                    });

                string extension = (result.DocExtn ?? "").TrimStart('.').ToLowerInvariant();

                string contentType = extension switch
                {
                    "pdf" => "application/pdf",
                    "png" => "image/png",
                    "jpg" => "image/jpeg",
                    "jpeg" => "image/jpeg",
                    _ => "application/octet-stream"
                };

                string fileName = result.FileName?? $"Document_{documentId}.{extension}";

                // B64 mode
                if (result.IsBase64)
                {
                    if (string.IsNullOrWhiteSpace(result.DocBase64) ||
                        result.DocBase64 == "-")
                    {
                        return NotFound();
                    }

                    byte[] bytes = Convert.FromBase64String(
                        result.DocBase64);

                    return File(bytes, contentType, fileName);
                }

                // DRV mode
                string mainFolder = Path.GetFullPath(Path.Combine( _environment.ContentRootPath,"Content", "FormAttachenents"));

                string historyFolder = Path.GetFullPath(Path.Combine(_environment.ContentRootPath,"Content", "FormAttachenentsHistory"));

                string fullPath = Path.GetFullPath(
                    !string.IsNullOrWhiteSpace(result.FilePath) &&
                    result.FilePath != "-"
                        ? result.FilePath
                        : Path.Combine(mainFolder,
                            $"{appId}_{documentId}.{extension}"));

                var comparison = OperatingSystem.IsWindows()
                    ? StringComparison.OrdinalIgnoreCase
                    : StringComparison.Ordinal;

                if (!fullPath.StartsWith(
                        mainFolder + Path.DirectorySeparatorChar, comparison) &&
                    !fullPath.StartsWith(
                        historyFolder + Path.DirectorySeparatorChar, comparison))
                {
                    return BadRequest(new
                    {
                        status = false,
                        message = "Invalid file path."
                    });
                }

                if (!System.IO.File.Exists(fullPath))
                    return NotFound(new
                    {
                        status = false,
                        message = "File not found."
                    });

                var stream = new FileStream(
                    fullPath,
                    FileMode.Open,
                    FileAccess.Read,
                    FileShare.Read);

                return File(stream, contentType, fileName);
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error in download enclosure");
                return StatusCode(500, new { status = false, message = "Server Error", response = new { msg = ex.Message } });
            }
        }
        #endregion
    }
}
