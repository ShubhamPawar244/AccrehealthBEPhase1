using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using WebAPI.Models.AuditModule;
using WebAPI.Services.AuditModule;
using WebAPI.Models.Common;    
using System;


namespace WebAPI.Controllers.AuditModule
{
   [ApiController]
[Route("api/[controller]")]
public class MetricsController : ControllerBase
{
    private readonly IMetricService _service;

    public MetricsController(IMetricService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var metrics = await _service.GetAllAsync();
        
        return Ok(new Result
        {
            Status = Status.Success,
            Message = Message.Fetch,
            Data = metrics
        });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var metric = await _service.GetByIdAsync(id);
        
        if (metric == null)
            return NotFound(new Result
            {
                Status = Status.Failure,
                Message = Message.NoRecord,
                Data = null
            });

        return Ok(new Result
        {
            Status = Status.Success,
            Message = Message.Fetch,
            Data = metric
        });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] AM_Metric metric)
    {
        // Add basic validation if needed
        if (!ModelState.IsValid)
            return BadRequest(new Result
            {
                Status = Status.Failure,
                Message = Message.InvalidPayload,
                Data = null
            });

            metric.createdAt = DateTime.Now;
            metric.createdBy = metric.LoginUserId;

        var result = await _service.CreateAsync(metric);

        return CreatedAtAction(
            nameof(GetById), 
            new { id = result.Id }, 
            new Result
            {
                Status = Status.Success,
                Message = Message.Add,
                Data = result
            });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] AM_Metric metric)
    {
        if (!ModelState.IsValid)
            return BadRequest(new Result
            {
                Status = Status.Failure,
                Message = Message.InvalidPayload,
                Data = null
            });

        var updated = await _service.UpdateAsync(id, metric);
        
        if (!updated)
            return NotFound(new Result
            {
                Status = Status.Failure,
                Message = Message.NoRecord,
                Data = null
            });

        return Ok(new Result
        {
            Status = Status.Success,
            Message = Message.Update,
            Data = null
        });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);
        
        if (!deleted)
            return NotFound(new Result
            {
                Status = Status.Failure,
                Message = Message.NoRecord,
                Data = null
            });

        return Ok(new Result
        {
            Status = Status.Success,
            Message = Message.Delete,
            Data = null
        });
    }
}
}