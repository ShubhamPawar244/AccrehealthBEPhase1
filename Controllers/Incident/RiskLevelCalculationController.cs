using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;
using WebAPI.Services.Contracts.Incident;
using WebAPI.Models.Incident;
using WebAPI.Services.Contracts.Common;
using System.Linq;
using WebAPI.Services.Implementation.Incident;
using System.Collections.Generic;

namespace WebAPI.Controllers.Incident
{
   // [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class RiskLevelCalculationController : ControllerBase
    {
        private readonly IRiskLevelCalculationService _riskLevelCalculationService;
        protected IErrorLogService _errorLogService;
        private readonly AppDbContext _context;

        public RiskLevelCalculationController(AppDbContext context,IErrorLogService errorLogService,IRiskLevelCalculationService riskLevelCalculationService)
        {
            _riskLevelCalculationService = riskLevelCalculationService;
            _errorLogService = errorLogService;
            _context = context;
        }

        #region Category Affected
        [HttpPost("GetAllCategoryAffected")]
        public async Task<IActionResult> GetAllCategoryAffected([FromBody] CategoryAffectedParams categoryAffectedParams)
        {
            try
            {
                var result = await _riskLevelCalculationService.GetAllCategoryAffected(categoryAffectedParams);

                if (result.Status == Status.Failure)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(categoryAffectedParams.ModuleId, categoryAffectedParams.MenuId, "GetAllCategoryAffected - Controller", ex.Message, ex.StackTrace, categoryAffectedParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = null
                });
            }
        }

        [HttpGet("GetCategoryAffectedById/{CategoryAffectedId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> GetCategoryAffectedById(int CategoryAffectedId, long LoginUserId,int MenuId)
        {
            try
            {
                var result = await _riskLevelCalculationService.GetCategoryAffectedById(CategoryAffectedId, LoginUserId, MenuId);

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


        [HttpPost("CreateCategoryAffected")]
        public async Task<IActionResult> CreateCategoryAffected([FromBody] IM_CategoryAffected categoryAffected)
        {
            if (categoryAffected == null)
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
                var result = await _riskLevelCalculationService.CreateCategoryAffected(categoryAffected);
                if (result.Status == Status.Failure)
                {
                    return BadRequest(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(categoryAffected.ModuleId, categoryAffected.MenuId, "CategoryAffected - Controller", ex.Message, ex.StackTrace, categoryAffected.LoginUserId);
                return StatusCode(500, new Result { Status = Status.Failure, Message = Message.Failure, Data = null });
            }
        }

        [HttpPut("UpdateCategoryAffected")]
        public async Task<IActionResult> UpdateCategoryAffected([FromBody] IM_CategoryAffected categoryAffected)
        {
            if (categoryAffected == null)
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
                var result = await _riskLevelCalculationService.UpdateCategoryAffected(categoryAffected);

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


        [HttpDelete("DeleteCategoryAffected/{CategoryAffectedId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> DeleteCategoryAffected(int CategoryAffectedId, long LoginUserId, int MenuId)
        {
            try
            {
                var result = await _riskLevelCalculationService.DeleteCategoryAffected(CategoryAffectedId, LoginUserId, MenuId);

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

        [HttpPut("ReorderCategoryAffected")]
        public async Task<IActionResult> ReorderCategoryAffected([FromBody] List<IM_CategoryAffected> categoryAffected)
        {
            if (categoryAffected == null)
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
                var result = await _riskLevelCalculationService.ReorderCategoryAffected(categoryAffected);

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

        #region Consequence Level
        [HttpPost("GetAllConsequenceLevel")]
        public async Task<IActionResult> GetAllConsequenceLevel([FromBody] ConsequenceLevelParams riskLevelCalculationParams)
        {
            try
            {
                var result = await _riskLevelCalculationService.GetAllConsequenceLevel(riskLevelCalculationParams);

                if (result.Status == Status.Failure)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(riskLevelCalculationParams.ModuleId, riskLevelCalculationParams.MenuId, "GetAllConsequenceLevel - Controller", ex.Message, ex.StackTrace, riskLevelCalculationParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = null
                });
            }
        }

        [HttpGet("GetConsequenceLevelById/{ConsequenceLevelId}/{LoginUserId}")]
        public async Task<IActionResult> GetConsequenceLevelById(int ConsequenceLevelId, long LoginUserId, int MenuId)
        {
            try
            {
                var result = await _riskLevelCalculationService.GetConsequenceLevelById(ConsequenceLevelId, LoginUserId, MenuId);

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

        [HttpPost("CreateConsequenceLevel")]
        public async Task<IActionResult> CreateConsequenceLevel([FromBody] IM_ConsequenceLevel consequenceLevel)
        {
            if (consequenceLevel == null)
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
                var result = await _riskLevelCalculationService.CreateConsequenceLevel(consequenceLevel);
                if (result.Status == Status.Failure)
                {
                    return BadRequest(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(consequenceLevel.ModuleId, consequenceLevel.MenuId, "ConsequenceLevel - Controller", ex.Message, ex.StackTrace, consequenceLevel.LoginUserId);
                return StatusCode(500, new Result { Status = Status.Failure, Message = Message.Failure, Data = null });
            }
        }

        [HttpPut("UpdateConsequenceLevel")]
        public async Task<IActionResult> UpdateConsequenceLevel([FromBody] IM_ConsequenceLevel consequenceLevel)
        {
            if (consequenceLevel == null)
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
                var result = await _riskLevelCalculationService.UpdateConsequenceLevel(consequenceLevel);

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

        [HttpDelete("DeleteConsequenceLevel/{ConsequenceLevelId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> DeleteConsequenceLevel(int ConsequenceLevelId, long LoginUserId, int MenuId)
        {
            try
            {
                var result = await _riskLevelCalculationService.DeleteConsequenceLevel(ConsequenceLevelId, LoginUserId, MenuId);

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

        [HttpPut("ReorderConsequenceLevel")]
        public async Task<IActionResult> ReorderConsequenceLevel([FromBody] List<IM_ConsequenceLevel> consequenceLevel)
        {
            if (consequenceLevel == null)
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
                var result = await _riskLevelCalculationService.ReorderConsequenceLevel(consequenceLevel);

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

        #region Consequence
        [HttpPost("GetAllConsequence")]
        public async Task<IActionResult> GetAllConsequence([FromBody] ConsequenceParams riskLevelCalculationParams)
        {
            try
            {
                var result = await _riskLevelCalculationService.GetAllConsequence(riskLevelCalculationParams);

                if (result.Status == Status.Failure)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(riskLevelCalculationParams.ModuleId, riskLevelCalculationParams.MenuId, "GetAllConsequence - Controller", ex.Message, ex.StackTrace, riskLevelCalculationParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = null
                });
            }
        }

        [HttpGet("GetConsequenceById/{ConsequenceId}/{LoginUserId}")]
        public async Task<IActionResult> GetConsequenceById(int ConsequenceId, long LoginUserId, int MenuId)
        {
            try
            {
                var result = await _riskLevelCalculationService.GetConsequenceById(ConsequenceId, LoginUserId, MenuId);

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

        [HttpPost("CreateConsequence")]
        public async Task<IActionResult> CreateConsequence([FromBody] IM_Consequence consequence)
        {
            if (consequence == null)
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
                var result = await _riskLevelCalculationService.CreateConsequence(consequence);
                if (result.Status == Status.Failure)
                {
                    return BadRequest(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(consequence.ModuleId, consequence.MenuId, "consequence - Controller", ex.Message, ex.StackTrace, consequence.LoginUserId);
                return StatusCode(500, new Result { Status = Status.Failure, Message = Message.Failure, Data = null });
            }
        }

        [HttpPut("UpdateConsequence")]
        public async Task<IActionResult> UpdateConsequence([FromBody] IM_Consequence consequence)
        {
            if (consequence == null)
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
                var result = await _riskLevelCalculationService.UpdateConsequence(consequence);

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

        [HttpDelete("DeleteConsequence/{ConsequenceId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> DeleteConsequence(int ConsequenceId, long LoginUserId, int MenuId)
        {
            try
            {
                var result = await _riskLevelCalculationService.DeleteConsequence(ConsequenceId, LoginUserId, MenuId);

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

        [HttpPut("ReorderConsequence")]
        public async Task<IActionResult> ReorderConsequence([FromBody] List<IM_Consequence> consequence)
        {
            if (consequence == null)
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
                var result = await _riskLevelCalculationService.ReorderConsequence(consequence);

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

        #region Likelihood
        [HttpPost("GetAllLikelihood")]
        public async Task<IActionResult> GetAllLikelihood([FromBody] LikelihoodParams riskLevelCalculationParams)
        {
            try
            {
                var result = await _riskLevelCalculationService.GetAllLikelihood(riskLevelCalculationParams);

                if (result.Status == Status.Failure)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(riskLevelCalculationParams.ModuleId, riskLevelCalculationParams.MenuId, "GetAllLikelihood - Controller", ex.Message, ex.StackTrace, riskLevelCalculationParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = null
                });
            }
        }

        [HttpGet("GetLikelihoodById/{LikelihoodId}/{LoginUserId}")]
        public async Task<IActionResult> GetLikelihoodById(int LikelihoodId, long LoginUserId, int MenuId)
        {
            try
            {
                var result = await _riskLevelCalculationService.GetLikelihoodById(LikelihoodId, LoginUserId, MenuId);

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

        [HttpPost("CreateLikelihood")]
        public async Task<IActionResult> CreateLikelihood([FromBody] IM_Likelihood likelihood)
        {
            if (likelihood == null)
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
                var result = await _riskLevelCalculationService.CreateLikelihood(likelihood);
                if (result.Status == Status.Failure)
                {
                    return BadRequest(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(likelihood.ModuleId, likelihood.MenuId, "Likelihood - Controller", ex.Message, ex.StackTrace, likelihood.LoginUserId);
                return StatusCode(500, new Result { Status = Status.Failure, Message = Message.Failure, Data = null });
            }
        }

        [HttpPut("UpdateLikelihood")]
        public async Task<IActionResult> UpdateLikelihood([FromBody] IM_Likelihood likelihood)
        {
            if (likelihood == null)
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
                var result = await _riskLevelCalculationService.UpdateLikelihood(likelihood);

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

        [HttpDelete("DeleteLikelihood/{LikelihoodId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> DeleteLikelihood(int LikelihoodId, long LoginUserId, int MenuId)
        {
            try
            {
                var result = await _riskLevelCalculationService.DeleteLikelihood(LikelihoodId, LoginUserId, MenuId);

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

        [HttpPut("ReorderLikelihood")]
        public async Task<IActionResult> ReorderLikelihood([FromBody] List<IM_Likelihood> likelihood)
        {
            if (likelihood == null)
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
                var result = await _riskLevelCalculationService.ReorderLikelihood(likelihood);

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

        #region Incident Risk Level
        [HttpPost("GetAllIncidentRiskLevel")]
        public async Task<IActionResult> GetAllIncidentRiskLevel([FromBody] IncidentRiskLevelParams riskLevelCalculationParams)
        {
            try
            {
                var result = await _riskLevelCalculationService.GetAllIncidentRiskLevel(riskLevelCalculationParams);

                if (result.Status == Status.Failure)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(riskLevelCalculationParams.ModuleId, riskLevelCalculationParams.MenuId, "GetAllIncidentRiskLevel - Controller", ex.Message, ex.StackTrace, riskLevelCalculationParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = null
                });
            }
        }

        [HttpGet("GetIncidentRiskLevelById/{IncidentRiskLevelId}/{LoginUserId}")]
        public async Task<IActionResult> GetIncidentRiskLevelById(int IncidentRiskLevelId, long LoginUserId, int MenuId)
        {
            try
            {
                var result = await _riskLevelCalculationService.GetIncidentRiskLevelById(IncidentRiskLevelId, LoginUserId, MenuId);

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

        [HttpPost("CreateIncidentRiskLevel")]
        public async Task<IActionResult> CreateIncidentRiskLevel([FromBody] IM_IncidentRiskLevel incidentRiskLevel)
        {
            if (incidentRiskLevel == null)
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
                var result = await _riskLevelCalculationService.CreateIncidentRiskLevel(incidentRiskLevel);
                if (result.Status == Status.Failure)
                {
                    return BadRequest(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentRiskLevel.ModuleId, incidentRiskLevel.MenuId, "incidentRiskLevel - Controller", ex.Message, ex.StackTrace, incidentRiskLevel.LoginUserId);
                return StatusCode(500, new Result { Status = Status.Failure, Message = Message.Failure, Data = null });
            }
        }

        [HttpPut("UpdateIncidentRiskLevel")]
        public async Task<IActionResult> UpdateIncidentRiskLevel([FromBody] IM_IncidentRiskLevel incidentRiskLevel)
        {
            if (incidentRiskLevel == null)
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
                var result = await _riskLevelCalculationService.UpdateIncidentRiskLevel(incidentRiskLevel);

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

        [HttpDelete("DeleteIncidentRiskLevel/{IncidentRiskLevelId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> DeleteIncidentRiskLevel(int IncidentRiskLevelId, long LoginUserId, int MenuId)
        {
            try
            {
                var result = await _riskLevelCalculationService.DeleteIncidentRiskLevel(IncidentRiskLevelId, LoginUserId, MenuId);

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

        [HttpPut("ReorderIncidentRiskLevel")]
        public async Task<IActionResult> ReorderIncidentRiskLevel([FromBody] List<IM_IncidentRiskLevel> incidentRiskLevels)
        {
            if (incidentRiskLevels == null)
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
                var result = await _riskLevelCalculationService.ReorderIncidentRiskLevel(incidentRiskLevels);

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

        #region Incident Risk Level Calculation
        [HttpPost("GetAllIncidentRiskLevelCalculation")]
        public async Task<IActionResult> GetAllIncidentRiskLevelCalculation([FromBody] IncidentRiskLevelCalculationParams riskLevelCalculationParams)
        {
            try
            {
                var result = await _riskLevelCalculationService.GetAllIncidentRiskLevelCalculation(riskLevelCalculationParams);

                if (result.Status == Status.Failure)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(riskLevelCalculationParams.ModuleId, riskLevelCalculationParams.MenuId, "GetAllIncidentRiskLevelCalculation - Controller", ex.Message, ex.StackTrace, riskLevelCalculationParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = null
                });
            }
        }

        [HttpPut("SaveIncidentRiskLevelCalculation")]
        public async Task<IActionResult> SaveIncidentRiskLevelCalculation([FromBody] IncidentRiskLevelCalculationParams incidentRiskLevelCalculationParams)
        {
            if (incidentRiskLevelCalculationParams == null)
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
                var result = await _riskLevelCalculationService.SaveIncidentRiskLevelCalculation(incidentRiskLevelCalculationParams);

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
    }
}
