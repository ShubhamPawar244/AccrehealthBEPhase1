using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Office2010.ExcelAc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;
using WebAPI.Respository.Contracts.Common;
using WebAPI.Services.Contracts.Common;

namespace WebAPI.Services.Implementation.Common
{
    public class PageUtilitiesService : IPageUtilitiesService
    {
        private readonly AppDbContext _context;
        private readonly IModuleListRepo _moduleListRepository;
        private readonly IEventLogService _eventLogService;
        private readonly IErrorLogService _errorLogService;
        private readonly IMenuRepo _menuRepository;
        private readonly IPageUtilitiesRepo _pageUtilitiesRepository;
        private readonly ILabelAccessRepo _labelAccessRepository;

        //Constructor Dependency Injection 
        public PageUtilitiesService(AppDbContext context, IModuleListRepo moduleListRepository, IErrorLogService errorLogService, IEventLogService eventLogService, IMenuRepo menuRepository, IPageUtilitiesRepo pageUtilitiesRepository, ILabelAccessRepo labelAccessRepository)
        {
            _moduleListRepository = moduleListRepository;
            _context = context;
            _eventLogService = eventLogService;
            _errorLogService = errorLogService;
            _menuRepository = menuRepository;
            _pageUtilitiesRepository = pageUtilitiesRepository;
            _labelAccessRepository = labelAccessRepository;
        }

        #region Module List
        public async Task<Result> GetAllModuleList(ModuleListParams moduleListParams)
        {
            try
            {
                var paginatedResponse = await _moduleListRepository.GetAllModuleList();
                if (paginatedResponse.TotalRecords == 0)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = paginatedResponse
                    };
                }
                else
                {
                    return new Result
                    {
                        Message = Message.Fetch,
                        Status = Status.Success,
                        Data = paginatedResponse
                    };
                }
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleListParams.PageModuleId, moduleListParams.PageMenuId, "GetAllModuleList", ex.Message, ex.StackTrace, moduleListParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> UpdateModuleList(List<ModuleList> moduleList)
        {
            try
            {
                var updatedModuleList = await _moduleListRepository.UpdateModuleList(moduleList);
                if (updatedModuleList == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }

                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = updatedModuleList
                };
            }
            catch (Exception ex)
            {
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }
        #endregion

        #region Menu List
        public async Task<Result> GetAllMenuList(MenuListParams menuListParams)
        {
            try
            {
                var paginatedResponse = await _menuRepository.GetAllMenuList(menuListParams.ModuleId);
                if (paginatedResponse.TotalRecords == 0)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = paginatedResponse
                    };
                }
                else
                {
                    return new Result
                    {
                        Message = Message.Fetch,
                        Status = Status.Success,
                        Data = paginatedResponse
                    };
                }
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(menuListParams.PageModuleId, menuListParams.PageMenuId, "GetAllMenuList", ex.Message, ex.StackTrace, menuListParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> UpdateMenuList(List<Menu> menuList)
        {
            try
            {
                var updatedMenuList = await _menuRepository.UpdateMenuList(menuList);
                if (updatedMenuList == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }

                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = updatedMenuList
                };
            }
            catch (Exception ex)
            {
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }
        #endregion

        #region Field Access List
        public async Task<Result> GetAllFieldAccessList(PageUtilityListParams pageUtilityListParams)
        {
            try
            {
                var paginatedResponse = await _pageUtilitiesRepository.GetAllFieldAccessList(pageUtilityListParams);
                if (paginatedResponse.TotalRecords == 0)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = paginatedResponse
                    };
                }
                else
                {
                    return new Result
                    {
                        Message = Message.Fetch,
                        Status = Status.Success,
                        Data = paginatedResponse
                    };
                }
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(pageUtilityListParams.PageModuleId, pageUtilityListParams.PageMenuId, "GetAllPageUtilityList", ex.Message, ex.StackTrace, pageUtilityListParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> UpdateFieldAccessList(List<PageUtility> fieldAccessList)
        {
            try
            {
                var updatedFieldAccessList = await _pageUtilitiesRepository.UpdateFieldAccessList(fieldAccessList);
                if (updatedFieldAccessList == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }

                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = updatedFieldAccessList
                };
            }
            catch (Exception ex)
            {
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetAllSubPageList(int ModuleId, int MenuId, long LoginUserId)
        {
            try
            {
                var paginatedResponse = await _pageUtilitiesRepository.GetSubPageList(ModuleId, MenuId);
                if (paginatedResponse.Count == 0)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = paginatedResponse
                    };
                }
                else
                {
                    return new Result
                    {
                        Message = Message.Fetch,
                        Status = Status.Success,
                        Data = paginatedResponse
                    };
                }
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetAllSubPageList", ex.Message, ex.StackTrace, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }
        #endregion

        #region Field Utilities
        public async Task<Result> GetFieldlabelByName(LabelResourceListParams labelResourceListParams)
        {
            var existingFieldLabel = await _context.LabelResource
           .Where(u => u.FieldLabelId == labelResourceListParams.FieldLabelId).FirstOrDefaultAsync();

            if (existingFieldLabel == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = ""

                };
            }
            try
            {
                var fieldLabelList = await _labelAccessRepository.GetFieldLabelData(labelResourceListParams);
                await _eventLogService.LogEventAsync(labelResourceListParams.HeaderFacilityId, "",labelResourceListParams.PageModuleId, labelResourceListParams.PageMenuId, "Get Field Label By Field Name", $"Searched for Field Label - {existingFieldLabel.FieldEnglishLabel} ", (int)labelResourceListParams.LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = fieldLabelList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(labelResourceListParams.PageModuleId, labelResourceListParams.PageMenuId, "Field Label", "Get Field Label By Field Name - Service", ex.Message, (int)labelResourceListParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetFieldlabelList(LabelResourceListParams labelResourceListParams)
        {
            try
            {
                var fieldLabelList = await _labelAccessRepository.GetFieldLabelList(labelResourceListParams);
                await _eventLogService.LogEventAsync(labelResourceListParams.HeaderFacilityId, "", labelResourceListParams.PageModuleId, labelResourceListParams.PageMenuId, "Get Field label List", $"Searched for Field Label", (int)labelResourceListParams.LoginUserId);

                if (fieldLabelList == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = ""

                    };
                }
                else
                {
                    return new Result
                    {
                        Message = Message.Fetch,
                        Status = Status.Success,
                        Data = fieldLabelList
                    };
                }
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(labelResourceListParams.PageModuleId, labelResourceListParams.PageMenuId, "Field Label", "Get Field label List - Service", ex.Message, (int)labelResourceListParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> UpdateFieldLabel(LabelResource labelResource)
        {
            try
            {
                var existingFieldLabel = await _context.LabelResource.Where(x => x.FieldDefaultLabel == labelResource.FieldDefaultLabel).ToListAsync();
                if (existingFieldLabel == null || existingFieldLabel.Count == 0)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = labelResource
                    };
                }
                var olddata = labelResource.Clone(); 
                long DefaultFacility = await (from um in _context.UserMaster
             .Where(u => u.UserId == labelResource.LoginUserId)select (long)um.DefaultFacilityId).FirstOrDefaultAsync();
                // Log the update event
                long eventId = _eventLogService.LogEvent(labelResource.HeaderFacilityId, "",(int)labelResource.PageModuleId, (int)labelResource.PageMenuId, "Update", $"Updated Employee Sub Type: {labelResource.FieldEnglishLabel}", labelResource.LoginUserId);
                _context.AddAuditLogs(eventId, DefaultFacility, "", (int)labelResource.ModuleId, (int)labelResource.MenuId, labelResource.LoginUserId, olddata, labelResource);
                var updatedFieldLabel = await _labelAccessRepository.UpdateLabelResource(labelResource);
                if (updatedFieldLabel == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }

                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = labelResource
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync((int)labelResource.PageModuleId, (int)labelResource.PageMenuId, "Update Field Label", ex.Message, ex.StackTrace, labelResource.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }
        #endregion
    }
}
