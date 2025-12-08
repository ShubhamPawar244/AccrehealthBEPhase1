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
using DocumentFormat.OpenXml.Bibliography;

namespace WebAPI.Respository.Implementation.Common
{
    public class ModuleListRepo : IModuleListRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IEventLogService _eventLogService;

        public ModuleListRepo(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
        }

        public async Task<PaginatedResponse<object>> GetAllModuleList()
        {
            try
            {
                var resultList = await _context.ModuleList.Where(x => x.IsDelete == false).Select(x => new { x.ModuleId, x.ModuleName, x.DisplayName, x.IsDeployed }).Cast<object>().ToListAsync();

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

        public async Task<List<ModuleList>> UpdateModuleList(List<ModuleList> moduleList)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            var individualData = moduleList[0];

            // Log the update event
            long eventId = _eventLogService.LogEvent(individualData.HeaderFacilityId, "", individualData.PageModuleId, individualData.PageMenuId, "Update", $"Updated Module List", individualData.LoginUserId);

            foreach (var updatedModule in moduleList)
            {
                // Find the existing module in the database by its ID
                var existingModule = _context.ModuleList.Find(updatedModule.ModuleId);

                if (existingModule != null)
                {
                    existingModule.ModifiedDate = DateTime.Now;
                    existingModule.ModifiedBy = individualData.LoginUserId;
                    existingModule.IsDeployed = updatedModule.IsDeployed;

                    var originalModuleList = existingModule.Clone(); // Cloning original for comparison

                    // Update the values from the provided ModuleList object
                    _context.ModuleList.Update(existingModule);

                    _context.AddAuditLogs(eventId, individualData.HeaderFacilityId, "", individualData.PageModuleId, individualData.PageMenuId, individualData.LoginUserId, originalModuleList, updatedModule);
                }
            }
            try
            {
                await _context.SaveChangesAsync();

                await _context.SaveChangesAsync();

                
                await transaction.CommitAsync();

                return moduleList;
            }
            catch (DbUpdateConcurrencyException ex)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}
