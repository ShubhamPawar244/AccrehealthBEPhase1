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
    public class PageUtilitiesRepo : IPageUtilitiesRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IEventLogService _eventLogService;

        public PageUtilitiesRepo(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
        }

        public async Task<PaginatedResponse<object>> GetAllFieldAccessList(PageUtilityListParams pageUtilityListParams)
        {
            try
            {
                var query = _context.PageUtility.Where(x=>x.ModuleId == pageUtilityListParams.ModuleId && x.MenuId == pageUtilityListParams.MenuId && x.RegionCode == pageUtilityListParams.RegionCode && x.IsDelete == false).OrderBy(x => x.OrderSequence).AsQueryable();

                if (pageUtilityListParams.SubPage != "" && pageUtilityListParams.SubPage != null)
                {
                    query = query.Where(x => x.SubPage == pageUtilityListParams.SubPage);
                }
                else {
                    query = query.Where(x => x.SubPage == null);
                }

                var resultQuery = from F in query
                                  join C in _context.LabelResource on F.FieldLabelId equals C.FieldLabelId
                                  select new
                                  {
                                      F.PageUtilityId,
                                      C.FieldEnglishLabel,
                                      C.FieldArabicLabel,
                                      F.IsShow,
                                      F.IsMandatory,
                                      F.DisableShowAccess,
                                      F.DisableMandatoryAccess,
                                      F.ScreenSection
                                  };

                var resultList = await resultQuery.Cast<object>().ToListAsync();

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

        public async Task<List<PageUtility>> UpdateFieldAccessList(List<PageUtility> pageUtility)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            var individualData = pageUtility[0];

            // Log the update event
            

            foreach (var updateFieldAccess in pageUtility)
            {
                // Find the existing Field Access in the database by its ID
                var existingFieldAccess = _context.PageUtility.Find(updateFieldAccess.PageUtilityId);

                if (existingFieldAccess != null)
                {
                    var updatedFieldAccess = existingFieldAccess;

                    updatedFieldAccess.IsShow = updateFieldAccess.IsShow;
                    updatedFieldAccess.IsMandatory = updateFieldAccess.IsMandatory;
                    updatedFieldAccess.ModifiedDate = DateTime.Now;
                    updatedFieldAccess.ModifiedBy = individualData.LoginUserId;
                    updatedFieldAccess.IsDelete = false;

                    var originalFieldAccess = existingFieldAccess.Clone();// Cloning original for comparison

                    // Update the values from the provided Field Access object
                    _context.Entry(existingFieldAccess).CurrentValues.SetValues(updatedFieldAccess);
                    long eventId = _eventLogService.LogEvent(individualData.HeaderFacilityId, "", (int)individualData.PageModuleId, (int)individualData.PageMenuId, "Update", $"Updated Field Access List", individualData.LoginUserId);
                    _context.AddAuditLogs(eventId, individualData.HeaderFacilityId, "", (int)individualData.PageModuleId, (int)individualData.PageMenuId, individualData.LoginUserId, originalFieldAccess, updatedFieldAccess);
                }
            }
            try
            {
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return pageUtility;
            }
            catch (DbUpdateConcurrencyException ex)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<List<string>> GetSubPageList(int ModuleId, int MenuId)
        {
            try
            {
                var subPageList = _context.PageUtility.Where(x => x.ModuleId == ModuleId && x.MenuId == MenuId && x.IsDelete == false && x.SubPage != "" && x.SubPage != null).Select(x => x.SubPage).ToList();

                return subPageList;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}
