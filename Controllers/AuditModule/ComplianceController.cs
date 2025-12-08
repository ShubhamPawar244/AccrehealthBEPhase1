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
using System.Security.Claims;
using System.Linq;
using System.Text;
using WebAPI.Services.Implementation.Common;
using WebAPI.Services.Contracts.Common;
using System.Security.Policy;

namespace WebAPI.Controllers.AuditModule
{
   // [Authorize]
    [Route("api/compliance-mappings")]
    [ApiController]
    public class ComplianceMappingsController : ControllerBase
    {
        private readonly IComplianceService _complianceMappingService;
        private readonly ILogger<ComplianceMappingsController> _logger;

        public ComplianceMappingsController(
            IComplianceService complianceMappingService,
            ILogger<ComplianceMappingsController> logger)
        {
            _complianceMappingService = complianceMappingService;
            _logger = logger;
        }


        
        [HttpGet]
        public async Task<ActionResult<Result>> GetAllComplianceMappings()
        {
            try
            {
                _logger.LogInformation("Fetching all compliance mappings");
                var result = await _complianceMappingService.GetAllComplianceMappingsAsync();

                // ✅ Check null or failure
                if (result == null)
                {
                    return NotFound(new Result
                    {
                        Status = Status.Failure,
                        Message = "No compliance mappings found",
                        Data = null
                    });
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                // ✅ Log full exception
                _logger.LogError(ex, "Error fetching all compliance mappings");
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = $"Internal server error: {ex.Message}",
                    Data = null
                });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Result>> GetComplianceMappingById(int id)
        {
            try
            {
                _logger.LogInformation($"Fetching compliance mapping with ID: {id}");
                var result = await _complianceMappingService.GetComplianceMappingByIdAsync(id);
                return result?.Status == Status.Success ? Ok(result) : NotFound(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching compliance mapping with ID: {MappingId}", id);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = $"Internal server error: {ex.Message}",
                    Data = null
                });
            }
        }
        [HttpPost]
        public async Task<ActionResult<Result>> CreateComplianceMapping([FromBody] AM_Compliance mapping)
        {
            try
            {
                _logger.LogInformation("Creating compliance mapping");
                if (!ModelState.IsValid)
                {
                    return BadRequest(new Result
                    {
                        Status = Status.Failure,
                        Message = "Invalid compliance mapping data",
                        Data = null
                    });
                }

                var result = await _complianceMappingService.CreateComplianceMappingAsync(mapping);
                return result.Status == Status.Success
                    ? CreatedAtAction(nameof(GetComplianceMappingById), new { id = ((AM_Compliance)result.Data).Id }, result)
                    : BadRequest(result);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Database error creating compliance mapping");
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = $"Database error: {ex.Message}",
                    Data = null
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating compliance mapping");
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = $"Internal server error: {ex.Message}",
                    Data = null
                });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Result>> UpdateComplianceMapping(int id, [FromBody] AM_Compliance mapping)
        {
            try
            {
                _logger.LogInformation($"Updating compliance mapping with ID: {id}");
                if (!ModelState.IsValid)
                {
                    return BadRequest(new Result
                    {
                        Status = Status.Failure,
                        Message = "Invalid compliance mapping data",
                        Data = null
                    });
                }

                var result = await _complianceMappingService.UpdateComplianceMappingAsync(id, mapping);
                return result.Status == Status.Success ? Ok(result) : NotFound(result);
            }
            catch (DbUpdateException)
            {
                _logger.LogError("Database error updating compliance mapping with ID: {MappingId}", id);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = "Database error: Unable to update compliance mapping",
                    Data = null
                });
            }
            catch (Exception)
            {
                _logger.LogError("Error updating compliance mapping with ID: {MappingId}", id);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = "Internal server error",
                    Data = null
                });
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<Result>> DeleteComplianceMapping(int id)
        {
            try
            {
                _logger.LogInformation($"Deleting compliance mapping with ID: {id}");
                var result = await _complianceMappingService.DeleteComplianceMappingAsync(id);
                return result.Status == Status.Success ? Ok(result) : NotFound(result);
            }
            catch (Exception)
            {
                _logger.LogError("Error deleting compliance mapping with ID: {MappingId}", id);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = "Internal server error",
                    Data = null
                });
            }
        }

        [HttpGet("status/{status}")]
        public async Task<ActionResult<Result>> GetComplianceMappingsByStatus(string status)
        {
            try
            {
                _logger.LogInformation($"Fetching compliance mappings with status: {status}");
                var result = await _complianceMappingService.GetComplianceMappingsByStatusAsync(status);
                return result.Status == Status.Success ? Ok(result) : BadRequest(result);
            }
            catch (Exception)
            {
                _logger.LogError("Error fetching compliance mappings with status: {Status}", status);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = "Internal server error",
                    Data = null
                });
            }
        }

        [HttpGet("active")]
        public async Task<ActionResult<Result>> GetActiveComplianceMappings()
        {
            try
            {
                _logger.LogInformation("Fetching active compliance mappings");
                var result = await _complianceMappingService.GetActiveComplianceMappingsAsync();
                return Ok(result);
            }
            catch (Exception)
            {
                _logger.LogInformation("Error fetching active compliance mappings");
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = "Internal server error",
                    Data = null
                });
            }
        }

        [HttpPut("{id}/displayorder")]
        public async Task<ActionResult<Result>> UpdateComplianceMappingDisplayOrder(int id, [FromBody] int displayOrder)
        {
            try
            {
                _logger.LogInformation($"Updating display order for compliance mapping ID: {id}");
                var result = await _complianceMappingService.UpdateComplianceMappingDisplayOrderAsync(id, displayOrder);
                return result.Status == Status.Success ? Ok(result) : BadRequest(result);
            }
            catch (Exception)
            {
                _logger.LogError("Error updating display order for compliance mapping ID: {MappingId}", id);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = "Internal server error",
                    Data = null
                });
            }
        }

        [HttpPut("reorder")]
        public async Task<ActionResult<Result>> ReorderComplianceMappings([FromBody] Dictionary<long, int> mappingOrders)
        {
            try
            {
                _logger.LogInformation("Reordering compliance mappings");
                var result = await _complianceMappingService.ReorderComplianceMappingsAsync(mappingOrders);
                return result.Status == Status.Success ? Ok(result) : BadRequest(result);
            }
            catch (Exception)
            {
                _logger.LogError("Error reordering compliance mappings");
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = "Internal server error",
                    Data = null
                });
            }
        }
        // public async Task<ActionResult<Result>> GetAllComplianceMappingsWithTemplate(String name, int tamplateId)
        // {
        //     try
        //     {
        //         _logger.LogInformation("Fetching all compliance mappings with templates");
        //         var result = await _complianceMappingService.GetAllComplianceMappingsWithTemplateAsync(name, tamplateId);

        //         // ✅ Check null or failure
        //         if (result == null)
        //         {

        //             return NotFound(new Result
        //             {
        //                 Status = Status.Failure,
        //                 Message = "No compliance mappings found",
        //                 Data = null
        //             });

        //         }
        //         return Ok(result);
        //     }
        //     catch (Exception ex)
        //     {
        //         // ✅ Log full exception
        //         _logger.LogError(ex, "Error fetching all compliance mappings with templates");
        //         return StatusCode(500, new Result
        //         {
        //             Status = Status.Failure,
        //             Message = $"Internal server error: {ex.Message}",
        //             Data = null
        //         });
        //     }

       // }
       [HttpGet("with-template/{id}")]
public async Task<ActionResult<Result>> GetComplianceWithTemplate(int id)
{
    var result = await _complianceMappingService.GetComplianceWithTemplateByIdAsync(id);
    return result.Status == Status.Success ? Ok(result) : NotFound(result);
}

    }
}