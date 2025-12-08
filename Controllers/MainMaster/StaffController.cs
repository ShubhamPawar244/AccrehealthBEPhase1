using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using SQLitePCL;
using System;
using System.Collections.Generic;
using System.Diagnostics;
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
    //[Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class StaffController : ControllerBase
    {
        private readonly IStaffService _staffService;
        protected IErrorLogService _errorLogService;
        private readonly AppDbContext _context;
        private readonly IEventLogService _eventLogService;
        public StaffController(AppDbContext context, IStaffService staffService, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _staffService = staffService;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
        }

        #region Staff Master
        [HttpGet("PageLoadData/{MenuId}/{LoginUserId}/{HeaderFacilityId}")]
        public async Task<IActionResult> PageLoadData(long MenuId, long LoginUserId, int HeaderFacilityId)
        {
            try
            {
                var result = await _staffService.PageLoadData(MenuId, LoginUserId, HeaderFacilityId);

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

        [HttpPost("GetAllStaff")]
        public async Task<IActionResult> GetAllStaff([FromBody] StaffListParams staffListParams)
        {
            try
            {
                //  var username = User.Claims.FirstOrDefault(c => c.Type == "UserName")?.Value;
                var result = await _staffService.GetAllStaff(staffListParams);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(staffListParams.ModuleId, staffListParams.MenuId, "GetAllStaff", ex.Message, ex.StackTrace, staffListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateStaff([FromBody] UserMaster userMaster)
        {
            if (userMaster == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = "Invalid Staff data",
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
                var result = await _staffService.CreateStaff(userMaster);

                if (result.Status == Status.Failure)
                {
                    return BadRequest(result);
                }
                if (result.Status == Status.Success && result.Data == null)
                {
                    return CreatedAtAction(nameof(CreateStaff), new { UserId = "" }, result);
                }
                return CreatedAtAction(nameof(CreateStaff), new { UserId = ((UserMaster)result.Data).UserId }, result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(userMaster.ModuleId, userMaster.MenuId, "CreateStaff", ex.Message, ex.StackTrace, userMaster.LoginUserId);
                return StatusCode(500, new Result { Status = Status.Failure, Message = ex.Message, Data = null });
            }
        }

        [HttpPut]
        public async Task<IActionResult> UpdateStaff([FromBody] UserMaster userMaster)
        {
            if (userMaster == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = "Invalid User data",
                    Data = null
                });
            }

            try
            {
                var result = await _staffService.UpdateStaff(userMaster);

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

        [HttpDelete("{UserId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> DeleteStaff(long UserId, long LoginUserId, int MenuId)
        {
            try
            {
                var result = await _staffService.DeleteStaff(UserId, LoginUserId, MenuId);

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

        [HttpGet("GetStaffById/{UserId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> GetStaffById(long UserId, long LoginUserId, int MenuId)
        {
            try
            {
                var result = await _staffService.GetStaffById(UserId, LoginUserId, MenuId);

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
                var (success, users, errorMessage) = await _staffService.ImportExcelData(file);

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
                return StatusCode(500,Message.ProcessingError);
            }
        }

        [HttpPost("DownloadData/{DownloadType}")]
        public async Task<IActionResult> DownloadData([FromBody] StaffListParams staffListParams, string DownloadType)
        {
            try
            {
                DownloadType = DownloadType==null ? "Excel" : DownloadType;
                var result = await _staffService.DownloadData(staffListParams, DownloadType);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                // Convert the byte array to FileResult
                var fileData = (dynamic)result.Data;
                var fileBytes = (byte[])fileData.fileBytes;
                var mimeType = (string)fileData.mimeType;
                var fileExtension = (string)fileData.fileExtension;
                string fileName = await _context.Menu.Where(x => x.MenuId == staffListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync() + $".{fileExtension}";
                return File(fileBytes, mimeType, fileName);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(staffListParams.ModuleId, staffListParams.MenuId, "DownloadData", ex.Message, ex.StackTrace, staffListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpGet("GetStaffUnlockList/{MenudId}/{LoginUserId}")]
        public async Task<IActionResult> GetStaffUnlockList(long MenudId, long LoginUserId)
        {
            try
            {
                var result = await _staffService.GetStaffUnlockList(MenudId, LoginUserId);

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


        [HttpPut("UnlockStaff")]
        public async Task<IActionResult> UnlockStaff([FromBody] UserUnlockList userUnlockList)
        {
            if (userUnlockList == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = "Invalid User data",
                    Data = null
                });
            }

            try
            {
                var result = await _staffService.UnlockStaff(userUnlockList);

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
        #endregion

        #region Staff Master Sub Master
        #region Employment Type
        [HttpPost("StaffMasterSubMaster/GetAllEmploymentTypes")]
        public async Task<IActionResult> GetAllEmploymentTypes([FromBody] EmploymentTypeListParams employmentTypeListParams)
        {
            try
            {
                var result = await _staffService.GetAllEmploymentTypes(employmentTypeListParams);
                await _eventLogService.LogEventAsync(employmentTypeListParams.HeaderFacilityId, "",employmentTypeListParams.ModuleId, employmentTypeListParams.MenuId, "SearchAllEmploymentTypes", $"Searched for All Employment Type", employmentTypeListParams.LoginUserId);
                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(employmentTypeListParams.ModuleId, employmentTypeListParams.MenuId, "GetAllEmploymentType", ex.Message, ex.StackTrace, employmentTypeListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("StaffMasterSubMaster/GetAllEmploymentTypesSearch")]
        public async Task<IActionResult> GetAllEmploymentTypesSearch([FromBody] EmploymentTypeListParams employmentTypeListParams)
        {
            try
            {
                var result = await _staffService.GetAllEmploymentTypesSearch(employmentTypeListParams);
                await _eventLogService.LogEventAsync(employmentTypeListParams.HeaderFacilityId, "", employmentTypeListParams.ModuleId, employmentTypeListParams.MenuId, "GetAllEmploymentTypesSearch", $"Searched for All Employment Type", employmentTypeListParams.LoginUserId);
                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(employmentTypeListParams.ModuleId, employmentTypeListParams.MenuId, "GetAllEmploymentTypesSearch", ex.Message, ex.StackTrace, employmentTypeListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }


        [HttpPost("StaffMasterSubMaster/CreateEmploymentType")]
        public async Task<IActionResult> CreateEmploymentType([FromBody] MM_EmploymentType employmentType)
        {
            if (employmentType == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = "Invalid Employment Type data",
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
                var result = await _staffService.CreateEmploymentType(employmentType);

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

        [HttpPut("StaffMasterSubMaster/UpdateEmploymentType")]
        public async Task<IActionResult> UpdateEmploymentType([FromBody] MM_EmploymentType employmentType)
        {
            if (employmentType == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = "Invalid Employment Type data",
                    Data = null
                });
            }

            try
            {
                var result = await _staffService.UpdateEmploymentType(employmentType);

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

        [HttpDelete("StaffMasterSubMaster/EmploymentType/{EmploymentTypeId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> DeleteEmploymentType(int EmploymentTypeId, long LoginUserId, int MenuId)
        {
            try
            {
                var result = await _staffService.DeleteEmploymentType(EmploymentTypeId, LoginUserId, MenuId);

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

        [HttpGet("StaffMasterSubMaster/GetEmploymentTypeById/{EmploymentTypeId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> GetEmploymentTypeById(int EmploymentTypeId, long LoginUserId, int MenuId)
        {
            try
            {
                var result = await _staffService.GetEmploymentTypeById(EmploymentTypeId, LoginUserId, MenuId);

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
        #region Staff Category
        [HttpPost("StaffMasterSubMaster/GetAllStaffCategory")]
        public async Task<IActionResult> GetAllStaffCategory([FromBody] StaffCategoryListParams staffCategoryListParams)
        {
            try
            {
                var result = await _staffService.GetAllStaffCategorys(staffCategoryListParams);
                await _eventLogService.LogEventAsync(0, "",1, 1, "SearchAllStaffCategory", $"Searched for All Staff Category", 0);
                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(staffCategoryListParams.ModuleId, staffCategoryListParams.MenuId, "GetAllStaffCategory", ex.Message, ex.StackTrace, staffCategoryListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("StaffMasterSubMaster/GetAllStaffCategorySearch")]
        public async Task<IActionResult> GetAllStaffCategorySearch([FromBody] StaffCategoryListParams staffCategoryListParams)
        {
            try
            {
                var result = await _staffService.GetAllStaffCategorySearch(staffCategoryListParams);
                await _eventLogService.LogEventAsync(0, "", 1, 1, "GetAllStaffCategorySearch", $"Searched Staff Category by keyword", 0);
                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(staffCategoryListParams.ModuleId, staffCategoryListParams.MenuId, "GetAllStaffCategorySearch", ex.Message, ex.StackTrace, staffCategoryListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("StaffMasterSubMaster/CreateStaffCategory")]
        public async Task<IActionResult> CreateStaffCategory([FromBody] StaffCategory staffCategory)
        {
            if (staffCategory == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = "Invalid Staff Category data",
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
                var result = await _staffService.CreateStaffCategory(staffCategory);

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

        [HttpPut("StaffMasterSubMaster/UpdateStaffCategory")]
        public async Task<IActionResult> UpdateStaffCategory([FromBody] StaffCategory staffCategory)
        {
            if (staffCategory == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = "Invalid Staff Category data",
                    Data = null
                });
            }

            try
            {
                var result = await _staffService.UpdateStaffCategory(staffCategory);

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

        [HttpDelete("StaffMasterSubMaster/StaffCategory/{StaffCategoryId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> DeleteStaffCategory(int StaffCategoryId, long LoginUserId, int MenuId)
        {
            try
            {
                var result = await _staffService.DeleteStaffCategory(StaffCategoryId, LoginUserId, MenuId);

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

        [HttpGet("StaffMasterSubMaster/GetStaffCategoryById/{StaffCategoryId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> GetStaffCategoryById(int StaffCategoryId, long LoginUserId, int MenuId)
        {
            try
            {
                var result = await _staffService.GetStaffCategoryById(StaffCategoryId, LoginUserId, MenuId);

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
        #region Physician Level
        [HttpPost("StaffMasterSubMaster/GetAllPhysicianLevel")]
        public async Task<IActionResult> GetAllPhysicianLevel([FromBody] PhysicianLevelListParams physicianLevelListParams)
        {
            try
            {
                var result = await _staffService.GetAllPhysicianLevels(physicianLevelListParams);
                await _eventLogService.LogEventAsync(0, "",1, 1, "SearchAllPhysicianLevel", $"Searched for All Physician Level", 0);
                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(physicianLevelListParams.ModuleId, physicianLevelListParams.MenuId, "GetAllPhysicianLevel", ex.Message, ex.StackTrace, physicianLevelListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("StaffMasterSubMaster/GetAllPhysicianLevelSearch")]
        public async Task<IActionResult> GetAllPhysicianLevelSearch([FromBody] PhysicianLevelListParams physicianLevelListParams)
        {
            try
            {
                var result = await _staffService.GetAllPhysicianLevelSearch(physicianLevelListParams);
                await _eventLogService.LogEventAsync(0, "", 1, 1, "GetAllPhysicianLevelSearch", $"Searched Physician Level by keyword", 0);
                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(physicianLevelListParams.ModuleId, physicianLevelListParams.MenuId, "GetAllPhysicianLevelSearch", ex.Message, ex.StackTrace, physicianLevelListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }


        [HttpPost("StaffMasterSubMaster/CreatePhysicianLevel")]
        public async Task<IActionResult> CreatePhysicianLevel([FromBody] MM_PhysicianLevel physicianLevel)
        {
            if (physicianLevel == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = "Invalid Physician Level data",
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
                var result = await _staffService.CreatePhysicianLevel(physicianLevel);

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

        [HttpPut("StaffMasterSubMaster/UpdatePhysicianLevel")]
        public async Task<IActionResult> UpdatePhysicianLevel([FromBody] MM_PhysicianLevel physicianLevel)
        {
            if (physicianLevel == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = "Invalid Physician Level data",
                    Data = null
                });
            }

            try
            {
                var result = await _staffService.UpdatePhysicianLevel(physicianLevel);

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

        [HttpDelete("StaffMasterSubMaster/PhysicianLevel/{PhysicianLevelId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> DeletePhysicianLevel(int PhysicianLevelId, long LoginUserId, int MenuId)
        {
            try
            {
                var result = await _staffService.DeletePhysicianLevel(PhysicianLevelId, LoginUserId, MenuId);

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

        [HttpGet("StaffMasterSubMaster/GetPhysicianLevelById/{PhysicianLevelId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> GetPhysicianLevelById(int PhysicianLevelId, long LoginUserId, int MenuId)
        {
            try
            {
                var result = await _staffService.GetPhysicianLevelById(PhysicianLevelId, LoginUserId, MenuId);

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
        #region Employment Sub Type
        [HttpPost("StaffMasterSubMaster/GetAllEmployeeSubTypes")]
        public async Task<IActionResult> GetAllEmployeeSubTypes([FromBody] EmployeeSubTypeListParams employeeSubTypeListParams)
        {
            try
            {
                var result = await _staffService.GetAllEmployeeSubTypes(employeeSubTypeListParams);
                await _eventLogService.LogEventAsync(0, "",1, 1, "SearchAllEmployeeSubTypes", $"Searched for All Employment Type", 0);
                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(employeeSubTypeListParams.ModuleId, employeeSubTypeListParams.MenuId, "GetAllEmployeeSubType", ex.Message, ex.StackTrace, employeeSubTypeListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }
        [HttpPost("StaffMasterSubMaster/GetAllEmployeeSubTypesSearch")]
        public async Task<IActionResult> GetAllEmployeeSubTypesSearch([FromBody] EmployeeSubTypeListParams employeeSubTypeListParams)
        {
            try
            {
                var result = await _staffService.GetAllEmployeeSubTypesSearch(employeeSubTypeListParams);
                await _eventLogService.LogEventAsync(0, "",1, 1, "GetAllEmployeeSubTypesSearch", $"Searched Employment Type by keyword", 0);
                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(employeeSubTypeListParams.ModuleId, employeeSubTypeListParams.MenuId, "GetAllEmployeeSubTypesSearch", ex.Message, ex.StackTrace, employeeSubTypeListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("StaffMasterSubMaster/CreateEmployeeSubType")]
        public async Task<IActionResult> CreateEmployeeSubType([FromBody] MM_EmployeeSubType employeeSubType)
        {
            if (employeeSubType == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = "Invalid Employment Type data",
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
                var result = await _staffService.CreateEmployeeSubType(employeeSubType);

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

        [HttpPut("StaffMasterSubMaster/UpdateEmployeeSubType")]
        public async Task<IActionResult> UpdateEmployeeSubType([FromBody] MM_EmployeeSubType employeeSubType)
        {
            if (employeeSubType == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = "Invalid Employment Type data",
                    Data = null
                });
            }

            try
            {
                var result = await _staffService.UpdateEmployeeSubType(employeeSubType);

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

        [HttpDelete("StaffMasterSubMaster/EmployeeSubType/{EmployeeSubTypeId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> DeleteEmployeeSubType(int EmployeeSubTypeId, long LoginUserId, int MenuId)
        {
            try
            {
                var result = await _staffService.DeleteEmployeeSubType(EmployeeSubTypeId, LoginUserId, MenuId);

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

        [HttpGet("StaffMasterSubMaster/GetEmployeeSubTypeById/{EmployeeSubTypeId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> GetEmployeeSubTypeById(int EmployeeSubTypeId, long LoginUserId, int MenuId)
        {
            try
            {
                var result = await _staffService.GetEmployeeSubTypeById(EmployeeSubTypeId, LoginUserId, MenuId);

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
        #endregion

        #region Search Keyword
        [HttpPost("GetPasswordMgmtStaffSearch")]
        public async Task<IActionResult> GetPasswordMgmtStaffSearch([FromBody] SearchStaffListParams staffListParams)
        {
            try
            {
                //  var username = User.Claims.FirstOrDefault(c => c.Type == "UserName")?.Value;
                var result = await _staffService.GetPasswordMgmtStaffSearch(staffListParams);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(staffListParams.ModuleId, staffListParams.MenuId, "GetPasswordMgmtStaffSearch", ex.Message, ex.StackTrace, staffListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }
        [HttpPost("GetNotificationStaffSearch")]
        public async Task<IActionResult> GetNotificationStaffSearch([FromBody] SearchStaffListParams staffListParams)
        {
            try
            {
                //  var username = User.Claims.FirstOrDefault(c => c.Type == "UserName")?.Value;
                var result = await _staffService.GetNotificationStaffSearch(staffListParams);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(staffListParams.ModuleId, staffListParams.MenuId, "GetNotificationStaffSearch", ex.Message, ex.StackTrace, staffListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }
         
        [HttpPost("GetUserAssignmentStaffSearch")]
        public async Task<IActionResult> GetUserAssignmentStaffSearch([FromBody] SearchStaffListParams staffListParams)
        {
            try
            {
                //  var username = User.Claims.FirstOrDefault(c => c.Type == "UserName")?.Value;
                var result = await _staffService.GetUserAssignmentStaffSearch(staffListParams);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(staffListParams.ModuleId, staffListParams.MenuId, "GetUserAssignmentStaffSearch", ex.Message, ex.StackTrace, staffListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }
        [HttpPost("GetReportGeneratorStaffSearch")]
        public async Task<IActionResult> GetReportGeneratorStaffSearch([FromBody] SearchStaffListParams staffListParams)
        {
            try
            {
                //  var username = User.Claims.FirstOrDefault(c => c.Type == "UserName")?.Value;
                var result = await _staffService.GetReportGeneratorStaffSearch(staffListParams);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(staffListParams.ModuleId, staffListParams.MenuId, "GetReportGeneratorStaffSearch", ex.Message, ex.StackTrace, staffListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        #endregion

        #region Merge User
        [HttpPost("MergeUser")]
        public async Task<IActionResult> MergeUser([FromBody] MergeUserSave mergeUserSave)
        {
            try
            {
                var result = await _staffService.MergeUser(mergeUserSave);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(mergeUserSave.ModuleId, mergeUserSave.MenuId, "Merge User", ex.Message, ex.StackTrace, mergeUserSave.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }
        #endregion
    }
}
