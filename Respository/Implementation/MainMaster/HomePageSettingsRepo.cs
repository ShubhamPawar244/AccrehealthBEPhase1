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

namespace WebAPI.Respository.Implementation.MainMaster
{
        public class HomePageSettingsRepo : IHomePageSettingsRepo
        {
            private readonly IHomePageSettingsRepo _homePageSettingsRepository;
            private readonly AppDbContext _context;
            private readonly IEventLogService _eventLogService;
            private readonly IErrorLogService _errorLogService;

            public HomePageSettingsRepo(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService)
            {
                _context = context;                
                _eventLogService = eventLogService;
                _errorLogService = errorLogService;
            }
        
        public async Task<object> PageLoadData(long LoginUserId)
        {
            try
            {                
                var userCategory = await _context.UserMaster
                    .Where(u => u.UserId == LoginUserId)
                    .Select(u => u.StaffCategoryId)
                    .FirstOrDefaultAsync();

                var dataList = new List<object>();
                
                if (userCategory != 1 && userCategory != 2)
                {                    
                    var user1 = await (from A in _context.HomePageSetting_User
                                       join B in _context.UserMaster on A.UserId equals B.UserId
                                       where A.UserId == LoginUserId
                                       orderby A.ModifiedDate descending
                                       select new
                                       {
                                           Level = "User Level",
                                           ModifiedBy = B.UserName,
                                           ModifiedDate = A.ModifiedDate.Date
                                       }).FirstOrDefaultAsync();
                    
                    if (user1 == null)
                    {
                        user1 = new
                        {
                            Level = "User Level",
                            ModifiedBy = (string)null,
                            ModifiedDate = DateTime.MinValue
                        };
                    }
                    
                    dataList.Add(new
                    {
                        user1.Level,
                        user1.ModifiedBy,
                        user1.ModifiedDate
                    });

                    return dataList;
                }

                var org = await (from A in _context.HomePageSetting_Organization
                                 join B in _context.UserMaster on A.ModifiedBy equals B.UserId into leftJoin
                                 from users in leftJoin.DefaultIfEmpty() 
                                 //where users == null || users.UserId == LoginUserId
                                 orderby A.ModifiedDate descending
                                 select new
                                 {
                                     Level = "Organization Level",
                                     ModifiedBy = users != null ? users.UserName : string.Empty,
                                     ModifiedDate = A.ModifiedDate.Date
                                 }).FirstOrDefaultAsync();

                var user = await (from A in _context.HomePageSetting_User
                                  join B in _context.UserMaster on A.UserId equals B.UserId
                                  //where A.UserId == LoginUserId
                                  orderby A.ModifiedDate descending
                                  select new
                                  {
                                      Level = "User Level",
                                      ModifiedBy = B.UserName,
                                      ModifiedDate = A.ModifiedDate.Date
                                  }).FirstOrDefaultAsync();
               
                var mergedData = new List<object>();

                if (org != null)
                {
                    mergedData.Add(org);
                }

                if (user != null)
                {
                    mergedData.Add(user);
                }

                return mergedData;
            }
            catch (Exception ex)
            {                
                throw;
            }
        }

        public async Task<object> GetOrganizationMenu(long LoginUserId)
        {
            try
            {
                var userCategory = await _context.UserMaster
                    .Where(u => u.UserId == LoginUserId)
                    .Select(u => u.StaffCategoryId)
                    .FirstOrDefaultAsync();
                
                if (userCategory == 1 || userCategory == 2)
                {
                    var query = await (from module in _context.ModuleList
                                       join menu in _context.Menu
                                           on module.ModuleId equals menu.ModuleId
                                       join homePageSetting in _context.HomePageSetting_Organization
                                           on menu.MenuId equals homePageSetting.MenuId into hpSetting
                                       from homePageSetting in hpSetting.DefaultIfEmpty()
                                       where module.IsDeployed == true && menu.IsDelete == false
                                       select new
                                       {
                                           module.ModuleId,
                                           module.ModuleName,
                                           menu.MenuId,
                                           menu.MenuName,
                                           menu.TranslationId,
                                           menu.ArabicLabel,
                                           IsChecked = homePageSetting != null
                                       }).ToListAsync();

                    var response = new
                    {
                        MenuList = query
                    };

                    return response;
                }
                
                return new { MenuList = new List<object>() };
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<object> GetUserMenu(long LoginUserId)
        {
            var query = await (from menu in _context.Menu
                               join module in _context.ModuleList on menu.ModuleId equals module.ModuleId
                               where menu.IsDelete == false && module.IsDeployed == true
                               join userMenu in _context.HomePageSetting_User.Where(b => b.UserId == LoginUserId)
                                   on menu.MenuId equals userMenu.MenuId into userMenuJoin
                               from userMenu in userMenuJoin.DefaultIfEmpty()
                               select new
                               {
                                   module.ModuleId,
                                   module.ModuleName,
                                   menu.MenuId,
                                   menu.MenuName,
                                   menu.TranslationId,
                                   menu.ArabicLabel,
                                   IsChecked = userMenu != null
                               }).ToListAsync();
            
            return query;
        }

        public async Task<List<MM_HomePageSetting_Organization>> CreateOrganizationMenus(List<MM_HomePageSetting_Organization> organizations)
        {
            try
            {
                
                var allRecordsToDelete = _context.HomePageSetting_Organization.ToList();
                _context.HomePageSetting_Organization.RemoveRange(allRecordsToDelete);

                foreach (var organization in organizations)
                {
                    organization.CreatedBy = organization.LoginUserId;
                    organization.CreatedDate = DateTime.Now;
                    organization.ModifiedBy = organization.LoginUserId;
                    organization.ModifiedDate = DateTime.Now;
                    organization.IsDelete = false;
                    _context.HomePageSetting_Organization.Add(organization);
                }

                await _context.SaveChangesAsync();
                return organizations;
            }
            catch (DbUpdateException ex)
            {
                await _errorLogService.LogErrorAsync(
                    organizations?.FirstOrDefault()?.ModuleId ?? 0,
                    organizations?.FirstOrDefault()?.MenuId ?? 0,
                    "CreateOrganizationMenus - Repository",
                    ex.Message,
                    ex.StackTrace,
                    organizations?.FirstOrDefault()?.LoginUserId ?? 0
                );

                throw;
            }
        }

        public async Task<List<MM_HomePageSetting_User>> CreateUserLevelMenus(List<MM_HomePageSetting_User> userLevels)
        {
            try
            {
                var userIdToDelete = userLevels.FirstOrDefault()?.LoginUserId;
                if (userIdToDelete.HasValue)
                {
                    var recordsToDelete = _context.HomePageSetting_User.Where(x => x.UserId == userIdToDelete.Value).ToList();
                    _context.HomePageSetting_User.RemoveRange(recordsToDelete);
                }

                foreach (var userLevel in userLevels)
                {
                    userLevel.UserId = userLevel.LoginUserId;
                    userLevel.MenuId = userLevel.MenuId;
                    userLevel.CreatedBy = userLevel.LoginUserId;
                    userLevel.CreatedDate = DateTime.Now;
                    userLevel.ModifiedBy = userLevel.LoginUserId;
                    userLevel.ModifiedDate = DateTime.Now;
                    userLevel.IsDelete = false;

                    _context.HomePageSetting_User.Add(userLevel);
                }

                await _context.SaveChangesAsync();
                return userLevels;
            }
            catch (DbUpdateException ex)
            {
                await _errorLogService.LogErrorAsync(
                    userLevels?.FirstOrDefault()?.ModuleId ?? 0,
                    userLevels?.FirstOrDefault()?.MenuId ?? 0,
                    "CreateUserLevelMenus - Repository",
                    ex.Message,
                    ex.StackTrace,
                    userLevels?.FirstOrDefault()?.LoginUserId ?? 0
                );

                throw;
            }
        }

        public async Task<object> GetPendingTasks(long LoginUserId)
        {
            try
            {
                var response = await _context.UserMaster
               .Where(u => u.IsDelete == false && u.UserId == LoginUserId)
               .Select(u => new
               {
                   u.UserId,
                   u.IsShowPendingHomeDashboard
               })
               .FirstOrDefaultAsync();

                return response;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<bool> UpdatePendingTasks(HomePageList homePageList)
        {
            try
            {
                var user = await _context.UserMaster.FirstOrDefaultAsync(u => u.UserId == homePageList.LoginUserId);

                if (user == null)
                {                    
                    return false;
                }
                
                user.IsShowPendingHomeDashboard = homePageList.IsShowPendingHomeDashboard;
                user.ModifiedBy = homePageList.LoginUserId;
                user.ModifiedDate = DateTime.Now;                
                await _context.SaveChangesAsync();

                return true;
            }           
            catch (DbUpdateConcurrencyException ex)
            {
                await _errorLogService.LogErrorAsync(homePageList.ModuleId, homePageList.MenuId, "Update Staff - Repository", ex.Message, ex.StackTrace, homePageList.LoginUserId);
                throw;
            }
        }

    }
}

