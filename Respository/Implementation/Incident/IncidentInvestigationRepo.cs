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
using Newtonsoft.Json;
using Microsoft.IdentityModel.Tokens;
using DocumentFormat.OpenXml.Drawing.Charts;
using WebAPI.Helpers.Common.Contracts;
namespace WebAPI.Respository.Implementation.Incident
{
    public class IncidentInvestigationRepo : IIncidentInvestigationRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IConfiguration _configuration;
        private readonly IEventLogService _eventLogService;
        protected ISendNotification _sendNotification;
        protected IStoredProcedureHelper _storedProcedureHelper;
        public IncidentInvestigationRepo(AppDbContext context, IErrorLogService errorLogService, IConfiguration configuration, IEventLogService eventLogService, ISendNotification sendNotification, IStoredProcedureHelper storedProcedureHelper)
        {
            _context = context;
            _configuration = configuration;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
            _sendNotification = sendNotification;
            _storedProcedureHelper = storedProcedureHelper;
        }

        public async Task<object> PageLoadData(int ModuleId, int MenuId, long LoginUserId, int HeaderFacilityId)
        {
            try
            {
                var pending = _context.IncidentInvestigationMaster
                       .Where(i => i.InvestigationStatus == "Pending" && i.FacilityId == HeaderFacilityId && i.IsDelete == false)
                       .Count();
                var completed = _context.IncidentInvestigationMaster
                       .Where(i => i.InvestigationStatus == "Completed" && i.FacilityId == HeaderFacilityId && i.IsDelete == false)
                       .Count();
                var rejected = _context.IncidentInvestigationMaster
                       .Where(i => i.InvestigationStatus == "Completed" && i.IsRejected == true && i.FacilityId == HeaderFacilityId && i.IsDelete == false)
                       .Count();
                var lastweekrecord = _context.IncidentInvestigationMaster
                      .Where(i => i.CreatedDate >= DateTime.Now.AddDays(-7).Date && i.FacilityId == HeaderFacilityId && i.IsDelete == false)
                      .Count();

                var facilityList = await (from F in _context.Facility
                                          join C in _context.Company on F.CompanyId equals C.CompanyId
                                          where F.IsDelete == false && F.FacilityId != 1 && F.IsActive == true
                                          select new
                                          {
                                              F.FacilityId,
                                              FacilityName = $"{C.CompanyName}-{F.FacilityName}",
                                              F.FacilityCode
                                          }).ToListAsync();
                //pending
                var incidentListPending = (from a in _context.ReportIncident
                                           join b in _context.IncidentInvestigationMaster
                                           on a.IncidentId equals b.IncidentId
                                           where a.IsDelete == false && b.InvestigationStatus == "Pending"
                                           select new
                                           {
                                               a.IncidentId,
                                               a.IncidentNo
                                           })
                    .Distinct()
                    .ToList();
                //completed
                var incidentListCompleted = (from a in _context.ReportIncident
                                             join b in _context.IncidentInvestigationMaster
                                             on a.IncidentId equals b.IncidentId
                                             where a.IsDelete == false && b.InvestigationStatus == "Completed"
                                             select new
                                             {
                                                 a.IncidentId,
                                                 a.IncidentNo
                                             })
                    .Distinct()
                    .ToList();
                //Rejected
                var incidentListRejected = (from a in _context.ReportIncident
                                            join b in _context.IncidentInvestigationMaster
                                            on a.IncidentId equals b.IncidentId
                                            where a.IsDelete == false && b.InvestigationStatus == "Completed" && b.IsRejected == true
                                            select new
                                            {
                                                a.IncidentId,
                                                a.IncidentNo
                                            })
                    .Distinct()
                    .ToList();

                var incidentDetailsPending = (from a in _context.ReportIncident
                                              join b in _context.IncidentInvestigationMaster
                                              on a.IncidentId equals b.IncidentId
                                              where a.IsDelete == false && b.InvestigationStatus == "Pending"
                                              select new
                                              {
                                                  a.IncidentDetailId,
                                                  a.IncidentDetail
                                              })
                       .Distinct()
                       .ToList();

                var incidentDetailsCompleted = (from a in _context.ReportIncident
                                                join b in _context.IncidentInvestigationMaster
                                                on a.IncidentId equals b.IncidentId
                                                where a.IsDelete == false && b.InvestigationStatus == "Completed"
                                                select new
                                                {
                                                    a.IncidentDetailId,
                                                    a.IncidentDetail
                                                })
                       .Distinct()
                       .ToList();

                var incidentDetailsRejected = (from a in _context.ReportIncident
                                               join b in _context.IncidentInvestigationMaster
                                               on a.IncidentId equals b.IncidentId
                                               where a.IsDelete == false && b.InvestigationStatus == "Completed" && b.IsRejected == true
                                               select new
                                               {
                                                   a.IncidentDetailId,
                                                   a.IncidentDetail
                                               })
                      .Distinct()
                      .ToList();
                var investigatorListCompleted = (from a in _context.IncidentInvestigationMaster
                                                 join b in _context.UserMaster
                                        on a.InvestigatorId equals b.UserId
                                                 where a.IsDelete == false && a.InvestigationStatus == "Completed"
                                                 select new
                                                 {
                                                     a.InvestigatorId,
                                                     b.UserName
                                                 })
                        .Distinct()
                        .ToList();


                var response = new
                {
                    Pending = pending,
                    Completed = completed,
                    Rejected = rejected,
                    LastWeekRecord = lastweekrecord,
                    FacilityList = facilityList,
                    IncidentListPending = incidentListPending,
                    IncidentListCompleted = incidentListCompleted,
                    IncidentListRejected = incidentListRejected,
                    IncidentDetailsPending = incidentDetailsPending,
                    IncidentDetailsCompleted = incidentDetailsCompleted,
                    IncidentDetailsRejected = incidentDetailsRejected,
                    InvestigatorListCompleted = investigatorListCompleted


                };

                return Task.FromResult((object)response);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "PageLoadData - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);
                throw;
            }
        }
        public static TATData CalculateWorkingDays(DateTime start, DateTime end, string calculationType, int TATDays)
        {
            int workingDays = 0; TATData tATData = new TATData();
            try
            {

                if (calculationType == "Calendar Days") { workingDays = (end - start).Days; }
                else
                {
                    // Swap if dates are in reverse order
                    if (start > end)
                        (start, end) = (end, start);

                    int totalDays = (end - start).Days + 1; // Including the start date

                    for (int i = 0; i < totalDays; i++)
                    {
                        var currentDay = start.AddDays(i);

                        // Check if the day is not a weekend
                        if (currentDay.DayOfWeek != DayOfWeek.Saturday && currentDay.DayOfWeek != DayOfWeek.Sunday)
                        {
                            workingDays++;
                        }
                    }
                }

                tATData.TATDays = workingDays;
                if (workingDays < TATDays) { tATData.TATCompliance = "Yes"; }
                else { tATData.TATCompliance = "No"; }
            }
            catch (Exception ex)
            {
                throw;
            }
            return tATData;
        }
        public async Task<PaginatedResponse<IncidentInvestigationMasterPending>> GetIncidentInvestigation(IncidentInvestigationListParams incidentInvestigationListParams)
        {
            try
            {
                // Start building the base query
                var query = from investigation in _context.IncidentInvestigationMaster
                            join report in _context.ReportIncident
                            on investigation.IncidentId equals report.IncidentId
                            select new { Investigation = investigation, Report = report };

                // Apply initial filter for IsDelete
                query = query.Where(x => x.Investigation.IsDelete == false);

                // FacilityId filter
                if (!string.IsNullOrEmpty(incidentInvestigationListParams.FacilityId))
                {
                    var facilityIds = incidentInvestigationListParams.FacilityId
                                      .Split(',')
                                      .Select(id => int.Parse(id.Trim()))
                                      .ToList();

                    query = query.Where(x => facilityIds.Contains((int)x.Investigation.FacilityId));
                }
                else
                {
                    query = query.Where(x => x.Investigation.FacilityId == incidentInvestigationListParams.HeaderFacilityId);
                }

                if (incidentInvestigationListParams.IncidentFromDate.HasValue && incidentInvestigationListParams.IncidentToDate.HasValue)
                {
                    query = query.Where(x => x.Report.IncidentDateTime >= incidentInvestigationListParams.IncidentFromDate
                                             && x.Report.IncidentDateTime <= incidentInvestigationListParams.IncidentToDate);
                }
                // IncidentId filter
                if (incidentInvestigationListParams.IncidentId > 0)
                {
                    query = query.Where(x => x.Investigation.IncidentId == incidentInvestigationListParams.IncidentId);
                }

                if (incidentInvestigationListParams.IncidentDetailId > 0)
                {
                    query = query.Where(x => x.Report.IncidentDetailId == incidentInvestigationListParams.IncidentDetailId);
                }

                // Additional joins and result projection
                var resultQuery = from q in query
                                  join Facility in _context.Facility
                                  on q.Investigation.FacilityId equals Facility.FacilityId
                                  join Company in _context.Company
                                  on Facility.CompanyId equals Company.CompanyId
                                  join status in _context.IncidentStatus
                                  on q.Report.IncidentStatusId equals status.IncidentStatusId
                                  join UserMaster in _context.UserMaster
                                  on q.Investigation.AssignedBy equals UserMaster.UserId
                                  //join TT in _context.IncidentClosureTAT on q.Report.FacilityId equals TT.FacilityId
                                  //where  TT.MenuId == 27
                                  where q.Investigation.InvestigationStatus == "Pending" && q.Investigation.IsDelete == false
                                  select new IncidentInvestigationMasterPending
                                  {
                                      IncidentInvestigationId = q.Investigation.IncidentInvestigationId,
                                      FacilityName = Company.CompanyName + '-' + Facility.FacilityName,
                                      IncidentId = q.Investigation.IncidentId,
                                      FacilityId = q.Investigation.FacilityId,
                                      IncidentApprovalId = q.Investigation.IncidentApprovalId,
                                      InvestigatorId = q.Investigation.InvestigatorId,
                                      IncidentDate = q.Report.IncidentDateTime,
                                      ReportedDate = q.Report.ReportingDateTime,
                                      IncidentNumber = q.Report.IncidentNo,
                                      IncidentDetail = q.Report.IncidentDetail,
                                      IncidentType = q.Report.IncidentType,
                                      DepartmentName = q.Report.DepartmentName,
                                      AssignedByApprover = UserMaster.UserName,
                                      AssignedOn = q.Investigation.AsssignedDate,
                                      TATDays= 50,
                                      TATCompliance= "Yes",
                                      //TATDays = CalculateWorkingDays(q.Report.ReportingDateTime, DateTime.Now, TT.TATCalculationType, TT.ClosureTATDays).TATDays,
                                      //TATCompliance = CalculateWorkingDays(q.Report.ReportingDateTime, DateTime.Now, TT.TATCalculationType, TT.ClosureTATDays).TATCompliance,
                                      IncidentStatus = status.DisplayName,
                                  };

                // Get total record count
                var totalRecords = await resultQuery.CountAsync();

                // If no records found, return an empty response
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<IncidentInvestigationMasterPending>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<IncidentInvestigationMasterPending>()
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)incidentInvestigationListParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = await resultQuery
                    .Skip((incidentInvestigationListParams.PageIndex - 1) * incidentInvestigationListParams.PageSize)
                    .Take(incidentInvestigationListParams.PageSize)
                    .ToListAsync();

                // Return paginated response
                return new PaginatedResponse<IncidentInvestigationMasterPending>
                {
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    Records = paginatedRecords
                };
            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(
                    incidentInvestigationListParams.ModuleId,
                    incidentInvestigationListParams.MenuId,
                    "GetIncidentInvestigation",
                    ex.Message,
                    ex.StackTrace,
                    incidentInvestigationListParams.LoginUserId);
                throw;
            }
        }


        public async Task<PaginatedResponse<IncidentInvestigationMasterComplete>> GetIncidentInvestigationcomplete(IncidentInvestigationListParams incidentInvestigationListParams)
        {
            try
            {
                // Start building the base query
                var query = from investigation in _context.IncidentInvestigationMaster
                            join report in _context.ReportIncident
                            on investigation.IncidentId equals report.IncidentId
                            select new { Investigation = investigation, Report = report };

                // Apply initial filter for IsDelete
                query = query.Where(x => x.Investigation.IsDelete == false);

                // FacilityId filter
                if (!string.IsNullOrEmpty(incidentInvestigationListParams.FacilityId))
                {
                    var facilityIds = incidentInvestigationListParams.FacilityId
                                      .Split(',')
                                      .Select(id => int.Parse(id.Trim()))
                                      .ToList();

                    query = query.Where(x => facilityIds.Contains((int)x.Investigation.FacilityId));
                }
                else
                {
                    query = query.Where(x => x.Investigation.FacilityId == incidentInvestigationListParams.HeaderFacilityId);
                }
                if (incidentInvestigationListParams.IncidentFromDate.HasValue && incidentInvestigationListParams.IncidentToDate.HasValue)
                {
                    query = query.Where(x => x.Report.IncidentDateTime >= incidentInvestigationListParams.IncidentFromDate
                                             && x.Report.IncidentDateTime <= incidentInvestigationListParams.IncidentToDate);
                }
                // IncidentId filter
                if (incidentInvestigationListParams.IncidentId > 0)
                {
                    query = query.Where(x => x.Investigation.IncidentId == incidentInvestigationListParams.IncidentId);
                }

                if (incidentInvestigationListParams.IncidentDetailId > 0)
                {
                    query = query.Where(x => x.Report.IncidentDetailId == incidentInvestigationListParams.IncidentDetailId);
                }

                if (incidentInvestigationListParams.InvestigatorId > 0)
                {
                    query = query.Where(x => x.Investigation.InvestigatorId == incidentInvestigationListParams.InvestigatorId);

                }
                // Additional joins and result projection
                var resultQuery = from q in query
                                  join Facility in _context.Facility
                                  on q.Investigation.FacilityId equals Facility.FacilityId
                                  join Company in _context.Company
                                  on Facility.CompanyId equals Company.CompanyId
                                  join status in _context.IncidentStatus
                                  on q.Report.IncidentStatusId equals status.IncidentStatusId
                                  join UserMaster in _context.UserMaster
                                  on q.Investigation.AssignedBy equals UserMaster.UserId
                                  join UserMasters in _context.UserMaster
                                  on q.Investigation.InvestigatorId equals UserMasters.UserId
                                  where q.Investigation.InvestigationStatus == "Completed" && q.Investigation.IsDelete == false && q.Investigation.IsRejected == false
                                  select new IncidentInvestigationMasterComplete
                                  {
                                      IncidentInvestigationId = q.Investigation.IncidentInvestigationId,
                                      IncidentId = q.Investigation.IncidentId,
                                      FacilityId = q.Investigation.FacilityId,
                                      IncidentApprovalId = q.Investigation.IncidentApprovalId,
                                      InvestigatorId = q.Investigation.InvestigatorId,
                                      FacilityName = Company.CompanyName + '-' + Facility.FacilityName,
                                      IncidentDate = q.Report.IncidentDateTime,
                                      ReportedDate = q.Report.ReportingDateTime,
                                      IncidentNumber = q.Report.IncidentNo,
                                      IncidentDetail = q.Report.IncidentDetail,
                                      IncidentType = q.Report.IncidentType,
                                      DepartmentName = q.Report.DepartmentName,
                                      AssignedByApprover = UserMaster.UserName,
                                      AssignedOn = q.Investigation.AsssignedDate,
                                      IncidentStatus = status.DisplayName,
                                      InvestigatorName = UserMasters.UserName,
                                      InvestigationStatus = q.Investigation.InvestigationStatus,
                                      TATDays = (DateTime.Now - (DateTime)q.Investigation.ModifiedDate).Days,
                                      TATCompliance =  "No",
                                      CompletedDate=q.Investigation.ModifiedDate
                                  };

                // Get total record count
                var totalRecords = await resultQuery.CountAsync();

                // If no records found, return an empty response
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<IncidentInvestigationMasterComplete>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<IncidentInvestigationMasterComplete>()
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)incidentInvestigationListParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = await resultQuery
                    .Skip((incidentInvestigationListParams.PageIndex - 1) * incidentInvestigationListParams.PageSize)
                    .Take(incidentInvestigationListParams.PageSize)
                    .ToListAsync();

                // Return paginated response
                return new PaginatedResponse<IncidentInvestigationMasterComplete>
                {
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    Records = paginatedRecords
                };
            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(
                    incidentInvestigationListParams.ModuleId,
                    incidentInvestigationListParams.MenuId,
                    "GetIncidentInvestigation",
                    ex.Message,
                    ex.StackTrace,
                    incidentInvestigationListParams.LoginUserId);
                throw;
            }
        }

        public async Task<PaginatedResponse<IncidentInvestigationMasterReject>> GetIncidentInvestigationreject(IncidentInvestigationListParams incidentInvestigationListParams)
        {
            try
            {
                // Start building the base query
                var query = from investigation in _context.IncidentInvestigationMaster
                            join report in _context.ReportIncident
                            on investigation.IncidentId equals report.IncidentId
                            select new { Investigation = investigation, Report = report };

                // Apply initial filter for IsDelete
                query = query.Where(x => x.Investigation.IsDelete == false);

                // FacilityId filter
                if (!string.IsNullOrEmpty(incidentInvestigationListParams.FacilityId))
                {
                    var facilityIds = incidentInvestigationListParams.FacilityId
                                      .Split(',')
                                      .Select(id => int.Parse(id.Trim()))
                                      .ToList();

                    query = query.Where(x => facilityIds.Contains((int)x.Investigation.FacilityId));
                }
                else
                {
                    query = query.Where(x => x.Investigation.FacilityId == incidentInvestigationListParams.HeaderFacilityId);
                }

                if (incidentInvestigationListParams.IncidentFromDate.HasValue && incidentInvestigationListParams.IncidentToDate.HasValue)
                {
                    query = query.Where(x => x.Report.IncidentDateTime >= incidentInvestigationListParams.IncidentFromDate
                                             && x.Report.IncidentDateTime <= incidentInvestigationListParams.IncidentToDate);
                }

                // IncidentId filter
                if (incidentInvestigationListParams.IncidentId > 0)
                {
                    query = query.Where(x => x.Investigation.IncidentId == incidentInvestigationListParams.IncidentId);
                }

                if (incidentInvestigationListParams.IncidentDetailId > 0)
                {
                    query = query.Where(x => x.Report.IncidentDetailId == incidentInvestigationListParams.IncidentDetailId);
                }

                // Additional joins and result projection
                var resultQuery = from q in query
                                  join Facility in _context.Facility
                                  on q.Investigation.FacilityId equals Facility.FacilityId
                                  join Company in _context.Company
                                  on Facility.CompanyId equals Company.CompanyId
                                  join status in _context.IncidentStatus
                                  on q.Report.IncidentStatusId equals status.IncidentStatusId
                                  join UserMaster in _context.UserMaster
                                  on q.Investigation.AssignedBy equals UserMaster.UserId
                                  //join c in _context.IncidentApproval
                                  //on q.Investigation.IncidentId equals c.IncidentId
                                  join UserMasters in _context.UserMaster
                                  on q.Investigation.ModifiedBy equals UserMasters.UserId
                                  where q.Investigation.InvestigationStatus == "Completed" && q.Investigation.IsDelete == false && q.Investigation.IsRejected == true
                                  select new IncidentInvestigationMasterReject
                                  {
                                      IncidentInvestigationId = q.Investigation.IncidentInvestigationId,
                                      IncidentId = q.Investigation.IncidentId,
                                      FacilityId = q.Investigation.FacilityId,
                                      IncidentApprovalId = q.Investigation.IncidentApprovalId,
                                      InvestigatorId = q.Investigation.InvestigatorId,
                                      FacilityName = Company.CompanyName + '-' + Facility.FacilityName,
                                      IncidentDate = q.Report.IncidentDateTime,
                                      ReportedDate = q.Report.ReportingDateTime,
                                      IncidentNumber = q.Report.IncidentNo,
                                      IncidentDetail = q.Report.IncidentDetail,
                                      IncidentType = q.Report.IncidentType,
                                      DepartmentName = q.Report.DepartmentName,
                                      AssignedByApprover = UserMaster.UserName,
                                      AssignedOn = q.Investigation.AsssignedDate,
                                      RejectedBy=UserMasters.UserName,
                                      RejectedDate=q.Investigation.ModifiedDate,
                                      IncidentStatus = status.DisplayName,
                                      TATDays = (DateTime.Now - (DateTime)q.Investigation.ModifiedDate).Days,
                                      TATCompliance =  "No",
                                  };

                // Get total record count
                var totalRecords = await resultQuery.CountAsync();

                // If no records found, return an empty response
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<IncidentInvestigationMasterReject>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<IncidentInvestigationMasterReject>()
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)incidentInvestigationListParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = await resultQuery
                    .Skip((incidentInvestigationListParams.PageIndex - 1) * incidentInvestigationListParams.PageSize)
                    .Take(incidentInvestigationListParams.PageSize)
                    .ToListAsync();

                // Return paginated response
                return new PaginatedResponse<IncidentInvestigationMasterReject>
                {
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    Records = paginatedRecords
                };
            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(
                    incidentInvestigationListParams.ModuleId,
                    incidentInvestigationListParams.MenuId,
                    "GetIncidentInvestigation",
                    ex.Message,
                    ex.StackTrace,
                    incidentInvestigationListParams.LoginUserId);
                throw;
            }
        }

        public async Task<List<object>> DownloadDataInvestigationPending(IncidentInvestigationListParams incidentInvestigationListParams)
        {
            try
            {
                // Start building the base query
                var query = from investigation in _context.IncidentInvestigationMaster
                            join report in _context.ReportIncident
                            on investigation.IncidentId equals report.IncidentId
                            select new { Investigation = investigation, Report = report };

                // Apply initial filter for IsDelete
                query = query.Where(x => x.Investigation.IsDelete == false);

                // FacilityId filter
                if (!string.IsNullOrEmpty(incidentInvestigationListParams.FacilityId))
                {
                    var facilityIds = incidentInvestigationListParams.FacilityId
                                      .Split(',')
                                      .Select(id => int.Parse(id.Trim()))
                                      .ToList();

                    query = query.Where(x => facilityIds.Contains((int)x.Investigation.FacilityId));
                }
                else
                {
                    query = query.Where(x => x.Investigation.FacilityId == incidentInvestigationListParams.HeaderFacilityId);
                }

                if (incidentInvestigationListParams.IncidentFromDate.HasValue && incidentInvestigationListParams.IncidentToDate.HasValue)
                {
                    query = query.Where(x => x.Report.IncidentDateTime >= incidentInvestigationListParams.IncidentFromDate
                                             && x.Report.IncidentDateTime <= incidentInvestigationListParams.IncidentToDate);
                }
                // IncidentId filter
                if (incidentInvestigationListParams.IncidentId > 0)
                {
                    query = query.Where(x => x.Investigation.IncidentId == incidentInvestigationListParams.IncidentId);
                }

                if (incidentInvestigationListParams.IncidentDetailId > 0)
                {
                    query = query.Where(x => x.Report.IncidentDetailId == incidentInvestigationListParams.IncidentDetailId);
                }

                // Additional joins and result projection
                var resultQuery = from q in query
                                  join Facility in _context.Facility
                                  on q.Investigation.FacilityId equals Facility.FacilityId
                                  join Company in _context.Company
                                  on Facility.CompanyId equals Company.CompanyId
                                  join status in _context.IncidentStatus
                                  on q.Report.IncidentStatusId equals status.IncidentStatusId
                                  join UserMaster in _context.UserMaster
                                  on q.Investigation.AssignedBy equals UserMaster.UserId
                                  join c in _context.IncidentApproval
                                  on q.Investigation.IncidentId equals c.IncidentId
                                  where q.Investigation.InvestigationStatus == "Pending" && q.Investigation.IsDelete == false
                                  select new IncidentInvestigationMasterPending
                                  {
                                      IncidentInvestigationId = q.Investigation.IncidentInvestigationId,
                                      FacilityName = Company.CompanyName + '-' + Facility.FacilityName,
                                      IncidentId = q.Investigation.IncidentId,
                                      FacilityId = q.Investigation.FacilityId,
                                      IncidentApprovalId = q.Investigation.IncidentApprovalId,
                                      InvestigatorId = q.Investigation.InvestigatorId,
                                      IncidentDate = q.Report.IncidentDateTime,
                                      ReportedDate = q.Report.ReportingDateTime,
                                      IncidentNumber = q.Report.IncidentNo,
                                      IncidentDetail = q.Report.IncidentDetail,
                                      IncidentType = q.Report.IncidentType,
                                      DepartmentName = q.Report.DepartmentName,
                                      AssignedByApprover = UserMaster.UserName,
                                      AssignedOn = q.Investigation.AsssignedDate,
                                      TATDays = (DateTime.Now - q.Investigation.AsssignedDate).Days,
                                      TATCompliance = q.Investigation.ModifiedDate == null ? "" : (DateTime.Now - (DateTime)q.Investigation.ModifiedDate).Days < c.ClosureTATDays ? "Yes" : "No",
                                      IncidentStatus = status.DisplayName,
                                  };


                var resultList = await resultQuery.ToListAsync();

                var processedResults = resultList.Select(r =>
                {
                    return new
                    {
                        FacilityName=r.FacilityName,
                        IncidentDate = r.IncidentDate,
                        ReportedDate = r.ReportedDate,
                        IncidentNumber = r.IncidentNumber,
                        IncidentDetail = r.IncidentDetail,
                        IncidentType = r.IncidentType,
                        DepartmentName = r.DepartmentName,
                        AssignedByApprover = r.AssignedByApprover,
                        AssignedOn = r.AssignedOn,
                        IncidentStatus = r.IncidentStatus,
                        TATDays=r.TATDays,
                        TATCompliance=r.TATCompliance
                    };
                }).ToList();


                return processedResults.Cast<object>().ToList();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentInvestigationListParams.ModuleId, incidentInvestigationListParams.MenuId, "GetQueryExecution - Repository", ex.Message, ex.StackTrace, incidentInvestigationListParams.LoginUserId);
                throw;
            }
        }

        public async Task<List<object>> DownloadDataInvestigationComplete(IncidentInvestigationListParams incidentInvestigationListParams)
        {
            try
            {
                // Start building the base query
                var query = from investigation in _context.IncidentInvestigationMaster
                            join report in _context.ReportIncident
                            on investigation.IncidentId equals report.IncidentId
                            select new { Investigation = investigation, Report = report };

                // Apply initial filter for IsDelete
                query = query.Where(x => x.Investigation.IsDelete == false);

                // FacilityId filter
                if (!string.IsNullOrEmpty(incidentInvestigationListParams.FacilityId))
                {
                    var facilityIds = incidentInvestigationListParams.FacilityId
                                      .Split(',')
                                      .Select(id => int.Parse(id.Trim()))
                                      .ToList();

                    query = query.Where(x => facilityIds.Contains((int)x.Investigation.FacilityId));
                }
                else
                {
                    query = query.Where(x => x.Investigation.FacilityId == incidentInvestigationListParams.HeaderFacilityId);
                }

                if (incidentInvestigationListParams.IncidentFromDate.HasValue && incidentInvestigationListParams.IncidentToDate.HasValue)
                {
                    query = query.Where(x => x.Report.IncidentDateTime >= incidentInvestigationListParams.IncidentFromDate
                                             && x.Report.IncidentDateTime <= incidentInvestigationListParams.IncidentToDate);
                }
                // IncidentId filter
                if (incidentInvestigationListParams.IncidentId > 0)
                {
                    query = query.Where(x => x.Investigation.IncidentId == incidentInvestigationListParams.IncidentId);
                }

                if (incidentInvestigationListParams.IncidentDetailId > 0)
                {
                    query = query.Where(x => x.Report.IncidentDetailId == incidentInvestigationListParams.IncidentDetailId);
                }

                // Additional joins and result projection
                var resultQuery = from q in query
                                  join Facility in _context.Facility
                                  on q.Investigation.FacilityId equals Facility.FacilityId
                                  join Company in _context.Company
                                  on Facility.CompanyId equals Company.CompanyId
                                  join status in _context.IncidentStatus
                                  on q.Report.IncidentStatusId equals status.IncidentStatusId
                                  join UserMaster in _context.UserMaster
                                  on q.Investigation.AssignedBy equals UserMaster.UserId
                                  join UserMasters in _context.UserMaster
                                  on q.Investigation.InvestigatorId equals UserMasters.UserId
                                  join c in _context.IncidentApproval
                                  on q.Investigation.IncidentId equals c.IncidentId
                                  where q.Investigation.InvestigationStatus == "Completed" && q.Investigation.IsDelete == false && q.Investigation.IsRejected == false
                                  select new IncidentInvestigationMasterComplete
                                  {
                                      IncidentInvestigationId = q.Investigation.IncidentInvestigationId,
                                      IncidentId = q.Investigation.IncidentId,
                                      FacilityId = q.Investigation.FacilityId,
                                      IncidentApprovalId = q.Investigation.IncidentApprovalId,
                                      InvestigatorId = q.Investigation.InvestigatorId,
                                      FacilityName = Company.CompanyName + '-' + Facility.FacilityName,
                                      IncidentDate = q.Report.IncidentDateTime,
                                      ReportedDate = q.Report.ReportingDateTime,
                                      IncidentNumber = q.Report.IncidentNo,
                                      IncidentDetail = q.Report.IncidentDetail,
                                      IncidentType = q.Report.IncidentType,
                                      DepartmentName = q.Report.DepartmentName,
                                      AssignedByApprover = UserMaster.UserName,
                                      AssignedOn = q.Investigation.AsssignedDate,
                                      IncidentStatus = status.DisplayName,
                                      InvestigatorName = UserMasters.UserName,
                                      InvestigationStatus = q.Investigation.InvestigationStatus,
                                      TATDays = (DateTime.Now - (DateTime)q.Investigation.ModifiedDate).Days,
                                      TATCompliance = q.Investigation.ModifiedDate == null? "": (DateTime.Now - (DateTime)q.Investigation.ModifiedDate).Days < c.ClosureTATDays? "Yes": "No",
                                      CompletedDate = q.Investigation.ModifiedDate
                                  };


                var resultList = await resultQuery.ToListAsync();

                var processedResults = resultList.Select(r =>
                {
                    return new
                    {
                        IncidentDate = r.IncidentDate,
                        ReportedDate = r.ReportedDate,
                        IncidentNumber = r.IncidentNumber,
                        IncidentDetail = r.IncidentDetail,
                        IncidentType = r.IncidentType,
                        DepartmentName = r.DepartmentName,
                        AssignedByApprover = r.AssignedByApprover,
                        AssignedOn = r.AssignedOn,
                        IncidentStatus = r.IncidentStatus,
                        InvestigatorName = r.InvestigatorName,
                        InvestigationStatus = r.InvestigationStatus,
                        CompletedDate=r.CompletedDate,
                        TATDays = r.TATDays,
                        TATCompliance = r.TATCompliance
                    };
                }).ToList();


                return processedResults.Cast<object>().ToList();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentInvestigationListParams.ModuleId, incidentInvestigationListParams.MenuId, "GetQueryExecution - Repository", ex.Message, ex.StackTrace, incidentInvestigationListParams.LoginUserId);
                throw;
            }
        }

        public async Task<List<object>> DownloadDataInvestigationReject(IncidentInvestigationListParams incidentInvestigationListParams)
        {
            try
            {
                // Start building the base query
                var query = from investigation in _context.IncidentInvestigationMaster
                            join report in _context.ReportIncident
                            on investigation.IncidentId equals report.IncidentId
                            select new { Investigation = investigation, Report = report };

                // Apply initial filter for IsDelete
                query = query.Where(x => x.Investigation.IsDelete == false);

                // FacilityId filter
                if (!string.IsNullOrEmpty(incidentInvestigationListParams.FacilityId))
                {
                    var facilityIds = incidentInvestigationListParams.FacilityId
                                      .Split(',')
                                      .Select(id => int.Parse(id.Trim()))
                                      .ToList();

                    query = query.Where(x => facilityIds.Contains((int)x.Investigation.FacilityId));
                }
                else
                {
                    query = query.Where(x => x.Investigation.FacilityId == incidentInvestigationListParams.HeaderFacilityId);
                }

                if (incidentInvestigationListParams.IncidentFromDate.HasValue && incidentInvestigationListParams.IncidentToDate.HasValue)
                {
                    query = query.Where(x => x.Report.IncidentDateTime >= incidentInvestigationListParams.IncidentFromDate
                                             && x.Report.IncidentDateTime <= incidentInvestigationListParams.IncidentToDate);
                }
                // IncidentId filter
                if (incidentInvestigationListParams.IncidentId > 0)
                {
                    query = query.Where(x => x.Investigation.IncidentId == incidentInvestigationListParams.IncidentId);
                }

                if (incidentInvestigationListParams.IncidentDetailId > 0)
                {
                    query = query.Where(x => x.Report.IncidentDetailId == incidentInvestigationListParams.IncidentDetailId);
                }

                // Additional joins and result projection
                var resultQuery = from q in query
                                  join Facility in _context.Facility
                                  on q.Investigation.FacilityId equals Facility.FacilityId
                                  join Company in _context.Company
                                  on Facility.CompanyId equals Company.CompanyId
                                  join status in _context.IncidentStatus
                                  on q.Report.IncidentStatusId equals status.IncidentStatusId
                                  join UserMaster in _context.UserMaster
                                  on q.Investigation.AssignedBy equals UserMaster.UserId
                                  join UserMasters in _context.UserMaster
                                  on q.Investigation.ModifiedBy equals UserMasters.UserId
                                  join c in _context.IncidentApproval
                                  on q.Investigation.IncidentId equals c.IncidentId
                                  where q.Investigation.InvestigationStatus == "Completed" && q.Investigation.IsDelete == false && q.Investigation.IsRejected == true
                                  select new IncidentInvestigationMasterReject
                                  {
                                      IncidentInvestigationId = q.Investigation.IncidentInvestigationId,
                                      IncidentId = q.Investigation.IncidentId,
                                      FacilityId = q.Investigation.FacilityId,
                                      IncidentApprovalId = q.Investigation.IncidentApprovalId,
                                      InvestigatorId = q.Investigation.InvestigatorId,
                                      FacilityName = Company.CompanyName + '-' + Facility.FacilityName,
                                      IncidentDate = q.Report.IncidentDateTime,
                                      ReportedDate = q.Report.ReportingDateTime,
                                      IncidentNumber = q.Report.IncidentNo,
                                      IncidentDetail = q.Report.IncidentDetail,
                                      IncidentType = q.Report.IncidentType,
                                      DepartmentName = q.Report.DepartmentName,
                                      AssignedByApprover = UserMaster.UserName,
                                      AssignedOn = q.Investigation.AsssignedDate,
                                      RejectedBy = UserMasters.UserName,
                                      RejectedDate = q.Investigation.ModifiedDate,
                                      IncidentStatus = status.DisplayName,
                                      TATDays = (DateTime.Now - (DateTime)q.Investigation.ModifiedDate).Days,
                                      TATCompliance = q.Investigation.ModifiedDate == null ? "" : (DateTime.Now - (DateTime)q.Investigation.ModifiedDate).Days < c.ClosureTATDays ? "Yes" : "No",
                                  };


                var resultList = await resultQuery.ToListAsync();

                var processedResults = resultList.Select(r =>
                {
                    return new
                    {
                        IncidentDate = r.IncidentDate,
                        ReportedDate = r.ReportedDate,
                        IncidentNumber = r.IncidentNumber,
                        IncidentDetail = r.IncidentDetail,
                        IncidentType = r.IncidentType,
                        DepartmentName = r.DepartmentName,
                        AssignedByApprover = r.AssignedByApprover,
                        AssignedOn = r.AssignedOn,
                        RejectedBy=r.RejectedBy,
                        RejectedDate=r.RejectedDate,
                        IncidentStatus = r.IncidentStatus,
                        TATDays = r.TATDays,
                        TATCompliance = r.TATCompliance
                    };
                }).ToList();


                return processedResults.Cast<object>().ToList();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentInvestigationListParams.ModuleId, incidentInvestigationListParams.MenuId, "GetQueryExecution - Repository", ex.Message, ex.StackTrace, incidentInvestigationListParams.LoginUserId);
                throw;
            }
        }

        public async Task<IncidentDetailView> GetIncidentDetailspendingById(long IncidentId, long LoginUserId, int ModuleId, int MenuId,bool IsDeletedIncident)
        {
            try
            {
                var incidentDetailView = new IncidentDetailView();
                string connectionString = _configuration.GetConnectionString("DefaultConnection");
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Create the command to execute the stored procedure
                    using (var command = new SqlCommand("GetIncidentDetails", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        // Add the parameter for IncidentId
                        command.Parameters.Add(new SqlParameter("@IncidentId", SqlDbType.Int) { Value = IncidentId });

                        // Execute the query
                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read()) // Only read one row (assuming there should be only one row for IncidentId)
                            {
                                var reportincidentDetail = new ReportIncident
                                {
                                    FacilityName = reader["FacilityName"] as string,
                                    IncidentNo = reader["IncidentNo"] as string,
                                    Anonymous = reader["Anonymous"] as string,
                                    IncidentDate = Convert.ToDateTime(reader["IncidentDate"]),
                                    IncidentDay = reader["IncidentDay"] as string,
                                    IncidentTime = reader["IncidentTime"] as string,
                                    ReportDate = Convert.ToDateTime(reader["ReportDate"]),
                                    ReportDay = reader["ReportDay"] as string,
                                    ReportTime = reader["ReportTime"] as string,
                                    ReportingEmployeeId = reader["ReportingEmployeeId"] as string,
                                    ReportingEmployeeName = reader["ReportingEmployeeName"] as string,
                                    DepartmentName = reader["DepartmentName"] as string,
                                    IncidentTypeName = reader["IncidentTypeName"] as string,
                                    ClinicalType = reader["ClinicalType"] as string,
                                    MainCategory = reader["MainCategory"] as string,
                                    IncidentDetail = reader["IncidentDetail"] as string,
                                    BriefDescriptionOfIncident = reader["BriefDescriptionOfIncident"] as string,
                                    LocationDetails = reader["LocationDetails"] as string,
                                    IncidentHarmLevel = reader["IncidentHarmLevel"] as string,
                                    AdditionalStaffNotify = reader["AdditionalStaffNotify"] as string,
                                    DesignationName = reader["DesignationName"] as string,
                                    StaffInvolved = reader["StaffInvolved"] != DBNull.Value && Convert.ToBoolean(reader["StaffInvolved"]),
                                    PatientInvolved = reader["PatientInvolved"] != DBNull.Value && Convert.ToBoolean(reader["PatientInvolved"]),
                                    VisitorInvolved = reader["VisitorInvolved"] != DBNull.Value && Convert.ToBoolean(reader["VisitorInvolved"]),
                                    CompanionInvolved = reader["CompanionInvolved"] != DBNull.Value && Convert.ToBoolean(reader["CompanionInvolved"]),
                                    OutSourcedStaffInvolved = reader["OutSourcedStaffInvolved"] != DBNull.Value && Convert.ToBoolean(reader["OutSourcedStaffInvolved"]),
                                    OthersInvolved = reader["OthersInvolved"] != DBNull.Value && Convert.ToBoolean(reader["OthersInvolved"]),
                                    IsWitnessedBy = reader["IsWitnessedBy"] != DBNull.Value && Convert.ToBoolean(reader["IsWitnessedBy"]),
                                    IsSentinel = reader["IsSentinel"] != DBNull.Value && Convert.ToBoolean(reader["IsSentinel"]),
                                    MedicationBrandNameInvolvedIfApplicable = reader["MedicationBrandNameInvolvedIfApplicable"] as string,
                                    MedicationGenricNameInvolvedIfApplicable = reader["MedicationGenricNameInvolvedIfApplicable"] as string,
                                    MedicationRoute = reader["MedicationRoute"] as string,
                                    MedicationDose = reader["MedicationDose"] as string,
                                    MedicationForm = reader["MedicationForm"] as string,
                                    ReactionCode = reader["ReactionCode"] as string,
                                    ReactionName = reader["ReactionName"] as string,
                                    MedicationInvolvedGeneric = reader["MedicationInvolvedGeneric"] as string,
                                    MedicationInvolvedBrand = reader["MedicationInvolvedBrand"] as string,
                                    ConsentSinged = reader["ConsentSinged"] as string,
                                    AffectedCategoryId = reader["AffectedCategoryId"] != DBNull.Value ? Convert.ToInt32(reader["AffectedCategoryId"]) : (int?)null
                                };

                                // Assign the result to the view model
                                incidentDetailView.reportIncident = reportincidentDetail;
                            }
                        }
                    }

                    // Initializing lists
                    var immediateActionTaken = new List<IncidentActionTaken>();
                    var incidentStaffInvolved = new List<IncidentStaffInvolved>();
                    var incidentPatientInvolved = new List<IncidentPatientInvolved>();
                    var incidentVisitorInvolved = new List<IncidentVisitorInvolved>();
                    var incidentRelativeInvolved = new List<IncidentRelativeInvolved>();
                    var incidentOutStaffInvolved = new List<IncidentOutStaffInvolved>();
                    var incidentOthersInvolved = new List<IncidentOthersInvolved>();
                    var incidentWitnessedBy = new List<IncidentWitnessedBy>();
                    var incidentAdditionalNotifyStaff = new List<IncidentAdditionalNotifyStaff>();

                    // Fetch other details if conditions are true
                    if (incidentDetailView.reportIncident.IsActionTakenTable == true)
                    {
                        immediateActionTaken = (from a in _context.IncidentActionTaken
                                                join b in _context.UserMaster on a.ResponsibleStaffId equals b.UserId
                                                join c in _context.DepartmentMaster on b.DepartmentId equals c.DepartmentId
                                                join d in _context.DesignationMaster on b.DesignationId equals d.DesignationId
                                                where a.IncidentId == IncidentId && a.IsDelete == false && ((IsDeletedIncident && a.IsDelete == true) || (!IsDeletedIncident && a.IsDelete != true))
                                                select new IncidentActionTaken
                                                {
                                                    ImmediateActionId = a.ImmediateActionId,
                                                    RowNo = a.RowNo,
                                                    IncidentId = a.IncidentId,
                                                    ResponsibleStaffId = a.ResponsibleStaffId,
                                                    ResponsibleStaffName = b.UserName,
                                                    DepartmentName = c.DepartmentName,
                                                    DesignationName = d.DesignationName,
                                                    ImmediateActionTaken = a.ImmediateActionTaken
                                                }).ToList();
                    }

                    if (incidentDetailView.reportIncident.StaffInvolved == true)
                    {
                        incidentStaffInvolved = (from a in _context.IncidentStaffInvolved
                                                 join b in _context.UserMaster on a.StaffId equals b.UserId
                                                 join c in _context.DepartmentMaster on b.DepartmentId equals c.DepartmentId
                                                 join d in _context.DesignationMaster on b.DesignationId equals d.DesignationId
                                                 join e in _context.StaffCategory on b.StaffCategoryId equals e.StaffCategoryId
                                                 where a.IncidentId == IncidentId && a.IsDelete == false && ((IsDeletedIncident && a.IsDelete == true) || (!IsDeletedIncident && a.IsDelete != true))
                                                 select new IncidentStaffInvolved
                                                 {
                                                     StaffInvolvedId = a.StaffInvolvedId,
                                                     StaffId = a.StaffId,
                                                     IncidentId = a.IncidentId,
                                                     StaffName = b.UserName,
                                                     DepartmentName = c.DepartmentName,
                                                     DesignationName = d.DesignationName,
                                                     StaffCategoryName = e.StaffCategoryName
                                                 }).ToList();
                    }

                    if (incidentDetailView.reportIncident.PatientInvolved == true)
                    {
                        incidentPatientInvolved = _context.IncidentPatientInvolved
                                  .Where(armm => armm.IncidentId == IncidentId && armm.IsDelete == false && ((IsDeletedIncident && armm.IsDelete == true) || (!IsDeletedIncident && armm.IsDelete != true)))
                                  .Select(armm => new IncidentPatientInvolved
                                  {
                                      PatientInvolvedId = armm.PatientInvolvedId,
                                      PatientId = armm.PatientId,
                                      IncidentId = armm.IncidentId,
                                      PatientName = armm.PatientName,
                                      RowNo = armm.RowNo,
                                      Age = armm.Age,
                                      Gender = armm.Gender,
                                      DepartmentId = armm.DepartmentId,
                                      RoomNo = armm.RoomNo,
                                      PhysicianUserId = armm.PhysicianUserId,
                                      Diagnosis = armm.Diagnosis,
                                      VisitId = armm.VisitId,
                                      IsPhysicianNotified = armm.IsPhysicianNotified,
                                      NotifiedPhysicianUserId = armm.NotifiedPhysicianUserId
                                  }).ToList();
                    }

                    var reportIncidentAttachment = _context.ReportIncidentAttachment
                                      .Where(armm => armm.IncidentId == IncidentId && armm.IsDelete == false && ((IsDeletedIncident && armm.IsDelete == true) || (!IsDeletedIncident && armm.IsDelete != true)))
                                      .Select(armm => new ReportIncidentAttachment
                                      {
                                          AutogenFileName = armm.AutogenFileName,
                                          OriginalFileName = armm.OriginalFileName,
                                          AutogenFilePath = armm.AutogenFilePath,
                                          RowNo = armm.RowNo,
                                          IncidentId = armm.IncidentId
                                      }).ToList();

                    // Assign all data to the view model
                    incidentDetailView.incidentActionTaken = immediateActionTaken;
                    incidentDetailView.incidentPatientInvolved = incidentPatientInvolved;
                    incidentDetailView.incidentStaffInvolved = incidentStaffInvolved;
                    incidentDetailView.incidentVisitorInvolved = incidentVisitorInvolved;
                    incidentDetailView.incidentRelativeInvolved = incidentRelativeInvolved;
                    incidentDetailView.incidentOutStaffInvolved = incidentOutStaffInvolved;
                    incidentDetailView.incidentOthersInvolved = incidentOthersInvolved;
                    incidentDetailView.incidentWitnessedBy = incidentWitnessedBy;
                    incidentDetailView.incidentAdditionalNotifyStaff = incidentAdditionalNotifyStaff;
                    incidentDetailView.reportIncidentAttachment = reportIncidentAttachment;

                    return incidentDetailView;
                }
            }
            catch (Exception ex)
            {
                // Log error and rethrow if necessary
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetIncidentById - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);
                throw;
            }
        }

        public async Task<IncidentInvestigationMasterView> GetIncidentInvestigationpendingById(long IncidentId, long LoginUserId, int ModuleId, int MenuId, bool IsDeletedIncident)
        {
            try
            {
                var investigation = await (from a in _context.IncidentInvestigationMaster
                                           join b in _context.UserMaster on a.InvestigatorId equals b.UserId
                                           join c in _context.DepartmentMaster on b.DepartmentId equals c.DepartmentId
                                           join d in _context.DesignationMaster on b.DesignationId equals d.DesignationId
                                           join e in _context.IncidentInvestigationApproval on a.IncidentInvestigationId equals e.IncidentInvestigationId into eGroup
                                           from e in eGroup.DefaultIfEmpty()  // Left join
                                           join f in _context.ReportIncident on a.IncidentId equals f.IncidentId
                                           where a.IncidentId == IncidentId && a.IsDelete == false && ((IsDeletedIncident && a.IsDelete == true) || (!IsDeletedIncident && a.IsDelete != true))
                                           select new IncidentInvestigationMaster
                                           {
                                               IncidentId=a.IncidentId,
                                               FacilityId=a.FacilityId,
                                               IncidentInvestigationId = a.IncidentInvestigationId,
                                               InvestigatorId = a.InvestigatorId,
                                               IncidentApprovalId=a.IncidentApprovalId,
                                               IncidentNo = f.IncidentNo,
                                               InvestigatorName = b.UserName,
                                               DepartmentName = c.DepartmentName,
                                               DesignationName = d.DesignationName
                                           }).FirstOrDefaultAsync();

                var investigateActionTaken = new List<InvestigationActionTaken>();
                var investigateEventSequence = new List<InvestigationEventSequence>();
                var investigationOpinion = new List<IncidentOpinion>();


                investigateActionTaken = await (from a in _context.IncidentInvestigationMaster
                                                join b in _context.InvestigationActionTaken on a.IncidentInvestigationId equals b.IncidentInvestigationId
                                                join c in _context.UserMaster on b.ResponsibleStaffId equals c.UserId
                                                join d in _context.DepartmentMaster on c.DepartmentId equals d.DepartmentId
                                                where a.IncidentId == IncidentId && a.IsDelete == false && ((IsDeletedIncident && a.IsDelete == true) || (!IsDeletedIncident && a.IsDelete != true))
                                                select new InvestigationActionTaken
                                                {
                                                    InvestigationActionsId=b.IncidentInvestigationId,
                                                    IncidentInvestigationId=b.IncidentInvestigationId,
                                                    ResponsibleStaffId=c.UserId,
                                                    TaskAssigned = b.AssignedTask,
                                                    Responsiblestaff = c.UserName,
                                                    DepartmentName = d.DepartmentName,
                                                    TargetDate = b.TargetDate,
                                                    IncidentId=a.IncidentId
                                                }).ToListAsync();

                investigateEventSequence = await (from a in _context.IncidentInvestigationMaster
                                                  join b in _context.InvestigationEventSequence on a.IncidentInvestigationId equals b.IncidentInvestigationId
                                                  where a.IncidentId == IncidentId && a.IsDelete == false && ((IsDeletedIncident && a.IsDelete == true) || (!IsDeletedIncident && a.IsDelete != true))
                                                  select new InvestigationEventSequence
                                                  {
                                                      EventSequenceId=b.EventSequenceId,
                                                      IncidentInvestigationId=b.IncidentInvestigationId,
                                                      EventDate = b.EventDate.Date,
                                                      EventTime = b.EventDate.TimeOfDay,
                                                      Activity = b.Activity,
                                                      SequenceNo = b.SequenceNo
                                                  }).ToListAsync();
                investigationOpinion = await (from a in _context.IncidentOpinion
                                              join b in _context.UserMaster on a.OpinionUserId equals b.UserId
                                              join c in _context.DepartmentMaster on b.DepartmentId equals c.DepartmentId
                                              join d in _context.DesignationMaster on b.DesignationId equals d.DesignationId
                                              where a.IncidentId == IncidentId && a.IsDelete == false && ((IsDeletedIncident && a.IsDelete == true) || (!IsDeletedIncident && a.IsDelete != true))
                                              select new IncidentOpinion
                                              {
                                                  OpinionId = a.OpinionId,
                                                  OpinionNo=a.OpinionNo,
                                                  OpinionUserId=a.OpinionUserId,
                                                  IncidentId =a.IncidentId,
                                                  FacilityId=a.FacilityId,
                                                  RequestedUserId=LoginUserId,
                                                  RespondentName = b.UserName,
                                                  DepartmentName = c.DepartmentName,
                                                  DesignationName = d.DesignationName,
                                                  RequestorComments = a.RequestorComments,
                                                  OpinionComments = a.OpinionComments,
                                                  RequestedDate = a.RequestedDate,
                                                  ResponseDate = a.ResponseDate
                                              }).ToListAsync();

                var invetigateAttachment = await (from a in _context.IncidentInvestigationMaster
                                                  join b in _context.InvestigationAttachment on a.IncidentInvestigationId equals b.IncidentInvestigationId
                                                  where b.IsDelete == false && a.IncidentId == IncidentId && a.IsDelete == false && ((IsDeletedIncident && a.IsDelete == true) || (!IsDeletedIncident && a.IsDelete != true))
                                                  select new InvestigationAttachment
                                                  {
                                                      InvestigationAttachmentId=b.InvestigationAttachmentId,
                                                      IncidentInvestigationId=b.IncidentInvestigationId,
                                                      AutogenFileName = b.AutogenFileName,
                                                      OriginalFileName = b.OriginalFileName,
                                                      AutogenFilePath = b.AutogenFilePath,
                                                      RowNo = b.RowNo, // Assuming RowNo is a property in the table
                                                      IncidentId = a.IncidentId
                                                  }).ToListAsync();



                var getReportInvestigation = new IncidentInvestigationMasterView();
                getReportInvestigation.Investigation = investigation;
                getReportInvestigation.ActionTaken = investigateActionTaken;
                getReportInvestigation.EventSequence = investigateEventSequence;
                getReportInvestigation.Attachments = invetigateAttachment;
                getReportInvestigation.Opinions = investigationOpinion;
                return getReportInvestigation;


            }
            catch (Exception ex)
            {
                // Log error and rethrow if necessary
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetIncidentById - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);
                throw;
            }
        }
        public async Task<IncidentInvestigationMaster> UpdateIncidentInvestigation(InvestigationUpdate investigationUpdate)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    // Fetch the existing investigation record
                    var existingIncidentInvestigation = await _context.IncidentInvestigationMaster
     .FirstOrDefaultAsync(i => i.IncidentId == investigationUpdate.incidentInvestigationMaster.IncidentId
         && i.IncidentInvestigationId == investigationUpdate.incidentInvestigationMaster.IncidentInvestigationId);
                    var investigationsIncidentNo = await _context.ReportIncident
    .Where(r => r.IncidentId == investigationUpdate.incidentInvestigationMaster.IncidentId)
    .Select(r => r.IncidentNo)
    .FirstOrDefaultAsync();
                    if (existingIncidentInvestigation == null)
                        throw new Exception("NoRecord");

                    // Clone old data for audit logging
                    var oldData = existingIncidentInvestigation.Clone();

                    // Update investigation master
                    existingIncidentInvestigation.IncidentInvestigationId = investigationUpdate.incidentInvestigationMaster.IncidentInvestigationId;
                    existingIncidentInvestigation.FacilityId = investigationUpdate.incidentInvestigationMaster.FacilityId;
                    existingIncidentInvestigation.IncidentApprovalId = investigationUpdate.incidentInvestigationMaster.IncidentApprovalId;
                    existingIncidentInvestigation.InvestigatorId = investigationUpdate.incidentInvestigationMaster.InvestigatorId;
                    existingIncidentInvestigation.IncidentReason = investigationUpdate.incidentInvestigationMaster.IncidentReason;
                    existingIncidentInvestigation.Recommendation = investigationUpdate.incidentInvestigationMaster.Recommendation;
                    existingIncidentInvestigation.InvestigationStatus = investigationUpdate.incidentInvestigationMaster.InvestigationStatus;
                    existingIncidentInvestigation.IsRejected = investigationUpdate.incidentInvestigationMaster.IsRejected;
                    existingIncidentInvestigation.IsDelete = investigationUpdate.incidentInvestigationMaster.IsDelete;
                    existingIncidentInvestigation.Comments = investigationUpdate.incidentInvestigationMaster.Comments;
                    existingIncidentInvestigation.ModifiedBy = investigationUpdate.incidentInvestigationMaster.LoginUserId;
                    existingIncidentInvestigation.ModifiedDate = DateTime.Now;
                   
                    _context.IncidentInvestigationMaster.Update(existingIncidentInvestigation);
                    await _context.SaveChangesAsync();
                    long insertedIncidentId = existingIncidentInvestigation.IncidentId;
                    long investigationId = existingIncidentInvestigation.IncidentInvestigationId;
                    // Insert incidentInvestigation Approval
                    if (investigationUpdate.incidentInvestigationMaster.InvestigationStatus == "Completed" &&
    investigationUpdate.incidentInvestigationMaster.IsDelete == false)
                    {
                        var newAction = new IncidentInvestigationApproval
                        {
                            IncidentInvestigationId = investigationUpdate.incidentInvestigationMaster.IncidentInvestigationId,
                            IncidentId = investigationUpdate.incidentInvestigationMaster.IncidentId,
                            FacilityId = investigationUpdate.incidentInvestigationMaster.FacilityId,
                            InvestigatorId = investigationUpdate.incidentInvestigationMaster.InvestigatorId,
                            //InvestigationApprovalUserId=investigationUpdate.incidentInvestigationMaster.IncidentApprovalId,
                            InvestigationApprovalUserId = null,
                            ApproverStatus = "Pending",
                            CreatedBy = investigationUpdate.incidentInvestigationMaster.LoginUserId,
                            CreatedDate = DateTime.Now,
                            ModifiedBy = investigationUpdate.incidentInvestigationMaster.LoginUserId,
                            ModifiedDate = DateTime.Now,
                            InvestigationApprovedDate = DateTime.Now,
                            IsDelete = false
                        };
                        _context.IncidentInvestigationApproval.Add(newAction);
                    }
                    await _context.SaveChangesAsync();
                    // Find the existing report incident record
                    var existingReport = await _context.ReportIncident
                        .FirstOrDefaultAsync(r => r.IncidentId == investigationUpdate.incidentInvestigationMaster.IncidentId);

                    if (existingReport != null)
                    {
                        existingReport.IncidentStatusId = 6; 
                        existingReport.ModifiedBy = investigationUpdate.incidentInvestigationMaster.LoginUserId;
                        existingReport.ModifiedDate = DateTime.Now;

                        await _context.SaveChangesAsync();
                    }
                    else
                    {
                        Console.WriteLine("No matching report incident found.");
                    }

                    if (investigationUpdate.MaincategoryFormBuilderData != null && investigationUpdate.MaincategoryFormBuilderValue != null)
                    {
                        for (int i = 0; i < investigationUpdate.MaincategoryFormBuilderData.Count; i++)
                        {
                            // Get corresponding data and value
                            var builderData = investigationUpdate.MaincategoryFormBuilderData;
                            var builderValue = investigationUpdate.MaincategoryFormBuilderValue;

                            if (builderValue != null)
                            {
                                var existingAction = await _context.Incidentinvestigationformbuilderdata
                                    .FirstOrDefaultAsync(a => a.IncidentInvestigationId == existingIncidentInvestigation.IncidentInvestigationId);

                                if (existingAction != null)
                                {
                                    // Update existing record
                                    existingIncidentInvestigation.IncidentInvestigationId = investigationId;
                                    existingIncidentInvestigation.IncidentId = insertedIncidentId;
                                    existingAction.MainCategoryFormData = JsonConvert.SerializeObject(builderData);
                                    existingAction.MainCategoryFormValue = JsonConvert.SerializeObject(builderValue);
                                    _context.Incidentinvestigationformbuilderdata.Update(existingAction);
                                }
                                else
                                {
                                    // Add new record
                                    var newAction = new Incidentinvestigationformbuilderdata
                                    {
                                        IncidentInvestigationId = existingIncidentInvestigation.IncidentInvestigationId,
                                        MainCategoryFormData = JsonConvert.SerializeObject(builderData),
                                        MainCategoryFormValue = JsonConvert.SerializeObject(builderValue)
                                    };
                                    _context.Incidentinvestigationformbuilderdata.Add(newAction);
                                }
                            }
                        }
                    }

                    if (investigationUpdate.SubcategoryFormBuilderData != null && investigationUpdate.SubcategoryFormBuilderValue != null)
                    {
                        for (int i = 0; i < investigationUpdate.SubcategoryFormBuilderData.Count; i++)
                        {
                            // Get corresponding data and value
                            var builderData = investigationUpdate.SubcategoryFormBuilderData;
                            var builderValue = investigationUpdate.SubcategoryFormBuilderValue;
                                

                            if (builderValue != null)
                            {
                                var existingAction = await _context.Incidentinvestigationformbuilderdata
                                    .FirstOrDefaultAsync(a => a.IncidentInvestigationId == existingIncidentInvestigation.IncidentInvestigationId);

                                if (existingAction != null)
                                {
                                    // Update existing record
                                    existingIncidentInvestigation.IncidentInvestigationId = investigationId;
                                    existingIncidentInvestigation.IncidentId = insertedIncidentId;
                                    existingAction.SubCategoryFormData = JsonConvert.SerializeObject(builderData);
                                    existingAction.SubCategoryFormValue = JsonConvert.SerializeObject(builderValue);
                                    _context.Incidentinvestigationformbuilderdata.Update(existingAction);
                                }
                                else
                                {
                                    // Add new record
                                    var newAction = new Incidentinvestigationformbuilderdata
                                    {
                                        IncidentInvestigationId = existingIncidentInvestigation.IncidentInvestigationId,
                                        SubCategoryFormData = JsonConvert.SerializeObject(builderData),
                                        SubCategoryFormValue = JsonConvert.SerializeObject(builderValue)
                                    };
                                    _context.Incidentinvestigationformbuilderdata.Add(newAction);
                                }
                            }
                        }
                    }

                    if (investigationUpdate.IncidentDetailFormBuilderData != null && investigationUpdate.IncidentDetailFormBuilderValue != null)
                    {
                        for (int i = 0; i < investigationUpdate.IncidentDetailFormBuilderData.Count; i++)
                        {
                            // Get corresponding data and value
                            var builderData = investigationUpdate.IncidentDetailFormBuilderData;
                            var builderValue = investigationUpdate.IncidentDetailFormBuilderValue;


                            if (builderValue != null)
                            {
                                var existingAction = await _context.Incidentinvestigationformbuilderdata
                                    .FirstOrDefaultAsync(a => a.IncidentInvestigationId == existingIncidentInvestigation.IncidentInvestigationId);

                                if (existingAction != null)
                                {
                                    // Update existing record
                                    existingIncidentInvestigation.IncidentInvestigationId = investigationId;
                                    existingIncidentInvestigation.IncidentId = insertedIncidentId;
                                    existingAction.IncidentDetailFormData = JsonConvert.SerializeObject(builderData);
                                    existingAction.IncidentDetailFormValue = JsonConvert.SerializeObject(builderValue);
                                    _context.Incidentinvestigationformbuilderdata.Update(existingAction);
                                }
                                else
                                {
                                    // Add new record
                                    var newAction = new Incidentinvestigationformbuilderdata
                                    {
                                        IncidentInvestigationId = existingIncidentInvestigation.IncidentInvestigationId,
                                        SubCategoryFormData = JsonConvert.SerializeObject(builderData),
                                        SubCategoryFormValue = JsonConvert.SerializeObject(builderValue)
                                    };
                                    _context.Incidentinvestigationformbuilderdata.Add(newAction);
                                }
                            }
                        }
                    }



                    // Update or insert actions taken
                    foreach (var actionTaken in investigationUpdate.investigationActionTakens)
                    {
                        if (actionTaken.IncidentInvestigationId > 0)
                        {
                            var existingAction = await _context.InvestigationActionTaken
                                .FirstOrDefaultAsync(a => a.IncidentInvestigationId==actionTaken.IncidentInvestigationId && a.RowNo==actionTaken.RowNo && a.IsDelete==false);

                            if (existingAction != null)
                            {
                                
                                existingAction.IncidentInvestigationId = actionTaken.IncidentInvestigationId;
                                existingAction.IncidentId = insertedIncidentId;
                                existingAction.RowNo = actionTaken.RowNo;
                                existingAction.AssignedTask = actionTaken.AssignedTask;
                                existingAction.ResponsibleStaffId = actionTaken.ResponsibleStaffId;
                                existingAction.TargetDate = actionTaken.TargetDate;
                                existingAction.IsDelete = actionTaken.IsDelete;
                                _context.InvestigationActionTaken.Update(existingAction);
                            }
                        }
                        else
                        {
                            var newAction = new InvestigationActionTaken
                            {

                                IncidentInvestigationId = actionTaken.IncidentInvestigationId,
                                RowNo = actionTaken.RowNo,
                                IncidentId = insertedIncidentId,
                                ResponsibleStaffId = actionTaken.ResponsibleStaffId,
                                TargetDate=actionTaken.TargetDate,
                                AssignedTask = actionTaken.AssignedTask,
                                IsDelete = false
                            };
                            _context.InvestigationActionTaken.Add(newAction);
                        }
                    }

                    await _context.SaveChangesAsync();

                    // Update or insert event sequences
                    foreach (var eventSequence in investigationUpdate.investigationEventSequences)
                    {
                        if (eventSequence.IncidentInvestigationId > 0)
                        {
                            var existingSequence = await _context.InvestigationEventSequence
                                .FirstOrDefaultAsync(e => e.IncidentInvestigationId==eventSequence.IncidentInvestigationId && e.SequenceNo==eventSequence.SequenceNo && e.IsDelete==false);

                            if (existingSequence != null)
                            {
                                
                                existingSequence.IncidentInvestigationId = eventSequence.IncidentInvestigationId;
                                existingSequence.EventDate = eventSequence.EventDate;
                                existingSequence.Activity = eventSequence.Activity;
                                existingSequence.SequenceNo = eventSequence.SequenceNo;
                                existingSequence.IncidentId = insertedIncidentId;
                                existingSequence.IsDelete = eventSequence.IsDelete;
                                _context.InvestigationEventSequence.Update(existingSequence);
                            }
                        }
                        else
                        {
                            var newSequence = new InvestigationEventSequence
                            {
                                
                                IncidentInvestigationId=eventSequence.IncidentInvestigationId,
                                EventDate = eventSequence.EventDate,
                                IncidentId = insertedIncidentId,
                                Activity = eventSequence.Activity,
                                SequenceNo = eventSequence.SequenceNo,
                                IsDelete = false
                            };
                            _context.InvestigationEventSequence.Add(newSequence);
                        }
                    }

                    await _context.SaveChangesAsync();

                    // Update or insert opinions
                    foreach (var opinion in investigationUpdate.incidentOpinions)
                    {
                        if (opinion.OpinionId > 0)
                        {
                            var existingOpinion = await _context.IncidentOpinion
                                .FirstOrDefaultAsync(o => o.OpinionId == opinion.OpinionId);

                            if (existingOpinion != null)
                            {
                                existingOpinion.OpinionId = opinion.OpinionId;
                                existingOpinion.OpinionNo = opinion.OpinionNo;
                                existingOpinion.IncidentId = insertedIncidentId;
                                existingOpinion.FacilityId = opinion.FacilityId;
                                existingOpinion.RequestedUserId = opinion.RequestedUserId;
                                existingOpinion.RequestorType = opinion.RequestorType;
                                existingOpinion.RequestedDate = opinion.RequestedDate;
                                existingOpinion.RequestorComments = opinion.RequestorComments;
                                existingOpinion.OpinionUserId = opinion.OpinionUserId;
                                existingOpinion.ResponseDate = opinion.ResponseDate;
                                existingOpinion.OpinionComments = opinion.OpinionComments;
                                existingOpinion.OpinionStatus = opinion.OpinionStatus;
                                existingOpinion.IsDelete = opinion.IsDelete;
                                _context.IncidentOpinion.Update(existingOpinion);
                            }
                        }
                        else
                        {
                            var newOpinion = new IncidentOpinion
                            {
                                IncidentId = insertedIncidentId,
                                OpinionNo = opinion.OpinionNo,
                                RequestedUserId = opinion.RequestedUserId,
                                RequestorComments = opinion.RequestorComments,
                                OpinionUserId = opinion.OpinionUserId,
                                OpinionComments = opinion.OpinionComments,
                                OpinionStatus = opinion.OpinionStatus,
                                IsDelete = false
                            };
                            _context.IncidentOpinion.Add(newOpinion);
                        }
                    }

                    await _context.SaveChangesAsync();

                    // Update or delete attachments
                    foreach (var attachment in investigationUpdate.investigationAttachments)
                    {
                        if (attachment.InvestigationAttachmentId > 0)
                        {
                            var existingAttachment = await _context.InvestigationAttachment
                                .FirstOrDefaultAsync(a => a.InvestigationAttachmentId == attachment.InvestigationAttachmentId);

                            if (existingAttachment != null)
                            {
                                existingAttachment.IsDelete = attachment.IsDelete;
                                if (!attachment.IsDelete)
                                {
                                    existingAttachment.InvestigationAttachmentId = attachment.InvestigationAttachmentId;
                                    existingAttachment.IncidentInvestigationId = attachment.IncidentInvestigationId;
                                    existingAttachment.RowNo = attachment.RowNo;
                                    existingAttachment.AutogenFileName = attachment.AutogenFileName;
                                    existingAttachment.FilePath = attachment.FilePath;
                                    existingAttachment.OriginalFileName = attachment.OriginalFileName;
                                    existingAttachment.AutogenFilePath = attachment.AutogenFilePath;
                                    existingAttachment.IsDelete = attachment.IsDelete;
                                }
                                _context.InvestigationAttachment.Update(existingAttachment);
                            }
                        }
                    }

                    await _context.SaveChangesAsync();

                    // Commit transaction
                    await transaction.CommitAsync();

                    // Log event and add audit logs
                    long eventId = _eventLogService.LogEvent(
                        (long)investigationUpdate.incidentInvestigationMaster.FacilityId,
                        investigationsIncidentNo,
                        investigationUpdate.incidentInvestigationMaster.ModuleId,
                        investigationUpdate.incidentInvestigationMaster.MenuId,
                        "Update",
                        $"Updated Report Incident : {investigationUpdate.incidentInvestigationMaster.IncidentNo}",
                        investigationUpdate.incidentInvestigationMaster.LoginUserId);

                    _context.AddAuditLogs(eventId, (long)investigationUpdate.incidentInvestigationMaster.FacilityId, investigationsIncidentNo, investigationUpdate.incidentInvestigationMaster.ModuleId, investigationUpdate.incidentInvestigationMaster.MenuId, investigationUpdate.incidentInvestigationMaster.LoginUserId, oldData, investigationUpdate.incidentInvestigationMaster);

                    return existingIncidentInvestigation;
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();

                    // Log error
                    await _errorLogService.LogErrorAsync(
                        investigationUpdate.incidentInvestigationMaster.ModuleId,
                        investigationUpdate.incidentInvestigationMaster.MenuId,
                        "Update Incident Investigation - Repository",
                        ex.Message,
                        ex.StackTrace,
                        investigationUpdate.incidentInvestigationMaster.LoginUserId);

                    throw;
                }
            }
        }


        public async Task<object> SaveAttachmentsAsync(List<InvestigationAttachment> investigationAttachments, long LoginUserId, int ModuleId, int MenuId)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    int counter = 1;
                    foreach (var incidentAttachment in investigationAttachments)
                    {
                        var attachment = new InvestigationAttachment
                        {
                            RowNo = counter,
                            AutogenFilePath = incidentAttachment.AutogenFilePath,
                            IncidentId = incidentAttachment.IncidentId,
                            IncidentInvestigationId = incidentAttachment.IncidentInvestigationId,
                            AutogenFileName = incidentAttachment.AutogenFileName,
                            OriginalFileName = incidentAttachment.OriginalFileName,
                            FilePath = incidentAttachment.FilePath,
                            IsDelete = false
                        };
                        _context.InvestigationAttachment.Add(attachment);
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
                    await _errorLogService.LogErrorAsync(ModuleId, MenuId, "Create Investigation Incident Attachment - Repository", ex.Message, ex.StackTrace, LoginUserId);

                    throw;
                }
                catch (Exception ex)
                {
                    // Handle any other non-DbUpdateException errors
                    await transaction.RollbackAsync();

                    // Log the error
                    await _errorLogService.LogErrorAsync(ModuleId, MenuId, "Create Investigation Incident Attachment - Repository", ex.Message, ex.StackTrace, LoginUserId);

                    throw;
                }
            }
        }

        public async Task<IncidentOpinion> CreateRequestOpinion(IncidentOpinion incidentopinion)
        {
            try
            {
                var incidentOpinion = await _context.IncidentOpinion.CountAsync();
                var incrementIncidentOpinion = incidentOpinion + 1;
                var distinctOpinionPrefixes = await _context.IncidentReferenceNo
                     .Select(x => x.OpinionPrefix)
                     .Distinct()
                     .ToListAsync();
                incidentopinion.OpinionNo = distinctOpinionPrefixes.First() + "-" + "I" + "-" + incrementIncidentOpinion;
                incidentopinion.RequestedUserId = incidentopinion.LoginUserId;
                incidentopinion.RequestedDate = DateTime.Now;
                incidentopinion.RequestorType = "Investigator";
                _context.IncidentOpinion.Add(incidentopinion);
                await _context.SaveChangesAsync();
                return incidentopinion;
            }
            catch (DbUpdateException ex)
            {
                await _errorLogService.LogErrorAsync(incidentopinion.ModuleId, incidentopinion.MenuId, "CreateOpinion - Repository", ex.Message, ex.StackTrace, incidentopinion.LoginUserId);
                throw;
            }
        }

        public async Task<InvestigationReAssigned> GetOpinionInvestigationById(long IncidentId, long LoginUserId, int ModuleId, int MenuId, bool IsDeletedIncident)
        {
            try
            {
                var investigation = await (from a in _context.IncidentInvestigationMaster
                                           join b in _context.InvestigationReAssigned
                                               on a.IncidentInvestigationId equals b.IncidentInvestigationId
                                           join c in _context.IncidentOpinion
                                               on b.OpinionId equals c.OpinionId
                                           join d in _context.UserMaster
                                           on b.OpinionId equals d.UserId into previousRespondent
                                           from d in previousRespondent.DefaultIfEmpty()
                                           join e in _context.UserMaster
                                               on b.ReAssignedOpinionUserId equals e.UserId into reassignrespondent
                                           from e in reassignrespondent.DefaultIfEmpty()
                                           join f in _context.DepartmentMaster
                                               on e.DepartmentId equals f.DepartmentId
                                           join g in _context.DesignationMaster
                                               on e.DesignationId equals g.DesignationId
                                           join h in _context.ReportIncident
                                           on a.IncidentId equals h.IncidentId
                                           where a.IncidentId == IncidentId && c.OpinionStatus == "pending" && ((IsDeletedIncident && a.IsDelete == true) || (!IsDeletedIncident && a.IsDelete != true))
                                           select new InvestigationReAssigned
                                           {
                                               OpinionNo = c.OpinionNo,
                                               OpinionId = c.OpinionId,
                                               PreviousRespondentName = d.UserName,
                                               RespondentName = e.UserName,
                                               DepartmentName = f.DepartmentName,
                                               DesignationName = g.DesignationName,
                                               Comments = b.ReAssignedRemarks,
                                               IncidentNo = h.IncidentNo
                                           }).FirstOrDefaultAsync();


                return investigation;


            }
            catch (Exception ex)
            {
                // Log error and rethrow if necessary
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetIncidentById - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);
                throw;
            }
        }

        public async Task<List<InvestigationReAssigned>> CreateReAssigntOpinion(ReassignSave reassignSave)
        {
            try
            {
                List<InvestigationReAssigned> insertedRecords = new List<InvestigationReAssigned>();

                // Loop through the opinion reassign list and create new InvestigationReAssigned entries
                foreach (var opinion in reassignSave.opinionReassign)
                {
                    var newReassign = new InvestigationReAssigned
                    {
                        IncidentInvestigationId = reassignSave.IncidentInvestigationId,
                        ReAssignedRemarks = reassignSave.ReAssignedRemarks,
                        CreatedDate = DateTime.Now,
                        CreatedBy = reassignSave.LoginUserId,
                        IsDelete = false,
                        OpinionId = opinion.OpinionId,
                        OpinionUserId = opinion.OpinionUserId,
                        ReAssignedOpinionUserId = opinion.ReAssignedOpinionUserId
                    };

                    // Add the new reassign entry to the context
                    _context.InvestigationReAssigned.Add(newReassign);
                    insertedRecords.Add(newReassign);
                }

                // Save the inserted records to the database
                await _context.SaveChangesAsync();

                // Update IncidentOpinion for each OpinionId in the reassign list
                var opinionIds = reassignSave.opinionReassign.Select(o => o.OpinionId).ToList();
                var incidentOpinions = _context.IncidentOpinion.Where(io => opinionIds.Contains(io.OpinionId)).ToList();

                foreach (var incidentOpinion in incidentOpinions)
                {
                    // Find the corresponding OpinionReassign to update the OpinionUserId
                    var matchingOpinion = reassignSave.opinionReassign
                        .FirstOrDefault(o => o.OpinionId == incidentOpinion.OpinionId);

                    if (matchingOpinion != null)
                    {
                        incidentOpinion.OpinionUserId = matchingOpinion.ReAssignedOpinionUserId; // Update with ReAssignedOpinionUserId
                    }
                }

                // Save the updated IncidentOpinion records
                await _context.SaveChangesAsync();

                // Return the list of inserted records
                return insertedRecords;
            }
            catch (DbUpdateException ex)
            {
                await _errorLogService.LogErrorAsync(
                    reassignSave.ModuleId,
                    reassignSave.MenuId,
                    "CreateReassignOpinion - Repository",
                    ex.Message,
                    ex.StackTrace,
                    reassignSave.LoginUserId
                );
                throw;
            }
        }




        public async Task<IncidentApprovalView> GetIncidentApprovalById(long IncidentId, long LoginUserId, int ModuleId, int MenuId, bool IsDeletedIncident)
        {
            try
            {
                var incidentApprovalView = new IncidentApprovalView();

                // Fetching incident approval data
                var incidentApprovalData = await (
                    from a in _context.IncidentApproval
                    join b in _context.IncidentDetail on a.IncidentDetailId equals b.IncidentDetailId
                    join c in _context.IncidentType on a.IncidentTypeId equals c.IncidentTypeId
                    join d in _context.DepartmentMaster on a.DepartmentId equals d.DepartmentId
                    join e in _context.UserMaster on a.ApproverUserId equals e.UserId
                    join f in _context.DepartmentMaster on e.DepartmentId equals f.DepartmentId
                    join g in _context.ReportIncident on a.IncidentId equals g.IncidentId
                    where !a.IsDelete && a.IncidentId == IncidentId && ((IsDeletedIncident && a.IsDelete == true) || (!IsDeletedIncident && a.IsDelete != true))
                    select new IncidentApproval
                    {
                        IncidentMainCategory = a.MainCategory,
                        IncidentDetail = b.IncidentDetail,
                        IncidentTypeName = c.IncidentTypeName,
                        ClinicalType = a.ClinicalType,
                        DepartmentName = d.DepartmentName,
                        LocationDetials = a.LocationDetials,
                        IncidentHarmLevel = a.IncidentHarmLevel,
                        AdditionalStaffNotify = a.AdditionalStaffNotify,
                        ApproverStatus = a.ApproverStatus,
                        ApprovedBy = e.UserName,
                        ApprovalDate = ((DateTime)a.ApprovalDate).Date,
                        ApprovalTime = ((DateTime)a.ApprovalDate).TimeOfDay,
                        ApproverDepartment = f.DepartmentName,
                        IncidentNo = g.IncidentNo
                    }
                ).FirstOrDefaultAsync();

                // Fetching assigned investigators data
                var incidentAssignedInvestigators = await (
                    from a in _context.IncidentApprovalInvestigators
                    join b in _context.UserMaster on a.UserId equals b.UserId
                    join c in _context.DepartmentMaster on b.DepartmentId equals c.DepartmentId
                    join d in _context.DesignationMaster on b.DesignationId equals d.DesignationId
                    where !a.IsDelete
                    select new IncidentApprovalInvestigators
                    {
                        UserName = b.UserName,
                        DepartmentName = c.DepartmentName,
                        DesignationName = d.DesignationName,
                        AssignedBy = b.UserName
                    }
                ).ToListAsync();

                incidentApprovalView.incidentApproval = incidentApprovalData;
                incidentApprovalView.incidentApprovalInvestigators = incidentAssignedInvestigators;

                return incidentApprovalView;
            }
            catch (Exception ex)
            {
                // Log the error and rethrow if necessary
                await _errorLogService.LogErrorAsync(
                    ModuleId,
                    MenuId,
                    "GetIncidentApprovalById - Repository",
                    ex.Message,
                    ex.StackTrace,
                    (int)LoginUserId
                );
                throw;
            }


        }

        public async Task<IncidentApprovalView> DownloadFullPageRecords(IncidentInvestigationListParams incidentInvestigationListParams, long IncidentId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                var incidentApprovalView = new IncidentApprovalView();

                // Fetching incident approval data
                var incidentApprovalData = await (
                    from a in _context.IncidentApproval
                    join b in _context.IncidentDetail on a.IncidentDetailId equals b.IncidentDetailId
                    join c in _context.IncidentType on a.IncidentTypeId equals c.IncidentTypeId
                    join d in _context.DepartmentMaster on a.DepartmentId equals d.DepartmentId
                    join e in _context.UserMaster on a.ApproverUserId equals e.UserId
                    join f in _context.DepartmentMaster on e.DepartmentId equals f.DepartmentId
                    join g in _context.ReportIncident on a.IncidentId equals g.IncidentId
                    where !a.IsDelete && a.IncidentId == IncidentId
                    select new IncidentApproval
                    {
                        IncidentMainCategory = a.MainCategory,
                        IncidentDetail = b.IncidentDetail,
                        IncidentTypeName = c.IncidentTypeName,
                        ClinicalType = a.ClinicalType,
                        DepartmentName = d.DepartmentName,
                        LocationDetials = a.LocationDetials,
                        IncidentHarmLevel = a.IncidentHarmLevel,
                        AdditionalStaffNotify = a.AdditionalStaffNotify,
                        ApproverStatus = a.ApproverStatus,
                        ApprovedBy = e.UserName,
                        ApprovalDate = ((DateTime)a.ApprovalDate).Date,
                        ApprovalTime = ((DateTime)a.ApprovalDate).TimeOfDay,
                        ApproverDepartment = f.DepartmentName,
                        IncidentNo = g.IncidentNo
                    }
                ).FirstOrDefaultAsync();

                // Fetching assigned investigators data
                var incidentAssignedInvestigators = await (
                    from a in _context.IncidentApprovalInvestigators
                    join b in _context.UserMaster on a.UserId equals b.UserId
                    join c in _context.DepartmentMaster on b.DepartmentId equals c.DepartmentId
                    join d in _context.DesignationMaster on b.DesignationId equals d.DesignationId
                    where !a.IsDelete
                    select new IncidentApprovalInvestigators
                    {
                        UserName = b.UserName,
                        DepartmentName = c.DepartmentName,
                        DesignationName = d.DesignationName,
                        AssignedBy = b.UserName
                    }
                ).ToListAsync();

                incidentApprovalView.incidentApproval = incidentApprovalData;
                incidentApprovalView.incidentApprovalInvestigators = incidentAssignedInvestigators;

                return incidentApprovalView;
            }
            catch (Exception ex)
            {
                // Log the error and rethrow if necessary
                await _errorLogService.LogErrorAsync(
                    ModuleId,
                    MenuId,
                    "GetIncidentApprovalById - Repository",
                    ex.Message,
                    ex.StackTrace,
                    (int)LoginUserId
                );
                throw;
            }
        }

        public Task<List<object>> DownloadFullPageRecords(IncidentInvestigationListParams incidentInvestigationListParams)
        {
            throw new NotImplementedException();
        }

        public async Task<InvestigationEventSequence> CreateInvestigationEvent(InvestigationEventSequence investigationEventSequence)
        {
            try
            {
                string datePart = investigationEventSequence.EventDate.ToString();
                string timePart = investigationEventSequence.EventTime.ToString();

                // Ensure proper formatting
                datePart = DateTime.Parse(datePart).ToString("yyyy-MM-dd");
                timePart = DateTime.Parse(timePart).ToString("HH:mm:ss.fff");
                DateTime eventDateTime = DateTime.ParseExact($"{datePart} {timePart}", "yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture);
                investigationEventSequence.EventDate = eventDateTime;
                investigationEventSequence.IsDelete = false;
                _context.InvestigationEventSequence.Add(investigationEventSequence);
                await _context.SaveChangesAsync();
                return investigationEventSequence;
            }
            catch (DbUpdateException ex)
            {
                await _errorLogService.LogErrorAsync(investigationEventSequence.ModuleId, investigationEventSequence.MenuId, "CreateEvent - Repository", ex.Message, ex.StackTrace, investigationEventSequence.LoginUserId);
                throw;
            }
        }

        public async Task<InvestigationEventSequence> DeleteInvestigationEvent(int EventSequenceId, long LoginUserId, int moduleId, int menuId)
        {
            var entity = await _context.InvestigationEventSequence
               .FirstOrDefaultAsync(u => u.EventSequenceId == EventSequenceId && u.IsDelete == false);

            if (entity == null)
            {
                return null;
            }

            entity.IsDelete = true;


            try
            {
                await _context.SaveChangesAsync();

                return entity;
            }
            catch (DbUpdateConcurrencyException ex)
            {
                // Log error
                await _errorLogService.LogErrorAsync(moduleId, menuId, "DeleteEvent - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }

        public async Task<List<object>> GetQueryExecutionTab(EventSequenceListParams eventSequenceListParams)
        {
            try
            {


                var resultQuery = await (from a in _context.IncidentInvestigationMaster
                                         join b in _context.InvestigationEventSequence
                                         on a.IncidentInvestigationId equals b.IncidentInvestigationId
                                         where !b.IsDelete
                                         select new InvestigationEventSequence
                                         {
                                             EventDate = b.EventDate.Date,
                                             EventTime = b.EventDate.TimeOfDay,
                                             Activity = b.Activity,
                                             SequenceNo = b.SequenceNo
                                         }).ToListAsync();

                return resultQuery.Cast<object>().ToList();

            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(eventSequenceListParams.ModuleId, eventSequenceListParams.MenuId, "GetQueryExecution - Repository", ex.Message, ex.StackTrace, eventSequenceListParams.LoginUserId);
                throw;
            }
        }

        public async Task<List<object>> GetQueryExecutionTabOrderByEventSequence(EventSequenceListParams eventSequenceListParams)
        {
            try
            {


                var resultQuery = await (from a in _context.IncidentInvestigationMaster
                                         join b in _context.InvestigationEventSequence
                                         on a.IncidentInvestigationId equals b.IncidentInvestigationId
                                         where !b.IsDelete
                                         orderby b.EventDate ascending // Sort by EventDate in ascending order
                                         select new InvestigationEventSequence
                                         {
                                             EventDate = b.EventDate.Date,
                                             EventTime = b.EventDate.TimeOfDay,
                                             Activity = b.Activity,
                                             SequenceNo = b.SequenceNo
                                         }).ToListAsync();
                return resultQuery.Cast<object>().ToList();

            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(eventSequenceListParams.ModuleId, eventSequenceListParams.MenuId, "GetQueryExecution - Repository", ex.Message, ex.StackTrace, eventSequenceListParams.LoginUserId);
                throw;
            }
        }

        public async Task<PaginatedResponse<object>> GetAllEventSequence(EventSequenceListParams eventSequenceListParams)
        {
            try
            {
                // Fetch query results asynchronously
                var queryResult = await GetQueryExecutionTab(eventSequenceListParams);

                // Calculate total records
                var totalRecords = queryResult.Count;

                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<object>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<object>() // Match return type with MM_Certification
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)eventSequenceListParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = queryResult
                    .Skip((eventSequenceListParams.PageIndex - 1) * eventSequenceListParams.PageSize)
                    .Take(eventSequenceListParams.PageSize)
                    .Select(r => new  // Map to MM_Certification object directly
                    {
                        ((dynamic)r).EventDate,
                        ((dynamic)r).EventTime,
                        ((dynamic)r).Activity,
                        ((dynamic)r).SequenceNo,
                    })
                    .Cast<object>()
                    .ToList();

                // Return paginated response
                return new PaginatedResponse<object>
                {
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    Records = paginatedRecords
                };
            }
            catch (Exception ex)
            {
                return null; // Return null in case of exception (can be replaced with a meaningful error response)
            }
        }

        public async Task<object> GetEventSequencebyID(int IncidentId, long LoginUserId, int moduleId, int menuId, bool IsDeletedIncident)
        {
            try
            {
                //var wares = await _context.Facility.Where(u => u.FacilityId == FacilityId && u.IsDelete == false).FirstAsync();

                var EventSequence = from a in _context.IncidentInvestigationMaster
                                    join b in _context.InvestigationEventSequence
                                    on a.IncidentInvestigationId equals b.IncidentInvestigationId
                                    where a.IncidentId == IncidentId && ((IsDeletedIncident && a.IsDelete == true) || (!IsDeletedIncident && a.IsDelete != true))
                                    select new InvestigationEventSequence
                                    {
                                        EventDate = b.EventDate.Date,       // Extracted date part
                                        EventTime = b.EventDate.TimeOfDay,  // Extracted time part
                                        Activity = b.Activity
                                    };

                return EventSequence; // Return the result
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, menuId, "GetEventSequencebyID", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }

        public async Task<PaginatedResponse<object>> GetAllEventSequenceOrderBy(EventSequenceListParams eventSequenceListParams)
        {
            try
            {
                // Fetch query results asynchronously
                var queryResult = await GetQueryExecutionTabOrderByEventSequence(eventSequenceListParams);

                // Calculate total records
                var totalRecords = queryResult.Count;

                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<object>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<object>() // Match return type with MM_Certification
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)eventSequenceListParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = queryResult
                    .Skip((eventSequenceListParams.PageIndex - 1) * eventSequenceListParams.PageSize)
                    .Take(eventSequenceListParams.PageSize)
                    .Select(r => new  // Map to MM_Certification object directly
                    {
                        ((dynamic)r).EventDate,
                        ((dynamic)r).EventTime,
                        ((dynamic)r).Activity,
                        ((dynamic)r).SequenceNo,
                    })
                    .Cast<object>()
                    .ToList();

                // Return paginated response
                return new PaginatedResponse<object>
                {
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    Records = paginatedRecords
                };
            }
            catch (Exception ex)
            {
                return null; // Return null in case of exception (can be replaced with a meaningful error response)
            }
        }

        public async Task<IncidentInvestigationMaster> UpdateRejectInvestigation(IncidentInvestigationMaster incidentInvestigationMaster)
        {
            try
            {
                // Fetch the existing record from the IncidentInvestigationMaster table
                var existingTab = await _context.IncidentInvestigationMaster.FindAsync(incidentInvestigationMaster.IncidentInvestigationId);
                //var incidentApproval = await _context.IncidentApproval.FindAsync(existingTab.IncidentApprovalId);
                if (existingTab == null)
                {
                    return null; // Record not found
                }

                var oldtabdata = existingTab.Clone(); // Cloning original for comparison

                // Update values in IncidentInvestigationMaster
                _context.Entry(existingTab).CurrentValues.SetValues(incidentInvestigationMaster);

                // Set metadata for tracking
                existingTab.InvestigationStatus = "Completed";
                existingTab.IsRejected = true;
                existingTab.Comments = incidentInvestigationMaster.Comments;
                existingTab.IsDelete = false;


                var incidentApproval = _context.IncidentApproval.Where(x => x.IncidentApprovalId == incidentInvestigationMaster.IncidentApprovalId).FirstOrDefault();

                incidentApproval.IsRejected = true; incidentApproval.IsEdited = false;

                _context.IncidentApproval.Update(incidentApproval);

                // Save changes for IncidentInvestigationMaster separately
                await _context.SaveChangesAsync();


                await _context.Database.ExecuteSqlRawAsync(
"UPDATE tbl_IM_IncidentApproval SET IsRejected = {0} WHERE IncidentApprovalId = {1} AND IncidentId = {2}", true, incidentInvestigationMaster.IncidentApprovalId, incidentInvestigationMaster.IncidentId);

                var rejectedAndReAssignedData = new IncidentInvestigator_RejectedAndReAssigned
                {
                    IncidentInvestigationId = incidentInvestigationMaster.IncidentInvestigationId,
                    FacilityId = incidentInvestigationMaster.FacilityId, // Add relevant field from input
                    IncidentApprovalId=incidentInvestigationMaster.IncidentApprovalId,
                    RejectedInvestigatorId = incidentInvestigationMaster.LoginUserId,
                    InvestigatorRejectedDate=DateTime.Now,
                    RejectedReason= incidentInvestigationMaster.Comments,
                    IsDelete=false,
                    IsAssigned=false,
                    AssignedBy=incidentInvestigationMaster.AssignedBy,
                    ReAssignedInvestigatorId = null,
                    CreatedDate = DateTime.Now,
                    CreatedBy = incidentInvestigationMaster.LoginUserId
                };
                _context.IncidentInvestigator_RejectedAndReAssigned.Add(rejectedAndReAssignedData);

                await _context.SaveChangesAsync();


                // Log the event after both SaveChanges calls
                long eventId = _eventLogService.LogEvent(
                    incidentInvestigationMaster.IncidentInvestigationId,
                    "",
                    incidentInvestigationMaster.ModuleId,
                    incidentInvestigationMaster.MenuId,
                    "Update",
                    $"Submit Opinion Button Clicked for {incidentInvestigationMaster.IncidentInvestigationId}",
                    incidentInvestigationMaster.LoginUserId);

                // Add audit logs after both SaveChanges calls
                _context.AddAuditLogs(
                    eventId,
                    incidentInvestigationMaster.IncidentInvestigationId,
                    "",
                    incidentInvestigationMaster.ModuleId,
                    incidentInvestigationMaster.MenuId,
                    incidentInvestigationMaster.LoginUserId,
                    oldtabdata,
                    incidentInvestigationMaster);

                return incidentInvestigationMaster;
            }
            catch (DbUpdateConcurrencyException ex)
            {
                // Log concurrency error
                await _errorLogService.LogErrorAsync(
                    incidentInvestigationMaster.ModuleId,
                    incidentInvestigationMaster.MenuId,
                    "RejectInvestigation - Repository",
                    ex.Message,
                    ex.StackTrace,
                    incidentInvestigationMaster.LoginUserId);
                throw;
            }
            catch (Exception ex)
            {
                // Log other errors
                await _errorLogService.LogErrorAsync(
                    incidentInvestigationMaster.ModuleId,
                    incidentInvestigationMaster.MenuId,
                    "RejectInvestigation - Repository",
                    ex.Message,
                    ex.StackTrace,
                    incidentInvestigationMaster.LoginUserId);
                throw;
            }
        }

        public async Task<IncidentInvestigationMaster> CreateIncidentInvestigation(InvestigationUpdate investigationUpdate)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    IncidentInvestigationMaster incidentInvestigationMaster = new IncidentInvestigationMaster();
                    incidentInvestigationMaster.IncidentId = investigationUpdate.incidentInvestigationMaster.IncidentId;
                    incidentInvestigationMaster.FacilityId = investigationUpdate.incidentInvestigationMaster.FacilityId;
                    incidentInvestigationMaster.IncidentApprovalId = investigationUpdate.incidentInvestigationMaster.IncidentApprovalId;
                    incidentInvestigationMaster.InvestigatorId = investigationUpdate.incidentInvestigationMaster.InvestigatorId;
                    incidentInvestigationMaster.AsssignedDate = DateTime.Now;
                    incidentInvestigationMaster.AssignedBy = investigationUpdate.incidentInvestigationMaster.AssignedBy;
                    incidentInvestigationMaster.IncidentReason = investigationUpdate.incidentInvestigationMaster.IncidentReason;
                    incidentInvestigationMaster.Recommendation = investigationUpdate.incidentInvestigationMaster.Recommendation;
                    incidentInvestigationMaster.Comments = investigationUpdate.incidentInvestigationMaster.Comments;
                    incidentInvestigationMaster.CreatedBy = investigationUpdate.incidentInvestigationMaster.LoginUserId;
                    incidentInvestigationMaster.CreatedDate = DateTime.Now;
                    incidentInvestigationMaster.ModifiedBy = investigationUpdate.incidentInvestigationMaster.ModifiedBy;
                    incidentInvestigationMaster.ModifiedDate = DateTime.Now;
                    incidentInvestigationMaster.IsDelete = false;
                    incidentInvestigationMaster.InvestigationStatus = "Pending";
                    incidentInvestigationMaster.IsRejected = false;
                    incidentInvestigationMaster.LoginUserId = investigationUpdate.incidentInvestigationMaster.LoginUserId;
                    incidentInvestigationMaster.ModuleId = investigationUpdate.incidentInvestigationMaster.ModuleId;
                    incidentInvestigationMaster.MenuId = investigationUpdate.incidentInvestigationMaster.MenuId;
                    //if (!investigationUpdate.FormBuilderData.IsNullOrEmpty())
                    //{
                    //    if (investigationUpdate.FormBuilderData.Count > 0)
                    //        incidentInvestigationMaster.FormData = JsonConvert.SerializeObject(investigationUpdate.FormBuilderData);
                    //}
                    //if (!investigationUpdate.FormBuilderValue.IsNullOrEmpty())
                    //{
                    //    if (investigationUpdate.FormBuilderValue.Count > 0)
                    //        incidentInvestigationMaster.FormValue = JsonConvert.SerializeObject(investigationUpdate.FormBuilderValue);
                    //}
                    _context.IncidentInvestigationMaster.Add(incidentInvestigationMaster);
                    await _context.SaveChangesAsync();
                    long insertedIncidentId = incidentInvestigationMaster.IncidentId;
                    long InvestigationId = incidentInvestigationMaster.IncidentInvestigationId;

                    // Extract and serialize data with null handling
                    var builderMainCategoryData = investigationUpdate.MaincategoryFormBuilderData ?? new object();
                    var builderMainCategoryValue = investigationUpdate.MaincategoryFormBuilderValue ?? new object();
                    var builderSubCategoryData = investigationUpdate.SubcategoryFormBuilderData ?? new object();
                    var builderSubCategoryValue = investigationUpdate.SubcategoryFormBuilderValue ?? new object();
                    var builderIncidentDetailData = investigationUpdate.IncidentDetailFormBuilderData ?? new object();
                    var builderIncidentDetailValue = investigationUpdate.IncidentDetailFormBuilderValue ?? new object();

                    // Add new record
                    var newAction = new Incidentinvestigationformbuilderdata
                    {
                        IncidentInvestigationId = InvestigationId,
                        IncidentId = insertedIncidentId,
                        MainCategoryFormData = JsonConvert.SerializeObject(builderMainCategoryData),
                        MainCategoryFormValue = JsonConvert.SerializeObject(builderMainCategoryValue),
                        SubCategoryFormData = JsonConvert.SerializeObject(builderSubCategoryData),
                        SubCategoryFormValue = JsonConvert.SerializeObject(builderSubCategoryValue),
                        IncidentDetailFormData = JsonConvert.SerializeObject(builderIncidentDetailData),
                        IncidentDetailFormValue = JsonConvert.SerializeObject(builderIncidentDetailValue),
                    };

                    // Add the record to the database context
                    _context.Incidentinvestigationformbuilderdata.Add(newAction);
                    await _context.SaveChangesAsync();






                    // Update or insert event sequences
                    foreach (var eventSequence in investigationUpdate.investigationEventSequences)
                    {
                        if (eventSequence.EventSequenceId > 0)
                        {
                            var existingSequence = await _context.InvestigationEventSequence
                                .FirstOrDefaultAsync(e => e.EventSequenceId == eventSequence.EventSequenceId);

                            if (existingSequence != null)
                            {
                                //existingSequence.EventSequenceId = eventSequence.EventSequenceId;
                                existingSequence.EventDate = eventSequence.EventDate;
                                existingSequence.Activity = eventSequence.Activity;
                                existingSequence.SequenceNo = eventSequence.SequenceNo;
                                existingSequence.IncidentId = insertedIncidentId;
                                existingSequence.IsDelete = eventSequence.IsDelete;
                                _context.InvestigationEventSequence.Update(existingSequence);
                            }
                        }
                        else
                        {
                            var newSequence = new InvestigationEventSequence
                            {
                                EventSequenceId = eventSequence.EventSequenceId,
                                IncidentInvestigationId = InvestigationId,
                                EventDate = eventSequence.EventDate,
                                IncidentId = insertedIncidentId,
                                Activity = eventSequence.Activity,
                                SequenceNo = eventSequence.SequenceNo,
                                IsDelete = false
                            };
                            _context.InvestigationEventSequence.Add(newSequence);
                        }
                    }

                    await _context.SaveChangesAsync();

                    // Update or insert opinions
                    foreach (var opinion in investigationUpdate.incidentOpinions)
                    {
                        if (opinion.OpinionId > 0)
                        {
                            var existingOpinion = await _context.IncidentOpinion
                                .FirstOrDefaultAsync(o => o.OpinionId == opinion.OpinionId);

                            if (existingOpinion != null)
                            {
                                //existingOpinion.OpinionId = opinion.OpinionId;
                                existingOpinion.OpinionNo = opinion.OpinionNo;
                                existingOpinion.IncidentId = insertedIncidentId;
                                existingOpinion.FacilityId = opinion.FacilityId;
                                existingOpinion.RequestedUserId = opinion.RequestedUserId;
                                existingOpinion.RequestorType = opinion.RequestorType;
                                existingOpinion.RequestedDate = opinion.RequestedDate;
                                existingOpinion.RequestorComments = opinion.RequestorComments;
                                existingOpinion.OpinionUserId = opinion.OpinionUserId;
                                existingOpinion.ResponseDate = opinion.ResponseDate;
                                existingOpinion.OpinionComments = opinion.OpinionComments;
                                existingOpinion.OpinionStatus = opinion.OpinionStatus;
                                existingOpinion.IsDelete = opinion.IsDelete;
                                _context.IncidentOpinion.Update(existingOpinion);
                            }
                        }
                        else
                        {
                            var newOpinion = new IncidentOpinion
                            {
                                IncidentId = insertedIncidentId,
                                OpinionNo = opinion.OpinionNo,
                                RequestedUserId = opinion.RequestedUserId,
                                RequestorComments = opinion.RequestorComments,
                                OpinionUserId = opinion.OpinionUserId,
                                OpinionComments = opinion.OpinionComments,
                                OpinionStatus = opinion.OpinionStatus,
                                IsDelete = false
                            };
                            _context.IncidentOpinion.Add(newOpinion);
                        }
                    }

                    await _context.SaveChangesAsync();

                    // Update or delete attachments
                    foreach (var attachment in investigationUpdate.investigationAttachments)
                    {
                        if (attachment.InvestigationAttachmentId > 0)
                        {
                            var existingAttachment = await _context.InvestigationAttachment
                                .FirstOrDefaultAsync(a => a.InvestigationAttachmentId == attachment.InvestigationAttachmentId);

                            if (existingAttachment != null)
                            {
                                existingAttachment.IsDelete = attachment.IsDelete;
                                if (!attachment.IsDelete)
                                {
                                    //existingAttachment.InvestigationAttachmentId = attachment.InvestigationAttachmentId;
                                    existingAttachment.IncidentInvestigationId = InvestigationId;
                                    existingAttachment.RowNo = attachment.RowNo;
                                    existingAttachment.AutogenFileName = attachment.AutogenFileName;
                                    existingAttachment.FilePath = attachment.FilePath;
                                    existingAttachment.OriginalFileName = attachment.OriginalFileName;
                                    existingAttachment.AutogenFilePath = attachment.AutogenFilePath;
                                    existingAttachment.IsDelete = attachment.IsDelete;
                                }
                                _context.InvestigationAttachment.Update(existingAttachment);
                            }
                        }
                    }

                    await _context.SaveChangesAsync();

                    // Commit transaction
                    await transaction.CommitAsync();


                    incidentInvestigationMaster.IncidentId = insertedIncidentId;
                    incidentInvestigationMaster.IncidentNumber = incidentInvestigationMaster.IncidentNo;

                    
                        var incidentMailSupportingFields = new IncidentMailSupportingFields();
                    var requiredData = await (
                                              from u in _context.UserMaster
                                              join de in _context.DesignationMaster on u.DesignationId equals de.DesignationId
                                              join d in _context.DepartmentMaster on de.DepartmentId equals d.DepartmentId
                                              where u.UserId == incidentInvestigationMaster.InvestigatorId
                                              select new
                                              {
                                              d.DepartmentName,
                                              de.DesignationName
                                              }
                                              ).FirstOrDefaultAsync();

                    if (requiredData != null)
                        {
                            incidentMailSupportingFields.ReportingDepartmentName = requiredData.DepartmentName;
                            incidentMailSupportingFields.ReportingDesignationName = requiredData.DesignationName;
                        }

                        var websiteURL = await _context.Facility
                            .Where(f => f.FacilityId == incidentInvestigationMaster.FacilityId)
                            .Select(f => f.WebsiteURL)
                            .FirstOrDefaultAsync();

                        incidentMailSupportingFields.WebsiteURL = websiteURL;
                    if (incidentInvestigationMaster.InvestigationStatus == "Pending")
                    {
                        await ReportIncidentCreationMailTrigger(incidentInvestigationMaster, incidentMailSupportingFields);

                    }
                    else
                    { 
                        await InvestigationApproveMailTrigger(incidentInvestigationMaster, incidentMailSupportingFields);
                    }

                    // Ensure return value in all cases
                    return incidentInvestigationMaster;
                }

                catch (DbUpdateException ex)
                {
                    // Rollback the transaction in case of an error
                    await transaction.RollbackAsync();

                    // Log the error
                    await _errorLogService.LogErrorAsync(investigationUpdate.incidentInvestigationMaster.ModuleId, investigationUpdate.incidentInvestigationMaster.MenuId, "Create Report Incident - Repository", ex.Message, ex.StackTrace, investigationUpdate.incidentInvestigationMaster.LoginUserId);

                    throw;
                }
                catch (Exception ex)
                {
                    // Handle any other non-DbUpdateException errors
                    await transaction.RollbackAsync();

                    // Log the error
                    await _errorLogService.LogErrorAsync(investigationUpdate.incidentInvestigationMaster.ModuleId, investigationUpdate.incidentInvestigationMaster.MenuId, "Create Report Incident - Repository", ex.Message, ex.StackTrace, investigationUpdate.incidentInvestigationMaster.LoginUserId);

                    throw;
                }

            }
        }

        private async Task InvestigationApproveMailTrigger(IncidentInvestigationMaster incidentInvestigationMaster, IncidentMailSupportingFields incidentMailSupportingFields)
        {
            try
            {
                // Passing MailTaskId 
                var MailTaskId = 44;
                var notificationTemplates = (dynamic)await _sendNotification.GetNotificationTemplateAsync(MailTaskId);
                var notificationDetails = await _sendNotification.GetNotificationMailRecipientsDetails(MailTaskId, (int)incidentInvestigationMaster.FacilityId, incidentInvestigationMaster.ModuleId, incidentInvestigationMaster.MenuId, incidentInvestigationMaster.LoginUserId);
                var result = _context.ReportIncident.Where(i => i.IncidentId == incidentInvestigationMaster.IncidentId).FirstOrDefault();
                if (notificationTemplates != null)
                {
                    // get template's Button variables
                    var buttonVariables = await _context.NotificationTaskVariable
                        .Where(n => n.MailTaskId == MailTaskId && !string.IsNullOrEmpty(n.ButtonLink))
                        .Select(n => new
                        {
                            n.VariableName,
                            n.ButtonLink
                        }).FirstOrDefaultAsync();

                    var websiteURL = incidentMailSupportingFields.WebsiteURL + buttonVariables.ButtonLink;
                    // Define the parameters
                    var parameters = new Dictionary<string, object>
                    {
                        { "@FacilityId", incidentInvestigationMaster.FacilityId }
                    };

                    var dataSet = await _storedProcedureHelper.ExecuteStoredProcedureAsync("GetMailSendQualityUsers_Role", parameters);
                    var mailSendUsersList = new List<MailSendUsersList>();
                    if (dataSet.Tables.Count > 0)
                    {
                        // First result set
                        var table1 = dataSet.Tables[0];

                        // Sort the rows by SenderType to prioritize "To" over "CC"
                        var sortedRows = table1.AsEnumerable()
                            .OrderBy(row => row["SenderType"].ToString() == "To" ? 0 : 1);

                        var uniqueUserIds = new HashSet<long>();

                        foreach (var row in sortedRows)
                        {
                            long userId = Convert.ToInt64(row["UserId"]);

                            // Check if the UserId already exists in the HashSet
                            if (!uniqueUserIds.Contains(userId))
                            {
                                // Add the UserId to the HashSet and the mailSendUsersList
                                uniqueUserIds.Add(userId);

                                mailSendUsersList.Add(new MailSendUsersList
                                {
                                    UserName = row["UserName"].ToString(),
                                    MailId = row["MailId"].ToString(),
                                    SenderType = row["SenderType"].ToString(),
                                    UserId = userId
                                });
                            }
                        }
                    }


                    // Step 1: Include all records and order by "To" first, then "CC"
                    var orderedList = (notificationDetails ?? new List<MailSendUsersList>())
                        .Concat(mailSendUsersList ?? new List<MailSendUsersList>())
                        .OrderBy(user => user.SenderType == "To" ? 0 : 1) // Prioritize "To" (0) over "CC" (1)
                        .ToList();

                    // Step 2: Remove duplicates based on UserId, retaining the first (prioritized) record
                    var combinedList = orderedList
                        .GroupBy(user => user.UserId) // Group by UserId
                        .Select(group => group.First()) // Take the first record in each group
                        .ToList();

                    // Step 2: Separate into "To" and "CC"
                    var toUserList = new List<ToUserList>();
                    var ccMailIds = new List<string>();

                    foreach (var user in combinedList)
                    {
                        if (user.SenderType == "To")
                        {
                            toUserList.Add(new ToUserList
                            {
                                ToUserId = user.UserId,
                                ToMailId = user.MailId
                            });
                        }
                        else if (user.SenderType == "CC")
                        {
                            ccMailIds.Add(user.MailId);
                        }
                    }
                    string ccMailIdString = string.Join(",", ccMailIds);

                    if (toUserList.Any())
                    {
                        var existingTemplate = !string.IsNullOrEmpty(notificationTemplates.CustomTemplate) ? notificationTemplates.CustomTemplate : notificationTemplates.DefaultTemplate;
                        //Template relavant data fetch
                        var ccExistingTemplate = "";
                        existingTemplate = existingTemplate.Replace("{{IncidentNo}}", result.IncidentNo ?? "")
                        .Replace("{{IncidentDetails}}", result.IncidentDetail ?? "")
                        .Replace("{{IncidentDate}}", result != null ? result.IncidentDate.ToString("dd-MMM-yyyy HH:mm") : "")
                        .Replace("{{ReportedDate}}", result != null ? result.ReportDate.ToString("dd-MMM-yyyy") : "")
                        .Replace("{{IncidentDepartment}}", result.DepartmentName ?? "")
                        .Replace("{{LocationDetails}}", result.LocationDetails)
                        .Replace("{{Task}}", "Incident Investigation")
                        .Replace("{{Purpose}}", "Submission")
                        .Replace("{{SubmittedOn}}", incidentInvestigationMaster.ModifiedDate?.ToString("dd-MMM-yyyy HH:mm") ?? "")
                        .Replace("{{SubmittedBy}}", result.DesignationName ?? "")
                        .Replace("{{Department}}", result.DepartmentName ?? "")
                        .Replace("{{Designation}}", result.DesignationName ?? "")
                        .Trim();
                        ccExistingTemplate = existingTemplate;
                        existingTemplate = existingTemplate.Replace("{{ApproveLink}}",
                                            "<div style='text-align:center; margin-top:20px;'>" +
                                            "<a href='" + websiteURL + "' style='display:inline-block; padding:12px 25px; background-color:#28a745; color:white; text-decoration:none; font-size:16px; font-weight:600; border-radius:8px; border:1px solid #218838; font-family:Lato, sans-serif; box-shadow:0px 4px 6px rgba(0,0,0,0.1); cursor:pointer; text-align:center; width:auto;'>" +
                                            "Approve Incident</a></div>");
                        ccExistingTemplate = ccExistingTemplate.Replace("{{ApproveLink}}", "");

                        // Prepare mail parameters
                        var sendMailParamsToUser = new SendMailParams
                        {
                            FacilityId = (int)incidentInvestigationMaster.FacilityId,
                            ModuleId = incidentInvestigationMaster.ModuleId,
                            MenuId = incidentInvestigationMaster.MenuId,
                            TemplateId = notificationTemplates.TemplateId,
                            ToUser = toUserList,
                            CCMailId = null,
                            MailSubject = notificationTemplates.MailSubject.Replace("{0}", incidentInvestigationMaster.IncidentNo),
                            HTMLTemplate = existingTemplate,
                            LoginUserId = (int)incidentInvestigationMaster.LoginUserId,
                            ReferenceNo = incidentInvestigationMaster.IncidentNo
                            // Add additional parameters as needed
                        };
                        var sendMailParamsCCUser = new SendMailParams
                        {
                            FacilityId = (int)incidentInvestigationMaster.FacilityId,
                            ModuleId = incidentInvestigationMaster.ModuleId,
                            MenuId = incidentInvestigationMaster.MenuId,
                            TemplateId = notificationTemplates.TemplateId,
                            ToUser = null,
                            CCMailId = ccMailIds.Any() ? ccMailIds : null,
                            MailSubject = notificationTemplates.MailSubject.Replace("{0}", incidentInvestigationMaster.IncidentNo),
                            HTMLTemplate = ccExistingTemplate,
                            LoginUserId = (int)incidentInvestigationMaster.LoginUserId,
                            ReferenceNo = incidentInvestigationMaster.IncidentNo
                            // Add additional parameters as needed
                        };

                        //// Send the mail asynchronously
                        if (toUserList.Any())
                            Task.Run(() => _sendNotification.SendMailNotification(sendMailParamsToUser));
                        if (ccMailIds.Any())
                            Task.Run(() => _sendNotification.SendMailNotification(sendMailParamsCCUser));
                        //await _sendNotification.SendMailNotification(sendMailParams);
                    }
                }
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentInvestigationMaster.ModuleId, incidentInvestigationMaster.MenuId, "CreateIncidentApproveMailTrigger - Repository", ex.Message, ex.StackTrace, incidentInvestigationMaster.LoginUserId);
                //throw new InvalidOperationException("Mail not Triggerd");
                // throw new Exception("Mail Issue", ex);
            }
        }

        private async Task ReportIncidentCreationMailTrigger(IncidentInvestigationMaster incidentInvestigationMaster, IncidentMailSupportingFields incidentMailSupportingFields)
        {
            try
            {
                // Passing MailTaskId 
                var MailTaskId = 34;
                var notificationTemplates = (dynamic)await _sendNotification.GetNotificationTemplateAsync(MailTaskId);
                var notificationDetails = await _sendNotification.GetNotificationMailRecipientsDetails(MailTaskId, (int)incidentInvestigationMaster.FacilityId, incidentInvestigationMaster.ModuleId, incidentInvestigationMaster.MenuId, incidentInvestigationMaster.LoginUserId);
                var result = _context.ReportIncident.Where(i => i.IncidentId == incidentInvestigationMaster.IncidentId).FirstOrDefault();
                if (notificationTemplates != null)
                {

                    // Define the parameters
                    var parameters = new Dictionary<string, object>
                    {
                        { "@IncidentId", incidentInvestigationMaster.IncidentId },
                        { "@MailTaskId", MailTaskId },
                        { "@FacilityId", incidentInvestigationMaster.FacilityId }
                    };
                    var dataSet = await _storedProcedureHelper.ExecuteStoredProcedureAsync("GetCustomMailUsers_ReportIncidentCreate", parameters);
                    var mailSendUsersList = new List<MailSendUsersList>();
                    if (dataSet.Tables.Count > 0)
                    {
                        // First result set
                        var table1 = dataSet.Tables[0];

                        // Sort the rows by SenderType to prioritize "To" over "CC"
                        var sortedRows = table1.AsEnumerable()
                            .OrderBy(row => row["SenderType"].ToString() == "To" ? 0 : 1);

                        var uniqueUserIds = new HashSet<long>();

                        foreach (var row in sortedRows)
                        {
                            long userId = Convert.ToInt64(row["UserId"]);

                            // Check if the UserId already exists in the HashSet
                            if (!uniqueUserIds.Contains(userId))
                            {
                                // Add the UserId to the HashSet and the mailSendUsersList
                                uniqueUserIds.Add(userId);

                                mailSendUsersList.Add(new MailSendUsersList
                                {
                                    UserName = row["UserName"].ToString(),
                                    MailId = row["MailId"].ToString(),
                                    SenderType = row["SenderType"].ToString(),
                                    UserId = userId
                                });
                            }
                        }
                    }


                    // Step 1: Include all records and order by "To" first, then "CC"
                    var orderedList = (notificationDetails ?? new List<MailSendUsersList>())
                        .Concat(mailSendUsersList ?? new List<MailSendUsersList>())
                        .OrderBy(user => user.SenderType == "To" ? 0 : 1) // Prioritize "To" (0) over "CC" (1)
                        .ToList();

                    // Step 2: Remove duplicates based on UserId, retaining the first (prioritized) record
                    var combinedList = orderedList
                        .GroupBy(user => user.UserId) // Group by UserId
                        .Select(group => group.First()) // Take the first record in each group
                        .ToList();


                    // Step 2: Separate into "To" and "CC"
                    var toUserList = new List<ToUserList>();
                    var ccMailIds = new List<string>();

                    foreach (var user in combinedList)
                    {
                        if (user.SenderType == "To")
                        {
                            toUserList.Add(new ToUserList
                            {
                                ToUserId = user.UserId,
                                ToMailId = user.MailId
                            });
                        }
                        else if (user.SenderType == "CC")
                        {
                            ccMailIds.Add(user.MailId);
                        }
                    }
                    string ccMailIdString = string.Join(",", ccMailIds);

                    if (toUserList.Any() || ccMailIds.Any())
                    {
                        var existingTemplate = !string.IsNullOrEmpty(notificationTemplates.CustomTemplate) ? notificationTemplates.CustomTemplate : notificationTemplates.DefaultTemplate;
                        //Template relavant data fetch
                        var tableImmediateAction = "";
                        if (incidentInvestigationMaster.IsDelete == false && existingTemplate.Contains("{{Table-ImmediateAction}}"))
                        {
                            var actionTakenTable = await (from A in _context.IncidentActionTaken
                                                          join U in _context.UserMaster on A.ResponsibleStaffId equals U.UserId
                                                          join DE in _context.DesignationMaster on U.DesignationId equals DE.DesignationId
                                                          join D in _context.DepartmentMaster on DE.DepartmentId equals D.DepartmentId
                                                          where A.IncidentId == incidentInvestigationMaster.IncidentId
                                                          select new
                                                          {
                                                              ImmediateActionTaken = A.ImmediateActionTaken,
                                                              ResponsibleStaff = U.UserName,
                                                              Department = D.DepartmentName,
                                                              Designation = DE.DesignationName
                                                          }).ToListAsync();
                            var actionTakenDictList = actionTakenTable
                            .Select((row, index) => new Dictionary<string, object>
                            {
                                { "S.No", index + 1 },  // Row number (starting from 1)
                                { "ImmediateActionTaken", row.ImmediateActionTaken },
                                { "ResponsibleStaff", row.ResponsibleStaff },
                                { "Department", row.Department },
                                { "Designation", row.Designation }
                            }).ToList();
                            if (actionTakenDictList.Any())
                            {
                                var htmllinq = new HtmlTableHelperLinqBased();
                                tableImmediateAction = htmllinq.GenerateHtmlTable(actionTakenDictList);
                            }
                        }

                        existingTemplate = existingTemplate
                        .Replace("{{IncidentNo}}", result.IncidentNo ?? "")
                        .Replace("{{IncidentDetails}}", result.IncidentDetail ?? "")
                        .Replace("{{IncidentDate}}", result != null ? result.IncidentDate.ToString("dd-MMM-yyyy HH:mm") : "")
                        .Replace("{{ReportedDate}}", result != null ? result.ReportDate.ToString("dd-MMM-yyyy") : "")
                        .Replace("{{IncidentDepartment}}",result.DepartmentName ?? "")
                        .Replace("{{LocationDetails}}", "Not Applicable")
                        .Replace("{{Task}}", "Incident Investigation")
                        .Replace("{{Purpose}}", "Submission")
                        .Replace("{{SubmittedOn}}", incidentInvestigationMaster.ModifiedDate?.ToString("dd-MMM-yyyy HH:mm") ?? "")
                        .Replace("{{SubmittedBy}}", result.DesignationName?? "")
                        .Replace("{{Department/Speciality}}",result.DepartmentName ?? "")
                        .Replace("{{Designation}}",result.DesignationName ?? "")
                        .Trim();
                        // Prepare mail parameters
                        var sendMailParams = new SendMailParams
                        {
                            FacilityId = (int)incidentInvestigationMaster.FacilityId,
                            ModuleId = incidentInvestigationMaster.ModuleId,
                            MenuId = incidentInvestigationMaster.MenuId,
                            TemplateId = notificationTemplates.TemplateId,
                            ToUser = toUserList,
                            CCMailId = ccMailIds.Any() ? ccMailIds : null,
                            MailSubject = notificationTemplates.MailSubject.Replace("{0}", result.IncidentNo),
                            HTMLTemplate = existingTemplate,
                            LoginUserId = (int)incidentInvestigationMaster.LoginUserId,
                            ReferenceNo = result.IncidentNo
                            // Add additional parameters as needed
                        };

                        //// Send the mail asynchronously
                        Task.Run(() => _sendNotification.SendMailNotification(sendMailParams));
                        //await _sendNotification.SendMailNotification(sendMailParams);
                    }
                }
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentInvestigationMaster.ModuleId, incidentInvestigationMaster.MenuId, "ReportIncidentCreationMailTrigger - Repository", ex.Message, ex.StackTrace, incidentInvestigationMaster.LoginUserId);
                //throw new InvalidOperationException("Mail not Triggerd");
                // throw new Exception("Mail Issue", ex);
            }
        }



        public async Task<IncidentDetailView> GetIncidentInvestigationcompletedById(long IncidentId, long LoginUserId, int ModuleId, int MenuId, bool IsDeletedIncident)
        {
            try
            {
                var incidentDetailView = new IncidentDetailView();
                string connectionString = _configuration.GetConnectionString("DefaultConnection");
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Create the command to execute the stored procedure
                    using (var command = new SqlCommand("GetIncidentDetails", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        // Add the parameter for IncidentId
                        command.Parameters.Add(new SqlParameter("@IncidentId", SqlDbType.Int) { Value = IncidentId });

                        // Execute the query
                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read()) // Only read one row (assuming there should be only one row for IncidentId)
                            {
                                var reportincidentDetail = new ReportIncident
                                {
                                    FacilityName = reader["FacilityName"] as string,
                                    IncidentNo = reader["IncidentNo"] as string,
                                    Anonymous = reader["Anonymous"] as string,
                                    IncidentDate = Convert.ToDateTime(reader["IncidentDate"]),
                                    IncidentDay = reader["IncidentDay"] as string,
                                    IncidentTime = reader["IncidentTime"] as string,
                                    ReportDate = Convert.ToDateTime(reader["ReportDate"]),
                                    ReportDay = reader["ReportDay"] as string,
                                    ReportTime = reader["ReportTime"] as string,
                                    ReportingEmployeeId = reader["ReportingEmployeeId"] as string,
                                    ReportingEmployeeName = reader["ReportingEmployeeName"] as string,
                                    DepartmentName = reader["DepartmentName"] as string,
                                    IncidentTypeName = reader["IncidentTypeName"] as string,
                                    ClinicalType = reader["ClinicalType"] as string,
                                    MainCategory = reader["MainCategory"] as string,
                                    IncidentDetail = reader["IncidentDetail"] as string,
                                    BriefDescriptionOfIncident = reader["BriefDescriptionOfIncident"] as string,
                                    LocationDetails = reader["LocationDetails"] as string,
                                    IncidentHarmLevel = reader["IncidentHarmLevel"] as string,
                                    AdditionalStaffNotify = reader["AdditionalStaffNotify"] as string,
                                    DesignationName = reader["DesignationName"] as string,
                                    StaffInvolved = reader["StaffInvolved"] != DBNull.Value && Convert.ToBoolean(reader["StaffInvolved"]),
                                    PatientInvolved = reader["PatientInvolved"] != DBNull.Value && Convert.ToBoolean(reader["PatientInvolved"]),
                                    VisitorInvolved = reader["VisitorInvolved"] != DBNull.Value && Convert.ToBoolean(reader["VisitorInvolved"]),
                                    CompanionInvolved = reader["CompanionInvolved"] != DBNull.Value && Convert.ToBoolean(reader["CompanionInvolved"]),
                                    OutSourcedStaffInvolved = reader["OutSourcedStaffInvolved"] != DBNull.Value && Convert.ToBoolean(reader["OutSourcedStaffInvolved"]),
                                    OthersInvolved = reader["OthersInvolved"] != DBNull.Value && Convert.ToBoolean(reader["OthersInvolved"]),
                                    IsWitnessedBy = reader["IsWitnessedBy"] != DBNull.Value && Convert.ToBoolean(reader["IsWitnessedBy"]),
                                    IsSentinel = reader["IsSentinel"] != DBNull.Value && Convert.ToBoolean(reader["IsSentinel"]),
                                    MedicationBrandNameInvolvedIfApplicable = reader["MedicationBrandNameInvolvedIfApplicable"] as string,
                                    MedicationGenricNameInvolvedIfApplicable = reader["MedicationGenricNameInvolvedIfApplicable"] as string,
                                    MedicationRoute = reader["MedicationRoute"] as string,
                                    MedicationDose = reader["MedicationDose"] as string,
                                    MedicationForm = reader["MedicationForm"] as string,
                                    ReactionCode = reader["ReactionCode"] as string,
                                    ReactionName = reader["ReactionName"] as string,
                                    MedicationInvolvedGeneric = reader["MedicationInvolvedGeneric"] as string,
                                    MedicationInvolvedBrand = reader["MedicationInvolvedBrand"] as string,
                                    ConsentSinged = reader["ConsentSinged"] as string,
                                    AffectedCategoryId = reader["AffectedCategoryId"] != DBNull.Value ? Convert.ToInt32(reader["AffectedCategoryId"]) : (int?)null
                                };

                                // Assign the result to the view model
                                incidentDetailView.reportIncident = reportincidentDetail;
                            }
                        }
                    }

                    // Initializing lists
                    var immediateActionTaken = new List<IncidentActionTaken>();
                    var incidentStaffInvolved = new List<IncidentStaffInvolved>();
                    var incidentPatientInvolved = new List<IncidentPatientInvolved>();
                    var incidentVisitorInvolved = new List<IncidentVisitorInvolved>();
                    var incidentRelativeInvolved = new List<IncidentRelativeInvolved>();
                    var incidentOutStaffInvolved = new List<IncidentOutStaffInvolved>();
                    var incidentOthersInvolved = new List<IncidentOthersInvolved>();
                    var incidentWitnessedBy = new List<IncidentWitnessedBy>();
                    var incidentAdditionalNotifyStaff = new List<IncidentAdditionalNotifyStaff>();

                    // Fetch other details if conditions are true
                    if (incidentDetailView.reportIncident.IsActionTakenTable == true)
                    {
                        immediateActionTaken = (from a in _context.IncidentActionTaken
                                                join b in _context.UserMaster on a.ResponsibleStaffId equals b.UserId
                                                join c in _context.DepartmentMaster on b.DepartmentId equals c.DepartmentId
                                                join d in _context.DesignationMaster on b.DesignationId equals d.DesignationId
                                                where a.IncidentId == IncidentId && a.IsDelete == false && ((IsDeletedIncident && a.IsDelete == true) || (!IsDeletedIncident && a.IsDelete != true))
                                                select new IncidentActionTaken
                                                {
                                                    ImmediateActionId = a.ImmediateActionId,
                                                    RowNo = a.RowNo,
                                                    IncidentId = a.IncidentId,
                                                    ResponsibleStaffId = a.ResponsibleStaffId,
                                                    ResponsibleStaffName = b.UserName,
                                                    DepartmentName = c.DepartmentName,
                                                    DesignationName = d.DesignationName,
                                                    ImmediateActionTaken = a.ImmediateActionTaken
                                                }).ToList();
                    }

                    if (incidentDetailView.reportIncident.StaffInvolved == true)
                    {
                        incidentStaffInvolved = (from a in _context.IncidentStaffInvolved
                                                 join b in _context.UserMaster on a.StaffId equals b.UserId
                                                 join c in _context.DepartmentMaster on b.DepartmentId equals c.DepartmentId
                                                 join d in _context.DesignationMaster on b.DesignationId equals d.DesignationId
                                                 join e in _context.StaffCategory on b.StaffCategoryId equals e.StaffCategoryId
                                                 where a.IncidentId == IncidentId && a.IsDelete == false && ((IsDeletedIncident && a.IsDelete == true) || (!IsDeletedIncident && a.IsDelete != true))
                                                 select new IncidentStaffInvolved
                                                 {
                                                     StaffInvolvedId = a.StaffInvolvedId,
                                                     StaffId = a.StaffId,
                                                     IncidentId = a.IncidentId,
                                                     StaffName = b.UserName,
                                                     DepartmentName = c.DepartmentName,
                                                     DesignationName = d.DesignationName,
                                                     StaffCategoryName = e.StaffCategoryName
                                                 }).ToList();
                    }

                    if (incidentDetailView.reportIncident.PatientInvolved == true)
                    {
                        incidentPatientInvolved = _context.IncidentPatientInvolved
                                  .Where(armm => armm.IncidentId == IncidentId && armm.IsDelete == false && ((IsDeletedIncident && armm.IsDelete == true) || (!IsDeletedIncident && armm.IsDelete != true)))
                                  .Select(armm => new IncidentPatientInvolved
                                  {
                                      PatientInvolvedId = armm.PatientInvolvedId,
                                      PatientId = armm.PatientId,
                                      IncidentId = armm.IncidentId,
                                      PatientName = armm.PatientName,
                                      RowNo = armm.RowNo,
                                      Age = armm.Age,
                                      Gender = armm.Gender,
                                      DepartmentId = armm.DepartmentId,
                                      RoomNo = armm.RoomNo,
                                      PhysicianUserId = armm.PhysicianUserId,
                                      Diagnosis = armm.Diagnosis,
                                      VisitId = armm.VisitId,
                                      IsPhysicianNotified = armm.IsPhysicianNotified,
                                      NotifiedPhysicianUserId = armm.NotifiedPhysicianUserId
                                  }).ToList();
                    }

                    var reportIncidentAttachment = _context.ReportIncidentAttachment
                                      .Where(armm => armm.IncidentId == IncidentId && armm.IsDelete == false && ((IsDeletedIncident && armm.IsDelete == true) || (!IsDeletedIncident && armm.IsDelete != true)))
                                      .Select(armm => new ReportIncidentAttachment
                                      {
                                          AutogenFileName = armm.AutogenFileName,
                                          OriginalFileName = armm.OriginalFileName,
                                          AutogenFilePath = armm.AutogenFilePath,
                                          RowNo = armm.RowNo,
                                          IncidentId = armm.IncidentId
                                      }).ToList();

                    // Assign all data to the view model
                    incidentDetailView.incidentActionTaken = immediateActionTaken;
                    incidentDetailView.incidentPatientInvolved = incidentPatientInvolved;
                    incidentDetailView.incidentStaffInvolved = incidentStaffInvolved;
                    incidentDetailView.incidentVisitorInvolved = incidentVisitorInvolved;
                    incidentDetailView.incidentRelativeInvolved = incidentRelativeInvolved;
                    incidentDetailView.incidentOutStaffInvolved = incidentOutStaffInvolved;
                    incidentDetailView.incidentOthersInvolved = incidentOthersInvolved;
                    incidentDetailView.incidentWitnessedBy = incidentWitnessedBy;
                    incidentDetailView.incidentAdditionalNotifyStaff = incidentAdditionalNotifyStaff;
                    incidentDetailView.reportIncidentAttachment = reportIncidentAttachment;

                    return incidentDetailView;
                }
            }
            catch (Exception ex)
            {
                // Log error and rethrow if necessary
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetIncidentById - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);
                throw;
            }
        }

        public async Task<IncidentApprovalView> GetIncidentApprovalCompletedById(long IncidentId, long LoginUserId, int ModuleId, int MenuId,bool IsDeletedIncident)
        {
            try
            {
                var incidentApprovalView = new IncidentApprovalView();

                // Fetching incident approval data
                var incidentApprovalData = await(
                    from a in _context.IncidentApproval
                    join b in _context.IncidentDetail on a.IncidentDetailId equals b.IncidentDetailId
                    join c in _context.IncidentType on a.IncidentTypeId equals c.IncidentTypeId
                    join d in _context.DepartmentMaster on a.DepartmentId equals d.DepartmentId
                    join e in _context.UserMaster on a.ApproverUserId equals e.UserId
                    join f in _context.DepartmentMaster on e.DepartmentId equals f.DepartmentId
                    join g in _context.ReportIncident on a.IncidentId equals g.IncidentId
                    where !a.IsDelete && a.IncidentId == IncidentId && ((IsDeletedIncident && a.IsDelete == true) || (!IsDeletedIncident && a.IsDelete != true))
                    select new IncidentApproval
                    {
                        IncidentMainCategory = a.MainCategory,
                        IncidentDetail = b.IncidentDetail,
                        IncidentTypeName = c.IncidentTypeName,
                        ClinicalType = a.ClinicalType,
                        DepartmentName = d.DepartmentName,
                        LocationDetials = a.LocationDetials,
                        IncidentHarmLevel = a.IncidentHarmLevel,
                        AdditionalStaffNotify = a.AdditionalStaffNotify,
                        ApproverStatus = a.ApproverStatus,
                        ApprovedBy = e.UserName,
                        ApprovalDate = ((DateTime)a.ApprovalDate).Date,
                        ApprovalTime = ((DateTime)a.ApprovalDate).TimeOfDay,
                        ApproverDepartment = f.DepartmentName,
                        IncidentNo = g.IncidentNo
                    }
                ).FirstOrDefaultAsync();

                // Fetching assigned investigators data
                var incidentAssignedInvestigators = await(
                    from a in _context.IncidentApprovalInvestigators
                    join b in _context.UserMaster on a.UserId equals b.UserId
                    join c in _context.DepartmentMaster on b.DepartmentId equals c.DepartmentId
                    join d in _context.DesignationMaster on b.DesignationId equals d.DesignationId
                    where !a.IsDelete && ((IsDeletedIncident && a.IsDelete == true) || (!IsDeletedIncident && a.IsDelete != true))
                    select new IncidentApprovalInvestigators
                    {
                        UserName = b.UserName,
                        DepartmentName = c.DepartmentName,
                        DesignationName = d.DesignationName,
                        AssignedBy = b.UserName
                    }
                ).ToListAsync();

                incidentApprovalView.incidentApproval = incidentApprovalData;
                incidentApprovalView.incidentApprovalInvestigators = incidentAssignedInvestigators;

                return incidentApprovalView;
            }
            catch (Exception ex)
            {
                // Log the error and rethrow if necessary
                await _errorLogService.LogErrorAsync(
                    ModuleId,
                    MenuId,
                    "GetIncidentApprovalById - Repository",
                    ex.Message,
                    ex.StackTrace,
                    (int)LoginUserId
                );
                throw;
            }
        }

        public async Task<IncidentDetailView> GetIncidentInvestigationrejectedById(long IncidentId, long LoginUserId, int ModuleId, int MenuId,bool IsDeletedIncident)
        {
            try
            {
                var incidentDetailView = new IncidentDetailView();
                string connectionString = _configuration.GetConnectionString("DefaultConnection");
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Create the command to execute the stored procedure
                    using (var command = new SqlCommand("GetIncidentDetails", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        // Add the parameter for IncidentId
                        command.Parameters.Add(new SqlParameter("@IncidentId", SqlDbType.Int) { Value = IncidentId });

                        // Execute the query
                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read()) // Only read one row (assuming there should be only one row for IncidentId)
                            {
                                var reportincidentDetail = new ReportIncident
                                {
                                    FacilityName = reader["FacilityName"] as string,
                                    IncidentNo = reader["IncidentNo"] as string,
                                    Anonymous = reader["Anonymous"] as string,
                                    IncidentDate = Convert.ToDateTime(reader["IncidentDate"]),
                                    IncidentDay = reader["IncidentDay"] as string,
                                    IncidentTime = reader["IncidentTime"] as string,
                                    ReportDate = Convert.ToDateTime(reader["ReportDate"]),
                                    ReportDay = reader["ReportDay"] as string,
                                    ReportTime = reader["ReportTime"] as string,
                                    ReportingEmployeeId = reader["ReportingEmployeeId"] as string,
                                    ReportingEmployeeName = reader["ReportingEmployeeName"] as string,
                                    DepartmentName = reader["DepartmentName"] as string,
                                    IncidentTypeName = reader["IncidentTypeName"] as string,
                                    ClinicalType = reader["ClinicalType"] as string,
                                    MainCategory = reader["MainCategory"] as string,
                                    IncidentDetail = reader["IncidentDetail"] as string,
                                    BriefDescriptionOfIncident = reader["BriefDescriptionOfIncident"] as string,
                                    LocationDetails = reader["LocationDetails"] as string,
                                    IncidentHarmLevel = reader["IncidentHarmLevel"] as string,
                                    AdditionalStaffNotify = reader["AdditionalStaffNotify"] as string,
                                    DesignationName = reader["DesignationName"] as string,
                                    StaffInvolved = reader["StaffInvolved"] != DBNull.Value && Convert.ToBoolean(reader["StaffInvolved"]),
                                    PatientInvolved = reader["PatientInvolved"] != DBNull.Value && Convert.ToBoolean(reader["PatientInvolved"]),
                                    VisitorInvolved = reader["VisitorInvolved"] != DBNull.Value && Convert.ToBoolean(reader["VisitorInvolved"]),
                                    CompanionInvolved = reader["CompanionInvolved"] != DBNull.Value && Convert.ToBoolean(reader["CompanionInvolved"]),
                                    OutSourcedStaffInvolved = reader["OutSourcedStaffInvolved"] != DBNull.Value && Convert.ToBoolean(reader["OutSourcedStaffInvolved"]),
                                    OthersInvolved = reader["OthersInvolved"] != DBNull.Value && Convert.ToBoolean(reader["OthersInvolved"]),
                                    IsWitnessedBy = reader["IsWitnessedBy"] != DBNull.Value && Convert.ToBoolean(reader["IsWitnessedBy"]),
                                    IsSentinel = reader["IsSentinel"] != DBNull.Value && Convert.ToBoolean(reader["IsSentinel"]),
                                    MedicationBrandNameInvolvedIfApplicable = reader["MedicationBrandNameInvolvedIfApplicable"] as string,
                                    MedicationGenricNameInvolvedIfApplicable = reader["MedicationGenricNameInvolvedIfApplicable"] as string,
                                    MedicationRoute = reader["MedicationRoute"] as string,
                                    MedicationDose = reader["MedicationDose"] as string,
                                    MedicationForm = reader["MedicationForm"] as string,
                                    ReactionCode = reader["ReactionCode"] as string,
                                    ReactionName = reader["ReactionName"] as string,
                                    MedicationInvolvedGeneric = reader["MedicationInvolvedGeneric"] as string,
                                    MedicationInvolvedBrand = reader["MedicationInvolvedBrand"] as string,
                                    ConsentSinged = reader["ConsentSinged"] as string,
                                    AffectedCategoryId = reader["AffectedCategoryId"] != DBNull.Value ? Convert.ToInt32(reader["AffectedCategoryId"]) : (int?)null
                                };

                                // Assign the result to the view model
                                incidentDetailView.reportIncident = reportincidentDetail;
                            }
                        }
                    }

                    // Initializing lists
                    var immediateActionTaken = new List<IncidentActionTaken>();
                    var incidentStaffInvolved = new List<IncidentStaffInvolved>();
                    var incidentPatientInvolved = new List<IncidentPatientInvolved>();
                    var incidentVisitorInvolved = new List<IncidentVisitorInvolved>();
                    var incidentRelativeInvolved = new List<IncidentRelativeInvolved>();
                    var incidentOutStaffInvolved = new List<IncidentOutStaffInvolved>();
                    var incidentOthersInvolved = new List<IncidentOthersInvolved>();
                    var incidentWitnessedBy = new List<IncidentWitnessedBy>();
                    var incidentAdditionalNotifyStaff = new List<IncidentAdditionalNotifyStaff>();

                    // Fetch other details if conditions are true
                    if (incidentDetailView.reportIncident.IsActionTakenTable == true)
                    {
                        immediateActionTaken = (from a in _context.IncidentActionTaken
                                                join b in _context.UserMaster on a.ResponsibleStaffId equals b.UserId
                                                join c in _context.DepartmentMaster on b.DepartmentId equals c.DepartmentId
                                                join d in _context.DesignationMaster on b.DesignationId equals d.DesignationId
                                                where a.IncidentId == IncidentId && a.IsDelete == false && ((IsDeletedIncident && a.IsDelete == true) || (!IsDeletedIncident && a.IsDelete != true))
                                                select new IncidentActionTaken
                                                {
                                                    ImmediateActionId = a.ImmediateActionId,
                                                    RowNo = a.RowNo,
                                                    IncidentId = a.IncidentId,
                                                    ResponsibleStaffId = a.ResponsibleStaffId,
                                                    ResponsibleStaffName = b.UserName,
                                                    DepartmentName = c.DepartmentName,
                                                    DesignationName = d.DesignationName,
                                                    ImmediateActionTaken = a.ImmediateActionTaken
                                                }).ToList();
                    }

                    if (incidentDetailView.reportIncident.StaffInvolved == true)
                    {
                        incidentStaffInvolved = (from a in _context.IncidentStaffInvolved
                                                 join b in _context.UserMaster on a.StaffId equals b.UserId
                                                 join c in _context.DepartmentMaster on b.DepartmentId equals c.DepartmentId
                                                 join d in _context.DesignationMaster on b.DesignationId equals d.DesignationId
                                                 join e in _context.StaffCategory on b.StaffCategoryId equals e.StaffCategoryId
                                                 where a.IncidentId == IncidentId && a.IsDelete == false && ((IsDeletedIncident && a.IsDelete == true) || (!IsDeletedIncident && a.IsDelete != true))
                                                 select new IncidentStaffInvolved
                                                 {
                                                     StaffInvolvedId = a.StaffInvolvedId,
                                                     StaffId = a.StaffId,
                                                     IncidentId = a.IncidentId,
                                                     StaffName = b.UserName,
                                                     DepartmentName = c.DepartmentName,
                                                     DesignationName = d.DesignationName,
                                                     StaffCategoryName = e.StaffCategoryName
                                                 }).ToList();
                    }

                    if (incidentDetailView.reportIncident.PatientInvolved == true)
                    {
                        incidentPatientInvolved = _context.IncidentPatientInvolved
                                  .Where(armm => armm.IncidentId == IncidentId && armm.IsDelete == false && ((IsDeletedIncident && armm.IsDelete == true) || (!IsDeletedIncident && armm.IsDelete != true))) 
                                  .Select(armm => new IncidentPatientInvolved
                                  {
                                      PatientInvolvedId = armm.PatientInvolvedId,
                                      PatientId = armm.PatientId,
                                      IncidentId = armm.IncidentId,
                                      PatientName = armm.PatientName,
                                      RowNo = armm.RowNo,
                                      Age = armm.Age,
                                      Gender = armm.Gender,
                                      DepartmentId = armm.DepartmentId,
                                      RoomNo = armm.RoomNo,
                                      PhysicianUserId = armm.PhysicianUserId,
                                      Diagnosis = armm.Diagnosis,
                                      VisitId = armm.VisitId,
                                      IsPhysicianNotified = armm.IsPhysicianNotified,
                                      NotifiedPhysicianUserId = armm.NotifiedPhysicianUserId
                                  }).ToList();
                    }

                    var reportIncidentAttachment = _context.ReportIncidentAttachment
                                      .Where(armm => armm.IncidentId == IncidentId && armm.IsDelete == false && ((IsDeletedIncident && armm.IsDelete == true) || (!IsDeletedIncident && armm.IsDelete != true)))
                                      .Select(armm => new ReportIncidentAttachment
                                      {
                                          AutogenFileName = armm.AutogenFileName,
                                          OriginalFileName = armm.OriginalFileName,
                                          AutogenFilePath = armm.AutogenFilePath,
                                          RowNo = armm.RowNo,
                                          IncidentId = armm.IncidentId
                                      }).ToList();

                    // Assign all data to the view model
                    incidentDetailView.incidentActionTaken = immediateActionTaken;
                    incidentDetailView.incidentPatientInvolved = incidentPatientInvolved;
                    incidentDetailView.incidentStaffInvolved = incidentStaffInvolved;
                    incidentDetailView.incidentVisitorInvolved = incidentVisitorInvolved;
                    incidentDetailView.incidentRelativeInvolved = incidentRelativeInvolved;
                    incidentDetailView.incidentOutStaffInvolved = incidentOutStaffInvolved;
                    incidentDetailView.incidentOthersInvolved = incidentOthersInvolved;
                    incidentDetailView.incidentWitnessedBy = incidentWitnessedBy;
                    incidentDetailView.incidentAdditionalNotifyStaff = incidentAdditionalNotifyStaff;
                    incidentDetailView.reportIncidentAttachment = reportIncidentAttachment;

                    return incidentDetailView;
                }
            }
            catch (Exception ex)
            {
                // Log error and rethrow if necessary
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetIncidentById - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);
                throw;
            }
        }

        public async  Task<IncidentApprovalView> GetIncidentApprovalrejectedById(long IncidentId, long LoginUserId, int ModuleId, int MenuId,bool IsDeletedIncident)
        {
            try
            {
                var incidentApprovalView = new IncidentApprovalView();

                // Fetching incident approval data
                var incidentApprovalData = await(
                    from a in _context.IncidentApproval
                    join b in _context.IncidentDetail on a.IncidentDetailId equals b.IncidentDetailId
                    join c in _context.IncidentType on a.IncidentTypeId equals c.IncidentTypeId
                    join d in _context.DepartmentMaster on a.DepartmentId equals d.DepartmentId
                    join e in _context.UserMaster on a.ApproverUserId equals e.UserId
                    join f in _context.DepartmentMaster on e.DepartmentId equals f.DepartmentId
                    join g in _context.ReportIncident on a.IncidentId equals g.IncidentId
                    where !a.IsDelete && a.IncidentId == IncidentId && ((IsDeletedIncident && a.IsDelete == true) || (!IsDeletedIncident && a.IsDelete != true))
                    select new IncidentApproval
                    {
                        IncidentMainCategory = a.MainCategory,
                        IncidentDetail = b.IncidentDetail,
                        IncidentTypeName = c.IncidentTypeName,
                        ClinicalType = a.ClinicalType,
                        DepartmentName = d.DepartmentName,
                        LocationDetials = a.LocationDetials,
                        IncidentHarmLevel = a.IncidentHarmLevel,
                        AdditionalStaffNotify = a.AdditionalStaffNotify,
                        ApproverStatus = a.ApproverStatus,
                        ApprovedBy = e.UserName,
                        ApprovalDate = ((DateTime)a.ApprovalDate).Date,
                        ApprovalTime = ((DateTime)a.ApprovalDate).TimeOfDay,
                        ApproverDepartment = f.DepartmentName,
                        IncidentNo = g.IncidentNo
                    }
                ).FirstOrDefaultAsync();

                // Fetching assigned investigators data
                var incidentAssignedInvestigators = await(
                    from a in _context.IncidentApprovalInvestigators
                    join b in _context.UserMaster on a.UserId equals b.UserId
                    join c in _context.DepartmentMaster on b.DepartmentId equals c.DepartmentId
                    join d in _context.DesignationMaster on b.DesignationId equals d.DesignationId
                    where !a.IsDelete && ((IsDeletedIncident && a.IsDelete == true) || (!IsDeletedIncident && a.IsDelete != true))
                    select new IncidentApprovalInvestigators
                    {
                        UserName = b.UserName,
                        DepartmentName = c.DepartmentName,
                        DesignationName = d.DesignationName,
                        AssignedBy = b.UserName
                    }
                ).ToListAsync();

                incidentApprovalView.incidentApproval = incidentApprovalData;
                incidentApprovalView.incidentApprovalInvestigators = incidentAssignedInvestigators;

                return incidentApprovalView;
            }
            catch (Exception ex)
            {
                // Log the error and rethrow if necessary
                await _errorLogService.LogErrorAsync(
                    ModuleId,
                    MenuId,
                    "GetIncidentApprovalById - Repository",
                    ex.Message,
                    ex.StackTrace,
                    (int)LoginUserId
                );
                throw;
            }
        }

        public async Task<List<RejectionData>> GetincidentInvestigationRejectionHistoryById(long IncidentId, long LoginUserId, int ModuleId, int MenuId,bool IsDeletedIncident)
        {
            try
            {
                // Fetching data using async LINQ query
                var investigationRejection = await (from a in _context.IncidentInvestigationApproval
                                                    join b in _context.UserMaster
                                                    on a.ModifiedBy equals b.UserId
                                                    join c in _context.ReportIncident
                                                    on a.IncidentId equals c.IncidentId
                                                    where a.IncidentId == IncidentId && ((IsDeletedIncident && a.IsDelete == true) || (!IsDeletedIncident && a.IsDelete != true))
                                                    select new RejectionData
                                                    {
                                                        IncidentNo=c.IncidentNo,
                                                        RejectedBy = b.UserName,
                                                        RejectedDate = a.ModifiedDate,
                                                        Remarks = a.ApproverRemarks
                                                    }).ToListAsync();

                // Returning the list of results
                return investigationRejection;
            }
            catch (Exception ex)
            {
                // Log the error and rethrow
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetIncidentInvestigationRejectionHistoryById - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);
                throw;
            }
        }

        public async Task<List<AssignedInvestigatorList>> GetInvestigationHistory(long IncidentApprovalId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                var query = _context.IncidentApprovalInvestigators.AsQueryable();

                var resultQuery = from F in query
                                  join AD in _context.UserMaster on F.UserId equals AD.UserId
                                  join D in _context.DepartmentMaster on AD.DepartmentId equals D.DepartmentId
                                  join DS in _context.DesignationMaster on AD.DesignationId equals DS.DesignationId
                                  join FC in _context.Facility on AD.DefaultFacilityId equals FC.FacilityId
                                  join C in _context.Company on FC.CompanyId equals C.CompanyId
                                  where F.IncidentApprovalId == IncidentApprovalId && F.IsDelete == false
                                  && _context.IncidentInvestigationMaster.Where(IA => IA.IsDelete == false &&
                                  IA.IncidentApprovalId == F.IncidentApprovalId && IA.ModifiedBy == null && IA.IsRejected == false && IA.InvestigatorId == F.UserId).Select(IA => IA.InvestigatorId).Contains(F.UserId)

                                  select new AssignedInvestigatorList
                                  {
                                      AssignedInvestigatorsId = F.AssignedInvestigatorsId,
                                      UserName = AD.UserName,
                                      Department = D.DepartmentName,
                                      Designation = DS.DesignationName,
                                      RowNo = F.RowNo,
                                      FacilityName = C.CompanyName + " - " + FC.FacilityName,
                                      FacilityId = (long)AD.DefaultFacilityId,
                                      Comments = F.Comments,
                                      UserId = F.UserId
                                  };

                var investigation = await resultQuery.ToListAsync();

                return investigation;
            }
            catch (Exception ex)
            {

                // Log the error and rethrow
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetInvestigationHistory - Repository", ex.Message, ex.StackTrace, LoginUserId);
                return null;
            }
        }
    }
}
