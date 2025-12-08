//using Hl7.Fhir.Utility;
using DocumentFormat.OpenXml.InkML;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Helpers.Common;
using WebAPI.Models.Common;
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
    public class FacilityController : ControllerBase
    {
        private readonly IFacilityService _facilityService;
        protected IErrorLogService _errorLogService;
        private readonly AppDbContext _context;
        public FacilityController(AppDbContext context,IFacilityService facilityService, IErrorLogService errorLogService) 
        {
            _facilityService = facilityService;
            _errorLogService = errorLogService;
            _context = context;

        }
       

        [HttpPost("GetAllFacility")]
        public async Task<IActionResult> GetAllFacility([FromBody] FacilityListParams facilityListParams)
        {
            try
            {
                //var username = User.Claims.FirstOrDefault(c => c.Type == "UserName")?.Value;
                var result = await _facilityService.GetAllFacility(facilityListParams);

                if (result.Status == Status.Failure)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(facilityListParams.ModuleId, facilityListParams.MenuId, "GetAllFacility - Controller", ex.Message, ex.StackTrace, facilityListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = null
                });
            }
        }

        [HttpPost("GetAllFacilitySearch")]
        public async Task<IActionResult> GetAllFacilitySearch([FromBody] FacilityListParams facilityListParams)
        {
            try
            {
                //var username = User.Claims.FirstOrDefault(c => c.Type == "UserName")?.Value;
                var result = await _facilityService.GetAllFacilitySearch(facilityListParams);

                if (result.Status == Status.Failure)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(facilityListParams.ModuleId, facilityListParams.MenuId, "GetAllFacilitySearch - Controller", ex.Message, ex.StackTrace, facilityListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = null
                });
            }
        }



        [HttpGet("GetFacilityById/{FacilityId}/{LoginUserId}")]
        public async Task<IActionResult> GetFacilityById(long FacilityId, long LoginUserId)
        {
            try
            {
               
                var result = await _facilityService.GetFacilityById(FacilityId, LoginUserId);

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

        
        [HttpPost]
        public async Task<IActionResult> CreateFacility([FromBody] Facility facility)
        {
            if (facility == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Success,
                    Message =Message.NoRecord,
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
                var result = await _facilityService.CreateFacility(facility);
                if (result.Status== Status.Success && result.Data == null)
                {
                    return Ok(result);
                }

                return CreatedAtAction(nameof(CreateFacility), new { FacilityId = ((Facility)result.Data).FacilityId }, result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(facility.ModuleId, facility.MenuId, "CreateFacility - Controller", ex.Message, ex.StackTrace, facility.LoginUserId);
                return StatusCode(500, new Result{Status = Status.Failure,Message = Message.Failure,Data = null});
            }
        }


        [HttpPut]
        public async Task<IActionResult> UpdateFacility([FromBody] Facility facility)
        {
            if (facility == null)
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
                var result = await _facilityService.UpdateFacility(facility);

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


        [HttpDelete("{FacilityId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> DeleteFacility(long FacilityId,long LoginUserId, int MenuId)
        {
            try
            {
                //var username = User.Claims.FirstOrDefault(c => c.Type == "UserName")?.Value;
                var result = await _facilityService.DeleteFacility(FacilityId, LoginUserId, MenuId);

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

        [HttpPost("DownloadData/{DownloadType}")]
        public async Task<IActionResult> DownloadData([FromBody] FacilityListParams facilityListParams, string DownloadType)
        {
            try
            {
                DownloadType = DownloadType == null ? "Excel" : DownloadType;
                var result = await _facilityService.DownloadData(facilityListParams, DownloadType);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                // Convert the byte array to FileResult
                var fileData = (dynamic)result.Data;
                var fileBytes = (byte[])fileData.fileBytes;
                var mimeType = (string)fileData.mimeType;
                var fileExtension = (string)fileData.fileExtension;
                string fileName = await _context.Menu.Where(x => x.MenuId == facilityListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync() + $".{fileExtension}";
                return File(fileBytes, mimeType, fileName);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(facilityListParams.ModuleId, facilityListParams.MenuId, "DownloadData", ex.Message, ex.StackTrace, facilityListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = null
                });
            }
        }

        [HttpGet("PageLoadData/{MenuId}/{LoginUserId}")]
        public async Task<IActionResult> PageLoadData(long MenuId, long LoginUserId)
        {
            try
            {
                var result = await _facilityService.PageLoadData(MenuId, LoginUserId);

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
    }
}
