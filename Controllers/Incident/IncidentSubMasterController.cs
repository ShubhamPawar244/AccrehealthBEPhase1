using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.Incident;
using WebAPI.Models.MainMaster;
using WebAPI.Services.Contracts.Common;
using WebAPI.Services.Contracts.Incident;
using WebAPI.Services.Implementation.Incident;

namespace WebAPI.Controllers.Incident
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class IncidentSubMasterController : ControllerBase
    {
        private readonly IIncidentSubMasterService _incidentSubMasterService;
        protected IErrorLogService _errorLogService;
        private readonly AppDbContext _context;

        public IncidentSubMasterController(AppDbContext context, IErrorLogService errorLogService, IIncidentSubMasterService incidentSubMasterService)
        {
            _incidentSubMasterService = incidentSubMasterService;
            _errorLogService = errorLogService;
            _context = context;
        }

        #region common
        [HttpGet("PageLoadData/{MenuId}/{LoginUserId}/{HeaderFacilityId}")]
        public async Task<IActionResult> PageLoadData(long MenuId, long LoginUserId, int HeaderFacilityId)
        {
            try
            {
                var result = await _incidentSubMasterService.PageLoadData(MenuId, LoginUserId, HeaderFacilityId);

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

        #region Reference Number
        [HttpPost("GetAllIncidentReferenceNumber")]
        public async Task<IActionResult> GetAllIncidentReferenceNumber([FromBody] IncidentRefNoParams incidentSubMasterParams)
        {
            try
            {
                var result = await _incidentSubMasterService.GetAllIncidentReferenceNumber(incidentSubMasterParams);

                if (result.Status == Status.Failure)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentSubMasterParams.ModuleId, incidentSubMasterParams.MenuId, "GetAllIncidentReferenceNumber - Controller", ex.Message, ex.StackTrace, incidentSubMasterParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = null
                });
            }
        }

        [HttpGet("GetIncidentReferenceNumberById/{IncidentReferenceId}/{LoginUserId}")]
        public async Task<IActionResult> GetIncidentReferenceNumberById(int IncidentReferenceId, long LoginUserId, int MenuId)
        {
            try
            {
                var result = await _incidentSubMasterService.GetIncidentReferenceNumberById(IncidentReferenceId, LoginUserId, MenuId);

                if (result.Status == Status.Failure && result.Data == null)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new Result { Data = null, Status = Status.Failure, Message = Message.Failure });
            }
        }


        [HttpPost("CreateIncidentReferenceNumber")]
        public async Task<IActionResult> CreateIncidentReferenceNumber([FromBody] IM_IncidentReferenceNo incidentReferenceNo)
        {
            if (incidentReferenceNo == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Success,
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
                var result = await _incidentSubMasterService.CreateIncidentReferenceNumber(incidentReferenceNo);
                if (result.Status == Status.Failure)
                {
                    return BadRequest(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentReferenceNo.ModuleId, incidentReferenceNo.MenuId, "CreateIncidentReferenceNo - Controller", ex.Message, ex.StackTrace, incidentReferenceNo.LoginUserId);
                return StatusCode(500, new Result { Status = Status.Failure, Message = Message.Failure, Data = null });
            }
        }

        [HttpPut("UpdateIncidentReferenceNumber")]
        public async Task<IActionResult> UpdateIncidentReferenceNumber([FromBody] IM_IncidentReferenceNo incidentReferenceNo)
        {
            if (incidentReferenceNo == null)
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
                var result = await _incidentSubMasterService.UpdateIncidentReferenceNumber(incidentReferenceNo);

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


        [HttpDelete("DeleteIncidentReferenceNumber/{IncidentReferenceId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> DeleteIncidentReferenceNumber(int IncidentReferenceId, long LoginUserId, int MenuId)
        {
            try
            {
                var result = await _incidentSubMasterService.DeleteIncidentReferenceNumber(IncidentReferenceId, LoginUserId, MenuId);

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
                    Message = Message.Failure,
                    Data = null
                });
            }
        }

        #endregion

        #region Incident Type
        [HttpPost("GetAllIncidentType")]
        public async Task<IActionResult> GetAllIncidentType([FromBody] IncidentTypeParams incidentTypeParams)
        {
            try
            {
                var result = await _incidentSubMasterService.GetAllIncidentType(incidentTypeParams);

                if (result.Status == Status.Failure)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentTypeParams.ModuleId, incidentTypeParams.MenuId, "GetAllIncidentType - Controller", ex.Message, ex.StackTrace, incidentTypeParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = null
                });
            }
        }

        [HttpGet("GetIncidentTypeById/{IncidentTypeId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> GetIncidentTypeById(int IncidentTypeId, long LoginUserId, int MenuId)
        {
            try
            {
                var result = await _incidentSubMasterService.GetIncidentTypeById(IncidentTypeId, LoginUserId, MenuId);

                if (result.Status == Status.Failure && result.Data == null)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new Result { Data = null, Status = Status.Failure, Message = Message.Failure });
            }
        }

        [HttpPost("CreateIncidentType")]
        public async Task<IActionResult> CreateIncidentType([FromBody] IncidentType incidentType)
        {
            if (incidentType == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Success,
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
                var result = await _incidentSubMasterService.CreateIncidentType(incidentType);
                if (result.Status == Status.Failure)
                {
                    return BadRequest(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentType.ModuleId, incidentType.MenuId, "CreateIncidentType - Controller", ex.Message, ex.StackTrace, incidentType.LoginUserId);
                return StatusCode(500, new Result { Status = Status.Failure, Message = Message.Failure, Data = null });
            }
        }

        [HttpPut("UpdateIncidentType")]
        public async Task<IActionResult> UpdateIncidentType([FromBody] IncidentType incidentType)
        {
            if (incidentType == null)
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
                var result = await _incidentSubMasterService.UpdateIncidentType(incidentType);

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

        [HttpDelete("DeleteIncidentType/{IncidentTypeId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> DeleteIncidentType(int IncidentTypeId, long LoginUserId, int MenuId)
        {
            try
            {
                var result = await _incidentSubMasterService.DeleteIncidentType(IncidentTypeId, LoginUserId, MenuId);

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
                    Message = Message.Failure,
                    Data = null
                });
            }
        }
       
        [HttpPut("ReorderIncidentType")]
        public async Task<IActionResult> ReorderIncidentType([FromBody] List<IncidentType> incidentTypes)
        {
            if (incidentTypes == null)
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
                var result = await _incidentSubMasterService.ReorderIncidentType(incidentTypes);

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
        public async Task<IActionResult> DownloadData([FromBody] IncidentTypeParams incidentTypeParams, string DownloadType)
        {
            try
            {
                DownloadType = DownloadType == null ? "pdf" : DownloadType;
                var result = await _incidentSubMasterService.DownloadData(incidentTypeParams, DownloadType);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                // Convert the byte array to FileResult
                var fileData = (dynamic)result.Data;
                var fileBytes = (byte[])fileData.fileBytes;
                var mimeType = (string)fileData.mimeType;
                var fileExtension = (string)fileData.fileExtension;
                string fileName = await _context.Menu.Where(x => x.MenuId == incidentTypeParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync() + $".{fileExtension}";
                return File(fileBytes, mimeType, fileName);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentTypeParams.ModuleId, incidentTypeParams.MenuId, "DownloadData", ex.Message, ex.StackTrace, incidentTypeParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = null
                });
            }
        }

        #endregion

        #region Harm Level
        [HttpPost("GetAllHarmLevel")]
        public async Task<IActionResult> GetAllHarmLevel([FromBody] HarmLevelParams harmLevelParams)
        {
            try
            {
                var result = await _incidentSubMasterService.GetAllHarmLevel(harmLevelParams);

                if (result.Status == Status.Failure)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(harmLevelParams.ModuleId, harmLevelParams.MenuId, "GetAllHarmLevel - Controller", ex.Message, ex.StackTrace, harmLevelParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = null
                });
            }
        }

        [HttpGet("GetIncidentHarmLevelById/{IncidentHarmLevelId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> GetIncidentHarmLevelById(int IncidentHarmLevelId, long LoginUserId, int MenuId)
        {
            try
            {
                var result = await _incidentSubMasterService.GetIncidentHarmLevelById(IncidentHarmLevelId, LoginUserId, MenuId);

                if (result.Status == Status.Failure && result.Data == null)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new Result { Data = null, Status = Status.Failure, Message = Message.Failure });
            }
        }

        [HttpPost("CreateIncidentHarmLevel")]
        public async Task<IActionResult> CreateIncidentHarmLevel([FromBody] IM_IncidentHarmLevel incidentHarmLevel)
        {
            if (incidentHarmLevel == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Success,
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
                var result = await _incidentSubMasterService.CreateIncidentHarmLevel(incidentHarmLevel);
                if (result.Status == Status.Failure)
                {
                    return BadRequest(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentHarmLevel.ModuleId, incidentHarmLevel.MenuId, "CreateHarmLevel - Controller", ex.Message, ex.StackTrace, incidentHarmLevel.LoginUserId);
                return StatusCode(500, new Result { Status = Status.Failure, Message = Message.Failure, Data = null });
            }
        }

        [HttpPut("UpdateIncidentHarmLevel")]
        public async Task<IActionResult> UpdateIncidentHarmLevel([FromBody] IM_IncidentHarmLevel incidentHarmLevel)
        {
            if (incidentHarmLevel == null)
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
                var result = await _incidentSubMasterService.UpdateIncidentHarmLevel(incidentHarmLevel);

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

        [HttpDelete("DeleteIncidentHarmLevel/{IncidentHarmLevelId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> DeleteIncidentHarmLevel(int IncidentHarmLevelId, long LoginUserId, int MenuId)
        {
            try
            {
                var result = await _incidentSubMasterService.DeleteIncidentHarmLevel(IncidentHarmLevelId, LoginUserId, MenuId);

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
                    Message = Message.Failure,
                    Data = null
                });
            }
        }

        [HttpPut("ReorderIncidentHarmLevel")]
        public async Task<IActionResult> ReorderIncidentHarmLevel([FromBody] List<IM_IncidentHarmLevel> incidentHarmLevels)
        {
            if (incidentHarmLevels == null)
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
                var result = await _incidentSubMasterService.ReorderIncidentHarmLevel(incidentHarmLevels);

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

        [HttpPost("HarmlevelDownloadData/{DownloadType}")]
        public async Task<IActionResult> HarmlevelDownloadData([FromBody] HarmLevelParams harmLevelParams, string DownloadType)
        {
            try
            {
                DownloadType = DownloadType == null ? "pdf" : DownloadType;
                var result = await _incidentSubMasterService.HarmLevelDownloadData(harmLevelParams, DownloadType);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                // Convert the byte array to FileResult
                var fileData = (dynamic)result.Data;
                var fileBytes = (byte[])fileData.fileBytes;
                var mimeType = (string)fileData.mimeType;
                var fileExtension = (string)fileData.fileExtension;
                string fileName = await _context.Menu.Where(x => x.MenuId == harmLevelParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync() + $".{fileExtension}";
                return File(fileBytes, mimeType, fileName);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(harmLevelParams.ModuleId, harmLevelParams.MenuId, "DownloadData", ex.Message, ex.StackTrace, harmLevelParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = null
                });
            }
        }

        #endregion

        #region Medication Harm Level
        [HttpPost("GetAllMedicationHarmLevel")]
        public async Task<IActionResult> GetAllMedicationHarmLevel([FromBody] MedicationHarmLevelParams harmLevelParams)
        {
            try
            {
                var result = await _incidentSubMasterService.GetAllMedicationHarmLevel(harmLevelParams);

                if (result.Status == Status.Failure)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(harmLevelParams.ModuleId, harmLevelParams.MenuId, "GetAllMedicationHarmLevel - Controller", ex.Message, ex.StackTrace, harmLevelParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = null
                });
            }
        }

        [HttpGet("GetIncidentMedicationHarmLevelById/{IncidentMedicationHarmId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> GetIncidentMedicationHarmLevelById(int IncidentMedicationHarmId, long LoginUserId, int MenuId)
        {
            try
            {
                var result = await _incidentSubMasterService.GetIncidentMedicationHarmLevelById(IncidentMedicationHarmId, LoginUserId, MenuId);

                if (result.Status == Status.Failure && result.Data == null)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new Result { Data = null, Status = Status.Failure, Message = Message.Failure });
            }
        }

        [HttpPost("CreateIncidentMedicationHarmLevel")]
        public async Task<IActionResult> CreateIncidentMedicationHarmLevel([FromBody] IM_IncidentMedicationHarmLevel incidentMedicationHarmLevel)
        {
            if (incidentMedicationHarmLevel == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Success,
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
                var result = await _incidentSubMasterService.CreateIncidentMedicationHarmLevel(incidentMedicationHarmLevel);
                if (result.Status == Status.Failure)
                {
                    return BadRequest(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentMedicationHarmLevel.ModuleId, incidentMedicationHarmLevel.MenuId, "CreateMedicationHarmLevel - Controller", ex.Message, ex.StackTrace, incidentMedicationHarmLevel.LoginUserId);
                return StatusCode(500, new Result { Status = Status.Failure, Message = Message.Failure, Data = null });
            }
        }

        [HttpPut("UpdateIncidentMedicationHarmLevel")]
        public async Task<IActionResult> UpdateIncidentMedicationHarmLevel([FromBody] IM_IncidentMedicationHarmLevel incidentMedicationHarmLevel)
        {
            if (incidentMedicationHarmLevel == null)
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
                var result = await _incidentSubMasterService.UpdateIncidentMedicationHarmLevel(incidentMedicationHarmLevel);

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

        [HttpDelete("DeleteIncidentMedicationHarmLevel/{IncidentMedicationHarmId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> DeleteIncidentMedicationHarmLevel(int IncidentMedicationHarmId, long LoginUserId, int MenuId)
        {
            try
            {
                var result = await _incidentSubMasterService.DeleteIncidentMedicationHarmLevel(IncidentMedicationHarmId, LoginUserId, MenuId);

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
                    Message = Message.Failure,
                    Data = null
                });
            }
        }

        [HttpPut("ReorderIncidentMedicationHarmLevel")]
        public async Task<IActionResult> ReorderIncidentMedicationHarmLevel([FromBody] List<IM_IncidentMedicationHarmLevel> incidentMedicationHarmLevels)
        {
            if (incidentMedicationHarmLevels == null)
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
                var result = await _incidentSubMasterService.ReorderIncidentMedicationHarmLevel(incidentMedicationHarmLevels);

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

        [HttpPost("MedicationHarmlevelDownloadData/{DownloadType}")]
        public async Task<IActionResult> MedicationHarmlevelDownloadData([FromBody] MedicationHarmLevelParams medicationHarmLevelParams, string DownloadType)
        {
            try
            {
                DownloadType = DownloadType == null ? "pdf" : DownloadType;
                var result = await _incidentSubMasterService.MedicationHarmlevelDownloadData(medicationHarmLevelParams, DownloadType);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                // Convert the byte array to FileResult
                var fileData = (dynamic)result.Data;
                var fileBytes = (byte[])fileData.fileBytes;
                var mimeType = (string)fileData.mimeType;
                var fileExtension = (string)fileData.fileExtension;
                string fileName = await _context.Menu.Where(x => x.MenuId == medicationHarmLevelParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync() + $".{fileExtension}";
                return File(fileBytes, mimeType, fileName);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(medicationHarmLevelParams.ModuleId, medicationHarmLevelParams.MenuId, "DownloadData", ex.Message, ex.StackTrace, medicationHarmLevelParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = null
                });
            }
        }

        #endregion

        #region Contributing Main Factor
        [HttpPost("GetAllContributingMainFactor")]
        public async Task<IActionResult> GetAllContributingMainFactor([FromBody] MainFactorParams mainFactorParams)
        {
            try
            {
                var result = await _incidentSubMasterService.GetAllContributingMainFactor(mainFactorParams);

                if (result.Status == Status.Failure)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(mainFactorParams.ModuleId, mainFactorParams.MenuId, "GetAllMainFactorParams - Controller", ex.Message, ex.StackTrace, mainFactorParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = null
                });
            }
        }
        [HttpPost("GetAllMainFactor")]
        public async Task<IActionResult> GetAllMainFactor([FromBody] MainFactorParams mainFactorParams)
        {
            try
            {
                var result = await _incidentSubMasterService.GetAllMainFactor(mainFactorParams);

                if (result.Status == Status.Failure)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(mainFactorParams.ModuleId, mainFactorParams.MenuId, "GetAllMainFactor - Controller", ex.Message, ex.StackTrace, mainFactorParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = null
                });
            }
        }

        [HttpGet("GetContributingMainFactorById/{MainFactorId}/{LoginUserId}")]
        public async Task<IActionResult> GetContributingMainFactorById(int MainFactorId, long LoginUserId, int MenuId)
        {
            try
            {
                var result = await _incidentSubMasterService.GetContributingMainFactorById(MainFactorId, LoginUserId, MenuId);

                if (result.Status == Status.Failure && result.Data == null)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new Result { Data = null, Status = Status.Failure, Message = Message.Failure });
            }
        }


        [HttpPost("CreateContributingMainFactor")]
        public async Task<IActionResult> CreateContributingMainFactor([FromBody] IM_ContributingFactor contributingFactor)
        {
            if (contributingFactor == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Success,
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
                var result = await _incidentSubMasterService.CreateContributingMainFactor(contributingFactor);
                if (result.Status == Status.Failure)
                {
                    return BadRequest(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(contributingFactor.ModuleId, contributingFactor.MenuId, "CreateMainFactor - Controller", ex.Message, ex.StackTrace, contributingFactor.LoginUserId);
                return StatusCode(500, new Result { Status = Status.Failure, Message = Message.Failure, Data = null });
            }
        }

        [HttpPut("UpdateContributingMainFactor")]
        public async Task<IActionResult> UpdateContributingMainFactor([FromBody] IM_ContributingFactor contributingFactor)
        {
            if (contributingFactor == null)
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
                var result = await _incidentSubMasterService.UpdateContributingMainFactor(contributingFactor);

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


        [HttpDelete("DeleteContributingMainFactor/{MainFactorId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> DeleteContributingMainFactor(int MainFactorId, long LoginUserId, int MenuId)
        {
            try
            {
                var result = await _incidentSubMasterService.DeleteContributingMainFactor(MainFactorId, LoginUserId, MenuId);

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
                    Message = Message.Failure,
                    Data = null
                });
            }
        }

        [HttpPost("MainFactorDownloadData/{DownloadType}")]
        public async Task<IActionResult> MainFactorDownloadData([FromBody] MainFactorParams mainFactorParams, string DownloadType)
        {
            try
            {
                DownloadType = DownloadType == null ? "pdf" : DownloadType;
                var result = await _incidentSubMasterService.MainFactorDownloadData(mainFactorParams, DownloadType);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                // Convert the byte array to FileResult
                var fileData = (dynamic)result.Data;
                var fileBytes = (byte[])fileData.fileBytes;
                var mimeType = (string)fileData.mimeType;
                var fileExtension = (string)fileData.fileExtension;
                string fileName = await _context.Menu.Where(x => x.MenuId == mainFactorParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync() + $".{fileExtension}";
                return File(fileBytes, mimeType, fileName);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(mainFactorParams.ModuleId, mainFactorParams.MenuId, "DownloadData", ex.Message, ex.StackTrace, mainFactorParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = null
                });
            }
        }

        [HttpPut("ReorderContributingMainFactor")]
        public async Task<IActionResult> ReorderContributingMainFactor([FromBody] List<IM_ContributingFactor> contributingFactors)
        {
            if (contributingFactors == null)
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
                var result = await _incidentSubMasterService.ReorderContributingMainFactor(contributingFactors);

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


        #endregion

        #region Contributing Sub Factor
        [HttpPost("GetAllContributingSubFactor")]
        public async Task<IActionResult> GetAllContributingSubFactor([FromBody] SubFactorParams subFactorParams)
        {
            try
            {
                var result = await _incidentSubMasterService.GetAllContributingSubFactor(subFactorParams);

                if (result.Status == Status.Failure)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(subFactorParams.ModuleId, subFactorParams.MenuId, "GetAllSubFactor - Controller", ex.Message, ex.StackTrace, subFactorParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = null
                });
            }
        }

        [HttpGet("GetContributingSubFactorById/{SubFactorId}/{LoginUserId}")]
        public async Task<IActionResult> GetContributingSubFactorById(int SubFactorId, long LoginUserId, int MenuId)
        {
            try
            {
                var result = await _incidentSubMasterService.GetContributingSubFactorById(SubFactorId, LoginUserId, MenuId);

                if (result.Status == Status.Failure && result.Data == null)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new Result { Data = null, Status = Status.Failure, Message = Message.Failure });
            }
        }

        [HttpPost("CreateContributingSubFactor")]
        public async Task<IActionResult> CreateContributingSubFactor([FromBody] IM_ContributingSubFactor contributingSubFactor)
        {
            if (contributingSubFactor == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Success,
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
                var result = await _incidentSubMasterService.CreateContributingSubFactor(contributingSubFactor);
                if (result.Status == Status.Failure)
                {
                    return BadRequest(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(contributingSubFactor.ModuleId, contributingSubFactor.MenuId, "CreateSubFactor - Controller", ex.Message, ex.StackTrace, contributingSubFactor.LoginUserId);
                return StatusCode(500, new Result { Status = Status.Failure, Message = Message.Failure, Data = null });
            }
        }

        [HttpPut("UpdateContributingSubFactor")]
        public async Task<IActionResult> UpdateContributingSubFactor([FromBody] IM_ContributingSubFactor contributingSubFactor)
        {
            if (contributingSubFactor == null)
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
                var result = await _incidentSubMasterService.UpdateContributingSubFactor(contributingSubFactor);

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

        [HttpDelete("DeleteContributingSubFactor/{SubFactorId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> DeleteContributingSubFactor(int SubFactorId, long LoginUserId, int MenuId)
        {
            try
            {
                var result = await _incidentSubMasterService.DeleteContributingSubFactor(SubFactorId, LoginUserId, MenuId);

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
                    Message = Message.Failure,
                    Data = null
                });
            }
        }

        [HttpPost("SubFactorDownloadData/{DownloadType}")]
        public async Task<IActionResult> SubFactorDownloadData([FromBody] SubFactorParams subFactorParams, string DownloadType)
        {
            try
            {
                DownloadType = DownloadType == null ? "pdf" : DownloadType;
                var result = await _incidentSubMasterService.SubFactorDownloadData(subFactorParams, DownloadType);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                // Convert the byte array to FileResult
                var fileData = (dynamic)result.Data;
                var fileBytes = (byte[])fileData.fileBytes;
                var mimeType = (string)fileData.mimeType;
                var fileExtension = (string)fileData.fileExtension;
                string fileName = await _context.Menu.Where(x => x.MenuId == subFactorParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync() + $".{fileExtension}";
                return File(fileBytes, mimeType, fileName);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(subFactorParams.ModuleId, subFactorParams.MenuId, "DownloadData", ex.Message, ex.StackTrace, subFactorParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = null
                });
            }
        }

        [HttpPut("ReorderContributingSubFactor")]
        public async Task<IActionResult> ReorderContributingSubFactor([FromBody] List<IM_ContributingSubFactor> contributingSubFactors)
        {
            if (contributingSubFactors == null)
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
                var result = await _incidentSubMasterService.ReorderContributingSubFactor(contributingSubFactors);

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


        #endregion

        #region Level of Staff Negligence
        [HttpPost("GetAllStaffNegligence")]
        public async Task<IActionResult> GetAllStaffNegligence([FromBody] StaffNegligenceParams staffNegligenceParams)
        {
            try
            {
                var result = await _incidentSubMasterService.GetAllStaffNegligence(staffNegligenceParams);

                if (result.Status == Status.Failure)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(staffNegligenceParams.ModuleId, staffNegligenceParams.MenuId, "GetAllStaffNegligence - Controller", ex.Message, ex.StackTrace, staffNegligenceParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = null
                });
            }
        }

        [HttpGet("GetStaffNegligenceById/{StaffNegligenceId}/{LoginUserId}")]
        public async Task<IActionResult> GetStaffNegligenceById(int StaffNegligenceId, long LoginUserId, int MenuId)
        {
            try
            {
                var result = await _incidentSubMasterService.GetStaffNegligenceById(StaffNegligenceId, LoginUserId, MenuId);

                if (result.Status == Status.Failure && result.Data == null)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new Result { Data = null, Status = Status.Failure, Message = Message.Failure });
            }
        }
        [HttpPost("CreateStaffNegligence")]
        public async Task<IActionResult> CreateStaffNegligence([FromBody] StaffNegligence staffNegligence)
        {
            if (staffNegligence == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Success,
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
                var result = await _incidentSubMasterService.CreateStaffNegligence(staffNegligence);
                if (result.Status == Status.Failure)
                {
                    return BadRequest(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(staffNegligence.ModuleId, staffNegligence.MenuId, "CreateStaffNegligence - Controller", ex.Message, ex.StackTrace, staffNegligence.LoginUserId);
                return StatusCode(500, new Result { Status = Status.Failure, Message = Message.Failure, Data = null });
            }
        }
        [HttpPut("UpdateStaffNegligence")]
        public async Task<IActionResult> UpdateStaffNegligence([FromBody] StaffNegligence staffNegligence)
        {
            if (staffNegligence == null)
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
                var result = await _incidentSubMasterService.UpdateStaffNegligence(staffNegligence);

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

        [HttpDelete("DeleteStaffNegligence/{StaffNegligenceId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> DeleteStaffNegligence(int StaffNegligenceId, long LoginUserId, int MenuId)
        {
            try
            {
                var result = await _incidentSubMasterService.DeleteStaffNegligence(StaffNegligenceId, LoginUserId, MenuId);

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
                    Message = Message.Failure,
                    Data = null
                });
            }
        }
        [HttpPut("ReorderStaffNegligence")]
        public async Task<IActionResult> ReorderStaffNegligence([FromBody] List<StaffNegligence> staffNegligences)
        {
            if (staffNegligences == null)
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
                var result = await _incidentSubMasterService.ReorderStaffNegligence(staffNegligences);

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

        [HttpPost("StaffNegligenceDownloadData/{DownloadType}")]
        public async Task<IActionResult> StaffNegligenceDownloadData([FromBody] StaffNegligenceParams staffNegligenceParams, string DownloadType)
        {
            try
            {
                DownloadType = DownloadType == null ? "pdf" : DownloadType;
                var result = await _incidentSubMasterService.StaffNegligenceDownloadData(staffNegligenceParams, DownloadType);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                // Convert the byte array to FileResult
                var fileData = (dynamic)result.Data;
                var fileBytes = (byte[])fileData.fileBytes;
                var mimeType = (string)fileData.mimeType;
                var fileExtension = (string)fileData.fileExtension;
                string fileName = await _context.Menu.Where(x => x.MenuId == staffNegligenceParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync() + $".{fileExtension}";
                return File(fileBytes, mimeType, fileName);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(staffNegligenceParams.ModuleId, staffNegligenceParams.MenuId, "DownloadData", ex.Message, ex.StackTrace, staffNegligenceParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = null
                });
            }
        }

        #endregion

        #region Report To External Body
        [HttpPost("GetAllReportToExternalBody")]
        public async Task<IActionResult> GetAllReportToExternalBody([FromBody] ReportToExternalBodyParams reportToExternalBodyParams)
        {
            try
            {
                var result = await _incidentSubMasterService.GetAllReportToExternalBody(reportToExternalBodyParams);

                if (result.Status == Status.Failure)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(reportToExternalBodyParams.ModuleId, reportToExternalBodyParams.MenuId, "GetAllReportToExternalBody - Controller", ex.Message, ex.StackTrace, reportToExternalBodyParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = null
                });
            }
        }

        [HttpGet("GetReportToExternalBodyById/{ExternalBodyId}/{LoginUserId}")]
        public async Task<IActionResult> GetReportToExternalBodyById(int ExternalBodyId, long LoginUserId, int MenuId)
        {
            try
            {
                var result = await _incidentSubMasterService.GetReportToExternalBodyById(ExternalBodyId, LoginUserId, MenuId);

                if (result.Status == Status.Failure && result.Data == null)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new Result { Data = null, Status = Status.Failure, Message = Message.Failure });
            }
        }
        [HttpPost("CreateReportToExternalBody")]
        public async Task<IActionResult> CreateReportToExternalBody([FromBody] ReportToExternalBody reportToExternalBody)
        {
            if (reportToExternalBody == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Success,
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
                var result = await _incidentSubMasterService.CreateReportToExternalBody(reportToExternalBody);
                if (result.Status == Status.Failure)
                {
                    return BadRequest(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(reportToExternalBody.ModuleId, reportToExternalBody.MenuId, "CreateReportToExternalBody - Controller", ex.Message, ex.StackTrace, reportToExternalBody.LoginUserId);
                return StatusCode(500, new Result { Status = Status.Failure, Message = Message.Failure, Data = null });
            }
        }
        [HttpPut("UpdateReportToExternalBody")]
        public async Task<IActionResult> UpdateReportToExternalBody([FromBody] ReportToExternalBody reportToExternalBody)
        {
            if (reportToExternalBody == null)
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
                var result = await _incidentSubMasterService.UpdateReportToExternalBody(reportToExternalBody);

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

        [HttpDelete("DeleteReportToExternalBody/{ExternalBodyId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> DeleteReportToExternalBody(int ExternalBodyId, long LoginUserId, int MenuId)
        {
            try
            {
                var result = await _incidentSubMasterService.DeleteReportToExternalBody(ExternalBodyId, LoginUserId, MenuId);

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
                    Message = Message.Failure,
                    Data = null
                });
            }
        }

        [HttpPut("ReorderReportToExternalBody")]
        public async Task<IActionResult> ReorderReportToExternalBody([FromBody] List<ReportToExternalBody> reportToExternalBodies)
        {
            if (reportToExternalBodies == null)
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
                var result = await _incidentSubMasterService.ReorderReportToExternalBody(reportToExternalBodies);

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

        #endregion

        #region Common Setup
        [HttpPost("GetCommonSetupSubMaster")]
        public async Task<IActionResult> GetCommonSetupSubMaster([FromBody] CommonSetupParams commonSetupParams)
        {
            try
            {
                var result = await _incidentSubMasterService.GetCommonSetupSubMaster(commonSetupParams);

                if (result.Status == Status.Failure)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(commonSetupParams.ModuleId, commonSetupParams.MenuId, "GetCommonSetupSubMaster - Controller", ex.Message, ex.StackTrace, commonSetupParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = null
                });
            }
        }

        [HttpPut("SubmitCommonSetupSubMaster")]
        public async Task<IActionResult> SubmitCommonSetupSubMaster([FromBody] CommonSetupSubMaster commonSetupSubMaster)
        {
            if (commonSetupSubMaster == null)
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
                var result = await _incidentSubMasterService.SubmitCommonSetupSubMaster(commonSetupSubMaster);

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

        #endregion

        #region JWADA Incident Level
        [HttpPost("GetAllJAWDAIncidentLevel")]
        public async Task<IActionResult> GetAllJAWDAIncidentLevel([FromBody] JAWDAParams jAWDAParams)
        {
            try
            {
                var result = await _incidentSubMasterService.GetAllJAWDAIncidentLevel(jAWDAParams);

                if (result.Status == Status.Failure)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(jAWDAParams.ModuleId, jAWDAParams.MenuId, "GetAllJAWDAIncidentLevel - Controller", ex.Message, ex.StackTrace, jAWDAParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = null
                });
            }
        }

        [HttpGet("GetJAWDAIncidentLevelById/{JAWDALevelId}/{LoginUserId}")]
        public async Task<IActionResult> GetJAWDAIncidentLevelById(int JAWDALevelId, long LoginUserId, int MenuId)
        {
            try
            {
                var result = await _incidentSubMasterService.GetJAWDAIncidentLevelById(JAWDALevelId, LoginUserId, MenuId);

                if (result.Status == Status.Failure && result.Data == null)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new Result { Data = null, Status = Status.Failure, Message = Message.Failure });
            }
        }
        [HttpPost("CreateJAWDAIncidentLevel")]
        public async Task<IActionResult> CreateJAWDAIncidentLevel([FromBody] JAWDAIncidentLevel jAWDAIncidentLevel)
        {
            if (jAWDAIncidentLevel == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Success,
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
                var result = await _incidentSubMasterService.CreateJAWDAIncidentLevel(jAWDAIncidentLevel);
                if (result.Status == Status.Failure)
                {
                    return BadRequest(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(jAWDAIncidentLevel.ModuleId, jAWDAIncidentLevel.MenuId, "CreateJAWDAIncidentLevel - Controller", ex.Message, ex.StackTrace, jAWDAIncidentLevel.LoginUserId);
                return StatusCode(500, new Result { Status = Status.Failure, Message = Message.Failure, Data = null });
            }
        }
        [HttpPut("UpdateJAWDAIncidentLevel")]
        public async Task<IActionResult> UpdateJAWDAIncidentLevel([FromBody] JAWDAIncidentLevel jAWDAIncidentLevel)
        {
            if (jAWDAIncidentLevel == null)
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
                var result = await _incidentSubMasterService.UpdateJAWDAIncidentLevel(jAWDAIncidentLevel);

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

        [HttpDelete("DeleteJAWDAIncidentLevel/{JAWDALevelId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> DeleteJAWDAIncidentLevel(int JAWDALevelId, long LoginUserId, int MenuId)
        {
            try
            {
                var result = await _incidentSubMasterService.DeleteJAWDAIncidentLevel(JAWDALevelId, LoginUserId, MenuId);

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
                    Message = Message.Failure,
                    Data = null
                });
            }
        }

        [HttpPut("ReorderJAWDAIncidentLevel")]
        public async Task<IActionResult> ReorderJAWDAIncidentLevel([FromBody] List<JAWDAIncidentLevel> jAWDAIncidentLevel)
        {
            if (jAWDAIncidentLevel == null)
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
                var result = await _incidentSubMasterService.ReorderJAWDAIncidentLevel(jAWDAIncidentLevel);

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

        #endregion

        #region Clinical and Non Clinical 
        [HttpPost("GetClinicalNonClinicalDefinition")]
        public async Task<IActionResult> GetAllClinicalNonClinicalDefinition([FromBody] CNCParams cNCParams)
        {
            try
            {
                var result = await _incidentSubMasterService.GetClinicalNonClinicalDefinition(cNCParams);

                if (result.Status == Status.Failure)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(cNCParams.ModuleId, cNCParams.MenuId, "GetClinicalNonClinicalDefinition - Controller", ex.Message, ex.StackTrace, cNCParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = null
                });
            }
        }

        [HttpPut("SubmitClinicalNonClinicalDefinition")]
        public async Task<IActionResult> SubmitClinicalNonClinicalDefinition([FromBody] IM_ClinicalNonClinicalDefinition clinicalNonClinicalDefinition)
        {
            if (clinicalNonClinicalDefinition == null)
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
                var result = await _incidentSubMasterService.SubmitClinicalNonClinicalDefinition(clinicalNonClinicalDefinition);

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
        #endregion

        #region Report Customization
        [HttpPost("GetReportCustomize")]
        public async Task<IActionResult> GetReportCustomize([FromBody] CommonValuesParams commonValuesParams)
        {
            try
            {
                var result = await _incidentSubMasterService.GetReportCustomize(commonValuesParams);

                if (result.Status == Status.Failure)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(commonValuesParams.ModuleId, commonValuesParams.MenuId, "GetReportCustomize - Controller", ex.Message, ex.StackTrace, commonValuesParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = null
                });
            }
        }

        [HttpPut("SubmitReportCustomize")]
        public async Task<IActionResult> SubmitReportCustomize([FromBody] List<CommonListOfValues> commonListOfValues)
        {
            if (commonListOfValues == null || !commonListOfValues.Any())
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
                var listGroupKey = "ReportCustomize"; // Static for this endpoint
                var result = await _incidentSubMasterService.SubmitReportCustomize(listGroupKey, commonListOfValues);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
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
        #endregion

        #region Sentinal
        [HttpPost("GetAllSentinelEvent")]
        public async Task<IActionResult> GetAllSentinelEvent([FromBody] SentinelEventParams sentinelEventParams)
        {
            try
            {
                var result = await _incidentSubMasterService.GetAllSentinelEvent(sentinelEventParams);

                if (result.Status == Status.Failure)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(sentinelEventParams.ModuleId, sentinelEventParams.MenuId, "GetAllSentinelEvent - Controller", ex.Message, ex.StackTrace, sentinelEventParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = null
                });
            }
        }

        #endregion

        #region Incident RCA Questions
        [HttpPost("GetAllIncidentRCAQuestions")]
        public async Task<IActionResult> GetAllIncidentRCAQuestions([FromBody] IncidentRCAQuestionsParams incidentRCAQuestionsParams)
        {
            try
            {
                var result = await _incidentSubMasterService.GetAllIncidentRCAQuestions(incidentRCAQuestionsParams);

                if (result.Status == Status.Failure)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentRCAQuestionsParams.ModuleId, incidentRCAQuestionsParams.MenuId, "GetAllIncidentRCAQuestions - Controller", ex.Message, ex.StackTrace, incidentRCAQuestionsParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = null
                });
            }
        }

        [HttpGet("GetIncidentRCAQuestionById/{RCAQuestionstId}/{LoginUserId}")]
        public async Task<IActionResult> GetIncidentRCAQuestionById(int RCAQuestionstId, long LoginUserId, int MenuId)
        {
            try
            {
                var result = await _incidentSubMasterService.GetIncidentRCAQuestionById(RCAQuestionstId, LoginUserId, MenuId);

                if (result.Status == Status.Failure && result.Data == null)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new Result { Data = null, Status = Status.Failure, Message = Message.Failure });
            }
        }
        [HttpPost("CreateIncidentRCAQuestion")]
        public async Task<IActionResult> CreateIncidentRCAQuestion([FromBody] IncidentRCAQuestions incidentRCAQuestions)
        {
            if (incidentRCAQuestions == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Success,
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
                var result = await _incidentSubMasterService.CreateIncidentRCAQuestion(incidentRCAQuestions);
                if (result.Status == Status.Failure)
                {
                    return BadRequest(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentRCAQuestions.ModuleId, incidentRCAQuestions.MenuId, "CreateIncidentRCAQuestion - Controller", ex.Message, ex.StackTrace, incidentRCAQuestions.LoginUserId);
                return StatusCode(500, new Result { Status = Status.Failure, Message = Message.Failure, Data = null });
            }
        }
        [HttpPut("UpdateIncidentRCAQuestion")]
        public async Task<IActionResult> UpdateIncidentRCAQuestion([FromBody] IncidentRCAQuestions incidentRCAQuestions)
        {
            if (incidentRCAQuestions == null)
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
                var result = await _incidentSubMasterService.UpdateIncidentRCAQuestion(incidentRCAQuestions);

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

        [HttpDelete("DeleteIncidentRCAQuestion/{RCAQuestionstId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> DeleteIncidentRCAQuestion(int RCAQuestionstId, long LoginUserId, int MenuId)
        {
            try
            {
                var result = await _incidentSubMasterService.DeleteIncidentRCAQuestion(RCAQuestionstId, LoginUserId, MenuId);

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
                    Message = Message.Failure,
                    Data = null
                });
            }
        }

        [HttpPut("ReorderIncidentRCAQuestion")]
        public async Task<IActionResult> ReorderIncidentRCAQuestion([FromBody] List<IncidentRCAQuestions> incidentRCAQuestions)
        {
            if (incidentRCAQuestions == null)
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
                var result = await _incidentSubMasterService.ReorderIncidentRCAQuestion(incidentRCAQuestions);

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

        #endregion

        #region incident Search data access

        [HttpPut("SubmitIncidentSearchDataAccess")]
        public async Task<IActionResult> SubmitIncidentSearchDataAccess([FromBody] List<IncidentSearchDataAccess> incidentSearchDataAccesses)
        {
            if (incidentSearchDataAccesses == null || !incidentSearchDataAccesses.Any())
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
                var result = await _incidentSubMasterService.SubmitIncidentSearchDataAccess(incidentSearchDataAccesses);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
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
        #endregion

        #region Incident Closure TAT
        [HttpPut("SubmitIncidentClosureTAT")]
        public async Task<IActionResult> SubmitIncidentClosureTAT([FromBody] List<IncidentClosureTAT> incidentClosureTAT)
        {
            if (incidentClosureTAT == null || !incidentClosureTAT.Any())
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
                var result = await _incidentSubMasterService.SubmitIncidentClosureTAT(incidentClosureTAT);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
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
        #endregion

    }
}
