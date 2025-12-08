using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebAPI.Models.Common;
using WebAPI.Models.Incident;
using WebAPI.Models.MainMaster;
using WebAPI.Services.Contracts.Common;
using System.Linq.Expressions;
using WebAPI.Respository.Contracts.Incident;
using WebAPI.Helpers.Common;
using DocumentFormat.OpenXml.Bibliography;
using Org.BouncyCastle.Asn1.X509;
using WebAPI.Services.Implementation.Common;
using Microsoft.Extensions.Configuration;
using System.Configuration;
using Microsoft.Data.SqlClient;
using System.Data;
using DocumentFormat.OpenXml.InkML;
using static WebAPI.Models.Incident.IncidentInvestigationApproval;
using Org.BouncyCastle.Asn1.Ocsp;
using System.Reflection;
using DocumentFormat.OpenXml.Features;
using System.Globalization;
using System.ComponentModel;
using Elastic.Clients.Elasticsearch.Core.Search;
using Microsoft.AspNetCore.Http;
using Elastic.Clients.Elasticsearch;
using System.Drawing.Imaging;
namespace WebAPI.Respository.Implementation.Incident
{
    public class IncidentActionRepo : IIncidentActionRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IConfiguration _configuration;
        private readonly IEventLogService _eventLogService;
        public IncidentActionRepo(AppDbContext context, IErrorLogService errorLogService, IConfiguration configuration, IEventLogService eventLogService)
        {
            _context = context;
            _configuration = configuration;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
        }

        #region Listing

        public async Task<object> PageLoadActionData(int ModuleId, int MenuId, long LoginUserId, int HeaderFacilityId)
        {
            try
            {
                IncidentActionListParams incidentActionListParams = new IncidentActionListParams();
                incidentActionListParams.HeaderFacilityId = HeaderFacilityId; incidentActionListParams.ModuleId = ModuleId; incidentActionListParams.MenuId = MenuId;
                incidentActionListParams.LoginUserId = LoginUserId;
                var pending = GetPendingActions(incidentActionListParams).Result.TotalRecords;
                var approvalPending = GetApprovalPendingActions(incidentActionListParams).Result.TotalRecords;
                var completed = GetCompletedActions(incidentActionListParams).Result.TotalRecords;

                var departmentList = await (from D in _context.DepartmentMaster
                                            where D.IsDelete == false && D.FacilityId == HeaderFacilityId
                                            select new
                                            {
                                                D.DepartmentId,
                                                D.DepartmentName
                                            }).OrderBy(f => f.DepartmentName).ToListAsync();

                // Staff List
                var staffList = await (from user in _context.UserMaster
                                       where user.StaffCategoryId != 1 && user.IsDelete == false
                                       && user.DefaultFacilityId == HeaderFacilityId
                                       select new
                                       {
                                           user.UserId,
                                           user.UserName,
                                           user.EmployeeID,
                                           user.ADUserLogonName,
                                           user.ActiveStatus,
                                           user.DefaultFacilityId
                                       }).OrderBy(f => f.UserName).ToListAsync();

                var incidentNumberList = await (from S in _context.ReportIncident
                                                where S.IsDelete == false
                                                && S.FacilityId == HeaderFacilityId
                                                select new
                                                {
                                                    S.IncidentId,
                                                    S.IncidentNo
                                                }).OrderBy(f => f.IncidentNo).ToListAsync();



                var response = new
                {
                    Pending = pending,
                    ApprovalPending = approvalPending,
                    Completed = completed,
                    IncidentNumberList = incidentNumberList,
                    ResponsibleStaffList = staffList,
                    DepartmentList = departmentList,
                    //SpecallityList=

                };

                return Task.FromResult((object)response);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "PageLoadData - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);
                throw;
            }
        }

        public async Task<PaginatedResponse<IncidentPendingActions>> GetPendingActions(IncidentActionListParams incidentActionListParams)
        {
            try
            {

                var query = from action in _context.IncidentAction
                            where action.ActionStatus != "Completed" && action.IsDelete == false && (action.IsRejected == false)
                            join report in _context.ReportIncident
                            on action.IncidentId equals report.IncidentId
                            join closureaction in _context.IncidentClosure_Actions
                            on action.ClosureActionId equals closureaction.ClosureActionId
                            join responsiblestaff in _context.UserMaster
                            on closureaction.UserId equals responsiblestaff.UserId
                            where responsiblestaff.DefaultFacilityId == report.FacilityId
                            join department in _context.DepartmentMaster
                            on responsiblestaff.DepartmentId equals department.DepartmentId
                            select new { Actions = action, Report = report, ClosureActions = closureaction, ResponsibleStaff = responsiblestaff, Department = department };

                if (!string.IsNullOrEmpty(incidentActionListParams.FacilityIds))
                {
                    var facilityIds = incidentActionListParams.FacilityIds
                                        .Split(',')
                                        .Select(id => int.Parse(id.Trim()))
                                        .ToList();

                    query = query.Where(x => facilityIds.Contains((int)x.Report.FacilityId));
                }
                else
                {
                    query = query.Where(x => x.Report.FacilityId == incidentActionListParams.HeaderFacilityId);
                }

                if (incidentActionListParams.IncidentFromDate.HasValue)
                {
                    query = query.Where(x => x.Report.IncidentDateTime >= incidentActionListParams.IncidentFromDate);
                }
                if (incidentActionListParams.IncidentToDate.HasValue)
                {
                    query = query.Where(x => x.Report.IncidentDateTime <= incidentActionListParams.IncidentToDate);
                }
                if (incidentActionListParams.IncidentId > 0)
                {
                    query = query.Where(x => x.Actions.IncidentId == incidentActionListParams.IncidentId);
                }
                if (incidentActionListParams.DeadlineFromDate.HasValue)
                {
                    query = query.Where(x => x.ClosureActions.TargetDate >= incidentActionListParams.DeadlineFromDate);
                }
                if (incidentActionListParams.DeadlineToDate.HasValue)
                {
                    query = query.Where(x => x.ClosureActions.TargetDate <= incidentActionListParams.DeadlineToDate);
                }
                if (incidentActionListParams.ResponsibleStaff > 0)
                {
                    query = query.Where(x => x.ClosureActions.UserId == incidentActionListParams.ResponsibleStaff);
                }
                if (incidentActionListParams.ResponsibleDepartment > 0)
                {
                    query = query.Where(x => x.ClosureActions.UserId == incidentActionListParams.ResponsibleDepartment);
                }

                var resultQuery = from IA in query
                                  join F in _context.Facility on IA.Report.FacilityId equals F.FacilityId
                                  join C in _context.Company on F.CompanyId equals C.CompanyId
                                  select new IncidentPendingActions
                                  {
                                      ActionsId = IA.Actions.ActionsId,
                                      IncidentId = IA.Report.IncidentId,
                                      FacilityName = C.CompanyName + " - " + F.FacilityName,
                                      IncidentNo = IA.Report.IncidentNo,
                                      IncidentDateTime = IA.Report.IncidentDateTime,
                                      BriefDescriptionOfIncident = IA.Report.BriefDescriptionOfIncident,
                                      DepartmentName = IA.Department.DepartmentName,
                                      ResponsibleStaff = IA.ResponsibleStaff.UserName,
                                      TargetDate = IA.ClosureActions.TargetDate,
                                      TaskAssigned = IA.ClosureActions.TaskAssigned,
                                      ActionStatus = IA.Actions.ActionStatus,
                                      IncidentClosureId = IA.ClosureActions.IncidentClosureId,
                                      ClosureActionId = IA.ClosureActions.ClosureActionId,
                                      ResponsibleStaffDepartmentId = IA.Department.DepartmentId,
                                      ResponsibleStaffId = IA.ResponsibleStaff.UserId
                                  };


                var resultList = await resultQuery.OrderByDescending(r => r.TargetDate).ToListAsync();

                var totalRecords = await resultQuery.CountAsync();

                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<IncidentPendingActions>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<IncidentPendingActions>()
                    };
                }

                if (incidentActionListParams.PageIndex == 0) incidentActionListParams.PageIndex = 1;
                if (incidentActionListParams.PageSize == 0) incidentActionListParams.PageSize = totalRecords;

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)incidentActionListParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = await resultQuery
                    .Skip((incidentActionListParams.PageIndex - 1) * incidentActionListParams.PageSize)
                    .Take(incidentActionListParams.PageSize)
                    .ToListAsync();

                foreach (var record in paginatedRecords)
                {
                    if (record.TargetDate < DateTime.Now)
                    {
                        record.ColorCode = "#ee431f"; // Red for overdue tasks
                    }
                    else
                    {
                        record.ColorCode = "#39a750"; // Green for tasks on time
                    }
                }

                return new PaginatedResponse<IncidentPendingActions>
                {
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    Records = paginatedRecords
                };

            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(incidentActionListParams.ModuleId, incidentActionListParams.MenuId, "GetPendingActions - Repository", ex.Message, ex.StackTrace, incidentActionListParams.LoginUserId);
                throw;
            }
        }

        public async Task<PaginatedResponse<IncidentCompletedActions>> GetCompletedActions(IncidentActionListParams incidentActionListParams)
        {
            try
            {

                var query = from action in _context.IncidentAction
                            where action.ActionStatus == "Completed" && action.IsDelete == false && (action.IsRejected == false)
                            join report in _context.ReportIncident
                            on action.IncidentId equals report.IncidentId
                            join closureaction in _context.IncidentClosure_Actions
                            on action.ClosureActionId equals closureaction.ClosureActionId
                            join responsiblestaff in _context.UserMaster
                            on closureaction.UserId equals responsiblestaff.UserId
                            where responsiblestaff.DefaultFacilityId == report.FacilityId
                            join department in _context.DepartmentMaster
                            on responsiblestaff.DepartmentId equals department.DepartmentId
                            join approver in _context.UserMaster
                             on action.ApprovedBy equals approver.UserId
                            where responsiblestaff.DefaultFacilityId == report.FacilityId
                            select new { Actions = action, Report = report, ClosureActions = closureaction, ResponsibleStaff = responsiblestaff, Department = department, Approver = approver };

                if (!string.IsNullOrEmpty(incidentActionListParams.FacilityIds))
                {
                    var facilityIds = incidentActionListParams.FacilityIds
                                        .Split(',')
                                        .Select(id => int.Parse(id.Trim()))
                                        .ToList();

                    query = query.Where(x => facilityIds.Contains((int)x.Report.FacilityId));
                }
                else
                {
                    query = query.Where(x => x.Report.FacilityId == incidentActionListParams.HeaderFacilityId);
                }

                if (incidentActionListParams.IncidentFromDate.HasValue)
                {
                    query = query.Where(x => x.Report.IncidentDateTime >= incidentActionListParams.IncidentFromDate);
                }
                if (incidentActionListParams.IncidentToDate.HasValue)
                {
                    query = query.Where(x => x.Report.IncidentDateTime <= incidentActionListParams.IncidentToDate);
                }
                if (incidentActionListParams.IncidentId > 0)
                {
                    query = query.Where(x => x.Actions.IncidentId == incidentActionListParams.IncidentId);
                }
                if (incidentActionListParams.DeadlineFromDate.HasValue)
                {
                    query = query.Where(x => x.ClosureActions.TargetDate >= incidentActionListParams.DeadlineFromDate);
                }
                if (incidentActionListParams.DeadlineToDate.HasValue)
                {
                    query = query.Where(x => x.ClosureActions.TargetDate <= incidentActionListParams.DeadlineToDate);
                }
                if (incidentActionListParams.ResponsibleStaff > 0)
                {
                    query = query.Where(x => x.ClosureActions.UserId == incidentActionListParams.ResponsibleStaff);
                }
                if (incidentActionListParams.ResponsibleDepartment > 0)
                {
                    query = query.Where(x => x.ClosureActions.UserId == incidentActionListParams.ResponsibleDepartment);
                }

                var resultQuery = from IA in query
                                  join F in _context.Facility on IA.Report.FacilityId equals F.FacilityId
                                  join C in _context.Company on F.CompanyId equals C.CompanyId
                                  select new IncidentCompletedActions
                                  {
                                      ActionsId = IA.Actions.ActionsId,
                                      IncidentId = IA.Report.IncidentId,
                                      FacilityName = C.CompanyName + " - " + F.FacilityName,
                                      IncidentNo = IA.Report.IncidentNo,
                                      IncidentDateTime = IA.Report.IncidentDateTime,
                                      BriefDescriptionOfIncident = IA.Report.BriefDescriptionOfIncident,
                                      ClosureActionId = IA.ClosureActions.ClosureActionId,
                                      IncidentClosureId = IA.ClosureActions.IncidentClosureId,
                                      DepartmentName = IA.Department.DepartmentName,
                                      ResponsibleStaff = IA.ResponsibleStaff.UserName,
                                      ApprovalStatus = IA.Actions.ApprovalStatus,
                                      TargetDate = IA.ClosureActions.TargetDate,
                                      TaskAssigned = IA.ClosureActions.TaskAssigned,
                                      ActionStatus = IA.Actions.ActionStatus,
                                      ApprovedBy = IA.Actions.ApprovedBy,
                                      ApprovedDate = IA.Actions.ApprovedDate,
                                      ApproverRemarks = IA.Actions.ApprovalRemarks,
                                      SubmittedById = IA.Actions.ClosedBy,
                                      SubmittedDate = IA.Actions.ClosedDate,
                                      Comments = IA.Actions.Comments,
                                      ResponsibleStaffDepartmentId = IA.Department.DepartmentId,
                                      ResponsibleStaffId = IA.ResponsibleStaff.UserId,
                                      ApproverName = IA.Approver.UserName,
                                  };


                var resultList = await resultQuery.OrderByDescending(r => r.TargetDate).ToListAsync();

                var totalRecords = await resultQuery.CountAsync();

                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<IncidentCompletedActions>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<IncidentCompletedActions>()
                    };
                }

                if (incidentActionListParams.PageIndex == 0) incidentActionListParams.PageIndex = 1;
                if (incidentActionListParams.PageSize == 0) incidentActionListParams.PageSize = totalRecords;

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)incidentActionListParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = await resultQuery
                    .Skip((incidentActionListParams.PageIndex - 1) * incidentActionListParams.PageSize)
                    .Take(incidentActionListParams.PageSize)
                    .ToListAsync();
                foreach (var record in paginatedRecords)
                {
                    if (record.TargetDate < DateTime.Now)
                    {
                        record.ColorCode = "#ee431f"; // Red for overdue tasks
                    }
                    else
                    {
                        record.ColorCode = "#39a750"; // Green for tasks on time
                    }
                }
                return new PaginatedResponse<IncidentCompletedActions>
                {
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    Records = paginatedRecords
                };

            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(incidentActionListParams.ModuleId, incidentActionListParams.MenuId, "GetCompletedActions - Repository", ex.Message, ex.StackTrace, incidentActionListParams.LoginUserId);
                throw;
            }
        }

        public async Task<PaginatedResponse<IncidentApprovalPendingActions>> GetApprovalPendingActions(IncidentActionListParams incidentActionListParams)
        {
            try
            {

                var query = from action in _context.IncidentAction
                            where action.ApprovalStatus == "Pending" && action.IsDelete == false && (action.IsRejected == false)
                            join report in _context.ReportIncident
                            on action.IncidentId equals report.IncidentId
                            join closureaction in _context.IncidentClosure_Actions
                            on action.ClosureActionId equals closureaction.ClosureActionId
                            join responsiblestaff in _context.UserMaster
                            on closureaction.UserId equals responsiblestaff.UserId
                            where responsiblestaff.DefaultFacilityId == report.FacilityId
                            join department in _context.DepartmentMaster
                            on responsiblestaff.DepartmentId equals department.DepartmentId
                            select new { Actions = action, Report = report, ClosureActions = closureaction, ResponsibleStaff = responsiblestaff, Department = department };

                if (!string.IsNullOrEmpty(incidentActionListParams.FacilityIds))
                {
                    var facilityIds = incidentActionListParams.FacilityIds
                                        .Split(',')
                                        .Select(id => int.Parse(id.Trim()))
                                        .ToList();

                    query = query.Where(x => facilityIds.Contains((int)x.Report.FacilityId));
                }
                else
                {
                    query = query.Where(x => x.Report.FacilityId == incidentActionListParams.HeaderFacilityId);
                }

                if (incidentActionListParams.IncidentFromDate.HasValue)
                {
                    query = query.Where(x => x.Report.IncidentDateTime >= incidentActionListParams.IncidentFromDate);
                }
                if (incidentActionListParams.IncidentToDate.HasValue)
                {
                    query = query.Where(x => x.Report.IncidentDateTime <= incidentActionListParams.IncidentToDate);
                }
                if (incidentActionListParams.IncidentId > 0)
                {
                    query = query.Where(x => x.Actions.IncidentId == incidentActionListParams.IncidentId);
                }
                if (incidentActionListParams.DeadlineFromDate.HasValue)
                {
                    query = query.Where(x => x.ClosureActions.TargetDate >= incidentActionListParams.DeadlineFromDate);
                }
                if (incidentActionListParams.DeadlineToDate.HasValue)
                {
                    query = query.Where(x => x.ClosureActions.TargetDate <= incidentActionListParams.DeadlineToDate);
                }
                if (incidentActionListParams.ResponsibleStaff > 0)
                {
                    query = query.Where(x => x.ClosureActions.UserId == incidentActionListParams.ResponsibleStaff);
                }
                if (incidentActionListParams.ResponsibleDepartment > 0)
                {
                    query = query.Where(x => x.ClosureActions.UserId == incidentActionListParams.ResponsibleDepartment);
                }

                var resultQuery = from IA in query
                                  join F in _context.Facility on IA.Report.FacilityId equals F.FacilityId
                                  join C in _context.Company on F.CompanyId equals C.CompanyId
                                  select new IncidentApprovalPendingActions
                                  {
                                      ActionsId = IA.Actions.ActionsId,
                                      IncidentId = IA.Report.IncidentId,
                                      FacilityName = C.CompanyName + " - " + F.FacilityName,
                                      IncidentNo = IA.Report.IncidentNo,
                                      IncidentDateTime = IA.Report.IncidentDateTime,
                                      BriefDescriptionOfIncident = IA.Report.BriefDescriptionOfIncident,
                                      DepartmentName = IA.Department.DepartmentName,
                                      ResponsibleStaff = IA.ResponsibleStaff.UserName,
                                      TargetDate = IA.ClosureActions.TargetDate,
                                      TaskAssigned = IA.ClosureActions.TaskAssigned,
                                      ActionStatus = IA.Actions.ActionStatus,
                                      SubmittedById = IA.Actions.ClosedBy,
                                      SubmittedDate = IA.Actions.ClosedDate,
                                      Comments = IA.Actions.Comments,
                                      ApprovalStatus = IA.Actions.ApprovalStatus,
                                      ResponsibleStaffDepartmentId = IA.Department.DepartmentId,
                                      ResponsibleStaffId = IA.ResponsibleStaff.UserId
                                  };


                var resultList = await resultQuery.OrderByDescending(r => r.TargetDate).ToListAsync();

                var totalRecords = await resultQuery.CountAsync();

                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<IncidentApprovalPendingActions>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<IncidentApprovalPendingActions>()
                    };
                }

                if (incidentActionListParams.PageIndex == 0) incidentActionListParams.PageIndex = 1;
                if (incidentActionListParams.PageSize == 0) incidentActionListParams.PageSize = totalRecords;

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)incidentActionListParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = await resultQuery
                    .Skip((incidentActionListParams.PageIndex - 1) * incidentActionListParams.PageSize)
                    .Take(incidentActionListParams.PageSize)
                    .ToListAsync();

                foreach (var record in paginatedRecords)
                {
                    if (record.TargetDate < DateTime.Now)
                    {
                        record.ColorCode = "#ee431f"; // Red for overdue tasks
                    }
                    else
                    {
                        record.ColorCode = "#39a750"; // Green for tasks on time
                    }
                }

                return new PaginatedResponse<IncidentApprovalPendingActions>
                {
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    Records = paginatedRecords
                };

            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(incidentActionListParams.ModuleId, incidentActionListParams.MenuId, "GetApprovalPendingActions - Repository", ex.Message, ex.StackTrace, incidentActionListParams.LoginUserId);
                throw;
            }
        }

        public async Task<List<IncidentActionsPendingDownload>> DownloadDataPendingIncidentActions(IncidentActionListParams incidentActionListParams)
        {
            try
            {
                // Start building the base query
                var resultList = GetPendingActions(incidentActionListParams).Result.Records.ToList();

                var processedResults = resultList.Select(r =>
                {
                    return new IncidentActionsPendingDownload
                    {
                        //IncidentId = r.IncidentId,
                        FacilityName = r.FacilityName,
                        IncidentNo = r.IncidentNo,
                        IncidentDateTime = r.IncidentDateTime ?? DateTime.MinValue,
                        BriefDescriptionOfIncident = r.BriefDescriptionOfIncident,
                        DepartmentName = r.DepartmentName,
                        ResponsibleStaff = r.ResponsibleStaff,
                        TargetDate = r.TargetDate ?? DateTime.MinValue,
                        TaskAssigned = r.TaskAssigned,
                        ActionStatus = r.ActionStatus,
                        // ColorCode = r.ColorCode,

                    };
                }).ToList();


                return processedResults.ToList();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentActionListParams.ModuleId, incidentActionListParams.MenuId, "DownloadDataPendingIncidentActions - Repository", ex.Message, ex.StackTrace, incidentActionListParams.LoginUserId);
                throw;
            }
        }

        public async Task<List<IncidentActionsCompletedDownload>> DownloadDataCompletedIncidentActions(IncidentActionListParams incidentActionListParams)
        {
            try
            {
                // Start building the base query
                var resultList = GetCompletedActions(incidentActionListParams).Result.Records.ToList();

                var processedResults = resultList.Select(r =>
                {
                    return new IncidentActionsCompletedDownload
                    {
                        // IncidentId = r.IncidentId,
                        FacilityName = r.FacilityName,
                        IncidentNo = r.IncidentNo,
                        IncidentDateTime = r.IncidentDateTime,
                        BriefDescriptionOfIncident = r.BriefDescriptionOfIncident,
                        DepartmentName = r.DepartmentName,
                        ResponsibleStaff = r.ResponsibleStaff,
                        ApprovalStatus = r.ApprovalStatus,
                        TargetDate = r.TargetDate ?? null,
                        TaskAssigned = r.TaskAssigned,
                        ActionStatus = r.ActionStatus,
                        ApproverName = r.ApproverName,
                        ApprovedDate = r.ApprovedDate ?? null,
                        ApproverRemarks = r.ApproverRemarks,
                        SubmittedBy = r.SubmittedBy,
                        SubmittedDate = r.ClosedDate ?? null,
                        Comments = r.Comments,
                        // ColorCode = r.ColorCode,
                    };
                }).ToList();


                return processedResults.ToList();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentActionListParams.ModuleId, incidentActionListParams.MenuId, "DownloadDataCompletedIncidentActions - Repository", ex.Message, ex.StackTrace, incidentActionListParams.LoginUserId);
                throw;
            }
            throw new NotImplementedException();
        }

        public async Task<List<IncidentActionsApprovalPendingDownload>> DownloadDataApprovalPendingActions(IncidentActionListParams incidentActionListParams)
        {
            try
            {
                // Start building the base query
                var resultList = GetApprovalPendingActions(incidentActionListParams).Result.Records.ToList();

                var processedResults = resultList.Select(r =>
                {
                    return new IncidentActionsApprovalPendingDownload
                    {
                        // IncidentId = r.IncidentId,
                        FacilityName = r.FacilityName,
                        IncidentNo = r.IncidentNo,
                        IncidentDateTime = r.IncidentDateTime ?? null,
                        BriefDescriptionOfIncident = r.BriefDescriptionOfIncident,
                        DepartmentName = r.DepartmentName,
                        ResponsibleStaff = r.ResponsibleStaff,
                        ApprovalStatus = r.ApprovalStatus,
                        TargetDate = r.TargetDate ?? null,
                        TaskAssigned = r.TaskAssigned,
                        ActionStatus = r.ActionStatus,
                        SubmittedBy = r.ResponsibleStaff,
                        SubmittedDate = r.SubmittedDate ?? null,
                        Comments = r.Comments,
                        // ColorCode = r.ColorCode,
                    };
                }).ToList();

                return processedResults.ToList();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentActionListParams.ModuleId, incidentActionListParams.MenuId, "DownloadDataApprovalPendingActions - Repository", ex.Message, ex.StackTrace, incidentActionListParams.LoginUserId);
                throw;
            }
        }


        #endregion

        #region Detail
        public async Task<List<ActionAttachments>> GetIncidentActionsAttachmentById(long ActionId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                var query = from _attachments in _context.Actions_Attachment
                            where _attachments.ActionsId == ActionId && _attachments.IsDelete == false
                            select new ActionAttachments
                            {
                                ActionsAttachmentId = _attachments.ActionsAttachmentId,
                                ActionsId = _attachments.ActionsId,
                                AutogenFileName = _attachments.AutogenFileName,
                                AutogenFilePath = _attachments.AutogenFilePath,
                                IsDelete = _attachments.IsDelete,
                                OriginalFileName = _attachments.OriginalFileName,
                                OriginalFilePath = _attachments.OriginalFilePath,
                                RowNo = _attachments.RowNo,
                            };

                var resultList = await query.OrderByDescending(r => r.RowNo).ToListAsync();

                return resultList;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetIncidentAction Attachments By Id", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }

        public async Task<List<RejectedActionsList>> GetIncidentActionsRejectionHistoryById(long ActionId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                var query = from _rejectedlog in _context.Actions_RejectedLog
                            join _rejecteduser in _context.UserMaster
                            on _rejectedlog.RejectedBy equals _rejecteduser.UserId
                            where _rejectedlog.ActionsId == ActionId && _rejectedlog.IsDelete == false
                            select new RejectedActionsList
                            {
                                ActionRejectedId = _rejectedlog.ActionsId,
                                ActionsId = _rejectedlog.ActionsId,
                                ClosureActionId = _rejectedlog.ClosureActionId,
                                IncidentClosureId = _rejectedlog.IncidentClosureId,
                                IncidentId = _rejectedlog.IncidentId,
                                IsDelete = _rejectedlog.IsDelete,
                                RejectedBy = _rejectedlog.RejectedBy,
                                RejectedDate = _rejectedlog.RejectedDate,
                                RejectedName = _rejecteduser.UserName,
                                RejectedReason = _rejectedlog.RejectedReason,
                            };

                var resultList = await query.OrderByDescending(r => r.RejectedDate).ToListAsync();

                return resultList;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "Get Rejected Actions by Id", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }

        public async Task<IncidentActionSave> GetActionsById(long ActionId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                var incidentActions = await (from incidentAction in _context.IncidentAction
                                             join _incident in _context.ReportIncident on incidentAction.IncidentId equals _incident.IncidentId
                                             join closureaction in _context.IncidentClosure_Actions
                                            on incidentAction.ClosureActionId equals closureaction.ClosureActionId
                                             join responsiblestaff in _context.UserMaster
                                             on closureaction.UserId equals responsiblestaff.UserId
                                             join approver in _context.UserMaster
                                            on incidentAction.ApprovedBy equals approver.UserId
                                             where responsiblestaff.DefaultFacilityId == _incident.FacilityId
                                             join department in _context.DepartmentMaster
                                             on responsiblestaff.DepartmentId equals department.DepartmentId
                                             where incidentAction.ActionsId == ActionId
                                             select new IncidentActionSave
                                             {

                                                 IncidentId = _incident.IncidentId,
                                                 IncidentNo = _incident.IncidentNo,
                                                 IncidentDateTime = _incident.IncidentDateTime,
                                                 BriefDescriptionOfIncident = _incident.BriefDescriptionOfIncident,
                                                 DepartmentName = department.DepartmentName,
                                                 ApprovalStatus = incidentAction.ApprovalStatus,
                                                 ActionStatus = incidentAction.ActionStatus,
                                                 ApprovedBy = approver.StaffCategoryName,
                                                 ApprovedById = approver.StaffCategoryId,
                                                 ApprovedDate = incidentAction.ApprovedDate,
                                                 ApproverRemarks = incidentAction.ApprovalRemarks,
                                                 SubmittedBy = responsiblestaff.StaffCategoryName.ToString(),
                                                 SubmittedById = (long)responsiblestaff.StaffCategoryId,
                                                 SubmittedDate = incidentAction.ClosedDate,
                                                 ClosedBy = responsiblestaff.StaffCategoryName.ToString(),
                                                 ClosedById = (long)responsiblestaff.StaffCategoryId,
                                                 ClosedDate = Convert.ToDateTime(incidentAction.ClosedDate),
                                                 Comments = incidentAction.Comments,
                                                 ActionsId = incidentAction.ActionsId,
                                                 TargetDate = closureaction.TargetDate,
                                                 TaskAssigned = closureaction.TaskAssigned,


                                                 //ColorCode = closureaction.TargetDate != DateTime.MinValue && closureaction.TargetDate < DateTime.Now    ? "#ee431f"   : "#39a750"

                                             }).FirstOrDefaultAsync();
                if (incidentActions != null)
                {
                    incidentActions.ColorCode = incidentActions.TargetDate != DateTime.MinValue && incidentActions.TargetDate < DateTime.Now ? "#ee431f" : "#39a750";
                }

                var query = from _attachments in _context.Actions_Attachment
                            where _attachments.ActionsId == ActionId && _attachments.IsDelete == false
                            select new ActionAttachments
                            {
                                ActionsAttachmentId = _attachments.ActionsAttachmentId,
                                ActionsId = _attachments.ActionsId,
                                AutogenFileName = _attachments.AutogenFileName,
                                AutogenFilePath = _attachments.AutogenFilePath,
                                IsDelete = _attachments.IsDelete,
                                OriginalFileName = _attachments.OriginalFileName,
                                OriginalFilePath = _attachments.OriginalFilePath,
                                RowNo = _attachments.RowNo,
                            };

                incidentActions.ActionAttachmentList = await query.OrderByDescending(r => r.RowNo).ToListAsync();
                incidentActions.RejectedActionsList = await GetIncidentActionsRejectionHistoryById(ActionId, LoginUserId, ModuleId, MenuId);


                return incidentActions;

            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetActionsById - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);
                throw;
            }

        }

        public async Task<List<IncidentActionSave>> PrintActionsById(long ActionId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                List<IncidentActionSave> incidentActionSaves = new List<IncidentActionSave>();
                var incidentActions = await (from incidentAction in _context.IncidentAction
                                             join _incident in _context.ReportIncident on incidentAction.IncidentId equals _incident.IncidentId
                                             join closureaction in _context.IncidentClosure_Actions
                                            on incidentAction.ClosureActionId equals closureaction.ClosureActionId
                                             join responsiblestaff in _context.UserMaster
                                             on closureaction.UserId equals responsiblestaff.UserId
                                             join approver in _context.UserMaster
                                            on incidentAction.ApprovedBy equals approver.UserId
                                             where responsiblestaff.DefaultFacilityId == _incident.FacilityId
                                             join department in _context.DepartmentMaster
                                             on responsiblestaff.DepartmentId equals department.DepartmentId
                                             where incidentAction.ActionsId == ActionId
                                             select new IncidentActionSave
                                             {
                                                 IncidentId = _incident.IncidentId,
                                                 IncidentNo = _incident.IncidentNo,
                                                 IncidentDateTime = _incident.IncidentDateTime,
                                                 BriefDescriptionOfIncident = _incident.BriefDescriptionOfIncident,
                                                 DepartmentName = department.DepartmentName,
                                                 ApprovalStatus = incidentAction.ApprovalStatus,
                                                 ActionStatus = incidentAction.ActionStatus,
                                                 ApprovedBy = approver.StaffCategoryName,
                                                 ApprovedById = approver.StaffCategoryId,
                                                 ApprovedDate = incidentAction.ApprovedDate,
                                                 ApproverRemarks = incidentAction.ApprovalRemarks,
                                                 SubmittedBy = responsiblestaff.StaffCategoryName.ToString(),
                                                 SubmittedById =  (long)responsiblestaff.StaffCategoryId,
                                                 SubmittedDate = incidentAction.ClosedDate,
                                                 ClosedBy = responsiblestaff.StaffCategoryName.ToString(),
                                                 ClosedById =  (long)responsiblestaff.StaffCategoryId,
                                                 ClosedDate = Convert.ToDateTime(incidentAction.ClosedDate),
                                                 Comments = incidentAction.Comments,
                                                 ActionsId = incidentAction.ActionsId,
                                                 TargetDate = closureaction.TargetDate,
                                                 TaskAssigned = closureaction.TaskAssigned,

                                                 //ColorCode = closureaction.TargetDate != DateTime.MinValue && closureaction.TargetDate < DateTime.Now    ? "#ee431f"   : "#39a750"

                                             }).FirstOrDefaultAsync();
                if (incidentActions != null)
                {
                    incidentActions.ColorCode = incidentActions.TargetDate != DateTime.MinValue && incidentActions.TargetDate < DateTime.Now ? "#ee431f" : "#39a750";
                }

                var query = from _attachments in _context.Actions_Attachment
                            where _attachments.ActionsId == ActionId && _attachments.IsDelete == false
                            select new ActionAttachments
                            {
                                ActionsAttachmentId = _attachments.ActionsAttachmentId,
                                ActionsId = _attachments.ActionsId,
                                AutogenFileName = _attachments.AutogenFileName,
                                AutogenFilePath = _attachments.AutogenFilePath,
                                IsDelete = _attachments.IsDelete,
                                OriginalFileName = _attachments.OriginalFileName,
                                OriginalFilePath = _attachments.OriginalFilePath,
                                RowNo = _attachments.RowNo,
                            };

                incidentActions.ActionAttachmentList = await query.OrderByDescending(r => r.RowNo).ToListAsync();
                incidentActions.RejectedActionsList = await GetIncidentActionsRejectionHistoryById(ActionId, LoginUserId, ModuleId, MenuId);
                incidentActionSaves.Add(incidentActions);

                return incidentActionSaves;

            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetActionsById - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);
                throw;
            }

        }

        #endregion

        #region Save/Update
        public async Task<IncidentActionlList> CompleteActions(IncidentActionSave incidentActionSave)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    var incidentActions = await (from incidentAction in _context.IncidentAction
                                                 join _incident in _context.ReportIncident on incidentAction.IncidentId equals _incident.IncidentId
                                                 where incidentAction.ActionsId == incidentActionSave.ActionsId
                                                 select new IncidentActionlList
                                                 {
                                                     IncidentId = _incident.IncidentId,
                                                     ActionsId = incidentAction.ActionsId,
                                                     IncidentClosureId = incidentAction.IncidentClosureId,
                                                     ClosureActionId = incidentAction.ClosureActionId,
                                                     IncidentNo = _incident.IncidentNo,
                                                     IncidentDateTime = _incident.IncidentDateTime,
                                                     BriefDescriptionOfIncident = _incident.BriefDescriptionOfIncident,
                                                     IncidentType = _incident.IncidentType,
                                                     ApprovalStatus = incidentAction.ApprovalStatus,
                                                     ActionStatus = incidentAction.ActionStatus,
                                                     ApprovedBy = incidentAction.ApprovedBy,
                                                     ApprovedDate = incidentAction.ApprovedDate,
                                                     ApproverRemarks = incidentAction.ApprovalRemarks,
                                                     ClosedBy = incidentAction.ClosedBy,
                                                     ClosedDate = incidentAction.ClosedDate,
                                                     Comments = incidentAction.Comments,
                                                 }).FirstOrDefaultAsync();
                    if (incidentActions != null)
                    {
                        var _exisitingactions = await _context.IncidentAction.FirstOrDefaultAsync(x => x.ActionsId == incidentActionSave.ActionsId);
                        if (_exisitingactions != null)
                        {
                            _exisitingactions.ActionsId = incidentActions.ActionsId;
                            _exisitingactions.IncidentId = incidentActions.IncidentId;
                            _exisitingactions.IncidentClosureId = incidentActions.IncidentClosureId;
                            _exisitingactions.ClosureActionId = incidentActions.ClosureActionId;
                            _exisitingactions.ActionStatus = "Completed";
                            _exisitingactions.Comments = incidentActionSave.Comments;
                            _exisitingactions.ClosedBy = incidentActionSave.LoginUserId;
                            _exisitingactions.ClosedDate = System.DateTime.Now;
                            _exisitingactions.ApprovalStatus = "Pending";
                            _exisitingactions.ApprovalRemarks = incidentActions.ApproverRemarks;
                            _exisitingactions.ApprovedBy = incidentActions.ApprovedBy;
                            _exisitingactions.ApprovedDate = incidentActions.ApprovedDate;
                            _exisitingactions.IsRejected = false;
                            _exisitingactions.IsDelete = false;

                            _context.IncidentAction.Update(_exisitingactions);
                            await _context.SaveChangesAsync();
                            await transaction.CommitAsync();
                        }
                    }
                    else
                    {
                        throw new Exception("No Actions Found");
                    }
                    return incidentActions;
                }
                catch (Exception ex)
                {
                    // Handle any other non-DbUpdateException errors
                    await transaction.RollbackAsync();

                    // Log the error
                    await _errorLogService.LogErrorAsync(incidentActionSave.ModuleId, incidentActionSave.MenuId, "Actions Complete - Repository", ex.Message, ex.StackTrace, incidentActionSave.LoginUserId);

                    throw;
                }
            }
        }

        public async Task<IncidentActionlList> ReAssignActions(ReAssignIncidentActions reAssignIncidentActions)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    var incidentActions = await (from incidentAction in _context.IncidentAction
                                                 join _incident in _context.ReportIncident on incidentAction.IncidentId equals _incident.IncidentId
                                                 join closureaction in _context.IncidentClosure_Actions
                                                 on incidentAction.ClosureActionId equals closureaction.ClosureActionId
                                                 where incidentAction.ActionsId == reAssignIncidentActions.ActionsId &&
                                                 _incident.FacilityId == reAssignIncidentActions.HeaderFacilityId
                                                 select new IncidentActionlList
                                                 {
                                                     IncidentId = _incident.IncidentId,
                                                     ActionsId = incidentAction.ActionsId,
                                                     IncidentNo = _incident.IncidentNo,
                                                     IncidentDateTime = _incident.IncidentDateTime,
                                                     BriefDescriptionOfIncident = _incident.BriefDescriptionOfIncident,
                                                     IncidentType = _incident.IncidentType,
                                                     ApprovalStatus = incidentAction.ApprovalStatus,
                                                     ActionStatus = incidentAction.ActionStatus,
                                                     ApprovedBy = incidentAction.ApprovedBy,
                                                     ApprovedDate = incidentAction.ApprovedDate,
                                                     ApproverRemarks = incidentAction.ApprovalRemarks,
                                                     ClosedBy = incidentAction.ClosedBy,
                                                     ClosedDate = incidentAction.ClosedDate,
                                                     Comments = incidentAction.Comments,
                                                     ClosureActionId = closureaction.ClosureActionId,
                                                     IncidentClosureId = closureaction.IncidentClosureId,
                                                     ResponsibleStaffId = closureaction.UserId,
                                                     TargetDate = closureaction.TargetDate,
                                                     TaskAssigned = closureaction.TaskAssigned,

                                                 }).FirstOrDefaultAsync();
                    if (incidentActions != null)
                    {
                        Actions_ReAssignedActionsLog reAssignActions = new Actions_ReAssignedActionsLog();
                        reAssignActions.IncidentClosureId = incidentActions.IncidentClosureId;
                        reAssignActions.IncidentId = incidentActions.IncidentId;
                        reAssignActions.ClosureActionId = incidentActions.ClosureActionId;
                        reAssignActions.ResponsibleUserId = incidentActions.ResponsibleStaffId;
                        reAssignActions.ReAssignedResponsibleUserId = reAssignIncidentActions.ReAssignedResponsibleUserId;
                        reAssignActions.ReAssignedRemarks = reAssignIncidentActions.ReAssignedRemarks;
                        reAssignActions.PreviousTargetDate = Convert.ToDateTime(incidentActions.TargetDate);
                        reAssignActions.CreatedDate = DateTime.Now;
                        reAssignActions.CreatedBy = reAssignIncidentActions.LoginUserId;
                        reAssignActions.IsDelete = false;
                        _context.Actions_ReAssignedActionsLog.Add(reAssignActions);
                        await _context.SaveChangesAsync();

                        IncidentClosure_Actions incidentClosure_Actions = new IncidentClosure_Actions();
                        incidentClosure_Actions.TargetDate = reAssignIncidentActions.NextTargetDate;
                        incidentClosure_Actions.UserId = reAssignIncidentActions.ReAssignedResponsibleUserId;
                        incidentClosure_Actions.IncidentClosureId = incidentActions.IncidentClosureId;
                        _context.IncidentClosure_Actions.Update(incidentClosure_Actions);
                        await _context.SaveChangesAsync();
                        await transaction.CommitAsync();

                    }
                    else
                    {
                        throw new Exception("No Actions Found");
                    }
                    return incidentActions;
                }
                catch (Exception ex)
                {
                    // Handle any other non-DbUpdateException errors
                    await transaction.RollbackAsync();

                    // Log the error
                    await _errorLogService.LogErrorAsync(reAssignIncidentActions.ModuleId, reAssignIncidentActions.MenuId, "Actions Complete - Repository", ex.Message, ex.StackTrace, reAssignIncidentActions.LoginUserId);

                    throw;
                }
            }
        }

        public async Task<IncidentActionlList> ApproveRejectActions(IncidentActionSave incidentActionSave)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    var incidentActions = await (from incidentAction in _context.IncidentAction
                                                 join _incident in _context.ReportIncident on incidentAction.IncidentId equals _incident.IncidentId
                                                 where incidentAction.ActionsId == incidentActionSave.ActionsId
                                                 select new IncidentActionlList
                                                 {
                                                     IncidentId = _incident.IncidentId,
                                                     IncidentNo = _incident.IncidentNo,
                                                     IncidentDateTime = _incident.IncidentDateTime,
                                                     BriefDescriptionOfIncident = _incident.BriefDescriptionOfIncident,
                                                     IncidentType = _incident.IncidentType,
                                                     ApprovalStatus = incidentAction.ApprovalStatus,
                                                     ActionStatus = incidentAction.ActionStatus,
                                                     ApprovedBy = incidentAction.ApprovedBy,
                                                     ApprovedDate = incidentAction.ApprovedDate,
                                                     ApproverRemarks = incidentAction.ApprovalRemarks,
                                                     ClosedBy = incidentAction.ClosedBy,
                                                     ClosedDate = incidentAction.ClosedDate,
                                                     Comments = incidentAction.Comments,
                                                     ActionsId = incidentAction.ActionsId,
                                                 }).FirstOrDefaultAsync();
                    if (incidentActions != null)
                    {
                        var _exisitingactions = await _context.IncidentAction.FirstOrDefaultAsync(x => x.ActionsId == incidentActionSave.ActionsId);
                        if (_exisitingactions != null)
                        {
                            if (incidentActionSave.ApprovalStatus == "Rejected")
                            {
                                _exisitingactions.ActionStatus = "Rejected";
                                _exisitingactions.ApprovalStatus = "Rejected";
                                _exisitingactions.IsRejected = true;
                                _exisitingactions.ClosedBy = incidentActionSave.LoginUserId;
                                _exisitingactions.ClosedDate = System.DateTime.Now;
                                _exisitingactions.ApprovalRemarks = incidentActionSave.ApproverRemarks;

                                Actions_RejectedLog actions_RejectedLog = new Actions_RejectedLog();
                                actions_RejectedLog.ActionsId = incidentActions.ActionsId;
                                actions_RejectedLog.IncidentId = incidentActions.IncidentId;
                                actions_RejectedLog.IncidentClosureId = incidentActions.IncidentClosureId;
                                actions_RejectedLog.RejectedDate = System.DateTime.Now;
                                actions_RejectedLog.RejectedReason = incidentActionSave.Comments;
                                actions_RejectedLog.RejectedBy = incidentActionSave.LoginUserId;
                                actions_RejectedLog.RejectedDate = System.DateTime.Now;
                                actions_RejectedLog.ClosureActionId = incidentActions.ClosureActionId;
                                _context.Actions_RejectedLog.Add(actions_RejectedLog);
                                await _context.SaveChangesAsync();

                            }
                            else
                            {
                                _exisitingactions.ApprovalStatus = "Completed";
                                _exisitingactions.ApprovedBy = incidentActionSave.LoginUserId;
                                _exisitingactions.ApprovedDate = System.DateTime.Now;
                                _exisitingactions.ApprovalRemarks = incidentActionSave.ApproverRemarks;
                                _context.IncidentAction.Update(_exisitingactions);
                                await _context.SaveChangesAsync();
                            }

                            await transaction.CommitAsync();
                        }
                    }
                    else
                    {
                        throw new Exception("No Actions Found");
                    }
                    return incidentActions;
                }
                catch (Exception ex)
                {
                    // Handle any other non-DbUpdateException errors
                    await transaction.RollbackAsync();

                    // Log the error
                    await _errorLogService.LogErrorAsync(incidentActionSave.ModuleId, incidentActionSave.MenuId, "Actions Approve/Reject - Repository", ex.Message, ex.StackTrace, incidentActionSave.LoginUserId);

                    throw;
                }
            }
        }

        public async Task<object> SaveAttachmentsAsync(List<ActionAttachments> actionAttachments, long LoginUserId, int ModuleId, int MenuId)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    int counter = 1;
                    foreach (var incidentAttachment in actionAttachments)
                    {
                        var attachment = new Actions_Attachment
                        {
                            RowNo = counter,
                            AutogenFilePath = incidentAttachment.AutogenFilePath,
                            ActionsId = incidentAttachment.ActionsId,
                            AutogenFileName = incidentAttachment.AutogenFileName,
                            OriginalFileName = incidentAttachment.OriginalFileName,
                            OriginalFilePath = incidentAttachment.OriginalFilePath,
                            IsDelete = false
                        };
                        _context.Actions_Attachment.Add(attachment);
                        counter++;
                    }

                    await _context.SaveChangesAsync();
                    // Commit the transaction if everything is successful
                    await transaction.CommitAsync();
                    return "Success";
                }
                catch (DbUpdateException ex)
                {
                    // Rollback the transaction in case of an error
                    await transaction.RollbackAsync();

                    // Log the error
                    await _errorLogService.LogErrorAsync(ModuleId, MenuId, "Incident Actions Complete/Approve/Reject Attachment - Repository", ex.Message, ex.StackTrace, LoginUserId);

                    throw;
                }
                catch (Exception ex)
                {
                    // Handle any other non-DbUpdateException errors
                    await transaction.RollbackAsync();

                    // Log the error
                    await _errorLogService.LogErrorAsync(ModuleId, MenuId, "Create Brief/Report Incident Attachment - Repository", ex.Message, ex.StackTrace, LoginUserId);

                    throw;
                }
            }
        }

        public async Task<List<ReAssignedActionsList>> GetReAssignDetails(long HeaderFacilityId, long ActionId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                var incidentActions = from incidentAction in _context.IncidentAction
                                      join _incident in _context.ReportIncident on incidentAction.IncidentId equals _incident.IncidentId
                                      join closureaction in _context.IncidentClosure_Actions
                                        on incidentAction.ClosureActionId equals closureaction.ClosureActionId
                                      where incidentAction.ActionsId == ActionId
                                      select new { Actions = incidentAction, Report = _incident, ClosureActions = closureaction };

                var ReAssignedDetails = await (
                   from IA in incidentActions
                   join reassign in _context.Actions_ReAssignedActionsLog
                       on new { IA.Report.IncidentId, IA.ClosureActions.ClosureActionId, IA.Actions.IncidentClosureId }
                       equals new { reassign.IncidentId, reassign.ClosureActionId, reassign.IncidentClosureId }
                   join responsiblestaff in _context.UserMaster
                       on new { IA.ClosureActions.UserId, FacilityId = IA.Report.FacilityId }
                       equals new { responsiblestaff.UserId, FacilityId = responsiblestaff.DefaultFacilityId }
                   join reassignstaff in _context.UserMaster
                      on new { StaffId = IA.ClosureActions.UserId, ReAssignFacilityId = IA.Report.FacilityId }
                      equals new { StaffId = reassignstaff.UserId, ReAssignFacilityId = reassignstaff.DefaultFacilityId }

                   select new ReAssignedActionsList
                   {
                       IncidentClosureId = reassign.IncidentClosureId,
                       IncidentId = reassign.IncidentId,
                       ClosureActionId = reassign.ClosureActionId,
                       CreatedBy = reassign.CreatedBy,
                       NextTargetDate = IA.ClosureActions.TargetDate,
                       ResponsibleUserId = reassign.ResponsibleUserId,
                       ReAssignedActionsLogId = reassign.ReAssignedActionsLogId,
                       ReAssignedRemarks = reassign.ReAssignedRemarks,
                       PreviousTargetDate = reassign.PreviousTargetDate,
                       ReAssignedResponsibleUserId = reassign.ReAssignedResponsibleUserId,
                       ReAssignedResponsibleUserName = reassignstaff.UserName,
                       ResponsibleUserName = responsiblestaff.UserName,
                       CreatedDate = reassign.CreatedDate,
                       IsDelete = reassign.IsDelete,
                   }).ToListAsync();

                return ReAssignedDetails;

            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetReAssignDetails - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);
                throw;
            }

        }
        #endregion
    }
}
