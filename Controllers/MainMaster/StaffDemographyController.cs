using DocumentFormat.OpenXml.InkML;
using iTextSharp.text.pdf.security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Org.BouncyCastle.Ocsp;
using SQLitePCL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Helpers.Common;
using WebAPI.Models.Common;
using WebAPI.Models.Incident;
using WebAPI.Models.MainMaster;
using WebAPI.Respository.Contracts.MainMaster;
using WebAPI.Services.Contracts.Common;
using WebAPI.Services.Contracts.MainMaster;
using WebAPI.Services.Implementation.Common;
using WebAPI.Services.Implementation.MainMaster;

namespace WebAPI.Controllers.MainMaster
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class StaffDemographyController : Controller
    {
        private readonly IStaffDemographyService _staffDemographyService;
        protected IErrorLogService _errorLogService;
        private readonly AppDbContext _context;
        private readonly IEventLogService _eventLogService;
        public StaffDemographyController(AppDbContext context, IStaffDemographyService staffDemographyService, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _staffDemographyService = staffDemographyService;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;


        }

        [HttpGet("PageLoadStaffDemographyData/{MenuId}/{LoginUserId}/{HeaderFacilityId}")]
        public async Task<IActionResult> PageLoadStaffDemographyData(long MenuId, long LoginUserId, int HeaderFacilityId)
        {
            try
            {
                var result = await _staffDemographyService.PageLoadStaffDemographyData(MenuId, LoginUserId, HeaderFacilityId);

                if (result.Status == Status.Failure && result.Data == null)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new Result { Data = null, Status = Status.Failure, Message = ex.Message });
            }
        }

        [HttpPost("CreateStaffDemography")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CreateStaffDemography([FromForm] string staffDemogrpahySave, [FromForm] List<IFormFile> attachments)
        {

            if (string.IsNullOrWhiteSpace(staffDemogrpahySave))
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = Message.InvalidPayload,
                    Data = null
                });
            }


            // Deserialize the JSON payload into the expected object
            //var staffDemo = JsonConvert.DeserializeObject<MM_StaffDemography>(staffDemogrpahySave); //single object
            List<MM_StaffDemography> staffDemo;
             staffDemo = JsonConvert.DeserializeObject<List<MM_StaffDemography>>(staffDemogrpahySave);

            if (staffDemo == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = Message.InvalidPayload,
                    Data = null
                });
            }
            // Check if attachments are uploaded
            if (attachments != null)
            {
                // Validate total size of attachments
                long totalSize = attachments.Sum(file => file.Length);
                if (totalSize > 100 * 1024 * 1024) // 100 MB limit for all files combined
                {
                    return BadRequest(new Result
                    {
                        Status = Status.Failure,
                        Message = "Total file size exceeds 100 MB.",
                        Data = null
                    });
                }

                // Validate individual file types
                var allowedExtensions = new[] { ".png", ".jpeg", ".jpg", ".pdf", ".doc", ".docx", ".xlsx" };
                foreach (var file in attachments)
                {
                    var extension = Path.GetExtension(file.FileName).ToLower();
                    if (!allowedExtensions.Contains(extension))
                        return BadRequest(new Result
                        {
                            Status = Status.Success,
                            Message = Message.InvalidFileType,
                            Data = null
                        });
                    // return BadRequest(new { message = $"Invalid file type: {extension}. Only Images, PDF, Word and Excel files are allowed." });
                }
            }
            try
            {
                var result = await _staffDemographyService.CreateStaffDemography(staffDemo, attachments);

                if (result.Status == Status.Failure)
                {
                    return BadRequest(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                var firstStaff = staffDemo.FirstOrDefault();
                
                await _errorLogService.LogErrorAsync(firstStaff.ModuleId, firstStaff.MenuId, "CreateStaffDemography - Controller", ex.Message, ex.StackTrace, firstStaff.LoginUserId);
                return StatusCode(500, new Result { Status = Status.Failure, Message = ex.Message, Data = null });
            }
        }

        [HttpPut("ReorderStaffDemographyTabs")]
        public async Task<IActionResult> ReorderStaffDemographyTabs([FromBody] List<MM_Tabs> staffDemographyTabs)
        {
            if (staffDemographyTabs == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Success,
                    Message = Message.NoRecord,
                    Data = null
                });
            }

            try
            {
                var result = await _staffDemographyService.ReorderStaffDemographyTabs(staffDemographyTabs);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, new Result { Status = Status.Failure, Message = result.Message, Data = null });
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = null
                });
            }
        }

        [HttpPost("GetAllStaffDemographyTab")]
        public async Task<IActionResult> GetAllStaffDemographyTab([FromBody] StaffDemographyListParams staffdemographyListParams)
        {
            try
            {
                //  var username = User.Claims.FirstOrDefault(c => c.Type == "UserName")?.Value;
                var result = await _staffDemographyService.GetAllStaffDemographyTab(staffdemographyListParams);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(staffdemographyListParams.ModuleId, staffdemographyListParams.MenuId, "GetAllStaff", ex.Message, ex.StackTrace, staffdemographyListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("CreateStaffDemographyTab")]
        public async Task<IActionResult> CreateStaffDemographyTab([FromBody] MM_Tabs mm_tabs)
        {
            if (mm_tabs == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = Message.NoRecord,
                    Data = null
                });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)
                });
            }

            try
            {
                var result = await _staffDemographyService.CreateStaffDemographyTab(mm_tabs);
                if (result.Status == Status.Failure)
                {
                    return BadRequest(result);
                }
                return Ok(result);

                //return CreatedAtAction(nameof(CreateStaffDemographyTab), new { TabId = ((MM_Tabs)result.Data).TabId }, result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(mm_tabs.ModuleId, mm_tabs.MenuId, "CreateStaffDemography - Controller", ex.Message, ex.StackTrace, mm_tabs.LoginUserId);
                return StatusCode(500, new Result { Status = Status.Failure, Message = Message.Failure, Data = null });
            }
        }
        [HttpPut("UpdateStaffDemographyTab")]
        public async Task<IActionResult> UpdateStaffDemographyTab([FromBody] MM_Tabs mm_tabs)
        {
            if (mm_tabs == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = Message.NoRecord,
                    Data = null
                });
            }

            try
            {
                var result = await _staffDemographyService.UpdateStaffDemographyTab(mm_tabs);

                if (result.Status == Status.Failure)
                {
                    return BadRequest(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = null
                });
            }
        }

        [HttpGet("GetStaffdemographyTabById/{TabId}/{LoginUserId}")]
        public async Task<IActionResult> GetStaffdemographyById(int TabId,long LoginUserId)
        {
            try
            {

                var result = await _staffDemographyService.GetStaffDemographyById(TabId, LoginUserId);

                if (result.Status == Status.Failure && result.Data == null)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                //await _facilityService.LogErrorAsync(ex); // Log error in the service layer
                return StatusCode(500, new Result { Data = null, Status = Status.Failure, Message = Message.Failure });
            }
        }

        [HttpDelete("DeleteDemographyTab/{TabId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> DeleteStaffDemographyTab(int TabId, long LoginUserId, int MenuId)
        {
            try
            {
                //var username = User.Claims.FirstOrDefault(c => c.Type == "UserName")?.Value;
                var result = await _staffDemographyService.DeleteStaffDemographyTab(TabId, LoginUserId, MenuId);

                if (result.Status == Status.Failure)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                //await _facilityService.LogErrorAsync(ex); // Log error in the service layer
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = null
                });
            }
        }

        //License

        [HttpPost("GetAllStaffDemographyLicense")]
        public async Task<IActionResult> GetAllStaffDemographyLicense([FromBody] StaffDemographyLicenseListParams staffdemographyLicenseListParams)
        {
            try
            {
                //  var username = User.Claims.FirstOrDefault(c => c.Type == "UserName")?.Value;
                var result = await _staffDemographyService.GetAllStaffDemographyLicense(staffdemographyLicenseListParams);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(staffdemographyLicenseListParams.ModuleId, staffdemographyLicenseListParams.MenuId, "GetAllStaff", ex.Message, ex.StackTrace, staffdemographyLicenseListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }
        [HttpPost("CreateStaffDemographyLicense")]
        public async Task<IActionResult> CreateStaffDemographyLicense([FromBody] MM_License mm_license)
        {
            if (mm_license == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = Message.NoRecord,
                    Data = null
                });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)
                });
            }

            try
            {
                var result = await _staffDemographyService.CreateStaffDemographyLicense(mm_license);
                if (result.Status == Status.Failure)
                {
                    return BadRequest(result);
                }

                return CreatedAtAction(nameof(CreateStaffDemographyLicense), new { LicenseId = ((MM_License)result.Data).LicenseId }, result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(mm_license.ModuleId, mm_license.MenuId, "CreateStaffDemographyLicense - Controller", ex.Message, ex.StackTrace, mm_license.LoginUserId);
                return StatusCode(500, new Result { Status = Status.Failure, Message = Message.Failure, Data = null });
            }
        }

        [HttpPut("UpdateStaffDemographyLicense")]
        public async Task<IActionResult> UpdateStaffDemographyLicense([FromBody] MM_License mm_license)
        {
            if (mm_license == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = Message.NoRecord,
                    Data = null
                });
            }

            try
            {
                var result = await _staffDemographyService.UpdateStaffDemographyLicense(mm_license);

                if (result.Status == Status.Failure)
                {
                    return BadRequest(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = null
                });
            }
        }

        [HttpGet("GetStaffdemographyLicenseById/{LicenseId}/{LoginUserId}")]
        public async Task<IActionResult> GetStaffdemographyLicenseById(int LicenseId, long LoginUserId)
        {
            try
            {

                var result = await _staffDemographyService.GetStaffDemographyLicenseById(LicenseId, LoginUserId);

                if (result.Status == Status.Failure && result.Data == null)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                //await _facilityService.LogErrorAsync(ex); // Log error in the service layer
                return StatusCode(500, new Result { Data = null, Status = Status.Failure, Message = Message.Failure });
            }
        }
        [HttpDelete("DeleteDemographyLicense/{LicenseId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> DeleteDemographyLicense(int LicenseId, long LoginUserId, int MenuId)
        {
            try
            {
                //var username = User.Claims.FirstOrDefault(c => c.Type == "UserName")?.Value;
                var result = await _staffDemographyService.DeleteStaffDemographyLicense(LicenseId, LoginUserId, MenuId);

                if (result.Status == Status.Failure)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                //await _facilityService.LogErrorAsync(ex); // Log error in the service layer
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = null
                });
            }
        }

        //AdditionalTab

        [HttpPost("GetAllStaffDemographyAdditionalTab")]
        public async Task<IActionResult> GetAllStaffDemographyAdditionalTab([FromBody] StaffDemographyAdditionalListParams staffdemographyAdditionalListParams)
        {
            try
            {
                //  var username = User.Claims.FirstOrDefault(c => c.Type == "UserName")?.Value;
                var result = await _staffDemographyService.GetAllStaffDemographyAdditional(staffdemographyAdditionalListParams);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(staffdemographyAdditionalListParams.ModuleId, staffdemographyAdditionalListParams.MenuId, "GetAllStaffAdditional", ex.Message, ex.StackTrace, staffdemographyAdditionalListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("CreateStaffDemographyAdditional")]
        public async Task<IActionResult> CreateStaffDemographyAdditional([FromBody] MM_AdditionalTab mm_additionaltab)
        {
            if (mm_additionaltab == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = Message.NoRecord,
                    Data = null
                });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)
                });
            }

            try
            {
                var result = await _staffDemographyService.CreateStaffDemographyAdditional(mm_additionaltab);
                if (result.Status == Status.Failure)
                {
                    return BadRequest(result);
                }

                return CreatedAtAction(nameof(CreateStaffDemographyLicense), new { AdditionalTabId = ((MM_AdditionalTab)result.Data).AdditionalTabId }, result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(mm_additionaltab.ModuleId, mm_additionaltab.MenuId, "CreateStaffDemographyAdditional - Controller", ex.Message, ex.StackTrace, mm_additionaltab.LoginUserId);
                return StatusCode(500, new Result { Status = Status.Failure, Message = Message.Failure, Data = null });
            }
        }

        [HttpPut("UpdateStaffDemographyAdditional")]
        public async Task<IActionResult> UpdateStaffDemographyAdditional([FromBody] MM_AdditionalTab mm_additionaltab)
        {
            if (mm_additionaltab == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = Message.NoRecord,
                    Data = null
                });
            }

            try
            {
                var result = await _staffDemographyService.UpdateStaffDemographyAdditional(mm_additionaltab);

                if (result.Status == Status.Failure)
                {
                    return BadRequest(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = null
                });
            }
        }

        [HttpGet("GetStaffdemographyAdditionalById/{AdditionalTabId}/{LoginUserId}")]
        public async Task<IActionResult> GetStaffdemographyAdditionalById(int AdditionalTabId, long LoginUserId)
        {
            try
            {

                var result = await _staffDemographyService.GetStaffDemographyAdditionalById(AdditionalTabId, LoginUserId);

                if (result.Status == Status.Failure && result.Data == null)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                //await _facilityService.LogErrorAsync(ex); // Log error in the service layer
                return StatusCode(500, new Result { Data = null, Status = Status.Failure, Message = Message.Failure });
            }
        }

        [HttpDelete("DeleteDemographyAddition/{AdditionalTabId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> DeleteDemographyAddition(int AdditionalTabId, long LoginUserId, int MenuId)
        {
            try
            {
                //var username = User.Claims.FirstOrDefault(c => c.Type == "UserName")?.Value;
                var result = await _staffDemographyService.DeleteStaffDemographyAddition(AdditionalTabId, LoginUserId, MenuId);

                if (result.Status == Status.Failure)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                //await _facilityService.LogErrorAsync(ex); // Log error in the service layer
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = null
                });
            }
        }

        //Certification

        [HttpPost("GetAllStaffDemographyCertification")]
        public async Task<IActionResult> GetAllStaffDemographyCertification([FromBody] StaffDemographyCertificationListParams staffdemographyCertificationListParams)
        {
            try
            {
                var username = User.Claims.FirstOrDefault(c => c.Type == "UserName")?.Value;
                var result = await _staffDemographyService.GetAllStaffDemographyCertification(staffdemographyCertificationListParams);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(staffdemographyCertificationListParams.ModuleId, staffdemographyCertificationListParams.MenuId, "GetAllStaffCertification", ex.Message, ex.StackTrace, staffdemographyCertificationListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("CreateStaffDemographyCertification")]
        public async Task<IActionResult> CreateStaffDemographyCertification([FromBody] MM_Certification mm_certification)
        {
            if (mm_certification == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = Message.NoRecord,
                    Data = null
                });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)
                });
            }

            try
            {
                var result = await _staffDemographyService.CreateStaffDemographyCertification(mm_certification);
                if (result.Status == Status.Failure)
                {
                    return BadRequest(result);
                }

                return CreatedAtAction(nameof(CreateStaffDemographyCertification), new { CertificateId = ((MM_Certification)result.Data).CertificateId }, result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(mm_certification.ModuleId, mm_certification.MenuId, "CreateStaffDemographyCertification - Controller", ex.Message, ex.StackTrace, mm_certification.LoginUserId);
                return StatusCode(500, new Result { Status = Status.Failure, Message = Message.Failure, Data = null });
            }
        }

        [HttpPut("UpdateStaffDemographyCertification")]
        public async Task<IActionResult> UpdateStaffDemographyCertification([FromBody] MM_Certification mm_certification)
        {
            if (mm_certification == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = Message.NoRecord,
                    Data = null
                });
            }

            try
            {
                var result = await _staffDemographyService.UpdateStaffDemographyCertification(mm_certification);

                if (result.Status == Status.Failure)
                {
                    return BadRequest(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = null
                });
            }
        }

        [HttpGet("GetStaffdemographyCertificationById/{CertificateId}/{LoginUserId}")]
        public async Task<IActionResult> GetStaffdemographyCertificationById(int CertificateId, long LoginUserId)
        {
            try
            {

                var result = await _staffDemographyService.GetStaffDemographyCertificationById(CertificateId, LoginUserId);

                if (result.Status == Status.Failure && result.Data == null)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                //await _facilityService.LogErrorAsync(ex); // Log error in the service layer
                return StatusCode(500, new Result { Data = null, Status = Status.Failure, Message = Message.Failure });
            }
        }

        //Verification Status
        [HttpPost("GetStaffDemographyAllVerificationStatus")]
        public async Task<IActionResult> GetStaffDemographyAllVerificationStatus([FromBody] StaffDemographyVerificationStatusListParams staffDemographyVerificationStatusListParams)
        {
            try
            {
                var username = User.Claims.FirstOrDefault(c => c.Type == "UserName")?.Value;
                var result = await _staffDemographyService.GetStaffDemographyAllVerificationStatus(staffDemographyVerificationStatusListParams);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(staffDemographyVerificationStatusListParams.ModuleId, staffDemographyVerificationStatusListParams.MenuId, "GetAllStaffCertification", ex.Message, ex.StackTrace, staffDemographyVerificationStatusListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("CreateStaffDemographyVerificationStatus")]
        public async Task<IActionResult> CreateStaffDemographyVerificationStatus([FromBody] MM_VerificationStatus mm_verificationstatus)
        {
            if (mm_verificationstatus == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = Message.NoRecord,
                    Data = null
                });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)
                });
            }

            try
            {
                var result = await _staffDemographyService.CreateStaffDemographyVerificationStatus(mm_verificationstatus);
                if (result.Status == Status.Failure)
                {
                    return BadRequest(result);
                }

                return CreatedAtAction(nameof(CreateStaffDemographyVerificationStatus), new { VerificationId = ((MM_VerificationStatus)result.Data).VerificationId }, result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(mm_verificationstatus.ModuleId, mm_verificationstatus.MenuId, "CreateStaffDemographyCertification - Controller", ex.Message, ex.StackTrace, mm_verificationstatus.LoginUserId);
                return StatusCode(500, new Result { Status = Status.Failure, Message = Message.Failure, Data = null });
            }
        }

        [HttpPut("UpdateStaffDemographyVerificationStatus")]
        public async Task<IActionResult> UpdateStaffDemographyVerificationStatus([FromBody] MM_VerificationStatus mm_verificationstatus)
        {
            if (mm_verificationstatus == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = Message.NoRecord,
                    Data = null
                });
            }

            try
            {
                var result = await _staffDemographyService.UpdateStaffDemographyVerificationStatus(mm_verificationstatus);

                if (result.Status == Status.Failure)
                {
                    return BadRequest(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = null
                });
            }
        }

        [HttpGet("GetStaffdemographyVerificationStatusById/{VerificationStatusId}/{LoginUserId}")]
        public async Task<IActionResult> GetStaffdemographyVerificationStatusById(int VerificationStatusId, long LoginUserId)
        {
            try
            {
                var result = await _staffDemographyService.GetStaffdemographyVerificationStatusById(VerificationStatusId, LoginUserId);

                if (result.Status == Status.Failure && result.Data == null)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                //await _facilityService.LogErrorAsync(ex); // Log error in the service layer
                return StatusCode(500, new Result { Data = null, Status = Status.Failure, Message = Message.Failure });
            }
        }

        //Verification By HR
        [HttpPost("GetStaffDemographyAllVerificationByHR")]
        public async Task<IActionResult> GetStaffDemographyAllVerificationByHR([FromBody] StaffDemographyVerificationByHRListParams staffDemographyVerificationByHRListParams)
        {
            try
            {
                var username = User.Claims.FirstOrDefault(c => c.Type == "UserName")?.Value;
                var result = await _staffDemographyService.GetStaffDemographyAllVerificationByHR(staffDemographyVerificationByHRListParams);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(staffDemographyVerificationByHRListParams.ModuleId, staffDemographyVerificationByHRListParams.MenuId, "GetAllStaffCertification", ex.Message, ex.StackTrace, staffDemographyVerificationByHRListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("CreateStaffDemographyVerificationByHR")]
        public async Task<IActionResult> CreateStaffDemographyVerificationByHR([FromBody] MM_VerificationByHR mm_verificationByHR)
        {
            if (mm_verificationByHR == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = Message.NoRecord,
                    Data = null
                });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)
                });
            }

            try
            {
                var result = await _staffDemographyService.CreateStaffDemographyVerificationByHR(mm_verificationByHR);
                if (result.Status == Status.Failure)
                {
                    return BadRequest(result);
                }

                return CreatedAtAction(nameof(CreateStaffDemographyCertification), new { CertificateId = ((MM_Certification)result.Data).CertificateId }, result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(mm_verificationByHR.ModuleId, mm_verificationByHR.MenuId, "CreateStaffDemographyCertification - Controller", ex.Message, ex.StackTrace, mm_verificationByHR.LoginUserId);
                return StatusCode(500, new Result { Status = Status.Failure, Message = Message.Failure, Data = null });
            }
        }

        [HttpPut("UpdateStaffDemographyVerificationByHR")]
        public async Task<IActionResult> UpdateStaffDemographyVerificationByHR([FromBody] MM_VerificationByHR mm_verificationByHR)
        {
            if (mm_verificationByHR == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = Message.NoRecord,
                    Data = null
                });
            }

            try
            {
                var result = await _staffDemographyService.UpdateStaffDemographyVerificationByHR(mm_verificationByHR);

                if (result.Status == Status.Failure)
                {
                    return BadRequest(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = null
                });
            }
        }

        [HttpGet("GetStaffdemographyVerificationByHRById/{HRVerificationId}/{LoginUserId}")]
        public async Task<IActionResult> GetStaffdemographyVerificationByHRById(int HRVerificationId, long LoginUserId)
        {
            try
            {

                var result = await _staffDemographyService.GetStaffdemographyVerificationByHRById(HRVerificationId, LoginUserId);

                if (result.Status == Status.Failure && result.Data == null)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                //await _facilityService.LogErrorAsync(ex); // Log error in the service layer
                return StatusCode(500, new Result { Data = null, Status = Status.Failure, Message = Message.Failure });
            }
        }
    }
}
