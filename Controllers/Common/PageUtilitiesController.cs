using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;
using WebAPI.Services.Contracts.Common;
using WebAPI.Services.Contracts.MainMaster;
using WebAPI.Services.Implementation.MainMaster;
using WebAPI.Services.Implementation.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using WebAPI.Helpers.Common;

namespace WebAPI.Controllers.Common
{
    //[Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class PageUtilitiesController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IPageUtilitiesService _pageUtilitiesService;
        private readonly IEventLogService _eventLogService;
        protected IErrorLogService _errorLogService;

        public PageUtilitiesController(AppDbContext context, IPageUtilitiesService pageUtilitiesService, IEventLogService eventLogService, IErrorLogService errorLogService)
        {

            _context = context;
            _pageUtilitiesService = pageUtilitiesService;
            _eventLogService = eventLogService;
            _errorLogService = errorLogService;
        }

        #region Module List
        [HttpPost("GetAllModuleList")]
        public async Task<IActionResult> GetAllModuleList(ModuleListParams moduleListParams)
        {
            try
            {
                var result = await _pageUtilitiesService.GetAllModuleList(moduleListParams);
                
                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }
                await _eventLogService.LogEventAsync(moduleListParams.HeaderFacilityId, "", moduleListParams.PageModuleId, moduleListParams.PageMenuId, "SearchAllModuleList", $"Searched for All Module List", 0);
                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleListParams.PageModuleId, moduleListParams.PageMenuId, "GetAllModuleList", ex.Message, ex.StackTrace, moduleListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPut("UpdateModuleList")]
        public async Task<IActionResult> UpdateModuleList([FromBody] List<ModuleList> moduleList)
        {
            if (moduleList == null || moduleList.Count == 0)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = "Invalid Module List data",
                    Data = null
                });
            }

            try
            {
                var result = await _pageUtilitiesService.UpdateModuleList(moduleList);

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
                    Message = ex.Message,
                    Data = null
                });
            }
        }
        #endregion

        #region Menu List
        [HttpPost("GetAllMenuList")]
        public async Task<IActionResult> GetAllMenuList(MenuListParams menuListParams)
        {
            try
            {
                var result = await _pageUtilitiesService.GetAllMenuList(menuListParams);
                await _eventLogService.LogEventAsync(menuListParams.HeaderFacilityId, "", menuListParams.PageModuleId, menuListParams.PageMenuId, "SearchAllMenuList", $"Searched for All Menu List", menuListParams.LoginUserId);
                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(menuListParams.PageModuleId, menuListParams.PageMenuId, "GetAllMenuList", ex.Message, ex.StackTrace, menuListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPut("UpdateMenuList")]
        public async Task<IActionResult> UpdateMenuList([FromBody] List<Menu> menuList)
        {
            if (menuList == null || menuList.Count == 0)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = "Invalid Menu List data",
                    Data = null
                });
            }

            try
            {
                var result = await _pageUtilitiesService.UpdateMenuList(menuList);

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
                    Message = ex.Message,
                    Data = null
                });
            }
        }
        #endregion

        #region Field Access List
        [HttpPost("GetAllFieldAccessList")]
        public async Task<IActionResult> GetAllFieldAccessList(PageUtilityListParams fieldAccessListParams)
        {
            try
            {
                var result = await _pageUtilitiesService.GetAllFieldAccessList(fieldAccessListParams);
                await _eventLogService.LogEventAsync(fieldAccessListParams.HeaderFacilityId, "", fieldAccessListParams.PageModuleId, fieldAccessListParams.PageMenuId, "SearchAllFieldAccessList", $"Searched for All Field Access List", fieldAccessListParams.LoginUserId);
                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(fieldAccessListParams.PageModuleId, fieldAccessListParams.PageMenuId, "GetAllFieldAccessList", ex.Message, ex.StackTrace, fieldAccessListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPut("UpdateFieldAccessList")]
        public async Task<IActionResult> UpdateFieldAccessList([FromBody] List<PageUtility> fieldAccessList)
        {
            if (fieldAccessList == null || fieldAccessList.Count == 0)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = "Invalid Field Access List data",
                    Data = null
                });
            }

            try
            {
                var result = await _pageUtilitiesService.UpdateFieldAccessList(fieldAccessList);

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
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("GetAllSubPageList")]
        public async Task<IActionResult> GetAllSubPageList(int ModuleId, int MenuId, long LoginUserId, long HeaderFacilityId)
        {
            try
            {
                var result = await _pageUtilitiesService.GetAllSubPageList(ModuleId, MenuId, LoginUserId);
                await _eventLogService.LogEventAsync(HeaderFacilityId, "",ModuleId, MenuId, "SearchAllFieldAccessList", $"Searched for All Field Access List", LoginUserId);
                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetAllSubPageList", ex.Message, ex.StackTrace, LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }
        #endregion

        #region Field Utilities
        [HttpPost("GetFieldLabelData")]
        public async Task<IActionResult> GetFieldLabelData(LabelResourceListParams labelResourceListParams)
        {
            try
            {
                var result = await _pageUtilitiesService.GetFieldlabelByName(labelResourceListParams);
                await _eventLogService.LogEventAsync(labelResourceListParams.HeaderFacilityId, "",labelResourceListParams.ModuleId, labelResourceListParams.MenuId, "GetFieldLabelData", $"Get Field Label Data", labelResourceListParams.LoginUserId);
                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(labelResourceListParams.PageModuleId, labelResourceListParams.PageMenuId, "GetFieldLabelData", ex.Message, ex.StackTrace, labelResourceListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost("GetFieldLabelList")]
        public async Task<IActionResult> GetFieldLabelList(LabelResourceListParams labelResourceListParams)
        {
            try
            {
                var result = await _pageUtilitiesService.GetFieldlabelList(labelResourceListParams);
                await _eventLogService.LogEventAsync(labelResourceListParams.HeaderFacilityId, "", labelResourceListParams.ModuleId, labelResourceListParams.MenuId, "GetFieldLabelList", $"Get Field Label List", labelResourceListParams.LoginUserId);
                if (result.Status == Status.Failure)
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(labelResourceListParams.PageModuleId, labelResourceListParams.PageMenuId, "GetFieldLabelList", ex.Message, ex.StackTrace, labelResourceListParams.LoginUserId);
                return StatusCode(500, new Result
                {
                    Status = Status.Failure,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPut("UpdateFieldLabel")]
        public async Task<IActionResult> UpdateFieldLabel([FromBody] LabelResource labelResource)
        {
            if (labelResource == null)
            {
                return BadRequest(new Result
                {
                    Status = Status.Failure,
                    Message = "Invalid Field Name data",
                    Data = null
                });
            }

            try
            {
                var result = await _pageUtilitiesService.UpdateFieldLabel(labelResource);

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
                    Message = ex.Message,
                    Data = null
                });
            }
        }
        #endregion
    }
}
