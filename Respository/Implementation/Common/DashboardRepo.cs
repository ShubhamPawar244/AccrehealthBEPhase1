using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;
using WebAPI.Respository.Contracts.MainMaster;
using WebAPI.Services.Contracts.Common;
using System.Linq.Expressions;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using DocumentFormat.OpenXml.Math;
using DocumentFormat.OpenXml.Bibliography;
using WebAPI.Services.Implementation.Common;
using System.Text;
using WebAPI.Respository.Contracts.Common;
using WebAPI.Respository.Implementation.Common;
using WebAPI.Helpers.Common;
using Newtonsoft.Json;
using Microsoft.IdentityModel.Tokens;
using DocumentFormat.OpenXml.Wordprocessing;
using System.Reflection;
using Microsoft.AspNetCore.Identity;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using WebAPI.Services.Contracts.MainMaster;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.InkML;
using Azure;
using Microsoft.Data.SqlClient;
using WebAPI.Helpers.Common.Contracts;
using WebAPI.Models.Incident;

namespace WebAPI.Respository.Implementation.Common
{
    public class DashboardRepo : IDashboardRepo
    {
        private readonly IDashboardRepo _dashboardRepo;
        private readonly AppDbContext _context;
        private readonly IEventLogService _eventLogService;
        private readonly IErrorLogService _errorLogService;
        protected IStoredProcedureHelper _storedProcedureHelper;

        public DashboardRepo(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService, IStoredProcedureHelper storedProcedureHelper)
        {
            _context = context;
            _eventLogService = eventLogService;
            _errorLogService = errorLogService;
            _storedProcedureHelper = storedProcedureHelper;
        }
        public async Task<object> GetFavouritePages(long LoginUserId)
        {
            try
            {
                // Fetch the user's category first
                var userCategory = await _context.UserMaster
                    .Where(u => u.UserId == LoginUserId)
                    .Select(u => u.StaffCategoryId)
                    .FirstOrDefaultAsync();

                // Only proceed if userCategory is 1 or 2
                if (userCategory == 1 || userCategory == 2)
                {
                    // Run the organization-level query
                    var orgMenuList = await (from homePageSetting in _context.HomePageSetting_Organization
                                             join menu in _context.Menu
                                                 on homePageSetting.MenuId equals menu.MenuId into leftMenu
                                             from menu in leftMenu.DefaultIfEmpty()
                                             join module in _context.ModuleList
                                                 on menu.ModuleId equals module.ModuleId
                                             where module.IsDeployed == true && menu.IsDelete == false
                                             select new
                                             {
                                                 module.ModuleId,
                                                 module.ModuleName,
                                                 homePageSetting.MenuId,
                                                 menu.MenuName,
                                                 menu.TranslationId,
                                                 menu.ArabicLabel
                                             }).ToListAsync();

                    var response = new
                    {
                        MenuList = orgMenuList
                    };

                    return response;
                }
                else
                {
                    // Run the user-specific query
                    var userMenuList = await (from userSetting in _context.HomePageSetting_User
                                              join menu in _context.Menu
                                                  on userSetting.MenuId equals menu.MenuId into leftMenu
                                              from menu in leftMenu.DefaultIfEmpty()
                                              join module in _context.ModuleList
                                                  on menu.ModuleId equals module.ModuleId
                                              where module.IsDeployed == true && menu.IsDelete == false
                                                    && userSetting.UserId == LoginUserId
                                              select new
                                              {
                                                  userSetting.UserId,
                                                  module.ModuleId,
                                                  module.ModuleName,
                                                  userSetting.MenuId,                                                  
                                                  menu.MenuName,
                                                  menu.TranslationId,
                                                  menu.ArabicLabel
                                              }).ToListAsync();

                    var response = new
                    {
                        MenuList = userMenuList
                    };

                    return response;
                }
            }
            catch (Exception ex)
            {
                // Log exception if needed
                throw;
            }
        }

        public async Task<object> GetHomeDashboardTilesCount(HomePageDashboardParam homePageDashboardParam)
        {
            try
            {
                // Define the parameters
                var parameters = new Dictionary<string, object>
                    {
                        { "@ModuleId", homePageDashboardParam.ModuleId },
                        { "@HeaderFacilityId", homePageDashboardParam.HeaderFacilityId },
                        { "@LoginUserId", homePageDashboardParam.LoginUserId },
                        { "@RoleIds", homePageDashboardParam.RoleIds }
                    };

                var dataSet = await _storedProcedureHelper.ExecuteStoredProcedureAsync("GetHomeDashboardTilesCount", parameters);
                if (dataSet.Tables.Count > 0)
                {
                    // First result set
                    var result = dataSet.Tables[0];
                    var response = new
                    {
                        MenuList = result
                    };
                    return response;
                }
                else
                {
                    return null;
                }

            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(1, 1, "GetHomeDashboardTilesCount - Repository", ex.Message, ex.StackTrace, homePageDashboardParam.LoginUserId);
                // Log the exception as necessary
                throw;
            }
        }

    }
}
