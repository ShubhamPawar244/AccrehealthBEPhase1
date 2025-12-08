using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using WebAPI.Models.Common;
using WebAPI.Models.Incident;
using WebAPI.Services.Contracts.Common;
using WebAPI.Services.Contracts.Incident;
using WebAPI.Services.Implementation.Incident;
using Microsoft.AspNetCore.Http;
using WebAPI.Models.MainMaster;
using Microsoft.EntityFrameworkCore;
using WebAPI.Services.Implementation.Common;

namespace WebAPI.Controllers.Incident
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class IncidentCategoryController : ControllerBase
    {
        private readonly IIncidentCategoryService _incidentCategoryService;
        protected IErrorLogService _errorLogService;
        private readonly AppDbContext _context;

        public IncidentCategoryController(AppDbContext context, IErrorLogService errorLogService, IIncidentCategoryService incidentCategoryService)
        {
            _incidentCategoryService = incidentCategoryService;
            _errorLogService = errorLogService;
            _context = context;
        }

        #region Page Load
        [HttpGet("GetPageLoadFacility/{ModuleId}/{MenuId}/{LoginUserId}")]
        public async Task<IActionResult> GetPageLoadFacility(int MenuId, long LoginUserId, int ModuleId)
        {
            try
            {
                var result = await _incidentCategoryService.GetPageLoadFacility(ModuleId, MenuId, LoginUserId);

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

        [HttpGet("GetPageLoadAffectedCategory/{ModuleId}/{MenuId}/{LoginUserId}/{HeaderFacilityId}")]
        public async Task<IActionResult> GetPageLoadAffectedCategory(int MenuId, long LoginUserId, int ModuleId, long HeaderFacilityId)
        {
            try
            {
                var result = await _incidentCategoryService.GetPageLoadAffectedCategory(ModuleId, MenuId, LoginUserId, HeaderFacilityId);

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

        [HttpGet("GetPageLoadMainCategory/{ModuleId}/{MenuId}/{LoginUserId}/{AffectedCategoryId}/{HeaderFacilityId}")]
        public async Task<IActionResult> GetPageLoadMainCategory(int MenuId, long LoginUserId, int ModuleId, int AffectedCategoryId, long HeaderFacilityId)
        {
            try
            {
                var result = await _incidentCategoryService.GetPageLoadMainCategory(ModuleId, MenuId, LoginUserId, AffectedCategoryId, HeaderFacilityId);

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

        [HttpGet("GetPageLoadSubCategory/{ModuleId}/{MenuId}/{LoginUserId}/{MainCategoryId}")]
        public async Task<IActionResult> GetPageLoadSubCategory(int MenuId, long LoginUserId, int ModuleId, long MainCategoryId)
        {
            try
            {
                var result = await _incidentCategoryService.GetPageLoadSubCategory(ModuleId, MenuId, LoginUserId, MainCategoryId);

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

        [HttpGet("GetPageLoadIncidentDetail/{ModuleId}/{MenuId}/{LoginUserId}/{SubCategoryId}")]
        public async Task<IActionResult> GetPageLoadIncidentDetail(int MenuId, long LoginUserId, int ModuleId, long SubCategoryId)
        {
            try
            {
                var result = await _incidentCategoryService.GetPageLoadIncidentDetail(ModuleId, MenuId, LoginUserId, SubCategoryId);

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

        [HttpGet("GetPageLoadPageName/{ModuleId}/{MenuId}/{LoginUserId}")]
        public async Task<IActionResult> GetPageLoadPageName(int MenuId, long LoginUserId, int ModuleId)
        {
            try
            {
                var result = await _incidentCategoryService.GetPageLoadPageName(ModuleId, MenuId, LoginUserId);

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

        #region Affected Category
        [HttpPost("GetAllAffectedCategory")]
        public async Task<IActionResult> GetAllAffectedCategory([FromBody] AffectedCategoryParams affectedCategoryParams)
        {
            try
            {
                var result = await _incidentCategoryService.GetAllAffectedCategory(affectedCategoryParams);

                if (result.Status == Status.Failure)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(affectedCategoryParams.ModuleId, affectedCategoryParams.MenuId, "GetAllAffectedCategory - Controller", ex.Message, ex.StackTrace, affectedCategoryParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = null
                });
            }
        }

        [HttpGet("GetAffectedCategoryById/{AffectedCategoryId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> GetAffectedCategoryById(int AffectedCategoryId, long LoginUserId, int MenuId)
        {
            try
            {
                var result = await _incidentCategoryService.GetAffectedCategoryById(AffectedCategoryId, LoginUserId, MenuId);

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

        [HttpPost("CreateAffectedCategory")]
        public async Task<IActionResult> CreateAffectedCategory([FromBody] IM_AffectedCategory affectedCategory)
        {
            if (affectedCategory == null)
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
                var result = await _incidentCategoryService.CreateAffectedCategory(affectedCategory);
                if (result.Status == Status.Failure)
                {
                    return BadRequest(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(affectedCategory.ModuleId, affectedCategory.MenuId, "AffectedCategory - Controller", ex.Message, ex.StackTrace, affectedCategory.LoginUserId);
                return StatusCode(500, new Result { Status = Status.Failure, Message = Message.Failure, Data = null });
            }
        }

        [HttpPut("UpdateAffectedCategory")]
        public async Task<IActionResult> UpdateAffectedCategory([FromBody] IM_AffectedCategory affectedCategory)
        {
            if (affectedCategory == null)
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
                var result = await _incidentCategoryService.UpdateAffectedCategory(affectedCategory);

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

        [HttpDelete("DeleteAffectedCategory/{AffectedCategoryId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> DeleteAffectedCategory(int AffectedCategoryId, long LoginUserId, int MenuId)
        {
            try
            {
                var result = await _incidentCategoryService.DeleteAffectedCategory(AffectedCategoryId, LoginUserId, MenuId);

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

        [HttpPost("AffectedCategoryDownloadData/{DownloadType}")]
        public async Task<IActionResult> AffectedCategoryDownloadData([FromBody] AffectedCategoryParams affectedCategoryParams, string DownloadType)
        {
            try
            {
                DownloadType = DownloadType == null ? "Excel" : DownloadType;
                var result = await _incidentCategoryService.DownloadData(affectedCategoryParams, DownloadType);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                // Convert the byte array to FileResult
                var fileData = (dynamic)result.Data;
                var fileBytes = (byte[])fileData.fileBytes;
                var mimeType = (string)fileData.mimeType;
                var fileExtension = (string)fileData.fileExtension;
                string fileName = await _context.Menu.Where(x => x.MenuId == affectedCategoryParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync() + $".{fileExtension}";
                return File(fileBytes, mimeType, fileName);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(affectedCategoryParams.ModuleId, affectedCategoryParams.MenuId, "DownloadData", ex.Message, ex.StackTrace, affectedCategoryParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }
        #endregion

        #region Main Category
        [HttpPost("GetAllMainCategory")]
        public async Task<IActionResult> GetAllMainCategory([FromBody] MainCategoryParams mainCategoryParams)
        {
            try
            {
                var result = await _incidentCategoryService.GetAllMainCategory(mainCategoryParams);

                if (result.Status == Status.Failure)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(mainCategoryParams.ModuleId, mainCategoryParams.MenuId, "GetAllMainCategory - Controller", ex.Message, ex.StackTrace, mainCategoryParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = null
                });
            }
        }

        [HttpGet("GetMainCategoryById/{MainCategoryId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> GetMainCategoryById(int MainCategoryId, long LoginUserId, int MenuId)
        {
            try
            {
                var result = await _incidentCategoryService.GetMainCategoryById(MainCategoryId, LoginUserId, MenuId);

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

        [HttpPost("CreateMainCategory")]
        public async Task<IActionResult> CreateMainCategory([FromBody] IM_MainCategory mainCategory)
        {
            if (mainCategory == null)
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
                var result = await _incidentCategoryService.CreateMainCategory(mainCategory);
                if (result.Status == Status.Failure)
                {
                    return BadRequest(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(mainCategory.ModuleId, mainCategory.MenuId, "MainCategory - Controller", ex.Message, ex.StackTrace, mainCategory.LoginUserId);
                return StatusCode(500, new Result { Status = Status.Failure, Message = Message.Failure, Data = null });
            }
        }

        [HttpPut("UpdateMainCategory")]
        public async Task<IActionResult> UpdateMainCategory([FromBody] IM_MainCategory mainCategory)
        {
            if (mainCategory == null)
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
                var result = await _incidentCategoryService.UpdateMainCategory(mainCategory);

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


        [HttpDelete("DeleteMainCategory/{MainCategoryId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> DeleteMainCategory(int MainCategoryId, long LoginUserId, int MenuId)
        {
            try
            {
                var result = await _incidentCategoryService.DeleteMainCategory(MainCategoryId, LoginUserId, MenuId);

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

        [HttpPost("MainCategoryDownloadData/{DownloadType}")]
        public async Task<IActionResult> MainCategoryDownloadData([FromBody] MainCategoryParams mainCategoryParams, string DownloadType)
        {
            try
            {
                DownloadType = DownloadType == null ? "Excel" : DownloadType;
                var result = await _incidentCategoryService.DownloadData(mainCategoryParams, DownloadType);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                // Convert the byte array to FileResult
                var fileData = (dynamic)result.Data;
                var fileBytes = (byte[])fileData.fileBytes;
                var mimeType = (string)fileData.mimeType;
                var fileExtension = (string)fileData.fileExtension;
                string fileName = await _context.Menu.Where(x => x.MenuId == mainCategoryParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync() + $".{fileExtension}";
                return File(fileBytes, mimeType, fileName);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(mainCategoryParams.ModuleId, mainCategoryParams.MenuId, "DownloadData", ex.Message, ex.StackTrace, mainCategoryParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }
        #endregion

        #region Main Category Questions

        [HttpPost("GetMainCategoryFormBuilderById")]
        public async Task<IActionResult> GetMainCategoryFormBuilderById([FromBody] MainCategoryQuestionsParams mainCategoryQuestionsParams)
        {
            try
            {
                var result = await _incidentCategoryService.GetMainCategoryFormBuilderById(mainCategoryQuestionsParams);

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

        [HttpPost("SaveMainCategoryFormBuilder")]
        public async Task<IActionResult> SaveMainCategoryFormBuilder([FromBody] MainCategoryFormBuilder formBuilder)
        {
            if (formBuilder == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = "Invalid Main Category Form Builder data",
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
                var result = await _incidentCategoryService.SaveMainCategoryFormBuilder(formBuilder);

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
        #endregion

        #region Sub Category
        [HttpPost("GetAllSubCategory")]
        public async Task<IActionResult> GetAllSubCategory([FromBody] SubCategoryParams subCategoryParams)
        {
            try
            {
                var result = await _incidentCategoryService.GetAllSubCategory(subCategoryParams);

                if (result.Status == Status.Failure)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(subCategoryParams.ModuleId, subCategoryParams.MenuId, "GetAllSubCategory - Controller", ex.Message, ex.StackTrace, subCategoryParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = null
                });
            }
        }

        [HttpGet("GetSubCategoryById/{SubCategoryId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> GetSubCategoryById(int SubCategoryId, long LoginUserId, int MenuId)
        {
            try
            {
                var result = await _incidentCategoryService.GetSubCategoryById(SubCategoryId, LoginUserId, MenuId);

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


        [HttpPost("CreateSubCategory")]
        public async Task<IActionResult> CreateSubCategory([FromBody] IM_IncidentSubCategory subCategory)
        {
            if (subCategory == null)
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
                var result = await _incidentCategoryService.CreateSubCategory(subCategory);
                if (result.Status == Status.Failure)
                {
                    return BadRequest(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(subCategory.ModuleId, subCategory.MenuId, "SubCategory - Controller", ex.Message, ex.StackTrace, subCategory.LoginUserId);
                return StatusCode(500, new Result { Status = Status.Failure, Message = Message.Failure, Data = null });
            }
        }

        [HttpPut("UpdateSubCategory")]
        public async Task<IActionResult> UpdateSubCategory([FromBody] IM_IncidentSubCategory subCategory)
        {
            if (subCategory == null)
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
                var result = await _incidentCategoryService.UpdateSubCategory(subCategory);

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


        [HttpDelete("DeleteSubCategory/{SubCategoryId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> DeleteSubCategory(int SubCategoryId, long LoginUserId, int MenuId)
        {
            try
            {
                var result = await _incidentCategoryService.DeleteSubCategory(SubCategoryId, LoginUserId, MenuId);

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

        [HttpPost("SubCategoryDownloadData/{DownloadType}")]
        public async Task<IActionResult> SubCategoryDownloadData([FromBody] SubCategoryParams subCategoryParams, string DownloadType)
        {
            try
            {
                DownloadType = DownloadType == null ? "Excel" : DownloadType;
                var result = await _incidentCategoryService.DownloadData(subCategoryParams, DownloadType);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                // Convert the byte array to FileResult
                var fileData = (dynamic)result.Data;
                var fileBytes = (byte[])fileData.fileBytes;
                var mimeType = (string)fileData.mimeType;
                var fileExtension = (string)fileData.fileExtension;
                string fileName = await _context.Menu.Where(x => x.MenuId == subCategoryParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync() + $".{fileExtension}";
                return File(fileBytes, mimeType, fileName);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(subCategoryParams.ModuleId, subCategoryParams.MenuId, "SubCategoryDownloadData", ex.Message, ex.StackTrace, subCategoryParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }
        #endregion

        #region Sub Category Questions

        [HttpPost("GetSubCategoryFormBuilderById")]
        public async Task<IActionResult> GetSubCategoryFormBuilderById([FromBody] SubCategoryQuestionsParams subCategoryQuestionsParams)
        {
            try
            {
                var result = await _incidentCategoryService.GetSubCategoryFormBuilderById(subCategoryQuestionsParams);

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

        [HttpPost("SaveSubCategoryFormBuilder")]
        public async Task<IActionResult> SaveSubCategoryFormBuilder([FromBody] SubCategoryFormBuilder formBuilder)
        {
            if (formBuilder == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = "Invalid Sub Category Form Builder data",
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
                var result = await _incidentCategoryService.SaveSubCategoryFormBuilder(formBuilder);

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
        #endregion

        #region Incident Detail
        [HttpPost("GetAllIncidentDetail")]
        public async Task<IActionResult> GetAllIncidentDetail([FromBody] IncidentDetailParams incidentDetailParams)
        {
            try
            {
                var result = await _incidentCategoryService.GetAllIncidentDetail(incidentDetailParams);

                if (result.Status == Status.Failure)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentDetailParams.ModuleId, incidentDetailParams.MenuId, "GetAllIncidentDetail - Controller", ex.Message, ex.StackTrace, incidentDetailParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = null
                });
            }
        }

        [HttpGet("GetIncidentDetailById/{IncidentDetailId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> GetIncidentDetailById(int IncidentDetailId, long LoginUserId, int MenuId)
        {
            try
            {
                var result = await _incidentCategoryService.GetIncidentDetailById(IncidentDetailId, LoginUserId, MenuId);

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


        [HttpPost("CreateIncidentDetail")]
        public async Task<IActionResult> CreateIncidentDetail([FromBody] IM_IncidentDetail incidentDetail)
        {
            if (incidentDetail == null)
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
                var result = await _incidentCategoryService.CreateIncidentDetail(incidentDetail);
                if (result.Status == Status.Failure)
                {
                    return BadRequest(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentDetail.ModuleId, incidentDetail.MenuId, "IncidentDetail - Controller", ex.Message, ex.StackTrace, incidentDetail.LoginUserId);
                return StatusCode(500, new Result { Status = Status.Failure, Message = Message.Failure, Data = null });
            }
        }

        [HttpPut("UpdateIncidentDetail")]
        public async Task<IActionResult> UpdateIncidentDetail([FromBody] IM_IncidentDetail incidentDetail)
        {
            if (incidentDetail == null)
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
                var result = await _incidentCategoryService.UpdateIncidentDetail(incidentDetail);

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


        [HttpDelete("DeleteIncidentDetail/{IncidentDetailId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> DeleteIncidentDetail(int IncidentDetailId, long LoginUserId, int MenuId)
        {
            try
            {
                var result = await _incidentCategoryService.DeleteIncidentDetail(IncidentDetailId, LoginUserId, MenuId);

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

        [HttpPost("IncidentDetailDownloadData/{DownloadType}")]
        public async Task<IActionResult> IncidentDetailDownloadData([FromBody] IncidentDetailParams incidentDetailParams, string DownloadType)
        {
            try
            {
                DownloadType = DownloadType == null ? "Excel" : DownloadType;
                var result = await _incidentCategoryService.DownloadData(incidentDetailParams, DownloadType);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                // Convert the byte array to FileResult
                var fileData = (dynamic)result.Data;
                var fileBytes = (byte[])fileData.fileBytes;
                var mimeType = (string)fileData.mimeType;
                var fileExtension = (string)fileData.fileExtension;
                string fileName = await _context.Menu.Where(x => x.MenuId == incidentDetailParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync() + $".{fileExtension}";
                return File(fileBytes, mimeType, fileName);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentDetailParams.ModuleId, incidentDetailParams.MenuId, "IncidentDetailDownloadData", ex.Message, ex.StackTrace, incidentDetailParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }
        #endregion

        #region Incident Detail Questions

        [HttpPost("GetIncidentDetailFormBuilderById")]
        public async Task<IActionResult> GetIncidentDetailFormBuilderById([FromBody] IncidentDetailQuestionsParams incidentDetailQuestionsParams)
        {
            try
            {
                var result = await _incidentCategoryService.GetIncidentDetailFormBuilderById(incidentDetailQuestionsParams);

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

        [HttpPost("SaveIncidentDetailFormBuilder")]
        public async Task<IActionResult> SaveIncidentDetailFormBuilder([FromBody] IncidentDetailFormBuilder formBuilder)
        {
            if (formBuilder == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = "Invalid Incident Detail Form Builder data",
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
                var result = await _incidentCategoryService.SaveIncidentDetailFormBuilder(formBuilder);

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
        #endregion
    }
}
