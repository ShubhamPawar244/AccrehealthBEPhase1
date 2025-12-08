using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;
using WebAPI.Respository.Contracts.MainMaster;
using WebAPI.Services.Contracts.Common;
using WebAPI.Services.Contracts.MainMaster;
using WebAPI.Services.Implementation.MainMaster;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using static WebAPI.Models.MainMaster.Integartion;
namespace WebAPI.Controllers.MainMaster
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class V1V2IntegrationController : Controller
    {
        private readonly IV1V2IntegrationService _v1V2IntegrationService;
        protected IErrorLogService _errorLogService;
        private readonly AppDbContext _context;
        public V1V2IntegrationController(AppDbContext context,IV1V2IntegrationService v11V2IntegrationService, IErrorLogService errorLogService)
        {
            _v1V2IntegrationService = v11V2IntegrationService;
            _errorLogService = errorLogService;
            _context = context;
        }

        [HttpPost("GetAllIntegrationLog")]
        public async Task<IActionResult> GetAllIntegartion([FromBody] IntegrationListParams integrationListParams)
        {
            try
            {
                //var username = User.Claims.FirstOrDefault(c => c.Type == "UserName")?.Value;
                var result = await _v1V2IntegrationService.GetAllIntegartion(integrationListParams);

                if (result.Status == Status.Failure)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(integrationListParams.ModuleId, integrationListParams.MenuId, "GetAllIntegrationLog - Controller", ex.Message, ex.StackTrace, integrationListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = null
                });
            }
        }

        [HttpPost("DownloadData/{DownloadType}")]
        public async Task<IActionResult> DownloadData([FromBody] IntegrationListParams integrationListParams, string DownloadType)
        {
            try
            {
                DownloadType = DownloadType == null ? "Excel" : DownloadType;
                var result = await _v1V2IntegrationService.DownloadData(integrationListParams, DownloadType);

                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                // Convert the byte array to FileResult
                var fileData = (dynamic)result.Data;
                var fileBytes = (byte[])fileData.fileBytes;
                var mimeType = (string)fileData.mimeType;
                var fileExtension = (string)fileData.fileExtension;
                string fileName = await _context.Menu.Where(x => x.MenuId == integrationListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync() + $".{fileExtension}";
                return File(fileBytes, mimeType, fileName);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(integrationListParams.ModuleId, integrationListParams.MenuId, "DownloadData", ex.Message, ex.StackTrace, integrationListParams.LoginUserId);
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
