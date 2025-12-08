using DocumentFormat.OpenXml.Drawing.Spreadsheet;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using OfficeOpenXml;
using System.Text;
using System.Threading.Tasks;
using WebAPI.Helpers.Common;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;
using WebAPI.Respository.Contracts.MainMaster;
using WebAPI.Services.Contracts.Common;
using WebAPI.Services.Contracts.MainMaster;
using WebAPI.Services.Implementation.Common;
using System.IO;
using Microsoft.AspNetCore.Http;
using WebAPI.Respository.Implementation.MainMaster;

namespace WebAPI.Services.Implementation.MainMaster
{
    public class HomePageSettingsService : IHomePageSettingsService
    {
        private readonly IHomePageSettingsRepo _homePageSettingsRepository;
        private readonly AppDbContext _context;
        private readonly IEventLogService _eventLogService;
        private readonly IErrorLogService _errorLogService;

        public HomePageSettingsService(AppDbContext context, IHomePageSettingsRepo homePageSettingsRepository, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _homePageSettingsRepository = homePageSettingsRepository;
            _eventLogService = eventLogService;
            _errorLogService = errorLogService;            
        }

        public async Task<Result> PageLoadData(long LoginUserId)
        {
            try
            {
                var output = await _homePageSettingsRepository.PageLoadData(LoginUserId);
                
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = output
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

        public async Task<Result> GetOrganizationMenu(long LoginUserId)
        {
            try
            {
                var output = await _homePageSettingsRepository.GetOrganizationMenu(LoginUserId);

                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = output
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

        public async Task<Result> GetUserMenu(long LoginUserId)
        {
            try
            {
                var output = await _homePageSettingsRepository.GetUserMenu(LoginUserId);

                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = output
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

        public async Task<Result> CreateOrganizationMenus(List<MM_HomePageSetting_Organization> organizations)
        {
            try
            {
                var createdOrgLevels = await _homePageSettingsRepository.CreateOrganizationMenus(organizations);

                foreach (var organization in createdOrgLevels)
                {
                    _eventLogService.LogEvent(
                        organization.HPS_OrganizationId,
                        "",
                        organization.ModuleId,
                        organization.MenuId,
                        "Create",
                        $"Created Organization: {organization.MenuId}",
                        organization.LoginUserId
                    );
                }

                return new Result
                {
                    Message = Message.Add,
                    Status = Status.Success,
                    Data = createdOrgLevels
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(
                    organizations?.FirstOrDefault()?.ModuleId ?? 0,
                    organizations?.FirstOrDefault()?.MenuId ?? 0,
                    "MM_HomePageSetting_Organization",
                    "Create Organization Level Menus",
                    ex.Message,
                    organizations?.FirstOrDefault()?.LoginUserId ?? 0
                );

                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> CreateUserLevelMenus(List<MM_HomePageSetting_User> userLevels)
        {
            try
            {
                var createdUserLevels = await _homePageSettingsRepository.CreateUserLevelMenus(userLevels);

                foreach (var userLevel in createdUserLevels)
                {
                    _eventLogService.LogEvent(
                        userLevel.HPS_UserId,
                        "",
                        userLevel.ModuleId,
                        userLevel.MenuId,
                        "Create",
                        $"Created User Level Menu: {userLevel.MenuId}",
                        userLevel.LoginUserId
                    );
                }

                return new Result
                {
                    Message = Message.Add,
                    Status = Status.Success,
                    Data = createdUserLevels
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(
                    userLevels?.FirstOrDefault()?.ModuleId ?? 0,
                    userLevels?.FirstOrDefault()?.MenuId ?? 0,
                    "MM_HomePageSetting_User",
                    "Create User Level Menus",
                    ex.Message,
                    userLevels?.FirstOrDefault()?.LoginUserId ?? 0
                );

                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetPendingTasks(long LoginUserId)
        {
            try
            {
                var output = await _homePageSettingsRepository.GetPendingTasks(LoginUserId);

                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = output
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

        public async Task<Result> UpdatePendingTasks(HomePageList homePageList)
        {
            try
            {
                var result = await _homePageSettingsRepository.UpdatePendingTasks(homePageList);

                if (result)
                {
                    return new Result
                    {
                        Message = Message.Update,
                        Status = Status.Success,
                        Data = Message.Success
                    };
                }

                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(
                    homePageList.ModuleId,
                    homePageList.MenuId,
                    "Service - UpdateIsShowPendingHomeDashboard",
                    ex.Message,
                    ex.StackTrace,
                    homePageList.LoginUserId
                );

                return new Result
                {
                    Message = "Error occurred while updating.",
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

    }
}
