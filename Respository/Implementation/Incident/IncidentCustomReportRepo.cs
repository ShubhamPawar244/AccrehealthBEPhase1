using DocumentFormat.OpenXml.ExtendedProperties;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Controllers.Incident;
using WebAPI.Models.Common;
using WebAPI.Models.Incident;
using WebAPI.Models.MainMaster;
using WebAPI.Respository.Contracts.Incident;
using WebAPI.Services.Contracts.Common;

namespace WebAPI.Respository.Implementation.Incident
{
    public class IncidentCustomReportRepo : IIncidentCustomReportRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IConfiguration _configuration;
        private readonly IEventLogService _eventLogService;
        public IncidentCustomReportRepo(AppDbContext context, IErrorLogService errorLogService, IConfiguration configuration, IEventLogService eventLogService)
        {
            _context = context;
            _configuration = configuration;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
        }

        public async Task<object> PageLoadData(int ModuleId, int MenuId, long LoginUserId, int HeaderFacilityId)
        {
            try
            {

                var customReportList = await (from F in _context.CustomReportBuilder
                                              where F.IsDelete == false && F.ReportUserId == LoginUserId
                                              orderby F.BuilderId descending
                                              select new
                                              {
                                                  F.BuilderId,
                                                  F.ReportName,
                                                  F.FileDownloadPath,
                                                  F.LastGeneratedDate,
                                                  F.DownloadStatus,
                                              }).ToListAsync();


                //var facilityList = await (from M in _context.Company
                //                                  join S in _context.Facility on M.CompanyId equals S.CompanyId
                //                                  where M.IsDelete == false && S.IsDelete == false && M.IsActive == true
                //                                  && S.IsDelete == false && S.IsActive == true
                //                          orderby M.CompanyName
                //                                  select new
                //                                  {
                //                                      S.FacilityId,
                //                                      FacilityName = M.CompanyName + " - "+ S.FacilityName
                //                                  }).ToListAsync();

                var reportMenuList = await (from D in _context.Menu
                                            where D.IsDelete == false
                                                  && new List<int> { 24, 26, 27, 28, 29, 30, 31 }.Contains(D.MenuId)
                                            orderby D.MenuOrder ascending
                                            select new
                                            {
                                                D.MenuId,
                                                D.MenuName
                                            }).ToListAsync();


                // Construct the final JSON response
                var response = new
                {
                    CustomReportList = customReportList,
                    //FacilityList = facilityList,
                    ReportMenuList = reportMenuList
                };

                return response;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "PageLoadData - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);
                throw;
            }
        }

        public async Task<List<CustomReportBuilder>> CreateReportName(CustomReportBuilder customReportBuilder)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var customReportList = new List<CustomReportBuilder>();
                customReportBuilder.IsDelete = false;
                customReportBuilder.CreatedDate = DateTime.Now;
                customReportBuilder.CreatedBy = customReportBuilder.LoginUserId;
                customReportBuilder.ModifiedDate = DateTime.Now;
                customReportBuilder.ModifiedBy = customReportBuilder.LoginUserId;
                _context.CustomReportBuilder.Add(customReportBuilder);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                customReportList = await (from F in _context.CustomReportBuilder
                                          where F.IsDelete == false && F.ReportUserId == customReportBuilder.LoginUserId
                                          orderby F.BuilderId descending
                                          select new CustomReportBuilder
                                          {
                                             BuilderId =  F.BuilderId,
                                             ReportName= F.ReportName,
                                             FileDownloadPath = F.FileDownloadPath,
                                             LastGeneratedDate = F.LastGeneratedDate,
                                             DownloadStatus = F.DownloadStatus,
                                          }).ToListAsync();

                return customReportList;

            }
            catch (DbUpdateException ex)
            {
                await _errorLogService.LogErrorAsync(customReportBuilder.ModuleId, customReportBuilder.MenuId, "CreateReportName - Repository", ex.Message, ex.StackTrace, customReportBuilder.LoginUserId);
                return null;
            }

        }

        public async Task<object> GetReportDetails(CustomReportBuilderParams customReportBuilderParams)
        {
            try
            {
                var screenwiseFieldList = await (from F in _context.LabelResource
                                                 join C in _context.CustomReportBuilderDetail
                                                 on F.FieldLabelId equals C.FieldLabelId into CustomReportGroup // Left Join
                                                 from C in CustomReportGroup.DefaultIfEmpty() // Ensure Left Join works
                                                 join CB in _context.CustomReportBuilder
                                                 on C.BuilderId equals CB.BuilderId into CustomReportBuilderGroup // Left Join
                                                 from CB in CustomReportBuilderGroup.DefaultIfEmpty() // Ensure Left Join works
                                                 where F.IsDelete == false && F.IsCustomReportApplicable == true
                                                       && (CB == null || CB.ReportUserId == customReportBuilderParams.LoginUserId) // Handle null CB properly
                                                       && new List<int> { 24, 26, 27, 28, 29, 30, 31 }.Contains((int)F.MenuId)
                                                 select new
                                                 {
                                                     F.FieldLabelId,
                                                     F.FieldEnglishLabel,
                                                     F.MenuId,
                                                     IsAlreadyMapped = C != null 
                                                 }).Distinct().ToListAsync();

                var selectedReportFieldList = await (from C in _context.CustomReportBuilderDetail
                                                 join CB in _context.CustomReportBuilder on C.BuilderId equals CB.BuilderId
                                                 where CB.IsDelete == false && C.IsDelete == false &&
                                                 CB.ReportUserId == customReportBuilderParams.LoginUserId // Handle null CB properly
                                                 select new
                                                 {
                                                     C.FieldLabelId,
                                                     C.FieldEnglishLabel,
                                                     C.MenuId,
                                                     CB.BuilderId
                                                 }).ToListAsync();


                // Construct the final JSON response
                var response = new
                {
                    ScreenwiseFieldList = screenwiseFieldList,
                    SelectedReportFieldList = selectedReportFieldList
                };

                return response;

            }
            catch (DbUpdateException ex)
            {
                await _errorLogService.LogErrorAsync(customReportBuilderParams.ModuleId, customReportBuilderParams.MenuId, "GetReportDetails - Repository", ex.Message, ex.StackTrace, customReportBuilderParams.LoginUserId);
                return null;
            }

        }

        public async Task<bool> SubmitReportFields(CustomReportBuilderDetailSubmit customReportBuilderDetailSubmit)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var existingRecords = await _context.CustomReportBuilderDetail
                .Where(d => d.BuilderId == customReportBuilderDetailSubmit.BuilderId).ToListAsync(); 

                if (existingRecords.Any())
                {
                    _context.CustomReportBuilderDetail.RemoveRange(existingRecords); // Remove records
                    await _context.SaveChangesAsync(); // Apply deletion
                }
                if (customReportBuilderDetailSubmit.customReportBuilderDetail != null &&
                    customReportBuilderDetailSubmit.customReportBuilderDetail.Any())
                {
                    // Assign values from customReportBuilderDetailSubmit to each detail record
                    foreach (var detail in customReportBuilderDetailSubmit.customReportBuilderDetail)
                    {
                        detail.BuilderId = customReportBuilderDetailSubmit.BuilderId;
                        detail.FacilityId = customReportBuilderDetailSubmit.FacilityId;                        
                        detail.IsDelete = false; 
                    }

                    // Bulk insert all records in a single call
                    _context.CustomReportBuilderDetail.AddRange(customReportBuilderDetailSubmit.customReportBuilderDetail);
                    await _context.SaveChangesAsync();
                }

                await transaction.CommitAsync();
                return true;
            }
            catch (DbUpdateException ex)
            {
                await transaction.RollbackAsync(); // Ensure rollback on failure
                await _errorLogService.LogErrorAsync(customReportBuilderDetailSubmit.ModuleId, customReportBuilderDetailSubmit.PageMenuId, "Create/update Custom Reports Fields - Repository", ex.Message, ex.StackTrace, customReportBuilderDetailSubmit.LoginUserId);
                return false;
            }
        }

        public async Task<List<object>> GenerateExcelReport(CustomReportGenerateParams customReportGenerateParams)
        {
            try
            {
                // Start building the base query
                var query = await _context.ReportIncident.Where(r=> r.IsDelete == false).ToListAsync();


                return query.Cast<object>().ToList();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(customReportGenerateParams.ModuleId, customReportGenerateParams.MenuId, "GenerateCustomExcelReport - Repository", ex.Message, ex.StackTrace, customReportGenerateParams.LoginUserId);
                throw;
            }
        }
    }
}
