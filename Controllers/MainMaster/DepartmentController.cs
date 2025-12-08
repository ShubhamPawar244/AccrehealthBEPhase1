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
    public class DepartmentController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IDepartmentService _departmentService;
        private readonly IEventLogService _eventLogService;
        protected IErrorLogService _errorLogService;


        public DepartmentController(AppDbContext context, IDepartmentService departmentService, IEventLogService eventLogService, IErrorLogService errorLogService)
        {

            _context = context;
            _departmentService = departmentService;
            _eventLogService = eventLogService;
            _errorLogService = errorLogService;
        }

        #region Department
        [HttpGet("PageLoadData/{MenuId}/{LoginUserId}/{HeaderFacilityId}")]
        public async Task<IActionResult> PageLoadData(long MenuId, long LoginUserId, int HeaderFacilityId)
        {
            try
            {
                var result = await _departmentService.PageLoadData(MenuId, LoginUserId, HeaderFacilityId);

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

        [HttpPost("GetAllDepartments")]
        public async Task<IActionResult> GetAllDepartments([FromBody] DepartmentListParams departmentListParams)
        {
            try
            {
                var result = await _departmentService.GetAllDepartments(departmentListParams);
                await _eventLogService.LogEventAsync(departmentListParams.HeaderFacilityId, "",departmentListParams.ModuleId, departmentListParams.MenuId, "SearchAllDepartments", $"Searched for All department", departmentListParams.LoginUserId);
                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(departmentListParams.ModuleId, departmentListParams.MenuId, "GetAllDepartment", ex.Message, ex.StackTrace, departmentListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateDepartment([FromBody] DepartmentMaster department)
        {
            if (department == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = "Invalid Department data",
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
                var result = await _departmentService.CreateDepartment(department);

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

        [HttpPut]
        public async Task<IActionResult> UpdateDepartment([FromBody] DepartmentMaster department)
        {
            if (department == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = "Invalid Department data",
                    Data = null
                });
            }

            try
            {
                var result = await _departmentService.UpdateDepartment(department);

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

        [HttpDelete("{DepartmentId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> DeleteDepartment(int DepartmentId, long HeaderFacilityId, long LoginUserId, int MenuId)
        {
            try
            {
                var result = await _departmentService.DeleteDepartment(DepartmentId, HeaderFacilityId, LoginUserId, MenuId);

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

        [HttpGet("GetDepartmentById/{DepartmentId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> GetDepartmentById(int DepartmentId, long HeaderFacilityId, long LoginUserId, int MenuId)
        {
            try
            {
                var result = await _departmentService.GetDepartmentById(DepartmentId,  HeaderFacilityId, LoginUserId, MenuId);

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
        public async Task<IActionResult> DownloadData([FromBody] DepartmentListParams departmentListParams, string DownloadType)
        {
            try
            {
                DownloadType = DownloadType == null ? "Excel" : DownloadType;
                var result = await _departmentService.DownloadData(departmentListParams, DownloadType);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                var fileData = (dynamic)result.Data;
                var fileBytes = (byte[])fileData.fileBytes;
                var mimeType = (string)fileData.mimeType;
                var fileExtension = (string)fileData.fileExtension;
                string fileName = await _context.Menu.Where(x => x.MenuId == departmentListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync() + $".{fileExtension}";
                return File(fileBytes, mimeType, fileName);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(departmentListParams.ModuleId, departmentListParams.MenuId, "DownloadData", ex.Message, ex.StackTrace, departmentListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("import")]
        public async Task<IActionResult> ImportExcelData(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(Message.NoExcelAttachment);
            }

            if (!file.FileName.EndsWith(".xlsx"))
            {
                return BadRequest(Message.ExcelFormat);
            }

            try
            {
                // Process the Excel file using the service
                var (success, users, errorMessage) = await _departmentService.ImportExcel(file);

                if (!success)
                {
                    // If validation failed, return the errors
                    return BadRequest(new { Message = Message.ValidationFailed, Errors = errorMessage });
                }

                if (users == null || users.Count == 0)
                {
                    return BadRequest(Message.NoData);
                }

                // If the import is successful, return the inserted users
                return Ok(new { Message = Message.ImportSuccess, Data = users });
            }
            catch (Exception ex)
            {
                // Log the exception
                //await _errorLogService.LogErrorAsync(ex.Message);
                return StatusCode(500, Message.ProcessingError);
            }
        }

        #endregion

        #region Department Group
        [HttpPost("DepartmentGroup/GetAllDepartmentGroups")]
        public async Task<IActionResult> GetAllDepartmentGroups([FromBody] DepartmentGroupListParams departmentGroupListParams)
        {
            try
            {
                var result = await _departmentService.GetAllDepartmentGroups(departmentGroupListParams);
                await _eventLogService.LogEventAsync(departmentGroupListParams.HeaderFacilityId, "",departmentGroupListParams.ModuleId, departmentGroupListParams.MenuId, "SearchAllDepartmentGroups", $"Searched for All Department Group", departmentGroupListParams.LoginUserId);
                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(departmentGroupListParams.ModuleId, departmentGroupListParams.MenuId, "GetAllDepartmentGroup", ex.Message, ex.StackTrace, departmentGroupListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("DepartmentGroup/GetAllDepartmentGroupSearch")]
        public async Task<IActionResult> GetAllDepartmentGroupSearch([FromBody] DepartmentGroupListParams departmentGroupListParams)
        {
            try
            {
                var result = await _departmentService.GetAllDepartmentGroupSearch(departmentGroupListParams);
                await _eventLogService.LogEventAsync(departmentGroupListParams.HeaderFacilityId, "", departmentGroupListParams.ModuleId, departmentGroupListParams.MenuId, "GetAllDepartmentGroupSearch", $"Searched for All Department Group by keyword", departmentGroupListParams.LoginUserId);
                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(departmentGroupListParams.ModuleId, departmentGroupListParams.MenuId, "GetAllDepartmentGroup", ex.Message, ex.StackTrace, departmentGroupListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("DepartmentGroup/CreateDepartmentGroup")]
        public async Task<IActionResult> CreateDepartmentGroup([FromBody] DepartmentGroup departmentGroup)
        {
            if (departmentGroup == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = "Invalid Department Group data",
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
                var result = await _departmentService.CreateDepartmentGroup(departmentGroup);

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

        [HttpPut("DepartmentGroup/UpdateDepartmentGroup")]
        public async Task<IActionResult> UpdateDepartmentGroup([FromBody] DepartmentGroup departmentGroup)
        {
            if (departmentGroup == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = "Invalid Department Group data",
                    Data = null
                });
            }

            try
            {
                var result = await _departmentService.UpdateDepartmentGroup(departmentGroup);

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

        [HttpDelete("DepartmentGroup/{DepartmentGroupId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> DeleteDepartmentGroup(int DepartmentGroupId,long LoginUserId, int MenuId)
        {
            try
            {
                var result = await _departmentService.DeleteDepartmentGroup(DepartmentGroupId, LoginUserId, MenuId);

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

        [HttpGet("DepartmentGroup/GetDepartmentGroupById/{DepartmentGroupId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> GetDepartmentGroupById(int DepartmentGroupId, long LoginUserId, int MenuId)
        {
            try
            {
                var result = await _departmentService.GetDepartmentGroupById(DepartmentGroupId, LoginUserId, MenuId);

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
        #endregion
    }
}
