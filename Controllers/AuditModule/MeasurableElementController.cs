

using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.AuditModule;
using WebAPI.Services.AuditModule;
using WebAPI.Models.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using WebAPI.Services.Contracts.AuditModule;
using System.Linq;

namespace WebAPI.Controllers.AuditModule
{
  

   // [Authorize]
    [Route("api")]
    [ApiController]
    public class MeasurableElementController : ControllerBase
    {
        private readonly IMeasurableElementService _service;
        private readonly ILogger<MeasurableElementController> _logger;

        public MeasurableElementController(IMeasurableElementService service, ILogger<MeasurableElementController> logger)
        {
            _service = service;
            _logger = logger;
        }

        
        // GET: api/standards/{standardId}/measurable-elements
        [HttpGet("standards/{standardId}/measurable-elements")]
        public async Task<ActionResult<Result>> GetByStandardId(int standardId)
        {
            try
            {
                _logger.LogInformation($"Fetching measurable elements for standard ID: {standardId}");
                var result = await _service.GetMEsByStandardIdAsync(standardId);
                return result.Status == Status.Success ? Ok(result) : NotFound(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching measurable elements for standard ID: {StandardId}", standardId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = "Internal server error",
                    Data = null
                });
            }
        }

        // POST: api/standards/{standardId}/measurable-elements
        [HttpPost("standards/{standardId}/measurable-elements")]
        public async Task<ActionResult<Result>> AddMeasurableElementToStandard(int standardId, [FromBody] am_MeasurableElement entity)
        {
            try
            {
                _logger.LogInformation($"Creating measurable element for standard ID: {standardId}");
                if (!ModelState.IsValid || entity == null)
                {
                    return BadRequest(new Result
                    {
                        Status = Status.Failure,
                        Message = "Invalid measurable element data",
                        Data = null
                    });
                }

                var result = await _service.CreateMEAsync(standardId, entity);
                return result.Status == Status.Success
                    ? CreatedAtAction(nameof(GetByStandardId), new { standardId }, result)
                    : BadRequest(result);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Database error creating measurable element for standard ID: {StandardId}", standardId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = "Database error: Unable to create measurable element",
                    Data = null
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating measurable element for standard ID: {StandardId}", standardId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = "Internal server error",
                    Data = null
                });
            }
        }

        // GET: api/standards/{standardId}/measurable-elements/{id}
        [HttpGet("standards/{standardId}/measurable-elements/{id}")]
        public async Task<ActionResult<Result>> GetById(int standardId, int id)
        {
            try
            {
                _logger.LogInformation($"Fetching measurable element ID: {id} for standard ID: {standardId}");
                var result = await _service.GetMEByIdAsync(standardId, id);
                return result.Status == Status.Success && result.Data != null
                    ? Ok(result)
                    : NotFound(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching measurable element ID: {Id} for standard ID: {StandardId}", id, standardId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = "Internal server error",
                    Data = null
                });
            }
        }

        // PUT: api/standards/{standardId}/measurable-elements/{id}
        [HttpPut("standards/{standardId}/measurable-elements/{id}")]
        public async Task<ActionResult<Result>> UpdateMeasurableElement(int standardId, int id, [FromBody] am_MeasurableElement entity)
        {
            try
            {
                _logger.LogInformation($"Updating measurable element ID: {id} for standard ID: {standardId}");
                if (!ModelState.IsValid || entity == null)
                {
                    return BadRequest(new Result
                    {
                        Status = Status.Failure,
                        Message = "Invalid measurable element data",
                        Data = null
                    });
                }

                var result = await _service.UpdateMEAsync(standardId, id, entity);
                return result.Status == Status.Success
                    ? Ok(result)
                    : BadRequest(result);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Database error updating measurable element ID: {Id} for standard ID: {StandardId}", id, standardId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = "Database error: Unable to update measurable element",
                    Data = null
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating measurable element ID: {Id} for standard ID: {StandardId}", id, standardId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = "Internal server error",
                    Data = null
                });
            }
        }

        // DELETE: api/standards/{standardId}/measurable-elements/{id}
        [HttpDelete("standards/{standardId}/measurable-elements/{id}")]
        public async Task<ActionResult<Result>> DeleteMeasurableElement(int standardId, int id)
        {
            try
            {
                _logger.LogInformation($"Deleting measurable element ID: {id} for standard ID: {standardId}");
                var result = await _service.DeleteMEAsync(standardId, id);
                return result.Status == Status.Success ? Ok(result) : NotFound(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting measurable element ID: {Id} for standard ID: {StandardId}", id, standardId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = "Internal server error",
                    Data = null
                });
            }
        }

        // PUT: api/standards/{standardId}/measurable-elements/{id}/displayorder
        [HttpPut("standards/{standardId}/measurable-elements/{id}/displayorder")]
        public async Task<ActionResult<Result>> UpdateDisplayOrder(int standardId, int id, [FromBody] int displayOrder)
        {
            try
            {
                _logger.LogInformation($"Updating display order for measurable element ID: {id} for standard ID: {standardId}");
                var result = await _service.UpdateMEDisplayOrderAsync(standardId, id, displayOrder);
                return result.Status == Status.Success ? Ok(result) : BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating display order for measurable element ID: {Id} for standard ID: {StandardId}", id, standardId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = "Internal server error",
                    Data = null
                });
            }
        }

        // PUT: api/standards/{standardId}/measurable-elements/reorder
        [HttpPut("standards/{standardId}/measurable-elements/reorder")]
        public async Task<ActionResult<Result>> ReOrder(int standardId, [FromBody] Dictionary<int, int> meOrders)
        {
            try
            {
                _logger.LogInformation($"Reordering measurable elements for standard ID: {standardId}");
                if (meOrders == null || !meOrders.Any())
                {
                    return BadRequest(new Result
                    {
                        Status = Status.Failure,
                        Message = "Invalid reorder data",
                        Data = null
                    });
                }

                var result = await _service.ReorderMEsAsync(standardId, meOrders);
                return result.Status == Status.Success ? Ok(result) : BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error reordering measurable elements for standard ID: {StandardId}", standardId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = "Internal server error",
                    Data = null
                });
            }
        }
    }
}