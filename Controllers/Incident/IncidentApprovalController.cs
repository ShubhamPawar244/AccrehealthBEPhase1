using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System;
using WebAPI.Models.Common;
using WebAPI.Services.Contracts.Common;
using WebAPI.Services.Contracts.Incident;
using WebAPI.Services.Implementation.Incident;
using Microsoft.AspNetCore.Authorization;
using WebAPI.Models.Incident;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace WebAPI.Controllers.Incident
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class IncidentApprovalController : ControllerBase
    {
        private readonly IIncidentApprovalService _incidentApprovalService;
        protected IErrorLogService _errorLogService;
        private readonly AppDbContext _context;

        public IncidentApprovalController(AppDbContext context, IErrorLogService errorLogService, IIncidentApprovalService incidentApprovalService)
        {
            _incidentApprovalService = incidentApprovalService;
            _errorLogService = errorLogService;
            _context = context;
        }

        #region Listing
        [HttpGet("GetIncidentApprovalPageLoad/{ModuleId}/{MenuId}/{LoginUserId}")]
        public async Task<IActionResult> GetIncidentApprovalPageLoad(int MenuId, long LoginUserId, int ModuleId, long HeaderFacilityId)
        {
            try
            {
                var result = await _incidentApprovalService.GetIncidentApprovalPageLoad(ModuleId, MenuId, LoginUserId, HeaderFacilityId);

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

        [HttpPost("GetApprovalPending")]
        public async Task<IActionResult> GetApprovalPending([FromBody] IncidentApprovalListParams incidentApprovalListParams)
        {
            try
            {
                var result = await _incidentApprovalService.GetApprovalPending(incidentApprovalListParams);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentApprovalListParams.ModuleId, incidentApprovalListParams.MenuId, "Get Approval Pending", ex.Message, ex.StackTrace, incidentApprovalListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("GetApprovalCompleted")]
        public async Task<IActionResult> GetApprovalCompleted([FromBody] IncidentApprovalListParams incidentApprovalListParams)
        {
            try
            {
                var result = await _incidentApprovalService.GetApprovalCompleted(incidentApprovalListParams);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentApprovalListParams.ModuleId, incidentApprovalListParams.MenuId, "Get Approval Completed", ex.Message, ex.StackTrace, incidentApprovalListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("GetApprovalRejected")]
        public async Task<IActionResult> GetApprovalRejected([FromBody] IncidentApprovalListParams incidentApprovalListParams)
        {
            try
            {
                var result = await _incidentApprovalService.GetApprovalRejected(incidentApprovalListParams);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentApprovalListParams.ModuleId, incidentApprovalListParams.MenuId, "Get Approval Rejected", ex.Message, ex.StackTrace, incidentApprovalListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("DownloadDataIncidentApprovalPending/{DownloadType}")]
        public async Task<IActionResult> DownloadDataIncidentApprovalPending([FromBody] IncidentApprovalListParams incidentApprovalListParams, string DownloadType)
        {
            try
            {
                DownloadType = DownloadType == null ? "Excel" : DownloadType;
                var result = await _incidentApprovalService.DownloadDataIncidentApprovalPending(incidentApprovalListParams, DownloadType);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                var fileData = (dynamic)result.Data;
                var fileBytes = (byte[])fileData.fileBytes;
                var mimeType = (string)fileData.mimeType;
                var fileExtension = (string)fileData.fileExtension;
                string fileName = await _context.Menu.Where(x => x.MenuId == incidentApprovalListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync() + $"IncidentApprovalPending_{DateTime.Now:yyyyMMddHHmmss}.{fileExtension}";
                return File(fileBytes, mimeType, fileName);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentApprovalListParams.ModuleId, incidentApprovalListParams.MenuId, "DownloadDataIncidentApprovalPending", ex.Message, ex.StackTrace, incidentApprovalListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("DownloadDataIncidentApprovalCompleted/{DownloadType}")]
        public async Task<IActionResult> DownloadDataIncidentApprovalCompleted([FromBody] IncidentApprovalListParams incidentApprovalListParams, string DownloadType)
        {
            try
            {
                DownloadType = DownloadType == null ? "Excel" : DownloadType;
                var result = await _incidentApprovalService.DownloadDataIncidentApprovalCompleted(incidentApprovalListParams, DownloadType);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                var fileData = (dynamic)result.Data;
                var fileBytes = (byte[])fileData.fileBytes;
                var mimeType = (string)fileData.mimeType;
                var fileExtension = (string)fileData.fileExtension;
                string fileName = await _context.Menu.Where(x => x.MenuId == incidentApprovalListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync() + $"IncidentApprovalCompleted_{DateTime.Now:yyyyMMddHHmmss}.{fileExtension}";
                return File(fileBytes, mimeType, fileName);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentApprovalListParams.ModuleId, incidentApprovalListParams.MenuId, "DownloadDataIncidentApprovalCompleted", ex.Message, ex.StackTrace, incidentApprovalListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("DownloadDataIncidentApprovalRejected/{DownloadType}")]
        public async Task<IActionResult> DownloadDataIncidentApprovalRejected([FromBody] IncidentApprovalListParams incidentApprovalListParams, string DownloadType)
        {
            try
            {
                DownloadType = DownloadType == null ? "Excel" : DownloadType;
                var result = await _incidentApprovalService.DownloadDataIncidentApprovalRejected(incidentApprovalListParams, DownloadType);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                var fileData = (dynamic)result.Data;
                var fileBytes = (byte[])fileData.fileBytes;
                var mimeType = (string)fileData.mimeType;
                var fileExtension = (string)fileData.fileExtension;
                string fileName = await _context.Menu.Where(x => x.MenuId == incidentApprovalListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync() + $"IncidentApprovalRejected_{DateTime.Now:yyyyMMddHHmmss}.{fileExtension}";
                return File(fileBytes, mimeType, fileName);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentApprovalListParams.ModuleId, incidentApprovalListParams.MenuId, "DownloadDataIncidentApprovalRejected", ex.Message, ex.StackTrace, incidentApprovalListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }
        #endregion

        #region Detail
        [HttpGet("GetIncidentById/{IncidentId}/{LoginUserId}/{ModuleId}/{MenuId}")]
        public async Task<IActionResult> GetIncidentById(long IncidentId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {

                var result = await _incidentApprovalService.GetIncidentById(IncidentId, LoginUserId, ModuleId, MenuId);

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

        [HttpGet("GetIncidentApprovalEntryData/{IncidentId}/{LoginUserId}/{ModuleId}/{MenuId}")]
        public async Task<IActionResult> GetIncidentApprovalEntryData(long IncidentId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                var result = await _incidentApprovalService.GetIncidentApprovalEntryData(IncidentId, LoginUserId, ModuleId, MenuId);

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

        [HttpPost("GetIncidentCategoryList")]
        public async Task<IActionResult> GetIncidentCategoryList([FromBody] IncidentCategoryParams incidentCategoryParams)
        {
            try
            {
                var result = await _incidentApprovalService.GetIncidentCategoryList(incidentCategoryParams);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentCategoryParams.ModuleId, incidentCategoryParams.MenuId, "Get Incident Category List", ex.Message, ex.StackTrace, incidentCategoryParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }
        #endregion

        #region Merge Incident
        [HttpPost("MergeIncidentData")]
        public async Task<IActionResult> MergeIncidentData([FromBody] MergeIncidentSave mergeIncidentSave)
        {
            try
            {
                var result = await _incidentApprovalService.MergeIncidentData(mergeIncidentSave);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(mergeIncidentSave.ModuleId, mergeIncidentSave.MenuId, "Merge Incident Data", ex.Message, ex.StackTrace, mergeIncidentSave.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }
        #endregion

        #region Request Incident
        [HttpPost("RequestMoreInformationIncident")]
        public async Task<IActionResult> RequestMoreInformationIncident([FromBody] RequestIncidentSave requestIncidentSave)
        {
            try
            {
                var result = await _incidentApprovalService.RequestMoreInformationIncident(requestIncidentSave);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(requestIncidentSave.ModuleId, requestIncidentSave.MenuId, "Request More Information Incident", ex.Message, ex.StackTrace, requestIncidentSave.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }
        #endregion

        #region Skip Investigation
        [HttpPost("SkipInvestigation")]
        public async Task<IActionResult> SkipInvestigation([FromBody] SkipIncidentSave skipIncidentSave)
        {
            try
            {
                var result = await _incidentApprovalService.SkipInvestigation(skipIncidentSave);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(skipIncidentSave.ModuleId, skipIncidentSave.MenuId, "Skip Investigation", ex.Message, ex.StackTrace, skipIncidentSave.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }
        #endregion

        #region Opinions
        [HttpPost("CreateRequestOpinion")]
        public async Task<IActionResult> CreateRequestOpinion([FromBody] OpinionRequestSave opinionRequestSave)
        {
            try
            {
                var result = await _incidentApprovalService.CreateRequestOpinion(opinionRequestSave);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(opinionRequestSave.ModuleId, opinionRequestSave.MenuId, "Create Request Opinion", ex.Message, ex.StackTrace, opinionRequestSave.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("ReassignOpinions")]
        public async Task<IActionResult> ReassignOpinions([FromBody] ReassignOpinionSave reassignOpinionSave)
        {
            try
            {
                var result = await _incidentApprovalService.ReassignOpinions(reassignOpinionSave);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(reassignOpinionSave.ModuleId, reassignOpinionSave.MenuId, "Reassign Opinions", ex.Message, ex.StackTrace, reassignOpinionSave.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }
        #endregion

        #region Investigators
        [HttpPost("AssignInvestigator")]
        public async Task<IActionResult> AssignInvestigator([FromBody] AssignInvestigatorSave assignInvestigatorSave)
        {
            try
            {
                var result = await _incidentApprovalService.AssignInvestigator(assignInvestigatorSave);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(assignInvestigatorSave.ModuleId, assignInvestigatorSave.MenuId, "Assign Investigator", ex.Message, ex.StackTrace, assignInvestigatorSave.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("AdditionalInvestigators")]
        public async Task<IActionResult> AdditionalInvestigators([FromBody] AdditionalInvestigatorSave additionalInvestigatorSave)
        {
            try
            {
                var result = await _incidentApprovalService.AdditionalInvestigators(additionalInvestigatorSave);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(additionalInvestigatorSave.ModuleId, additionalInvestigatorSave.MenuId, "Additional Investigators", ex.Message, ex.StackTrace, additionalInvestigatorSave.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("ReassignInvestigators")]
        public async Task<IActionResult> ReassignInvestigators([FromBody] ReassignInvestigatorSave reassignInvestigatorSave)
        {
            try
            {
                var result = await _incidentApprovalService.ReassignInvestigators(reassignInvestigatorSave);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(reassignInvestigatorSave.ModuleId, reassignInvestigatorSave.MenuId, "Reassign Investigators", ex.Message, ex.StackTrace, reassignInvestigatorSave.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("DeleteInvestigators")]
        public async Task<IActionResult> DeleteInvestigators([FromBody] DeleteInvestigatorSave deleteInvestigatorSave)
        {
            try
            {
                var result = await _incidentApprovalService.DeleteInvestigators(deleteInvestigatorSave);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(deleteInvestigatorSave.ModuleId, deleteInvestigatorSave.MenuId, "Delete Investigators", ex.Message, ex.StackTrace, deleteInvestigatorSave.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }
        #endregion

        #region Approval Reject
        [HttpPost("IncidentApprovalRejection")]
        public async Task<IActionResult> IncidentApprovalRejection([FromBody] ApprovalRejectSave approvalRejectSave)
        {
            try
            {
                var result = await _incidentApprovalService.IncidentApprovalRejection(approvalRejectSave);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(approvalRejectSave.ModuleId, approvalRejectSave.MenuId, "Incident Approval Rejection", ex.Message, ex.StackTrace, approvalRejectSave.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }
        #endregion

        #region Fill RCA
        [HttpPost("FillRCA")]
        public async Task<IActionResult> FillRCA([FromBody] FillRCASave fillRCASave)
        {
            try
            {
                var result = await _incidentApprovalService.FillRCA(fillRCASave);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(fillRCASave.ModuleId, fillRCASave.MenuId, "Fill RCA", ex.Message, ex.StackTrace, fillRCASave.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }
        #endregion

        #region View
        [HttpGet("GetIncidentApprovalViewData/{IncidentId}/{LoginUserId}/{ModuleId}/{MenuId}")]
        public async Task<IActionResult> GetIncidentApprovalViewData(long IncidentId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                var result = await _incidentApprovalService.GetIncidentApprovalViewData(IncidentId, LoginUserId, ModuleId, MenuId);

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
