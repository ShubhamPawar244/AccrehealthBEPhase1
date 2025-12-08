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
  
  //  [Authorize]
    [ApiController]
    [Route("api/templates/{templateId}/sections")]
    public class SectionController : ControllerBase
    {
        private readonly ISectionService _sectionService;
        private readonly ILogger<SectionController> _logger;

        public SectionController(ISectionService sectionService, ILogger<SectionController> logger)
        {
            _sectionService = sectionService;
            _logger = logger;
        }

        /// <summary>
        /// Get all sections by template ID
        /// </summary>
        /// <param name="templateId">Template ID</param>
        /// <returns>Sections</returns>
        [HttpGet]
        public async Task<ActionResult<Result>> GetSectionsByTemplateId(int templateId)
        {
            try
            {
                _logger.LogInformation($"Fetching sections for template ID: {templateId}");
                var result = await _sectionService.GetSectionsByTemplateIdAsync(templateId);

                if (result.Status == Status.Failure)
                    return BadRequest(result);

                if (result.Message == Message.NoRecord)
                    return Ok(new Result { Status = Status.Success, Message = Message.NoRecord, Data = null });

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching sections for template ID: {TemplateId}", templateId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = $"An error occurred while retrieving sections: {ex.Message}",
                    Data = null
                });
            }
        }

        /// <summary>
        /// Get section by ID
        /// </summary>
        /// <param name="templateId">Template ID</param>
        /// <param name="id">Section ID</param>
        /// <returns>Section details</returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<Result>> GetSectionById(int templateId, int id)
        {
            try
            {
                _logger.LogInformation($"Fetching section with ID: {id} for template ID: {templateId}");
                var result = await _sectionService.GetSectionByIdAsync(templateId, id);

                if (result.Status == Status.Failure)
                    return BadRequest(result);

                if (result.Message == Message.NoRecord)
                    return NotFound(new Result { Status = Status.Success, Message = Message.NoRecord, Data = null });

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching section with ID: {SectionId} for template ID: {TemplateId}", id, templateId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = $"An error occurred while retrieving the section: {ex.Message}",
                    Data = null
                });
            }
        }

        /// <summary>
        /// Create a new section
        /// </summary>
        /// <param name="templateId">Template ID</param>
        /// <param name="section">Section data</param>
        /// <returns>Created section</returns>
        [HttpPost]
        public async Task<ActionResult<Result>> CreateSection(int templateId, [FromBody] AM_Section section)
        {
            try
            {
                _logger.LogInformation($"Creating section for template ID: {templateId}");
                if (section == null)
                    return BadRequest(new Result { Status = Status.Failure, Message = Message.InvalidPayload, Data = null });

                var result = await _sectionService.CreateSectionAsync(templateId, section);

                if (result.Status == Status.Failure)
                    return BadRequest(result);

                if (result.Message == Message.NoRecord)
                    return NotFound(result);

                return CreatedAtAction(nameof(GetSectionById), new { templateId, id = ((AM_Section)result.Data).Id }, result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating section for template ID: {TemplateId}", templateId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = $"An error occurred while creating the section: {ex.Message}",
                    Data = null
                });
            }
        }

        /// <summary>
        /// Update an existing section
        /// </summary>
        /// <param name="templateId">Template ID</param>
        /// <param name="id">Section ID</param>
        /// <param name="section">Updated section data</param>
        /// <returns>Updated section</returns>
        [HttpPut("{id}")]
        public async Task<ActionResult<Result>> UpdateSection(int templateId, int id, [FromBody] AM_Section section)
        {
            try
            {
                _logger.LogInformation($"Updating section with ID: {id} for template ID: {templateId}");
                if (section == null)
                    return BadRequest(new Result { Status = Status.Failure, Message = Message.InvalidPayload, Data = null });

                var result = await _sectionService.UpdateSectionAsync(templateId, id, section);

                if (result.Status == Status.Failure)
                    return BadRequest(result);

                if (result.Message == Message.NoRecord)
                    return NotFound(result);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating section with ID: {SectionId} for template ID: {TemplateId}", id, templateId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = $"An error occurred while updating the section: {ex.Message}",
                    Data = null
                });
            }
        }

        /// <summary>
        /// Delete a section
        /// </summary>
        /// <param name="templateId">Template ID</param>
        /// <param name="id">Section ID</param>
        /// <returns>Delete result</returns>
        [HttpDelete("{id}")]
        public async Task<ActionResult<Result>> DeleteSection(int templateId, int id)
        {
            try
            {
                _logger.LogInformation($"Deleting section with ID: {id} for template ID: {templateId}");
                var result = await _sectionService.DeleteSectionAsync(templateId, id);

                if (result.Status == Status.Failure)
                    return BadRequest(result);

                if (result.Message == Message.NoRecord)
                    return NotFound(result);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting section with ID: {SectionId} for template ID: {TemplateId}", id, templateId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = $"An error occurred while deleting the section: {ex.Message}",
                    Data = null
                });
            }
        }

        /// <summary>
        /// Update section display order
        /// </summary>
        /// <param name="templateId">Template ID</param>
        /// <param name="id">Section ID</param>
        /// <param name="displayOrder">New display order</param>
        /// <returns>Update result</returns>
        [HttpPatch("{id}/order")]
        public async Task<ActionResult<Result>> UpdateSectionDisplayOrder(int templateId, int id, [FromBody] int displayOrder)
        {
            try
            {
                _logger.LogInformation($"Updating display order for section ID: {id} in template ID: {templateId}");
                var result = await _sectionService.UpdateSectionDisplayOrderAsync(templateId, id, displayOrder);

                if (result.Status == Status.Failure)
                    return BadRequest(result);

                if (result.Message == Message.NoRecord)
                    return NotFound(result);

                return Ok(result);
            }
            catch (Exception ex)
            { 
                _logger.LogError(ex, "Error updating display order for section ID: {SectionId} in template ID: {TemplateId}", id, templateId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = $"An error occurred while updating section order: {ex.Message}",
                    Data = null
                });
            }
        }
    }
}