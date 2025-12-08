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

namespace WebAPI.Controllers.AuditModule
{
   // [Authorize]
    [Route("api/chapters/{chapterId}/standards")]
    [ApiController]
    public class StandardsController : ControllerBase
    {
        private readonly IStandardService _standardService;
        private readonly ILogger<StandardsController> _logger;

        public StandardsController(IStandardService standardService, ILogger<StandardsController> logger)
        {
            _standardService = standardService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<Result>> GetStandardsByChapterId(int chapterId)
        {
            try
            {
                _logger.LogInformation($"Fetching standards for chapter ID: {chapterId}");
                var result = await _standardService.GetStandardsByChapterIdAsync(chapterId);
                return result.Status == Status.Success ? Ok(result) : NotFound(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching standards for chapter ID: {ChapterId}", chapterId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = "Internal server error",
                    Data = null
                });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Result>> GetStandardById(int chapterId, int id)
        {
            try
            {
                _logger.LogInformation($"Fetching standard with ID: {id} for chapter ID: {chapterId}");
                var result = await _standardService.GetStandardByIdAsync(chapterId, id);
                return result.Status == Status.Success ? Ok(result) : NotFound(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching standard with ID: {StandardId} for chapter ID: {ChapterId}", id, chapterId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = "Internal server error",
                    Data = null
                });
            }
        }

        [HttpPost]
        public async Task<ActionResult<Result>> CreateStandard(int chapterId, [FromBody] AM_Standard standard)
        {
            try
            {
                _logger.LogInformation($"Creating standard for chapter ID: {chapterId}");
                if (!ModelState.IsValid)
                {
                    return BadRequest(new Result
                    {
                        Status = Status.Failure,
                        Message = "Invalid standard data",
                        Data = null
                    });
                }

                var result = await _standardService.CreateStandardAsync(chapterId, standard);
                return result.Status == Status.Success
                    ? CreatedAtAction(nameof(GetStandardById), new { chapterId, id = ((AM_Standard)result.Data).Id }, result)
                    : BadRequest(result);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Database error creating standard for chapter ID: {ChapterId}", chapterId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = "Database error: Unable to create standard",
                    Data = null
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating standard for chapter ID: {ChapterId}", chapterId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = "Internal server error",
                    Data = null
                });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Result>> UpdateStandard(int chapterId, int id, [FromBody] AM_Standard standard)
        {
            try
            {
                _logger.LogInformation($"Updating standard with ID: {id} for chapter ID: {chapterId}");
                if (!ModelState.IsValid)
                {
                    return BadRequest(new Result
                    {
                        Status = Status.Failure,
                        Message = "Invalid standard data",
                        Data = null
                    });
                }

                var result = await _standardService.UpdateStandardAsync(chapterId, id, standard);
                return result.Status == Status.Success ? Ok(result) : NotFound(result);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Database error updating standard with ID: {StandardId} for chapter ID: {ChapterId}", id, chapterId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = "Database error: Unable to update standard",
                    Data = null
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating standard with ID: {StandardId} for chapter ID: {ChapterId}", id, chapterId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = "Internal server error",
                    Data = null
                });
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<Result>> DeleteStandard(int chapterId, int id)
        {
            try
            {
                _logger.LogInformation($"Deleting standard with ID: {id} for chapter ID: {chapterId}");
                var result = await _standardService.DeleteStandardAsync(chapterId, id);
                return result.Status == Status.Success ? Ok(result) : NotFound(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting standard with ID: {StandardId} for chapter ID: {ChapterId}", id, chapterId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = "Internal server error",
                    Data = null
                });
            }
        }

        [HttpPut("{id}/displayorder")]
        public async Task<ActionResult<Result>> UpdateStandardDisplayOrder(int chapterId, int id, [FromBody] int displayOrder)
        {
            try
            {
                _logger.LogInformation($"Updating display order for standard ID: {id} in chapter ID: {chapterId}");
                var result = await _standardService.UpdateStandardDisplayOrderAsync(chapterId, id, displayOrder);
                return result.Status == Status.Success ? Ok(result) : BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating display order for standard ID: {StandardId} in chapter ID: {ChapterId}", id, chapterId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = "Internal server error",
                    Data = null
                });
            }
        }

        [HttpPut("reorder")]
        public async Task<ActionResult<Result>> ReorderStandards(int chapterId, [FromBody] Dictionary<int, int> standardOrders)
        {
            try
            {
                _logger.LogInformation($"Reordering standards for chapter ID: {chapterId}");
                var result = await _standardService.ReorderStandardsAsync(chapterId, standardOrders);
                return result.Status == Status.Success ? Ok(result) : BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error reordering standards for chapter ID: {ChapterId}", chapterId);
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