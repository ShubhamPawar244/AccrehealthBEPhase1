using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebAPI.Respository;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text.Json;
using WebAPI.Models.Common;
using WebAPI.Services.Implementation.Common;
using Microsoft.AspNetCore.Http;

namespace WebAPI.Controllers.Common
{
   //  [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class LabelAccessController : ControllerBase
    {
        private readonly LabelAccessService _labelAccessService;
        private readonly IConfiguration _configuration;

        public LabelAccessController(LabelAccessService accountService, IConfiguration configuration)
        {
            _labelAccessService = accountService;
            _configuration = configuration;
        }

        [HttpGet("getLabel/{MenuId}/{ModuleId}")]
        public async Task<IActionResult> getLabelDetail(int MenuId, int ModuleId)
        {
            try
            {
                // Fetch user detail from the repository
                var userDetail = await _labelAccessService.getLabelDetail(MenuId, ModuleId);

                if (userDetail == null)
                {
                    // Return a response indicating the user was not found
                    return Ok(new { Data = "", Status = "Failure", Message = "Label list not found" });
                }

                // Return the user detail as JSON in the required format
                return Ok(new
                {
                    Data =  userDetail ,
                    Status = "Success",
                    Message = "Label detail fetched successfully"
                });
            }
            catch (Exception ex)
            {
                // Handle exceptions and return an error response
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    Data = "",
                    Status = "Error",
                    Message = "An error occurred",
                    ErrorDetails = ex.Message
                });
            }
        }


        [HttpGet("getField/{MenuId}/{ModuleId}")]
        public async Task<IActionResult> getFieldAccess(int MenuId, int ModuleId)
        {
            try
            {
                // Fetch field access details from the service
                var fieldAccessDetails = await _labelAccessService.getFieldAccess(MenuId, ModuleId);

                if (fieldAccessDetails == null)
                {
                    // Return a response indicating that no data was found
                    return Ok(new { Data = "", Status = "Failure", Message = "Field access details not found" });
                }

                // Return the field access details as JSON in the required format
                return Ok(new
                {
                    Data = fieldAccessDetails,
                    Status = "Success",
                    Message = "Field access details fetched successfully"
                });
            }
            catch (Exception ex)
            {
                // Handle exceptions and return an error response
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    Data = "",
                    Status = "Error",
                    Message = "An error occurred",
                    ErrorDetails = ex.Message
                });
            }
        }

    }

}
