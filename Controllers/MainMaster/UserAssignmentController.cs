using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System;
using WebAPI.Models.Common;
using WebAPI.Services.Contracts.Common;
using WebAPI.Services.Contracts.MainMaster;
using WebAPI.Services.Implementation.MainMaster;
using WebAPI.Models.MainMaster;
using System.Linq;
using WebAPI.Helpers.Common;
using Microsoft.EntityFrameworkCore;

namespace WebAPI.Controllers.MainMaster
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserAssignmentController : ControllerBase
    {
      
        private readonly IUserAssignmentService _userAssignmentService;
        private readonly IErrorLogService _errorLogService;
        private readonly AppDbContext _context;

        public UserAssignmentController(AppDbContext context,IUserAssignmentService userAssignmentService,IErrorLogService errorLogService)
        {
            _userAssignmentService = userAssignmentService; 
            _errorLogService = errorLogService;
            _context = context;

        }

        [HttpGet("PageLoadData/{MenuId}/{LoginUserId}/{HeaderFacilityId}")]
        public async Task<IActionResult> PageLoadData(long MenuId, long LoginUserId, int HeaderFacilityId)
        {
            try
            {
                var result = await _userAssignmentService.PageLoadData(MenuId, LoginUserId, HeaderFacilityId);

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


        [HttpPost("GetAllUserAssignment")]
        public async Task<IActionResult> GetAllUserAssignment([FromBody] UserAssignmentListParams userAssignmentListParams)
        {
            try
            {
                //  var username = User.Claims.FirstOrDefault(c => c.Type == "UserName")?.Value;
                var result = await _userAssignmentService.GetAllUserAssignment(userAssignmentListParams);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(userAssignmentListParams.ModuleId, userAssignmentListParams.MenuId, "GetAllUserAssignment", ex.Message, ex.StackTrace, userAssignmentListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = null
                });
            }
        }

        [HttpGet("GetUserAssignmentById/{UserId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> GetUserAssignmentById(long UserId, long LoginUserId, int MenuId)
        {
            try
            {
                var result = await _userAssignmentService.GetUserAssignmentById(UserId, LoginUserId, MenuId);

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


        //[HttpPost]
        //public async Task<IActionResult> CreateUserAssignment([FromBody] MM_UserAssignment userAssignment)
        //{
        //    if (userAssignment == null)
        //    {
        //        return BadRequest(userAssignment);
        //    }

        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest(userAssignment);
        //    }
        //    try
        //    {
        //        var result = await _userAssignmentService.CreateUserAssignment(userAssignment);

        //        if (result.Status == Status.Failure)
        //        {
        //            return BadRequest(result);
        //        }

        //        return CreatedAtAction(nameof(CreateUserAssignment), new { UserId = ((MM_UserAssignment)result.Data).UserId }, result);
        //    }
        //    catch (Exception ex)
        //    {
        //        await _errorLogService.LogErrorAsync(userAssignment.ModuleId, userAssignment.MenuId, "CreateUserAssignment", ex.Message, ex.StackTrace, userAssignment.LoginUserId);
        //        return StatusCode(500, new Result { Status = Status.Failure, Message = ex.Message, Data = null });
        //    }
        //}

        [HttpPut]
        public async Task<IActionResult> UpdateUserAssignment([FromBody] UpdateUserAssignment userAssignment)
        {
            if (userAssignment == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = null
                });
            }

            try
            {
                var result = await _userAssignmentService.UpdateUserAssignment(userAssignment);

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

        [HttpPost("DownloadData/{DownloadType}")]
        public async Task<IActionResult> DownloadData([FromBody] UserAssignmentListParams userAssignmentListParams, string DownloadType)
        {
            try
            {
                DownloadType = DownloadType == null ? "Excel" : DownloadType;
                var result = await _userAssignmentService.DownloadData(userAssignmentListParams, DownloadType);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                // Convert the byte array to FileResult
                var fileData = (dynamic)result.Data;
                var fileBytes = (byte[])fileData.fileBytes;
                var mimeType = (string)fileData.mimeType;
                var fileExtension = (string)fileData.fileExtension;
                string fileName = await _context.Menu.Where(x => x.MenuId == userAssignmentListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync() + $".{fileExtension}";
                return File(fileBytes, mimeType, fileName);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(userAssignmentListParams.ModuleId, userAssignmentListParams.MenuId, "DownloadData", ex.Message, ex.StackTrace, userAssignmentListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = null
                });
            }
        }


    }
}
