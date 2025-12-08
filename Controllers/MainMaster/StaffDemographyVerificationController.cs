using Microsoft.AspNetCore.Mvc;
using DocumentFormat.OpenXml.InkML;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using SQLitePCL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Helpers.Common;
using WebAPI.Models.Common;
using WebAPI.Models.Incident;
using WebAPI.Models.MainMaster;
using WebAPI.Respository.Contracts.MainMaster;
using WebAPI.Services.Contracts.Common;
using WebAPI.Services.Contracts.MainMaster;
using WebAPI.Services.Implementation.Common;
using WebAPI.Services.Implementation.MainMaster;

namespace WebAPI.Controllers.MainMaster
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class StaffDemographyVerificationController : Controller
    {
        private readonly IStaffDemographyVerificationService _staffDemographyVerificationService;
        protected IErrorLogService _errorLogService;
        private readonly AppDbContext _context;
        private readonly IEventLogService _eventLogService;

        public StaffDemographyVerificationController(AppDbContext context, IStaffDemographyVerificationService staffDemographyVerificationService, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _staffDemographyVerificationService = staffDemographyVerificationService;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;


        }
        [HttpGet("PageLoadStaffDemographyData/{MenuId}/{LoginUserId}/{HeaderFacilityId}")]
        public async Task<IActionResult> PageLoadStaffDemographyVerificationData(long MenuId, long LoginUserId, int HeaderFacilityId)
        {
            try
            {
                var result = await _staffDemographyVerificationService.PageLoadStaffDemographyVerificationData(MenuId, LoginUserId, HeaderFacilityId);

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
