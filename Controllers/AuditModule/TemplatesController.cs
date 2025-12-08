using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;
using WebAPI.Models.AuditModule;
using WebAPI.Services.AuditModule;
using WebAPI.Models.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Collections.Generic;

namespace WebAPI.Controllers.AuditModule
{
   
    //[Authorize]
    [Route("api/templates")]
    [ApiController]
    public class TemplatesController : ControllerBase
    {
        private readonly ITemplateService _templateService;
        private readonly ILogger<TemplatesController> _logger;

        public TemplatesController(ITemplateService templateService, ILogger<TemplatesController> logger)
        {
            _templateService = templateService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<Result>> GetAllTemplates()
        {
            try
            {
                _logger.LogInformation("Fetching all templates");
                var result = await _templateService.GetAllTemplatesAsync();
                
                if (result.Status == Status.Success && result.Message == Message.NoRecord)
                    return Ok(new Result { Status = Status.Success, Message = Message.NoRecord, Data = new List<AM_Template>() });
                    
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all templates");
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = "Internal server error",
                    Data = null
                });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Result>> GetTemplateById(int id)
        {
            try
            {
                _logger.LogInformation($"Fetching template with ID: {id}");
                var result = await _templateService.GetTemplateByIdAsync(id);
                
                if (result.Status == Status.Success && result.Message == Message.NoRecord)
                    return NotFound(result);
                    
                return result.Status == Status.Success ? Ok(result) : BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching template with ID: {TemplateId}", id);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = "Internal server error",
                    Data = null
                });
            }
        }

        [HttpPost]
        public async Task<ActionResult<Result>> CreateTemplate([FromBody] AM_Template template)
        {
            try
            {
                _logger.LogInformation("Creating new template");
                
                if (!ModelState.IsValid)
                {
                    return BadRequest(new Result
                    {
                        Status = Status.Failure,
                        Message = "Invalid template data",
                        Data = ModelState.Values
                    });
                }

                var result = await _templateService.CreateTemplateAsync(template);
                
                if (result.Status == Status.Success)
                    return CreatedAtAction(nameof(GetTemplateById), new { id = ((AM_Template)result.Data).Id }, result);
                else
                    return BadRequest(result);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Database error creating template");
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = "Database error: Unable to create template",
                    Data = null
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating template");
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = "Internal server error",
                    Data = null
                });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Result>> UpdateTemplate(int id, [FromBody] AM_Template template)
        {
            try
            {
                _logger.LogInformation($"Updating template with ID: {id}");
                
                if (!ModelState.IsValid)
                {
                    return BadRequest(new Result
                    {
                        Status = Status.Failure,
                        Message = "Invalid template data",
                        Data = ModelState.Values
                    });
                }

                var result = await _templateService.UpdateTemplateAsync(id, template);
                
                if (result.Status == Status.Success && result.Message == Message.NoRecord)
                    return NotFound(result);
                    
                return result.Status == Status.Success ? Ok(result) : BadRequest(result);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Database error updating template with ID: {TemplateId}", id);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = "Database error: Unable to update template",
                    Data = null
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating template with ID: {TemplateId}", id);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = "Internal server error",
                    Data = null
                });
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<Result>> DeleteTemplate(int id)
        {
            try
            {
                _logger.LogInformation($"Deleting template with ID: {id}");
                var result = await _templateService.DeleteTemplateAsync(id);
                
                if (result.Status == Status.Success && result.Message == Message.NoRecord)
                    return NotFound(result);
                    
                return result.Status == Status.Success ? Ok(result) : BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting template with ID: {TemplateId}", id);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = "Internal server error",
                    Data = null
                });
            }
        }

        [HttpGet("{id}/qrcode")]
        public async Task<ActionResult<Result>> GenerateQrCode(int id)
        {
            try
            {
                _logger.LogInformation($"Generating QR code for template ID: {id}");
                var result = await _templateService.GenerateQrCodeAsync(id);
                
                if (result.Status == Status.Success && result.Message == Message.NoRecord)
                    return NotFound(result);
                    
                return result.Status == Status.Success ? Ok(result) : BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating QR code for template ID: {TemplateId}", id);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = "Internal server error",
                    Data = null
                });
            }
        }

        [HttpGet("{id}/details")]
        public async Task<ActionResult<Result>> GetTemplateDetails(int id)
        {
            try
            {
                _logger.LogInformation($"Fetching template details for ID: {id}");
                var result = await _templateService.GetTemplateDetailsAsync(id);
                
                if (result.Status == Status.Success && result.Message == Message.NoRecord)
                    return NotFound(result);
                    
                return result.Status == Status.Success ? Ok(result) : BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching template details for ID: {TemplateId}", id);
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