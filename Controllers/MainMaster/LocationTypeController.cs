using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Helpers.Common;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;
using WebAPI.Services.Contracts.Common;
using WebAPI.Services.Contracts.MainMaster;
using WebAPI.Services.Implementation.Common;
using WebAPI.Services.Implementation.MainMaster;

namespace WebAPI.Controllers.MainMaster
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class LocationTypeController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ILocationTypeService _locationTypeService;
        private readonly IEventLogService _eventLogService;
        protected IErrorLogService _errorLogService;


        public LocationTypeController(AppDbContext context, ILocationTypeService locationTypeService, IEventLogService eventLogService, IErrorLogService errorLogService)
        {

            _context = context;
            _locationTypeService = locationTypeService;
            _eventLogService = eventLogService;
            _errorLogService = errorLogService;
        }

        [HttpGet("PageLoadLocationTypeData/{MenuId}/{LoginUserId}/{HeaderFacilityId}")]
        public async Task<IActionResult> PageLoadLocationTypeData(long MenuId, long LoginUserId, int HeaderFacilityId)
        {
            try
            {
                var result = await _locationTypeService.PageLoadLocationTypeData(MenuId, LoginUserId, HeaderFacilityId);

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

        [HttpPost("GetAllLocationTypes")]
        public async Task<IActionResult> GetAllLocationTypes([FromBody] LocationListParams locationListParams)
        {
            try
            {
                var result = await _locationTypeService.GetAllLocationTypes(locationListParams);
                await _eventLogService.LogEventAsync(locationListParams.HeaderFacilityId, "",locationListParams.ModuleId, locationListParams.MenuId, "SearchAllLocationTypes", $"Searched for All Location Type", locationListParams.LoginUserId);
                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(locationListParams.ModuleId, locationListParams.MenuId, "GetAllLocationTypes", ex.Message, ex.StackTrace, locationListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }


















        [HttpPost("CreateLocationType")]
        //public async Task<IActionResult> CreateLocationType([FromBody] MM_LocationType location)
        //{
        //    if (location == null)
        //    {
        //        return BadRequest(new Result
        //        {
        //            Status = Status.Failure,
        //            Message = "Invalid Location Type data",
        //            Data = null
        //        });
        //    }

        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest(new Result
        //        {
        //            Status = Status.Failure,
        //            Message = "Model validation failed",
        //            Data = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)
        //        });
        //    }

        //    try
        //    {
        //        var result = await _locationTypeService.CreateLocationType(location);

        //        if (result.Status == Status.Failure)
        //        {
        //            return BadRequest(result);
        //        }

        //        return Ok(result);

        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new { success = false, message = ex.Message });
        //    }
        //}

        public async Task<IActionResult> CreateLocationType([FromBody] MM_LocationType location)
        {
            if (location == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = "Invalid Location Type data",
                    Data = null
                });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = "Model validation failed",
                    Data = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)
                });
            }

            try
            {
                var result = await _locationTypeService.CreateLocationType(location);

                if (result.Status == Status.Failure)
                {
                    return BadRequest(result);
                }

                return Ok(result);

            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpPut("UpdateLocationType")]
        public async Task<IActionResult> UpdateLocationType([FromBody] MM_LocationType location)
        {
            if (location == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = "Invalid Location Type data",
                    Data = null
                });
            }

            try
            {
                var result = await _locationTypeService.UpdateLocationType(location);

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
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpDelete("{LocationId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> DeleteLocationType(int LocationId, long LoginUserId, int MenuId)
        {
            try
            {
                var result = await _locationTypeService.DeleteLocationType(LocationId, LoginUserId, MenuId);

                if (result.Status == Status.Failure)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpGet("GetLocationTypeById/{LocationId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> GetLocationTypeById(int LocationId, long LoginUserId, int MenuId)
        {
            try
            {
                var result = await _locationTypeService.GetLocationTypeById(LocationId, LoginUserId, MenuId);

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

        [HttpPost("DownloadData/{DownloadType}")]
        public async Task<IActionResult> DownloadData([FromBody] LocationListParams locationListParams, string DownloadType)
        {
            try
            {
                DownloadType = DownloadType == null ? "Excel" : DownloadType;
                var result = await _locationTypeService.DownloadData(locationListParams, DownloadType);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                // Convert the byte array to FileResult
                var fileData = (dynamic)result.Data;
                var fileBytes = (byte[])fileData.fileBytes;
                var mimeType = (string)fileData.mimeType;
                var fileExtension = (string)fileData.fileExtension;
                //string fileName = await _context.Menu.Where(x => x.MenuId == locationListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync() + $".{fileExtension}";
                string fileName = $"Location.{fileExtension}";
                return File(fileBytes, mimeType, fileName);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(locationListParams.ModuleId, locationListParams.MenuId, "DownloadData", ex.Message, ex.StackTrace, locationListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("ImportLocationType")]
        public async Task<IActionResult> ImportLocationType([FromForm] ExcelUploadRequest request)
        {
            try
            {
                var result = await _locationTypeService.ImportLocationType(request);
                await _eventLogService.LogEventAsync(0, "", 1, 1, "ImportLocationType", $"Import Location Type", 0);
                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(request.ModuleId, request.MenuId, "ImportLocationType", ex.Message, ex.StackTrace, request.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpGet("GetLocationTypebyFacility/{FacilityId}/{LoginUserId}/{ModuleId}/{MenuId}")]
        public async Task<IActionResult> GetLocationTypebyFacility(int FacilityId, long LoginUserId, int MenuId, int ModuleId)
        {
            try
            {
                var result = await _locationTypeService.GetLocationTypebyFacility(FacilityId, LoginUserId, ModuleId, MenuId);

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
