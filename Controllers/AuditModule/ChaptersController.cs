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
    [Route("api/templates/{templateId}/chapters")]
    [ApiController]
    public class ChaptersController : ControllerBase
    {
        private readonly IChapterService _chapterService;
        private readonly ILogger<ChaptersController> _logger;

        public ChaptersController(IChapterService chapterService, ILogger<ChaptersController> logger)
        {
            _chapterService = chapterService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<Result>> GetChaptersByTemplateId(int templateId)
        {
            try
            {
                _logger.LogInformation($"Fetching chapters for template ID: {templateId}");
                var result = await _chapterService.GetChaptersByTemplateIdAsync(templateId);
                return result.Status == Status.Success ? Ok(result) : NotFound(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching chapters for template ID: {TemplateId}", templateId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = "Internal server error",
                    Data = null
                });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Result>> GetChapterById(int templateId, int id)
        {
            try
            {
                _logger.LogInformation($"Fetching chapter with ID: {id} for template ID: {templateId}");
                var result = await _chapterService.GetChapterByIdAsync(templateId, id);
                return result.Status == Status.Success ? Ok(result) : NotFound(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching chapter with ID: {ChapterId} for template ID: {TemplateId}", id, templateId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = "Internal server error",
                    Data = null
                });
            }
        }

        [HttpPost]
        public async Task<ActionResult<Result>> CreateChapter(int templateId, [FromBody] AM_Chapter chapter)
        {
            try
            {
                _logger.LogInformation($"Creating chapter for template ID: {templateId}");
                if (!ModelState.IsValid)
                {
                    return BadRequest(new Result
                    {
                        Status = Status.Failure,
                        Message = "Invalid chapter data",
                        Data = null
                    });
                }

                var result = await _chapterService.CreateChapterAsync(templateId, chapter);
                return result.Status == Status.Success
                    ? CreatedAtAction(nameof(GetChapterById), new { templateId, id = ((AM_Chapter)result.Data).Id }, result)
                    : BadRequest(result);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Database error creating chapter for template ID: {TemplateId}", templateId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = "Database error: Unable to create chapter",
                    Data = null
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating chapter for template ID: {TemplateId}", templateId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = "Internal server error",
                    Data = null
                });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Result>> UpdateChapter(int templateId, int id, [FromBody] AM_Chapter chapter)
        {
            try
            {
                _logger.LogInformation($"Updating chapter with ID: {id} for template ID: {templateId}");
                if (!ModelState.IsValid)
                {
                    return BadRequest(new Result
                    {
                        Status = Status.Failure,
                        Message = "Invalid chapter data",
                        Data = null
                    });
                }

                var result = await _chapterService.UpdateChapterAsync(templateId, id, chapter);
                return result.Status == Status.Success ? Ok(result) : NotFound(result);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Database error updating chapter with ID: {ChapterId} for template ID: {TemplateId}", id, templateId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = "Database error: Unable to update chapter",
                    Data = null
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating chapter with ID: {ChapterId} for template ID: {TemplateId}", id, templateId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = "Internal server error",
                    Data = null
                });
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<Result>> DeleteChapter(int templateId, int id)
        {
            try
            {
                _logger.LogInformation($"Deleting chapter with ID: {id} for template ID: {templateId}");
                var result = await _chapterService.DeleteChapterAsync(templateId, id);
                return result.Status == Status.Success ? Ok(result) : NotFound(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting chapter with ID: {ChapterId} for template ID: {TemplateId}", id, templateId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = "Internal server error",
                    Data = null
                });
            }
        }

        [HttpPut("{id}/displayorder")]
        public async Task<ActionResult<Result>> UpdateChapterDisplayOrder(int templateId, int id, [FromBody] int displayOrder)
        {
            try
            {
                _logger.LogInformation($"Updating display order for chapter ID: {id} in template ID: {templateId}");
                var result = await _chapterService.UpdateChapterDisplayOrderAsync(templateId, id, displayOrder);
                return result.Status == Status.Success ? Ok(result) : BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating display order for chapter ID: {ChapterId} in template ID: {TemplateId}", id, templateId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = "Internal server error",
                    Data = null
                });
            }
        }

        [HttpPut("reorder")]
        public async Task<ActionResult<Result>> ReorderChapters(int templateId, [FromBody] Dictionary<int, int> chapterOrders)
        {
            try
            {
                _logger.LogInformation($"Reordering chapters for template ID: {templateId}");
                var result = await _chapterService.ReorderChaptersAsync(templateId, chapterOrders);
                return result.Status == Status.Success ? Ok(result) : BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error reordering chapters for template ID: {TemplateId}", templateId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = "Internal server error",
                    Data = null
                });
            }
        }





        [HttpGet("all")]
public async Task<ActionResult<Result>> GetAllChapters()
{
    try
    {
        _logger.LogInformation("Fetching all chapters");
        var result = await _chapterService.GetAllChapterAsync();
        return result.Status == Status.Success ? Ok(result) : NotFound(result);
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error fetching all chapters");
        return StatusCode(500, new Result
        {
            Status = Status.Failure,
            Message = "Internal server error",
            Data = null
        });
    }
}        
        [HttpGet("{chapterId}/questions")]
        public async Task<IActionResult>GetChapterwithQustion(int chapterId)
        {
            var result = await _chapterService.GetChapterWithQustions(chapterId);
            return Ok(result);
        }
    }
}