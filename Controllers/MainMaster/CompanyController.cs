//using Hl7.Fhir.Utility;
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


namespace WebAPI.Controllers.MainMaster
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CompanyController : ControllerBase
    {
        private readonly ICompanyService _companyService;
        protected IErrorLogService _errorLogService;
        public CompanyController(ICompanyService companyService, IErrorLogService errorLogService)
        {
            _companyService = companyService;
            _errorLogService = errorLogService;
        }


        [HttpPost("GetAllCompany")]
        public async Task<IActionResult> GetAllCompany([FromBody] CompanyListParams companyListParams)
        {
            try
            {
                //var username = User.Claims.FirstOrDefault(c => c.Type == "UserName")?.Value;
                var result = await _companyService.GetAllCompany(companyListParams);

                if (result.Status == Status.Failure)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(companyListParams.ModuleId, companyListParams.MenuId, "GetAllCompany - Controller", ex.Message, ex.StackTrace, companyListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = null
                });
            }
        }

        [HttpPost("GetAllCompanySearch")]
        public async Task<IActionResult> GetAllCompanySearch([FromBody] CompanyListParams companyListParams)
        {
            try
            {
                //var username = User.Claims.FirstOrDefault(c => c.Type == "UserName")?.Value;
                var result = await _companyService.GetAllCompanySearch(companyListParams);

                if (result.Status == Status.Failure)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(companyListParams.ModuleId, companyListParams.MenuId, "GetAllCompanySearch - Controller", ex.Message, ex.StackTrace, companyListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = Message.Failure,
                    Data = null
                });
            }
        }

        [HttpGet("GetCompanyById/{CompanyId}/{LoginUserId}")]
        public async Task<IActionResult> GetCompanyById(long CompanyId, long LoginUserId)
        {
            try
            {

                var result = await _companyService.GetCompanyById(CompanyId, LoginUserId);

                if (result.Status == Status.Failure && result.Data == null)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                //await _facilityService.LogErrorAsync(ex); // Log error in the service layer
                return StatusCode(500, new Result { Data = null, Status = Status.Failure, Message = Message.Failure });
            }
        }

        [HttpGet("GetLicenseDetailById/{CompanyId}/{LoginUserId}/{ModuleId}/{MenuId}")]
        public async Task<IActionResult> GetLicenseDetailById(long CompanyId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {

                var result = await _companyService.GetLicenseDetailById(CompanyId, LoginUserId, ModuleId, MenuId);

                if (result.Status == Status.Failure && result.Data == null)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                //await _facilityService.LogErrorAsync(ex); // Log error in the service layer
                return StatusCode(500, new Result { Data = null, Status = Status.Failure, Message = Message.Failure });
            }
        }

        [HttpPost]
        
        public async Task<IActionResult> CreateCompany([FromBody] Company company)
        {
            if (company == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = Message.NoRecord,
                    Data = null
                });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(new Result
                {
                    Status = Status.Success,
                    Message = Message.Failure,
                    Data = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)
                });
            }

            try
            {
                var result = await _companyService.CreateCompany(company);
                if (result.Status == Status.Success && result.Data==null)
                {
                    return Ok(result);
                }

                return CreatedAtAction(nameof(CreateCompany), new { CompanyId = ((Company)result.Data).CompanyId }, result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(company.ModuleId, company.MenuId, "CreateCompany - Controller", ex.Message, ex.StackTrace, company.LoginUserId);
                return StatusCode(500, new Result { Status = Status.Failure, Message = Message.Failure, Data = null });
            }
        }



        //[HttpPost]
        //public async Task<IActionResult> CreateCompany([FromBody] Company company)
        //{
        //    if (company == null)
        //    {
        //        return BadRequest(new Result
        //        {
        //            Status = Status.Failure,
        //            Message = Message.NoRecord,
        //            Data = null
        //        });
        //    }

        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest(new Result
        //        {
        //            Status = Status.Failure,
        //            Message = Message.Failure,
        //            Data = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)
        //        });
        //    }

        //    try
        //    {
        //        var result = await _companyService.CreateCompany(company);
        //        if (result.Status == Status.Failure)
        //        {
        //            return BadRequest(result);
        //        }

        //        return CreatedAtAction(nameof(CreateCompany), new { CompanyId = ((Company)result.Data).CompanyId }, result);
        //    }
        //    catch (Exception ex)
        //    {
        //        //await _errorLogService.LogErrorAsync(company.ModuleId, company.MenuId, "CreateCompany - Controller", ex.Message, ex.StackTrace, company.LoginUserId);
        //        return StatusCode(500, new Result { Status = Status.Failure, Message = Message.Failure, Data = null });
        //    }
        //}


        [HttpPut]
        public async Task<IActionResult> UpdateCompany([FromBody] Company company)
        {
            if (company == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = Message.NoRecord,
                    Data = null
                });
            }

            try
            {
                var result = await _companyService.UpdateCompany(company);

                if (result.Status == Status.Failure)
                {
                    return BadRequest(result);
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

        [HttpPut("LicenseUpdate")]
        public async Task<IActionResult> LicenseUpdate([FromBody] Company company)
        {
            if (company == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = Message.NoRecord,
                    Data = null
                });
            }

            try
            {
                var result = await _companyService.LicenseUpdate(company);

                if (result.Status == Status.Failure)
                {
                    return BadRequest(result);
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

        [HttpDelete("{CompanyId}/{LoginUserId}/{MenuId}")]
        public async Task<IActionResult> DeleteCompany(long CompanyId, long LoginUserId, int MenuId)
        {
            try
            {
                //var username = User.Claims.FirstOrDefault(c => c.Type == "UserName")?.Value;
                var result = await _companyService.DeleteCompany(CompanyId, LoginUserId, MenuId);

                if (result.Status == Status.Failure)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                //await _facilityService.LogErrorAsync(ex); // Log error in the service layer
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
