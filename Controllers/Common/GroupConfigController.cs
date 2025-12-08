using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;
using WebAPI.Services.Contracts.Common;
using WebAPI.Services.Contracts.MainMaster;
using WebAPI.Services.Implementation.Common;
using WebAPI.Services.Implementation.MainMaster;

namespace WebAPI.Controllers.Common
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class GroupConfigController : ControllerBase
    {
        private readonly IGroupConfigService _groupConfigService;
        protected IErrorLogService _errorLogService;
        private readonly AppDbContext _context;

        public GroupConfigController(AppDbContext context, IGroupConfigService groupConfigService, IErrorLogService errorLogService)
        {
            _groupConfigService = groupConfigService;
            _errorLogService = errorLogService;
            _context = context;

        }

        [HttpGet("PageLoadData/{MenuId}/{LoginUserId}/{HeaderFacilityId}")]
        public async Task<IActionResult> PageLoadData(long MenuId, long LoginUserId, int HeaderFacilityId)
        {
            try
            {
                var result = await _groupConfigService.PageLoadData(MenuId, LoginUserId, HeaderFacilityId);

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
        [HttpPut]
        public async Task<IActionResult> UpdateGroupConfig([FromBody] GroupConfig groupConfig)
        {
            if (groupConfig == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = null
                });
            }

            try
            {
                var result = await _groupConfigService.CreateUpdateGroupConfig(groupConfig);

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



    }


}
