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
using APIResult = WebAPI.Models.Common.Result;
using WebAPI.Services.Contracts.Common;
using WebAPI.Services.Implementation.Common;
using System.Linq.Expressions;
using System.Reflection;
using WebAPI.Helpers.Common;
using WebAPI.Respository.Contracts.Common;
using SQLitePCL;
using DocumentFormat.OpenXml.InkML;

namespace WebAPI.Respository.Implementation.Common
{
    public class MenuRepo : IMenuRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IEventLogService _eventLogService;

        public MenuRepo(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
        }

        public async Task<PaginatedResponse<object>> GetAllMenuList(int ModuleId)
        {
            try
            {
                var resultList = await _context.Menu.Where(x => x.IsDelete == false && x.ModuleId == ModuleId).Select(x => new { x.MenuId, x.MenuName, x.IsDeployed }).Cast<object>().ToListAsync();

                return new PaginatedResponse<object>
                {
                    TotalPages = resultList.Count,
                    TotalRecords = resultList.Count,
                    Records = resultList
                };
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<List<Menu>> UpdateMenuList(List<Menu> menu)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            var individualData = menu[0];

            // Log the update event
            long eventId = _eventLogService.LogEvent(individualData.HeaderFacilityId, "",(int)individualData.PageModuleId, individualData.PageMenuId, "Update", $"Updated Menu List", individualData.LoginUserId);

            foreach (var updateMenu in menu)
            {
                // Find the existing module in the database by its ID
                var existingMenu = _context.Menu.Find(updateMenu.MenuId);

                if (existingMenu != null)
                {
                    var updatedMenu = existingMenu;

                    existingMenu.ModifiedDate = DateTime.Now;
                    existingMenu.ModifiedBy = updateMenu.LoginUserId;
                    existingMenu.IsDeployed = updateMenu.IsDeployed;

                    var originalMenu = existingMenu.Clone();// Cloning original for comparison

                    // Update the values from the provided Menu object
                    _context.Menu.Update(existingMenu);

                    _context.AddAuditLogs(eventId,individualData.HeaderFacilityId,"", (int)individualData.ModuleId, individualData.MenuId, individualData.LoginUserId, originalMenu, updatedMenu);
                }
            }
            try
            {
                await _context.SaveChangesAsync();

                await _context.SaveChangesAsync();

                
                await transaction.CommitAsync();

                return menu;
            }
            catch (DbUpdateConcurrencyException ex)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<PaginatedResponse<object>> GetQuestionsMenuList(int ModuleId, int MenuId, long LoginUserId)
        {
            try
            {
                var resultList = await _context.Menu.Where(x => x.IsDelete == false
                && (x.MenuId == 24 || x.MenuId == 27 || x.MenuId == 30)).Select(x => new { x.MenuId, x.MenuName }).Cast<object>().ToListAsync();

                return new PaginatedResponse<object>
                {
                    TotalPages = resultList.Count,
                    TotalRecords = resultList.Count,
                    Records = resultList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetQuestionMenuList", ex.Message, ex.StackTrace, LoginUserId);
                return null;
            }
        }
    }
}
