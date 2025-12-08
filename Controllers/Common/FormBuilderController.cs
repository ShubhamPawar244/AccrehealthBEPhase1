using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;
using System;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;
using WebAPI.Services.Contracts.Common;
using Microsoft.AspNetCore.Authorization;

namespace WebAPI.Controllers.Common
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class FormBuilderController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IFormBuilderDataService _formBuilderDataService;
        private readonly IEventLogService _eventLogService;
        protected IErrorLogService _errorLogService;

        public FormBuilderController(AppDbContext context, IFormBuilderDataService formBuilderDataService, IEventLogService eventLogService, IErrorLogService errorLogService)
        {

            _context = context;
            _formBuilderDataService = formBuilderDataService;
            _eventLogService = eventLogService;
            _errorLogService = errorLogService;
        }

        [HttpPost]
        public async Task<IActionResult> SaveFormBuilder([FromBody] FormBuilder formBuilder)
        {
            if (formBuilder == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = "Invalid Form Builder data",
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
                var result = await _formBuilderDataService.SaveFormBuilder(formBuilder);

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

        [HttpGet("GetFormBuilderById/{LoginUserId}/{ModuleId}/{MenuId}/{HeaderFacility}")]
        public async Task<IActionResult> GetFormBuilderById(int MenuId, long LoginUserId, int ModuleId, long HeaderFacility, int? Tabs = null)
        {
            try
            {
                var result = await _formBuilderDataService.GetFormBuilderById(MenuId, LoginUserId, ModuleId, HeaderFacility, Tabs);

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
    }
}
