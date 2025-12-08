using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebAPI.Models.Common;
using WebAPI.Models.Incident;
using WebAPI.Services.Contracts.Common;
using System.Linq.Expressions;
using WebAPI.Respository.Contracts.Incident;
using WebAPI.Models.MainMaster;
using WebAPI.Helpers.Common;
using DocumentFormat.OpenXml.Bibliography;
using Org.BouncyCastle.Asn1.X509;
using WebAPI.Services.Implementation.Common;
using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Spreadsheet;
using System.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;
using WebAPI.Helpers.Common.Contracts;
using Microsoft.IdentityModel.Tokens;
using Elastic.Clients.Elasticsearch;

namespace WebAPI.Respository.Implementation.Incident
{
    public class IncidentInvestigationApprovalRepo : IIncidentInvestigationApprovalRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IEventLogService _eventLogService;
        private readonly IConfiguration _configuration;
        protected ISendNotification _sendNotification;
        protected IStoredProcedureHelper _storedProcedureHelper;

        public IncidentInvestigationApprovalRepo(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService, IConfiguration configuration, ISendNotification sendNotification, IStoredProcedureHelper storedProcedureHelper)
        {
            _context = context;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
            _configuration = configuration;
            _sendNotification = sendNotification;
            _storedProcedureHelper = storedProcedureHelper;
        }

        public async Task<object> PageLoadData(int ModuleId, int MenuId, long LoginUserId, int HeaderFacilityId)
        {
            try
            {
                var pending = _context.IncidentInvestigationApproval
                       .Where(i => i.ApproverStatus == "Pending" && i.FacilityId == HeaderFacilityId && i.IsDelete == false)
                       .Count();
                var completed = _context.IncidentInvestigationApproval
                       .Where(i => i.ApproverStatus == "Approved" && i.FacilityId == HeaderFacilityId && i.IsDelete == false)
                       .Count();
                var rejected = _context.IncidentInvestigationApproval
                       .Where(i => i.ApproverStatus == "Rejected" && i.FacilityId == HeaderFacilityId && i.IsDelete == false)
                       .Count();
                var lastweekrecord = _context.IncidentInvestigationApproval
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
                //Pending
                var incidentListPending = (from a in _context.ReportIncident
                                           join b in _context.IncidentInvestigationApproval
                                           on a.IncidentId equals b.IncidentId
                                           where a.IsDelete == false && b.ApproverStatus == "Pending"
                                           select new
                                           {
                                               a.IncidentId,
                                               a.IncidentNo
                                           })
                    .Distinct()
                    .ToList();
                //Completed
                var incidentListCompleted = (from a in _context.ReportIncident
                                             join b in _context.IncidentInvestigationApproval
                                             on a.IncidentId equals b.IncidentId
                                             where a.IsDelete == false && b.ApproverStatus == "Approved"
                                             select new
                                             {
                                                 a.IncidentId,
                                                 a.IncidentNo
                                             })
                    .Distinct()
                    .ToList();
                //Rejected
                var incidentListRejected = (from a in _context.ReportIncident
                                            join b in _context.IncidentInvestigationApproval
                                            on a.IncidentId equals b.IncidentId
                                            where a.IsDelete == false && b.ApproverStatus == "Rejected"
                                            select new
                                            {
                                                a.IncidentId,
                                                a.IncidentNo
                                            })
                    .Distinct()
                    .ToList();

                var incidentDetailsPending = (from a in _context.ReportIncident
                                              join b in _context.IncidentInvestigationApproval
                                              on a.IncidentId equals b.IncidentId
                                              where a.IsDelete == false && b.ApproverStatus == "Pending"
                                              select new
                                              {
                                                  a.IncidentDetailId,
                                                  a.IncidentDetail
                                              })
                       .Distinct()
                       .ToList();

                var incidentDetailsCompleted = (from a in _context.ReportIncident
                                                join b in _context.IncidentInvestigationApproval
                                                on a.IncidentId equals b.IncidentId
                                                where a.IsDelete == false && b.ApproverStatus == "Approved"
                                                select new
                                                {
                                                    a.IncidentDetailId,
                                                    a.IncidentDetail
                                                })
                       .Distinct()
                       .ToList();

                var incidentDetailsRejected = (from a in _context.ReportIncident
                                               join b in _context.IncidentInvestigationApproval
                                               on a.IncidentId equals b.IncidentId
                                               where a.IsDelete == false && b.ApproverStatus == "Rejected"
                                               select new
                                               {
                                                   a.IncidentDetailId,
                                                   a.IncidentDetail
                                               })
                      .Distinct()
                      .ToList();

                var investigatorListPending = (from a in _context.IncidentInvestigationApproval
                                               join b in _context.UserMaster
                                      on a.InvestigatorId equals b.UserId
                                               where a.IsDelete == false && a.ApproverStatus == "Pending"
                                               select new
                                               {
                                                   a.InvestigatorId,
                                                   b.UserName
                                               })
                        .Distinct()
                        .ToList();

                var investigatorListCompleted = (from a in _context.IncidentInvestigationApproval
                                                 join b in _context.UserMaster
                                        on a.InvestigatorId equals b.UserId
                                                 where a.IsDelete == false && a.ApproverStatus == "Approved"
                                                 select new
                                                 {
                                                     a.InvestigatorId,
                                                     b.UserName
                                                 })
                    .Distinct()
                    .ToList();

                var investigatorListRejected = (from a in _context.IncidentInvestigationApproval
                                                join b in _context.UserMaster
                                       on a.InvestigatorId equals b.UserId
                                                where a.IsDelete == false && a.ApproverStatus == "Rejected"
                                                select new
                                                {
                                                    a.InvestigatorId,
                                                    b.UserName
                                                })
                .Distinct()
                .ToList();

                var incidentDepartmentPending = (from a in _context.IncidentInvestigationApproval
                                                 join b in _context.UserMaster on a.InvestigatorId equals b.UserId
                                                 join c in _context.DepartmentMaster on b.DepartmentId equals c.DepartmentId
                                                 where a.IsDelete == false && a.ApproverStatus == "Pending"
                                                 select new
                                                 {
                                                     c.DepartmentId,
                                                     c.DepartmentName
                                                 })
               .Distinct()
               .ToList();

                var incidentDepartmentCompleted = (from a in _context.IncidentInvestigationApproval
                                                   join b in _context.UserMaster on a.InvestigatorId equals b.UserId
                                                   join c in _context.DepartmentMaster on b.DepartmentId equals c.DepartmentId
                                                   where a.IsDelete == false && a.ApproverStatus == "Approved"
                                                   select new
                                                   {
                                                       c.DepartmentId,
                                                       c.DepartmentName
                                                   })
               .Distinct()
               .ToList();

                var incidentDepartmentRejected = (from a in _context.IncidentInvestigationApproval
                                                  join b in _context.UserMaster on a.InvestigatorId equals b.UserId
                                                  join c in _context.DepartmentMaster on b.DepartmentId equals c.DepartmentId
                                                  where a.IsDelete == false && a.ApproverStatus == "Rejected"
                                                  select new
                                                  {
                                                      c.DepartmentId,
                                                      c.DepartmentName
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
                    incidentListCompleted = incidentListCompleted,
                    incidentListRejected = incidentListRejected,
                    incidentDetailsPending = incidentDetailsPending,
                    incidentDetailsCompleted = incidentDetailsCompleted,
                    incidentDetailsRejected = incidentDetailsRejected,
                    investigatorListPending = investigatorListPending,
                    investigatorListCompleted = investigatorListCompleted,
                    investigatorListRejected = investigatorListRejected,
                    incidentDepartmentPending = incidentDepartmentPending,
                    incidentDepartmentCompleted = incidentDepartmentCompleted,
                    incidentDepartmentRejected = incidentDepartmentRejected

                };

                //return Task.FromResult((object)response);
                return response;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "PageLoadData - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);
                throw;
            }
        }

        public async Task<PaginatedResponse<IncidentInvestigationApproval>> GetIncidentInvestigationApprovalPending(IncidentInvestigationApprovalListParams incidentInvestigationApprovalListParams)
        {
            try
            {

                var query = (from investigationApproval in _context.IncidentInvestigationApproval
                             join report in _context.ReportIncident
                             on investigationApproval.IncidentId equals report.IncidentId
                             select new { InvestigationApproval = investigationApproval, Report = report }).Distinct();


                query = query.Where(x => x.InvestigationApproval.IsDelete == false);


                if (!string.IsNullOrEmpty(incidentInvestigationApprovalListParams.FacilityId))
                {
                    var facilityIds = incidentInvestigationApprovalListParams.FacilityId
                                      .Split(',')
                                      .Select(id => int.Parse(id.Trim()))
                                      .ToList();

                    query = query.Where(x => facilityIds.Contains((int)x.InvestigationApproval.FacilityId));
                }
                else
                {
                    query = query.Where(x => x.InvestigationApproval.FacilityId == incidentInvestigationApprovalListParams.HeaderFacilityId);
                }

                if (incidentInvestigationApprovalListParams.IncidentFromDate.HasValue && incidentInvestigationApprovalListParams.IncidentToDate.HasValue)
                {
                    DateTime fromDate = incidentInvestigationApprovalListParams.IncidentFromDate.Value.Date;
                    DateTime toDate = incidentInvestigationApprovalListParams.IncidentToDate.Value.Date;

                    query = query.Where(x => x.Report.IncidentDateTime.Date >= fromDate
                                             && x.Report.IncidentDateTime.Date <= toDate);
                }

                if (incidentInvestigationApprovalListParams.IncidentFromDate.HasValue)
                {
                    DateTime fromDate = incidentInvestigationApprovalListParams.IncidentFromDate.Value.Date;


                    query = query.Where(x => x.Report.IncidentDateTime.Date >= fromDate);
                }

                if (incidentInvestigationApprovalListParams.IncidentToDate.HasValue)
                {
                    DateTime toDate = incidentInvestigationApprovalListParams.IncidentToDate.Value.Date;


                    query = query.Where(x => x.Report.IncidentDateTime.Date >= toDate);
                }

                if (incidentInvestigationApprovalListParams.IncidentId > 0)
                {
                    query = query.Where(x => x.InvestigationApproval.IncidentId == incidentInvestigationApprovalListParams.IncidentId);
                }

                if (incidentInvestigationApprovalListParams.IncidentDetailId > 0)
                {
                    query = query.Where(x => x.Report.IncidentDetailId == incidentInvestigationApprovalListParams.IncidentDetailId);
                }

                if (incidentInvestigationApprovalListParams.InvestigatorId > 0)
                {
                    query = query.Where(x => x.InvestigationApproval.InvestigatorId == incidentInvestigationApprovalListParams.InvestigatorId);
                }

                var resultQuery = from q in query
                                  join status in _context.IncidentStatus on q.Report.IncidentStatusId equals status.IncidentStatusId
                                  join UserMaster in _context.UserMaster on q.InvestigationApproval.InvestigatorId equals UserMaster.UserId
                                  join c in _context.IncidentApproval on q.InvestigationApproval.IncidentId equals c.IncidentId
                                  join Facility in _context.Facility on q.InvestigationApproval.FacilityId equals Facility.FacilityId
                                  join Company in _context.Company on Facility.CompanyId equals Company.CompanyId
                                  where q.InvestigationApproval.ApproverStatus == "Pending" && q.InvestigationApproval.IsDelete == false
                                  && c.IsRejected == false

                                  //var resultQuery = from A in _context.IncidentInvestigationApproval
                                  //                  join B in _context.ReportIncident on A.IncidentId equals B.IncidentId
                                  //                  join status in _context.IncidentStatus on B.IncidentStatusId equals status.IncidentStatusId
                                  //                  join UserMaster in _context.UserMaster on A.InvestigatorId equals UserMaster.UserId
                                  //                  join C in _context.IncidentApproval on B.IncidentId equals C.IncidentId
                                  //                  join D in _context.Facility on B.FacilityId equals D.FacilityId
                                  //                  join E in _context.Company on D.CompanyId equals E.CompanyId
                                  //                  where A.ApproverStatus == "Pending" && A.IsDelete == false && C.IsRejected == false

                                  select new IncidentInvestigationApproval
                                  {
                                      IncidentId = q.InvestigationApproval.IncidentId,
                                      IncidentDate = q.Report.IncidentDateTime,
                                      ReportedDate = q.Report.ReportingDateTime,
                                      RequestReceivedDate = q.Report.CreatedDate,
                                      IncidentNumber = q.Report.IncidentNo,
                                      IncidentDetail = q.Report.IncidentDetail,
                                      IncidentType = q.Report.IncidentType,
                                      DepartmentName = q.Report.DepartmentName,
                                      InvestigatorName = UserMaster.UserName,
                                      TATDays = (DateTime.Now - q.InvestigationApproval.CreatedDate).Days,
                                      TATCompliance = (DateTime.Now - q.InvestigationApproval.CreatedDate).Days < c.ClosureTATDays ? "Yes" : "No",
                                      IncidentStatus = status.DisplayName,
                                      FacilityName = $"{Company.CompanyName}-{Facility.FacilityName}",
                                      FacilityId = Facility.FacilityId
                                  };

                var totalRecords = await resultQuery.CountAsync();

                if (totalRecords == 0)
                {
                    return new PaginatedResponse<IncidentInvestigationApproval>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<IncidentInvestigationApproval>()
                    };
                }

                var totalPages = (int)Math.Ceiling(totalRecords / (double)incidentInvestigationApprovalListParams.PageSize);

                var paginatedRecords = await resultQuery
                    .Skip((incidentInvestigationApprovalListParams.PageIndex - 1) * incidentInvestigationApprovalListParams.PageSize)
                    .Take(incidentInvestigationApprovalListParams.PageSize)
                    .ToListAsync();

                return new PaginatedResponse<IncidentInvestigationApproval>
                {
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    Records = paginatedRecords
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(
                    incidentInvestigationApprovalListParams.ModuleId,
                    incidentInvestigationApprovalListParams.MenuId,
                    "GetIncidentInvestigationApprovalPending",
                    ex.Message,
                    ex.StackTrace,
                    incidentInvestigationApprovalListParams.LoginUserId);
                throw;
            }
        }

        public async Task<PaginatedResponse<IncidentInvestigationApproval>> GetIncidentInvestigationApprovalCompleted(IncidentInvestigationApprovalListParams incidentInvestigationApprovalListParams)
        {
            try
            {

                var query = (from investigationApproval in _context.IncidentInvestigationApproval
                             join report in _context.ReportIncident on investigationApproval.IncidentId equals report.IncidentId
                             join user in _context.UserMaster on report.CreatedBy equals user.UserId
                             select new { InvestigationApproval = investigationApproval, Report = report, User = user }).Distinct();


                query = query.Where(x => x.InvestigationApproval.IsDelete == false);


                if (!string.IsNullOrEmpty(incidentInvestigationApprovalListParams.FacilityId))
                {
                    var facilityIds = incidentInvestigationApprovalListParams.FacilityId
                                      .Split(',')
                                      .Select(id => int.Parse(id.Trim()))
                                      .ToList();

                    query = query.Where(x => facilityIds.Contains((int)x.InvestigationApproval.FacilityId));
                }
                else
                {
                    query = query.Where(x => x.InvestigationApproval.FacilityId == incidentInvestigationApprovalListParams.HeaderFacilityId);
                }

                if (incidentInvestigationApprovalListParams.IncidentFromDate.HasValue && incidentInvestigationApprovalListParams.IncidentToDate.HasValue)
                {
                    DateTime fromDate = incidentInvestigationApprovalListParams.IncidentFromDate.Value.Date;
                    DateTime toDate = incidentInvestigationApprovalListParams.IncidentToDate.Value.Date;

                    query = query.Where(x => x.Report.IncidentDateTime.Date >= fromDate
                                             && x.Report.IncidentDateTime.Date <= toDate);
                }

                if (incidentInvestigationApprovalListParams.IncidentFromDate.HasValue)
                {
                    DateTime fromDate = incidentInvestigationApprovalListParams.IncidentFromDate.Value.Date;


                    query = query.Where(x => x.Report.IncidentDateTime.Date >= fromDate);
                }

                if (incidentInvestigationApprovalListParams.IncidentToDate.HasValue)
                {
                    DateTime toDate = incidentInvestigationApprovalListParams.IncidentToDate.Value.Date;


                    query = query.Where(x => x.Report.IncidentDateTime.Date >= toDate);
                }

                if (incidentInvestigationApprovalListParams.IncidentId > 0)
                {
                    query = query.Where(x => x.InvestigationApproval.IncidentId == incidentInvestigationApprovalListParams.IncidentId);
                }

                if (incidentInvestigationApprovalListParams.IncidentDetailId > 0)
                {
                    query = query.Where(x => x.Report.IncidentDetailId == incidentInvestigationApprovalListParams.IncidentDetailId);
                }

                if (incidentInvestigationApprovalListParams.InvestigatorId > 0)
                {
                    query = query.Where(x => x.InvestigationApproval.InvestigatorId == incidentInvestigationApprovalListParams.InvestigatorId);
                }

                if (incidentInvestigationApprovalListParams.DepartmentId > 0)
                {
                    query = query.Where(x => x.Report.DepartmentId == incidentInvestigationApprovalListParams.DepartmentId);
                }

                if (incidentInvestigationApprovalListParams.ModifiedDate.HasValue)
                {
                    query = query.Where(x => x.InvestigationApproval.ModifiedDate >= incidentInvestigationApprovalListParams.ModifiedDate);
                }

                var resultQuery = from q in query
                                  join status in _context.IncidentStatus on q.Report.IncidentStatusId equals status.IncidentStatusId
                                  join UserMaster in _context.UserMaster on q.InvestigationApproval.InvestigatorId equals UserMaster.UserId
                                  join c in _context.IncidentApproval on q.InvestigationApproval.IncidentId equals c.IncidentId
                                  join Facility in _context.Facility on c.FacilityId equals Facility.FacilityId
                                  join Company in _context.Company on Facility.CompanyId equals Company.CompanyId
                                  where q.InvestigationApproval.ApproverStatus == "Approved" || q.InvestigationApproval.ApproverStatus == "Rejected"
                                  && q.InvestigationApproval.IsDelete == false && c.IsRejected == false

                                  //from A in _context.IncidentInvestigationApproval
                                  //join B in _context.ReportIncident on A.IncidentId equals B.IncidentId
                                  //join UserMaster in _context.UserMaster on A.InvestigatorId equals UserMaster.UserId
                                  //join C in _context.IncidentApproval on B.IncidentId equals C.IncidentId
                                  //join D in _context.Facility on B.FacilityId equals D.FacilityId
                                  //join E in _context.Company on D.CompanyId equals E.CompanyId
                                  //where A.ApproverStatus == "Approved" || A.ApproverStatus == "Rejected" 
                                  //&& A.IsDelete == false && C.IsRejected == false

                                  select new IncidentInvestigationApproval
                                  {
                                      IncidentId = q.InvestigationApproval.IncidentId,
                                      IncidentDate = q.Report.IncidentDateTime,
                                      ReportedDate = q.Report.ReportingDateTime,
                                      RequestReceivedDate = q.Report.CreatedDate,
                                      IncidentNumber = q.Report.IncidentNo,
                                      IncidentDetail = q.Report.IncidentDetail,
                                      IncidentType = q.Report.IncidentType,
                                      DepartmentName = q.Report.DepartmentName,
                                      InvestigatorName = UserMaster.UserName,
                                      SubmittedBy = UserMaster.UserName,
                                      SubmittedDate = q.InvestigationApproval.CreatedDate,
                                      InvestigationApprovedDate = q.InvestigationApproval.InvestigationApprovedDate,
                                      TATDays = (q.InvestigationApproval.InvestigationApprovedDate - q.InvestigationApproval.CreatedDate).Days,
                                      TATCompliance = (q.InvestigationApproval.InvestigationApprovedDate - q.InvestigationApproval.CreatedDate).Days < c.ClosureTATDays ? "Yes" : "No",
                                      ApproverStatus = q.InvestigationApproval.ApproverStatus,
                                      FacilityName = $"{Company.CompanyName}-{Facility.FacilityName}",
                                      FacilityId = Facility.FacilityId
                                  };

                var totalRecords = await resultQuery.CountAsync();

                if (totalRecords == 0)
                {
                    return new PaginatedResponse<IncidentInvestigationApproval>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<IncidentInvestigationApproval>()
                    };
                }

                var totalPages = (int)Math.Ceiling(totalRecords / (double)incidentInvestigationApprovalListParams.PageSize);

                var paginatedRecords = await resultQuery
                    .Skip((incidentInvestigationApprovalListParams.PageIndex - 1) * incidentInvestigationApprovalListParams.PageSize)
                    .Take(incidentInvestigationApprovalListParams.PageSize)
                    .ToListAsync();

                return new PaginatedResponse<IncidentInvestigationApproval>
                {
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    Records = paginatedRecords
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(
                    incidentInvestigationApprovalListParams.ModuleId,
                    incidentInvestigationApprovalListParams.MenuId,
                    "GetIncidentInvestigationApprovalCompleted",
                    ex.Message,
                    ex.StackTrace,
                    incidentInvestigationApprovalListParams.LoginUserId);
                throw;
            }
        }

        public async Task<IncidentDetailView> GetIncidentDetailsById(long IncidentId, long LoginUserId, int ModuleId, int MenuId)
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
                                                where a.IncidentId == IncidentId && a.IsDelete == false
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
                                                 where a.IncidentId == IncidentId && a.IsDelete == false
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
                                  .Where(armm => armm.IncidentId == IncidentId && armm.IsDelete == false)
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
                                      .Where(armm => armm.IncidentId == IncidentId && armm.IsDelete == false)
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

        public async Task<IncidentApprovalView> GetIncidentApprovalDetailsById(long IncidentId, long LoginUserId, int ModuleId, int MenuId)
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

        public async Task<IncidentInvestigationView> GetIncidentInvestigationDetailsById(long IncidentId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                var investigation = await (from a in _context.IncidentInvestigationMaster
                                           join b in _context.UserMaster on a.InvestigatorId equals b.UserId
                                           join c in _context.DepartmentMaster on b.DepartmentId equals c.DepartmentId
                                           join d in _context.DesignationMaster on b.DesignationId equals d.DesignationId
                                           join e in _context.IncidentInvestigationApproval on a.IncidentInvestigationId equals e.IncidentInvestigationId
                                           join f in _context.ReportIncident on a.IncidentId equals f.IncidentId
                                           where a.IncidentId == IncidentId && a.IsDelete == false
                                           select new IncidentInvestigationApproval
                                           {
                                               IncidentNo = f.IncidentNo,
                                               ApproverRemarks = e.ApproverRemarks,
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
                                                where a.IncidentId == IncidentId && b.IsDelete == false
                                                select new InvestigationActionTaken
                                                {
                                                    TaskAssigned = b.AssignedTask,
                                                    Responsiblestaff = c.UserName,
                                                    DepartmentName = d.DepartmentName,
                                                    TargetDate = b.TargetDate
                                                }).ToListAsync();

                investigateEventSequence = await (from a in _context.IncidentInvestigationMaster
                                                  join b in _context.InvestigationEventSequence on a.IncidentInvestigationId equals b.IncidentInvestigationId
                                                  where a.IncidentId == IncidentId && b.IsDelete == false
                                                  select new InvestigationEventSequence
                                                  {
                                                      EventDate = b.EventDate.Date,
                                                      EventTime = b.EventDate.TimeOfDay,
                                                      Activity = b.Activity,
                                                      SequenceNo = b.SequenceNo
                                                  }).ToListAsync();
                investigationOpinion = await (from a in _context.IncidentOpinion
                                              join b in _context.UserMaster on a.OpinionUserId equals b.UserId
                                              join c in _context.DepartmentMaster on b.DepartmentId equals c.DepartmentId
                                              join d in _context.DesignationMaster on b.DesignationId equals d.DesignationId
                                              where a.IncidentId == IncidentId && a.IsDelete == false
                                              select new IncidentOpinion
                                              {
                                                  OpinionId = a.OpinionId,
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
                                                  where b.IsDelete == false && a.IncidentId == IncidentId
                                                  select new InvestigationAttachment
                                                  {
                                                      AutogenFileName = b.AutogenFileName,
                                                      OriginalFileName = b.OriginalFileName,
                                                      AutogenFilePath = b.AutogenFilePath,
                                                      RowNo = b.RowNo, // Assuming RowNo is a property in the table
                                                      IncidentId = a.IncidentId
                                                  }).ToListAsync();



                var getReportInvestigation = new IncidentInvestigationView();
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

        public async Task<IncidentInvestigationApproval> GetIncidentInvestigationApprovalDetailsById(long IncidentId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                // Query to fetch the incident investigation approval details
                var investigation = await (from a in _context.IncidentInvestigationApproval
                                           join b in _context.UserMaster on a.ModifiedBy equals b.UserId
                                           join c in _context.DepartmentMaster on b.DepartmentId equals c.DepartmentId
                                           join d in _context.DesignationMaster on b.DesignationId equals d.DesignationId
                                           where a.IncidentId == IncidentId && a.IsDelete == false
                                           select new IncidentInvestigationApproval
                                           {
                                               IncidentId = a.IncidentId,
                                               ApproverStatus = a.ApproverStatus,
                                               UserName = b.UserName,
                                               DepartmentName = c.DepartmentName,
                                               DesignationName = d.DesignationName,
                                               InvestigationApprovedDate = a.InvestigationApprovedDate,
                                               ApproverRemarks = a.ApproverRemarks
                                           }).FirstOrDefaultAsync();

                // If the result is null, return null or handle accordingly
                if (investigation == null)
                {
                    return null; // Or return a default value if necessary
                }

                return investigation; // Return the actual investigation details
            }
            catch (Exception ex)
            {
                // Log error and rethrow if necessary
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetIncidentInvestigationApprovalDetailsById - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);
                throw;
            }
        }

        public async Task<bool> UpdateIncidentInvestigationApprovalAsync(long incidentId, long loginUserId, int moduleId, int menuId, string approverStatus, string approverRemarks)
        {
            try
            {
                var result = 0;
                // Step 1: Check if IsAnyInvestigationComplete is false in the tbl_IM_CommonSetupSubMaster table
                var commonSetup = await _context.CommonSetupSubMaster
                .FirstOrDefaultAsync(c => c.CommonSetupId == 1);

                // Step 2: Update the ApproverStatus in the IncidentInvestigationApproval table
                var incidentInvestigationApproval = _context.IncidentInvestigationApproval
                    .Where(i => i.IncidentId == incidentId
                                && i.IsDelete == false
                                && i.ApproverStatus == "Pending"
                                )
                    .FirstOrDefault();

                if (incidentInvestigationApproval == null)
                {
                    return false;
                }

                incidentInvestigationApproval.ApproverStatus = approverStatus;
                incidentInvestigationApproval.ApproverRemarks = approverRemarks;
                incidentInvestigationApproval.ModifiedBy = loginUserId;
                incidentInvestigationApproval.ModifiedDate = DateTime.Now;
                incidentInvestigationApproval.ModuleId = moduleId;
                incidentInvestigationApproval.MenuId = menuId;
                incidentInvestigationApproval.LoginUserId = loginUserId;

                if (approverStatus == "Approved")
                {
                    incidentInvestigationApproval.InvestigationApprovalUserId = loginUserId;
                    incidentInvestigationApproval.InvestigationApprovedDate = DateTime.Now;

                    // Update the IncidentStatusId in the ReportIncident table to 7 (Approved)
                    var reportIncident = await _context.ReportIncident
                        .Where(r => r.IncidentId == incidentId)
                        .FirstOrDefaultAsync();

                    if (reportIncident != null)
                    {
                        reportIncident.IncidentStatusId = 7;  // Set IncidentStatusId to 7 (Approved)
                        _context.ReportIncident.Update(reportIncident);
                        _context.SaveChanges();
                    }
                }

               //// _context.IncidentInvestigationApproval.Update(incidentInvestigationApproval);

                // Step 3: If commonSetup is false, check if all related investigations are approved
                if (commonSetup != null && commonSetup.IsAnyInvestigationComplete == false)
                {
                    // Step 3.1: Get all investigations for the IncidentId from IncidentInvestigation table
                    var investigations = await _context.IncidentInvestigationMaster
                        .Where(i => i.IncidentId == incidentId)
                        .ToListAsync();

                    bool allInvestigationsApproved = true;

                    // Step 3.2: Check if all investigations are approved in IncidentInvestigationApproval
                    foreach (var investigation in investigations)
                    {
                        var investigationApproval = await _context.IncidentInvestigationApproval
                            .Where(i => i.IncidentInvestigationId == investigation.IncidentInvestigationId)
                            .FirstOrDefaultAsync();

                        if (investigationApproval == null || investigationApproval.ApproverStatus != "Approved")
                        {
                            allInvestigationsApproved = false;
                            break;  // Stop checking if any investigation is not approved
                        }
                    }

                    // Step 4: If all investigations are approved, insert into IncidentClosure table
                    if (allInvestigationsApproved)
                    {
                        //var incidentClosure = new IncidentClosure
                        //{
                        //    IncidentId = incidentId,
                        //    FacilityId = incidentInvestigationApproval.FacilityId,
                        //    IncidentReoccurence = "No",
                        //    IsRCARequired = false,
                        //    IsRCACompleted = false,
                        //    SkipRCA = false,
                        //    ClosureStatus = "Pending",
                        //    CreatedBy = loginUserId,
                        //    CreatedDate = DateTime.Now,
                        //    IsFillRCA = false,
                        //    IsAnyInvestigate = false
                        //};

                        var reportIncidentData = await (from A in _context.ReportIncident
                                                        join B in _context.IncidentApproval on A.IncidentId equals B.IncidentId
                                                        join C in _context.IncidentInvestigationMaster on new { B.IncidentId, B.IncidentApprovalId } equals new { C.IncidentId, C.IncidentApprovalId }
                                                        join D in _context.IncidentInvestigationApproval on new { C.IncidentId, C.IncidentInvestigationId } equals new { D.IncidentId, D.IncidentInvestigationId }
                                                        where D.IncidentId == incidentId
                                                        select new
                                                        {
                                                            A.IncidentId,
                                                            A.FacilityId,
                                                            D.InvestigationApprovalUserId,
                                                            A.IncidentTypeId,
                                                            A.IncidentType,
                                                            A.ClinicalType,
                                                            A.AffectedCategoryId,
                                                            A.AffectedCategory,
                                                            A.MainCategoryId,
                                                            A.MainCategory,
                                                            A.SubCategoryId,
                                                            A.SubCategory,
                                                            A.IncidentDetailId,
                                                            A.IncidentDetail,
                                                            B.DepartmentId,
                                                            A.DepartmentName,
                                                            B.IncidentHarmLevelId,
                                                            B.IncidentHarmLevel,
                                                            B.IncidentReoccurence,
                                                            B.IncidentClosureTATId,
                                                            B.ClosureTATDays,
                                                            B.LocationDetials,
                                                            D.ApproverStatus,
                                                            A.IsSentinel,
                                                            B.SLAPriority,
                                                            B.OthersName
                                                        }).FirstOrDefaultAsync();

                        //if (reportIncidentData == null)
                        //{
                        //    // Handle the case where no data was found (e.g., throw an exception or return early)
                        //    return;
                        //}

                        // Fetching the status ID for "Awaiting Closure"
                        var statusId = _context.IncidentStatus.Where(x => x.IncidentStatus == "Awaiting Closure").Select(x => x.IncidentStatusId).FirstOrDefault();

                        var websiteURL2 = await _context.Facility.Where(f => f.FacilityId == incidentInvestigationApproval.FacilityId)
                        .Select(f => f.WebsiteURL).FirstOrDefaultAsync();

                        // Fetching the ReportIncident to update
                        var reportIncident = await _context.ReportIncident.Where(x => x.IncidentId == reportIncidentData.IncidentId).FirstOrDefaultAsync();
                        if (reportIncident != null)
                        {
                            reportIncident.IncidentStatusId = statusId;
                        }

                        // Creating a new IncidentApproval
                        IncidentApproval incidentApproval = new IncidentApproval
                        {
                            IncidentId = reportIncidentData.IncidentId,
                            FacilityId = (long)reportIncidentData.FacilityId,
                            ApproverUserId = (long)reportIncidentData.InvestigationApprovalUserId,
                            ApprovalDate = DateTime.Now,
                            IncidentTypeId = reportIncidentData.IncidentTypeId,
                            IncidentType = reportIncidentData.IncidentType,
                            ClinicalType = reportIncidentData.ClinicalType,
                            AffectedCategoryId = reportIncidentData.AffectedCategoryId,
                            AffectedCategory = reportIncidentData.AffectedCategory,
                            MainCategoryId = reportIncidentData.MainCategoryId,
                            MainCategory = reportIncidentData.MainCategory,
                            SubCategoryId = reportIncidentData.SubCategoryId,
                            SubCategory = reportIncidentData.SubCategory,
                            IncidentDetailId = reportIncidentData.IncidentDetailId,
                            IncidentDetail = reportIncidentData.IncidentDetail,
                            DepartmentId = reportIncidentData.DepartmentId,
                            DepartmentName = reportIncidentData.DepartmentName,
                            IncidentHarmLevelId = reportIncidentData.IncidentHarmLevelId,
                            IncidentHarmLevel = reportIncidentData.IncidentHarmLevel,
                            IncidentReoccurence = reportIncidentData.IncidentReoccurence,
                            IncidentClosureTATId = reportIncidentData.IncidentClosureTATId,
                            ClosureTATDays = reportIncidentData.ClosureTATDays,
                            LocationDetials = reportIncidentData.LocationDetials,
                            ApproverStatus = reportIncidentData.ApproverStatus,
                            CreatedBy = loginUserId,
                            CreatedDate = DateTime.Now,
                            ModifiedBy = loginUserId,
                            ModifiedDate = DateTime.Now,
                            IsDelete = false,
                            IsSentinel = reportIncidentData.IsSentinel,
                            IsRejected = false,
                            SLAPriority = reportIncidentData.SLAPriority,
                            OthersName = reportIncidentData.OthersName,
                            LoginUserId = loginUserId,
                            ModuleId = moduleId,
                            MenuId = menuId
                        };

                        // Check for latest update flag and update ReportIncident if needed
                        bool isLatestUpdate = _context.CommonSetupSubMaster.Select(x => x.IsLatestValueUpdate).FirstOrDefault();
                        if (isLatestUpdate)
                        {
                            reportIncident.IncidentTypeId = incidentApproval.IncidentTypeId;
                            reportIncident.IncidentType = incidentApproval.IncidentType;
                            reportIncident.ClinicalType = incidentApproval.ClinicalType;
                            reportIncident.AffectedCategoryId = incidentApproval.AffectedCategoryId;
                            reportIncident.AffectedCategory = incidentApproval.AffectedCategory;
                            reportIncident.MainCategoryId = (int)incidentApproval.MainCategoryId;
                            reportIncident.MainCategory = incidentApproval.MainCategory;
                            reportIncident.SubCategoryId = (int)incidentApproval.SubCategoryId;
                            reportIncident.SubCategory = incidentApproval.SubCategory;
                            reportIncident.IncidentDetailId = (int)incidentApproval.IncidentDetailId;
                            reportIncident.IncidentDetail = incidentApproval.IncidentDetail;
                            reportIncident.OthersName = incidentApproval.OthersName;
                            reportIncident.IncidentHarmLevelId = incidentApproval.IncidentHarmLevelId;
                            reportIncident.IncidentHarmLevel = incidentApproval.IncidentHarmLevel;
                            reportIncident.IsSentinel = incidentApproval.IsSentinel;
                        }

                        // Creating a new IncidentClosure
                        IncidentClosure incidentClosure = new IncidentClosure
                        {
                            IncidentId = reportIncidentData.IncidentId,
                            FacilityId = (long)reportIncidentData.FacilityId,
                            IncidentTypeId = reportIncidentData.IncidentTypeId,
                            IncidentType = reportIncidentData.IncidentType,
                            ClinicalType = reportIncidentData.ClinicalType,
                            AffectedCategoryId = reportIncidentData.AffectedCategoryId,
                            AffectedCategory = reportIncidentData.AffectedCategory,
                            MainCategoryId = reportIncidentData.MainCategoryId,
                            MainCategory = reportIncidentData.MainCategory,
                            SubCategoryId = reportIncidentData.SubCategoryId,
                            SubCategory = reportIncidentData.SubCategory,
                            IncidentDetailId = reportIncidentData.IncidentDetailId,
                            IncidentDetail = reportIncidentData.IncidentDetail,
                            IncidentHarmLevelId = reportIncidentData.IncidentHarmLevelId,
                            IncidentHarmLevel = reportIncidentData.IncidentHarmLevel,
                            IncidentReoccurence = reportIncidentData.IncidentReoccurence,
                            IncidentClosureTATId = reportIncidentData.IncidentClosureTATId,
                            ClosureTATDays = reportIncidentData.ClosureTATDays,
                            ClosureStatus = "Pending",
                            CreatedBy = loginUserId,
                            CreatedDate = DateTime.Now,
                            IsDelete = false,
                            IsSentinel = (bool)reportIncidentData.IsSentinel,
                            IsFillRCA = false,
                            IsAnyInvestigate = false
                        };

                        // Save the changes to the database
                        _context.ReportIncident.Update(reportIncident);
                        _context.IncidentApproval.Add(incidentApproval);
                        _context.IncidentClosure.Add(incidentClosure);

                        result = await _context.SaveChangesAsync();
                        await IncidentClosureRequestMailTrigger(incidentApproval, reportIncident, websiteURL2);
                    }
                }
                else
                {
                    //Step 4: If IsAnyInvestigationComplete is true, insert directly into IncidentClosure table
                    //var incidentClosure = new IncidentClosure
                    //{
                    //    IncidentId = incidentId,
                    //    FacilityId = incidentInvestigationApproval.FacilityId,
                    //    IncidentReoccurence = "No",
                    //    IsRCARequired = false,
                    //    IsRCACompleted = false,
                    //    SkipRCA = false,
                    //    ClosureStatus = "Pending",
                    //    CreatedBy = loginUserId,
                    //    CreatedDate = DateTime.Now,
                    //    IsFillRCA = false,
                    //    IsAnyInvestigate = false
                    // };

                    //await _context.IncidentClosure.AddAsync(incidentClosure);

                    // Fetching necessary data directly from the database
                    var reportIncidentData1 = (from A in _context.ReportIncident
                                                    join B in _context.IncidentApproval on A.IncidentId equals B.IncidentId
                                                    join C in _context.IncidentInvestigationMaster on new { B.IncidentId, B.IncidentApprovalId } equals new { C.IncidentId, C.IncidentApprovalId }
                                                    join D in _context.IncidentInvestigationApproval on new { C.IncidentId, C.IncidentInvestigationId } equals new { D.IncidentId, D.IncidentInvestigationId }
                                                    where D.IncidentId == incidentId
                                                    select new
                                                    {
                                                        A.IncidentId,
                                                        A.FacilityId,
                                                        D.InvestigationApprovalUserId,
                                                        A.IncidentTypeId,
                                                        A.IncidentType,
                                                        A.ClinicalType,
                                                        A.AffectedCategoryId,
                                                        A.AffectedCategory,
                                                        A.MainCategoryId,
                                                        A.MainCategory,
                                                        A.SubCategoryId,
                                                        A.SubCategory,
                                                        A.IncidentDetailId,
                                                        A.IncidentDetail,
                                                        B.DepartmentId,
                                                        A.DepartmentName,
                                                        B.IncidentHarmLevelId,
                                                        B.IncidentHarmLevel,
                                                        B.IncidentReoccurence,
                                                        B.IncidentClosureTATId,
                                                        B.ClosureTATDays,
                                                        B.LocationDetials,
                                                        D.ApproverStatus,
                                                        A.IsSentinel,
                                                        B.SLAPriority,
                                                        B.OthersName
                                                    }).FirstOrDefault();

                    if (reportIncidentData1 == null)
                    {
                        // Handle the case where no data was found (e.g., throw an exception or return early)
                        return false;
                    }

                    // Fetching the status ID for "Awaiting Closure"
                    var statusId = _context.IncidentStatus.Where(x => x.IncidentStatus == "Awaiting Closure").Select(x => x.IncidentStatusId).FirstOrDefault();

                    var websiteURL2 = await _context.Facility.Where(f => f.FacilityId == incidentInvestigationApproval.FacilityId)
                   .Select(f => f.WebsiteURL).FirstOrDefaultAsync();

                    // Fetching the ReportIncident to update
                    var reportIncident = await _context.ReportIncident.Where(x => x.IncidentId == reportIncidentData1.IncidentId).FirstOrDefaultAsync();
                    if (reportIncident != null)
                    {
                        reportIncident.IncidentStatusId = statusId;
                    }

                    // Creating a new IncidentApproval
                    IncidentApproval incidentApproval = new IncidentApproval
                    {
                        IncidentId = reportIncidentData1.IncidentId,
                        FacilityId = (long)reportIncidentData1.FacilityId,
                        ApproverUserId = (long)reportIncidentData1.InvestigationApprovalUserId,
                        ApprovalDate = DateTime.Now,
                        IncidentTypeId = reportIncidentData1.IncidentTypeId,
                        IncidentType = reportIncidentData1.IncidentType,
                        ClinicalType = reportIncidentData1.ClinicalType,
                        AffectedCategoryId = reportIncidentData1.AffectedCategoryId,
                        AffectedCategory = reportIncidentData1.AffectedCategory,
                        MainCategoryId = reportIncidentData1.MainCategoryId,
                        MainCategory = reportIncidentData1.MainCategory,
                        SubCategoryId = reportIncidentData1.SubCategoryId,
                        SubCategory = reportIncidentData1.SubCategory,
                        IncidentDetailId = reportIncidentData1.IncidentDetailId,
                        IncidentDetail = reportIncidentData1.IncidentDetail,
                        DepartmentId = reportIncidentData1.DepartmentId,
                        DepartmentName = reportIncidentData1.DepartmentName,
                        IncidentHarmLevelId = reportIncidentData1.IncidentHarmLevelId,
                        IncidentHarmLevel = reportIncidentData1.IncidentHarmLevel,
                        IncidentReoccurence = reportIncidentData1.IncidentReoccurence,
                        IncidentClosureTATId = reportIncidentData1.IncidentClosureTATId,
                        ClosureTATDays = reportIncidentData1.ClosureTATDays,
                        LocationDetials = reportIncidentData1.LocationDetials,
                        ApproverStatus = reportIncidentData1.ApproverStatus,
                        CreatedBy = loginUserId,
                        CreatedDate = DateTime.Now,
                        ModifiedBy = loginUserId,
                        ModifiedDate = DateTime.Now,
                        IsDelete = false,
                        IsSentinel = reportIncidentData1.IsSentinel,
                        IsRejected = false,
                        SLAPriority = reportIncidentData1.SLAPriority,
                        OthersName = reportIncidentData1.OthersName,
                        LoginUserId = loginUserId,
                        ModuleId = moduleId,
                        MenuId = menuId
                    };

                    // Check for latest update flag and update ReportIncident if needed
                    bool isLatestUpdate = _context.CommonSetupSubMaster.Select(x => x.IsLatestValueUpdate).FirstOrDefault();
                    if (isLatestUpdate)
                    {
                        reportIncident.IncidentTypeId = incidentApproval.IncidentTypeId;
                        reportIncident.IncidentType = incidentApproval.IncidentType;
                        reportIncident.ClinicalType = incidentApproval.ClinicalType;
                        reportIncident.AffectedCategoryId = incidentApproval.AffectedCategoryId;
                        reportIncident.AffectedCategory = incidentApproval.AffectedCategory;
                        reportIncident.MainCategoryId = (int)incidentApproval.MainCategoryId;
                        reportIncident.MainCategory = incidentApproval.MainCategory;
                        reportIncident.SubCategoryId = (int)incidentApproval.SubCategoryId;
                        reportIncident.SubCategory = incidentApproval.SubCategory;
                        reportIncident.IncidentDetailId = (int)incidentApproval.IncidentDetailId;
                        reportIncident.IncidentDetail = incidentApproval.IncidentDetail;
                        reportIncident.OthersName = incidentApproval.OthersName;
                        reportIncident.IncidentHarmLevelId = incidentApproval.IncidentHarmLevelId;
                        reportIncident.IncidentHarmLevel = incidentApproval.IncidentHarmLevel;
                        reportIncident.IsSentinel = incidentApproval.IsSentinel;
                    }

                    // Creating a new IncidentClosure
                    IncidentClosure incidentClosure = new IncidentClosure
                    {
                        IncidentId = reportIncidentData1.IncidentId,
                        FacilityId = (long)reportIncidentData1.FacilityId,
                        IncidentTypeId = reportIncidentData1.IncidentTypeId,
                        IncidentType = reportIncidentData1.IncidentType,
                        ClinicalType = reportIncidentData1.ClinicalType,
                        AffectedCategoryId = reportIncidentData1.AffectedCategoryId,
                        AffectedCategory = reportIncidentData1.AffectedCategory,
                        MainCategoryId = reportIncidentData1.MainCategoryId,
                        MainCategory = reportIncidentData1.MainCategory,
                        SubCategoryId = reportIncidentData1.SubCategoryId,
                        SubCategory = reportIncidentData1.SubCategory,
                        IncidentDetailId = reportIncidentData1.IncidentDetailId,
                        IncidentDetail = reportIncidentData1.IncidentDetail,
                        IncidentHarmLevelId = reportIncidentData1.IncidentHarmLevelId,
                        IncidentHarmLevel = reportIncidentData1.IncidentHarmLevel,
                        IncidentReoccurence = reportIncidentData1.IncidentReoccurence,
                        IncidentClosureTATId = reportIncidentData1.IncidentClosureTATId,
                        ClosureTATDays = reportIncidentData1.ClosureTATDays,
                        ClosureStatus = "Pending",
                        CreatedBy = loginUserId,
                        CreatedDate = DateTime.Now,
                        IsDelete = false,
                        IsSentinel = (bool)reportIncidentData1.IsSentinel,
                        IsFillRCA = false,
                        IsAnyInvestigate = false
                    };

                    // Save the changes to the database
                   // _context.ReportIncident.Update(reportIncident);
                    _context.IncidentApproval.Add(incidentApproval);
                    _context.IncidentClosure.Add(incidentClosure);

                    result = await _context.SaveChangesAsync();
                    await IncidentClosureRequestMailTrigger(incidentApproval, reportIncident, websiteURL2);

                }

                 //await _context.SaveChangesAsync();

                // Send notifications or any other required actions here
                var incidentMailSupportingFields = new IncidentMailSupportingFields();
                var requiredData = await (from D in _context.DepartmentMaster
                                          join DE in _context.DesignationMaster on D.DepartmentId equals DE.DepartmentId
                                          join RI in _context.ReportIncident on DE.DesignationId equals RI.ReportingStaffDesignationId
                                          select new
                                          {
                                              D.DepartmentName,
                                              DE.DesignationName
                                          }).FirstOrDefaultAsync();
                if (requiredData != null)
                {
                    incidentMailSupportingFields.ReportingDepartmentName = requiredData.DepartmentName;
                    incidentMailSupportingFields.ReportingDesignationName = requiredData.DesignationName;
                }

                var websiteURL = await _context.Facility.Where(f => f.FacilityId == incidentInvestigationApproval.FacilityId)
                    .Select(f => f.WebsiteURL).FirstOrDefaultAsync();
                incidentMailSupportingFields.WebsiteURL = websiteURL;
                await _context.SaveChangesAsync();
                //await IncidentInvestigationApprovalApproveMailTrigger(incidentInvestigationApproval, incidentMailSupportingFields);
                //await IncidentClosureRequestMailTrigger(incidentInvestigationApproval, websiteURL);                

                return result > 0;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(
                    moduleId,
                    menuId,
                    "Service - UpdateIncidentInvestigationApproval",
                    ex.Message,
                    ex.StackTrace,
                    loginUserId
                );

                return false;
            }
        }

        public async Task<List<object>> DownloadInvestigationApprovalPending(IncidentInvestigationApprovalListParams incidentInvestigationApprovalListParams)
        {
            try
            {
                // Start building the base query
                var query = from investigation in _context.IncidentInvestigationApproval
                            join report in _context.ReportIncident
                            on investigation.IncidentId equals report.IncidentId
                            select new { Investigation = investigation, Report = report };

                // Apply initial filter for IsDelete
                query = query.Where(x => x.Investigation.IsDelete == false);

                // FacilityId filter
                if (!string.IsNullOrEmpty(incidentInvestigationApprovalListParams.FacilityId))
                {
                    var facilityIds = incidentInvestigationApprovalListParams.FacilityId
                                      .Split(',')
                                      .Select(id => int.Parse(id.Trim()))
                                      .ToList();

                    query = query.Where(x => facilityIds.Contains((int)x.Investigation.FacilityId));
                }
                else
                {
                    query = query.Where(x => x.Investigation.FacilityId == incidentInvestigationApprovalListParams.HeaderFacilityId);
                }

                if (incidentInvestigationApprovalListParams.IncidentFromDate.HasValue && incidentInvestigationApprovalListParams.IncidentToDate.HasValue)
                {
                    query = query.Where(x => x.Report.IncidentDateTime >= incidentInvestigationApprovalListParams.IncidentFromDate
                                             && x.Report.IncidentDateTime <= incidentInvestigationApprovalListParams.IncidentToDate);
                }
                // IncidentId filter
                if (incidentInvestigationApprovalListParams.IncidentId > 0)
                {
                    query = query.Where(x => x.Investigation.IncidentId == incidentInvestigationApprovalListParams.IncidentId);
                }

                if (incidentInvestigationApprovalListParams.IncidentDetailId > 0)
                {
                    query = query.Where(x => x.Report.IncidentDetailId == incidentInvestigationApprovalListParams.IncidentDetailId);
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
                                  on q.Investigation.InvestigatorId equals UserMaster.UserId
                                  where q.Investigation.ApproverStatus == "Pending" && q.Investigation.IsDelete == false

                                  select new IncidentInvestigationApproval
                                  {
                                      IncidentInvestigationId = q.Investigation.IncidentInvestigationId,
                                      FacilityName = Company.CompanyName + '-' + Facility.FacilityName,
                                      IncidentId = q.Investigation.IncidentId,
                                      FacilityId = q.Investigation.FacilityId,
                                      CreatedDate = q.Investigation.CreatedDate,
                                      InvestigatorId = q.Investigation.InvestigatorId,
                                      IncidentDate = q.Report.IncidentDateTime,
                                      ReportedDate = q.Report.ReportingDateTime,
                                      IncidentNumber = q.Report.IncidentNo,
                                      IncidentDetail = q.Report.IncidentDetail,
                                      IncidentType = q.Report.IncidentType,
                                      DepartmentName = q.Report.DepartmentName,
                                      InvestigatorName = UserMaster.UserName,
                                      IncidentStatus = status.DisplayName,
                                  };


                var resultList = await resultQuery.ToListAsync();

                var processedResults = resultList.Select((r, index) =>
                {
                    return new
                    {
                        SNo = index + 1,
                        Facility = r.FacilityName,
                        IncidentDate = r.IncidentDate,
                        ReportedDate = r.ReportedDate,
                        RequestReceivedDate = r.CreatedDate,
                        IncidentNumber = r.IncidentNumber,
                        IncidentDetails = r.IncidentDetail,
                        IncidentType = r.IncidentType,
                        IncidentDepartment = r.DepartmentName,
                        InvestigatorName = r.InvestigatorName
                    };
                }).ToList();


                return processedResults.Cast<object>().ToList();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentInvestigationApprovalListParams.ModuleId, incidentInvestigationApprovalListParams.MenuId, "GetQueryExecution - Repository", ex.Message, ex.StackTrace, incidentInvestigationApprovalListParams.LoginUserId);
                throw;
            }
        }

        public async Task<List<object>> DownloadInvestigationApprovalCompleted(IncidentInvestigationApprovalListParams incidentInvestigationApprovalListParams)
        {
            try
            {
                // Start building the base query
                var query = from investigation in _context.IncidentInvestigationApproval
                            join report in _context.ReportIncident
                            on investigation.IncidentId equals report.IncidentId
                            select new { Investigation = investigation, Report = report };

                // Apply initial filter for IsDelete
                query = query.Where(x => x.Investigation.IsDelete == false);

                // FacilityId filter
                if (!string.IsNullOrEmpty(incidentInvestigationApprovalListParams.FacilityId))
                {
                    var facilityIds = incidentInvestigationApprovalListParams.FacilityId
                                      .Split(',')
                                      .Select(id => int.Parse(id.Trim()))
                                      .ToList();

                    query = query.Where(x => facilityIds.Contains((int)x.Investigation.FacilityId));
                }
                else
                {
                    query = query.Where(x => x.Investigation.FacilityId == incidentInvestigationApprovalListParams.HeaderFacilityId);
                }

                if (incidentInvestigationApprovalListParams.IncidentFromDate.HasValue && incidentInvestigationApprovalListParams.IncidentToDate.HasValue)
                {
                    query = query.Where(x => x.Report.IncidentDateTime >= incidentInvestigationApprovalListParams.IncidentFromDate
                                             && x.Report.IncidentDateTime <= incidentInvestigationApprovalListParams.IncidentToDate);
                }
                // IncidentId filter
                if (incidentInvestigationApprovalListParams.IncidentId > 0)
                {
                    query = query.Where(x => x.Investigation.IncidentId == incidentInvestigationApprovalListParams.IncidentId);
                }

                if (incidentInvestigationApprovalListParams.IncidentDetailId > 0)
                {
                    query = query.Where(x => x.Report.IncidentDetailId == incidentInvestigationApprovalListParams.IncidentDetailId);
                }

                // Additional joins and result projection
                var resultQuery = from q in query
                                  join Facility in _context.Facility
                                  on q.Investigation.FacilityId equals Facility.FacilityId
                                  join Company in _context.Company
                                  on Facility.CompanyId equals Company.CompanyId
                                  join status in _context.IncidentStatus on q.Report.IncidentStatusId equals status.IncidentStatusId
                                  join UserMaster in _context.UserMaster on q.Investigation.InvestigatorId equals UserMaster.UserId
                                  //join UserMasters in _context.UserMaster on q.Investigation.InvestigatorId equals UserMasters.UserId
                                  where q.Investigation.ApproverStatus == "Approved" || q.Investigation.ApproverStatus == "Rejected"
                                  && q.Investigation.IsDelete == false

                                  select new IncidentInvestigationApproval
                                  {
                                      IncidentInvestigationId = q.Investigation.IncidentInvestigationId,
                                      FacilityName = Company.CompanyName + '-' + Facility.FacilityName,
                                      IncidentId = q.Investigation.IncidentId,
                                      FacilityId = q.Investigation.FacilityId,
                                      InvestigatorId = q.Investigation.InvestigatorId,
                                      IncidentDate = q.Report.IncidentDateTime,
                                      ReportedDate = q.Report.ReportingDateTime,
                                      IncidentNumber = q.Report.IncidentNo,
                                      IncidentDetail = q.Report.IncidentDetail,
                                      IncidentType = q.Report.IncidentType,
                                      DepartmentName = q.Report.DepartmentName,
                                      SubmittedBy = q.Investigation.SubmittedBy,
                                      SubmittedDate = q.Investigation.CreatedDate,
                                      IncidentStatus = status.DisplayName,
                                      InvestigatorName = UserMaster.UserName,
                                      ApproverStatus = q.Investigation.ApproverStatus
                                  };


                var resultList = await resultQuery.ToListAsync();

                var processedResults = resultList.Select((r, index) =>
                {
                    return new
                    {
                        SNo = index + 1,
                        Facility = r.FacilityName,
                        IncidentDate = r.IncidentDate,
                        ReportedDate = r.ReportedDate,
                        RequestReceivedDate = r.CreatedDate,
                        IncidentNumber = r.IncidentNumber,
                        IncidentDetails = r.IncidentDetail,
                        IncidentType = r.IncidentType,
                        IncidentDepartment = r.DepartmentName,
                        InvestigatorName = r.InvestigatorName,
                        SubmittedBy = r.InvestigatorName,
                        SubmittedDate = r.SubmittedDate,
                        InvestigationApprovalStatus = r.ApproverStatus
                    };
                }).ToList();


                return processedResults.Cast<object>().ToList();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentInvestigationApprovalListParams.ModuleId, incidentInvestigationApprovalListParams.MenuId, "IncidentInvestigationApproval - Repository", ex.Message, ex.StackTrace, incidentInvestigationApprovalListParams.LoginUserId);
                throw;
            }
        }

        private async Task IncidentInvestigationApprovalApproveMailTrigger(IncidentInvestigationApproval incidentInvestigationApproval, IncidentMailSupportingFields incidentMailSupportingFields)
        {
            try
            {
                // Passing MailTaskId 
                var MailTaskId = 11;
                var notificationTemplates = (dynamic)await _sendNotification.GetNotificationTemplateAsync(MailTaskId);
                var notificationDetails = await _sendNotification.GetNotificationMailRecipientsDetails(MailTaskId, (int)incidentInvestigationApproval.FacilityId, incidentInvestigationApproval.ModuleId, incidentInvestigationApproval.MenuId, incidentInvestigationApproval.LoginUserId);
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
                        { "@IncidentId", incidentInvestigationApproval.IncidentId },
                    };

                    var dataSet = await _storedProcedureHelper.ExecuteStoredProcedureAsync("[dbo].[GetSubmittedUser_IncidentInvestigationApproval]", parameters);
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
                    if (!incidentInvestigationApproval.MailId.IsNullOrEmpty())
                    {
                        toUserList.Add(new ToUserList
                        {
                            ToUserId = 0,
                            ToMailId = incidentInvestigationApproval.MailId
                        });
                    }
                    string ccMailIdString = string.Join(",", ccMailIds);

                    if (toUserList.Any() || ccMailIds.Any())
                    {
                        var existingTemplate = !string.IsNullOrEmpty(notificationTemplates.CustomTemplate) ? notificationTemplates.CustomTemplate : notificationTemplates.DefaultTemplate;

                        //Template relavant data fetch
                        var tableImmediateAction = "";
                        if (incidentInvestigationApproval.IsDelete == false && existingTemplate.Contains("{{Table-ImmediateAction}}"))
                        {
                            var actionTakenTable = await (from A in _context.IncidentActionTaken
                                                          join U in _context.UserMaster on A.ResponsibleStaffId equals U.UserId
                                                          join DE in _context.DesignationMaster on U.DesignationId equals DE.DesignationId
                                                          join D in _context.DepartmentMaster on DE.DepartmentId equals D.DepartmentId
                                                          where A.IncidentId == incidentInvestigationApproval.IncidentId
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

                        var ccExistingTemplate = "";
                        existingTemplate = existingTemplate.Replace("{{IncidentNo}}", incidentInvestigationApproval.IncidentNo)
                                       .Replace("{{IncidentDetails}}", incidentInvestigationApproval.IncidentDetail)
                                       .Replace("{{IncidentDate}}", incidentInvestigationApproval.IncidentDate.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{ReportedDate}}", incidentInvestigationApproval.ReportedDate.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{IncidentDepartment}}", incidentInvestigationApproval.DepartmentName)
                                       .Replace("{{LocationDetails}}", incidentInvestigationApproval.LocationDetails)
                                       .Replace("{{Task}}", "Incident Investigation Approval")
                                       .Replace("{{Purpose}}", "Submission")
                                       .Replace("{{SubmittedOn}}", incidentInvestigationApproval.ModifiedDate.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{SubmittedBy}}", incidentInvestigationApproval.SubmittedBy)
                                       .Replace("{{Designation}}", incidentInvestigationApproval.DesignationName)
                                       .Replace("{{ApprovalStatus}}", incidentInvestigationApproval.ApproverStatus)
                                       .Replace("{{ApproverRemarks}}", incidentInvestigationApproval.ApproverRemarks)
                                       .Replace("{{SystemDate}}", System.DateTime.Now.ToString("dd-MMM-yyyy HH:mm"))
                                       .Trim('"');

                        ccExistingTemplate = existingTemplate;
                        existingTemplate = existingTemplate.Replace("{{ApproveLink}}",
                                            "<div style='text-align:center; margin-top:20px;'>" +
                                            "<a href='" + websiteURL + "' style='display:inline-block; padding:12px 25px; background-color:#28a745; color:white; text-decoration:none; font-size:16px; font-weight:600; border-radius:8px; border:1px solid #218838; font-family:Lato, sans-serif; box-shadow:0px 4px 6px rgba(0,0,0,0.1); cursor:pointer; text-align:center; width:auto;'>" +
                                            "Approve Incident Investigation</a></div>");
                        ccExistingTemplate = ccExistingTemplate.Replace("{{ApproveLink}}", "");

                        // Prepare mail parameters
                        var sendMailParamsToUser = new SendMailParams
                        {
                            FacilityId = (int)incidentInvestigationApproval.FacilityId,
                            ModuleId = incidentInvestigationApproval.ModuleId,
                            MenuId = incidentInvestigationApproval.MenuId,
                            TemplateId = notificationTemplates.TemplateId,
                            ToUser = toUserList,
                            CCMailId = null,
                            MailSubject = notificationTemplates.MailSubject.Replace("{0}", incidentInvestigationApproval.IncidentNo),
                            HTMLTemplate = existingTemplate,
                            LoginUserId = (int)incidentInvestigationApproval.LoginUserId,
                            ReferenceNo = incidentInvestigationApproval.IncidentNo
                            // Add additional parameters as needed
                        };
                        var sendMailParamsCCUser = new SendMailParams
                        {
                            FacilityId = (int)incidentInvestigationApproval.FacilityId,
                            ModuleId = incidentInvestigationApproval.ModuleId,
                            MenuId = incidentInvestigationApproval.MenuId,
                            TemplateId = notificationTemplates.TemplateId,
                            ToUser = null,
                            CCMailId = ccMailIds.Any() ? ccMailIds : null,
                            MailSubject = notificationTemplates.MailSubject.Replace("{0}", incidentInvestigationApproval.IncidentNo),
                            HTMLTemplate = ccExistingTemplate,
                            LoginUserId = (int)incidentInvestigationApproval.LoginUserId,
                            ReferenceNo = incidentInvestigationApproval.IncidentNo
                            // Add additional parameters as needed
                        };

                        //var sendMailParamsToUser = new SendMailParams
                        //{
                        //    FacilityId = 2,
                        //    ModuleId = 2,
                        //    MenuId = 29,
                        //    TemplateId = notificationTemplates.TemplateId,
                        //    ToUser = toUserList,
                        //    CCMailId = null,
                        //    MailSubject = notificationTemplates.MailSubject.Replace("{0}", "MDS-25122024-001"),
                        //    HTMLTemplate = existingTemplate,
                        //    LoginUserId = 2,
                        //    ReferenceNo = "MDS-25122024-001"
                        //    // Add additional parameters as needed
                        //};
                        //var sendMailParamsCCUser = new SendMailParams
                        //{
                        //    FacilityId = 2,
                        //    ModuleId = 2,
                        //    MenuId = 29,
                        //    TemplateId = notificationTemplates.TemplateId,
                        //    ToUser = null,
                        //    CCMailId = ccMailIds.Any() ? ccMailIds : null,
                        //    MailSubject = notificationTemplates.MailSubject.Replace("{0}", "MDS-25122024-001"),
                        //    HTMLTemplate = ccExistingTemplate,
                        //    LoginUserId = 2,
                        //    ReferenceNo = "MDS-25122024-001"
                        //    // Add additional parameters as needed
                        //};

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
                await _errorLogService.LogErrorAsync(incidentInvestigationApproval.ModuleId, incidentInvestigationApproval.MenuId, "CreateIncidentInvestigationApproveMailTrigger - Repository", ex.Message, ex.StackTrace, incidentInvestigationApproval.LoginUserId);
                //throw new InvalidOperationException("Mail not Triggerd");
                // throw new Exception("Mail Issue", ex);
            }
        }

        //private async Task IncidentClosureRequestMailTrigger(IncidentInvestigationApproval incidentInvestigationApproval, string websiteURL)
        //{
        //    try
        //    {
        //        // Passing MailTaskId 
        //        var MailTaskId = 15;
        //        var notificationTemplates = (dynamic)await _sendNotification.GetNotificationTemplateAsync(MailTaskId);
        //        var notificationDetails = await _sendNotification.GetNotificationMailRecipientsDetails(MailTaskId, (int)incidentInvestigationApproval.FacilityId, incidentInvestigationApproval.ModuleId, incidentInvestigationApproval.MenuId, incidentInvestigationApproval.LoginUserId);

        //        var staffData = await (from A in _context.IncidentApproval
        //                               where A.IncidentApprovalId == incidentInvestigationApproval.IncidentApprovalId
        //                               join U in _context.UserMaster on A.ApproverUserId equals U.UserId
        //                               join DE in _context.DesignationMaster on U.DesignationId equals DE.DesignationId
        //                               join D in _context.DepartmentMaster on DE.DepartmentId equals D.DepartmentId
        //                               where A.IncidentId == incidentInvestigationApproval.IncidentId
        //                               select new
        //                               {
        //                                   StaffName = U.UserName,
        //                                   Department = D.DepartmentName,
        //                                   Designation = DE.DesignationName
        //                               }).FirstOrDefaultAsync();

        //        if (notificationTemplates != null)
        //        {
        //            var buttonVariables = await _context.NotificationTaskVariable
        //               .Where(n => n.MailTaskId == MailTaskId && !string.IsNullOrEmpty(n.ButtonLink))
        //               .Select(n => new
        //               {
        //                   n.VariableName,
        //                   n.ButtonLink
        //               }).FirstOrDefaultAsync();

        //            var finalWebsiteURL = websiteURL + buttonVariables.ButtonLink;

        //            var mailSendUsersList = new List<MailSendUsersList>();

        //            // Step 1: Include all records and order by "To" first, then "CC"
        //            var orderedList = (notificationDetails ?? new List<MailSendUsersList>())
        //                .Concat(mailSendUsersList ?? new List<MailSendUsersList>())
        //                .OrderBy(user => user.SenderType == "To" ? 0 : 1) // Prioritize "To" (0) over "CC" (1)
        //                .ToList();

        //            // Step 2: Remove duplicates based on UserId, retaining the first (prioritized) record
        //            var combinedList = orderedList
        //                .GroupBy(user => user.UserId) // Group by UserId
        //                .Select(group => group.First()) // Take the first record in each group
        //                .ToList();

        //            // Step 2: Separate into "To" and "CC"
        //            var toUserList = new List<ToUserList>();
        //            var ccMailIds = new List<string>();

        //            foreach (var user in combinedList)
        //            {
        //                if (user.SenderType == "To")
        //                {
        //                    toUserList.Add(new ToUserList
        //                    {
        //                        ToUserId = user.UserId,
        //                        ToMailId = user.MailId
        //                    });
        //                }
        //                else if (user.SenderType == "CC")
        //                {
        //                    ccMailIds.Add(user.MailId);
        //                }
        //            }
        //            string ccMailIdString = string.Join(",", ccMailIds);

        //            if (toUserList.Any() || ccMailIds.Any())

        //            {

        //                var MailData = await (from A in _context.ReportIncident
        //                                      join B in _context.IncidentApproval on A.IncidentId equals B.IncidentId
        //                                      join C in _context.IncidentInvestigationMaster on B.IncidentApprovalId equals C.IncidentApprovalId
        //                                      join D in _context.IncidentInvestigationApproval on C.IncidentInvestigationId equals D.IncidentInvestigationId
        //                                      join E in _context.IncidentDetail on (long)A.IncidentDetailId equals E.IncidentDetailId
        //                                      join F in _context.DepartmentMaster on A.DepartmentId equals F.DepartmentId
        //                                      where A.IncidentId == incidentInvestigationApproval.IncidentId
        //                                      select new
        //                                      {
        //                                          A.IncidentNo,
        //                                          E.IncidentDetail,
        //                                          A.IncidentDateTime,
        //                                          A.ReportingDateTime,
        //                                          A.LocationDetails,
        //                                          F.DepartmentName
        //                                      })
        //                            .Distinct().FirstOrDefaultAsync();

        //                var existingTemplate = !string.IsNullOrEmpty(notificationTemplates.CustomTemplate) ? notificationTemplates.CustomTemplate : notificationTemplates.DefaultTemplate;
        //                //Template relavant data fetch

        //                existingTemplate = existingTemplate.Replace("{{IncidentNo}}", MailData.IncidentNo)
        //                               .Replace("{{IncidentDetails}}", MailData.IncidentDetail)
        //                               .Replace("{{IncidentDate}}", MailData.IncidentDateTime.ToString("dd-MMM-yyyy HH:mm"))
        //                               .Replace("{{ReportedDate}}", MailData.ReportingDateTime.ToString("dd-MMM-yyyy"))
        //                               .Replace("{{IncidentDepartment}}", MailData.DepartmentName)
        //                               .Replace("{{LocationDetails}}", MailData.LocationDetails)
        //                               .Replace("{{SystemDate}}", System.DateTime.Now.ToString("dd-MMM-yyyy"))
        //                               .Replace("{{Task}}", "Merge Incident")
        //                               .Replace("{{Purpose}}", "Submission")
        //                               .Replace("{{SubmittedOn}}", ((DateTime)incidentInvestigationApproval.ModifiedDate).ToString("dd-MMM-yyyy"))
        //                               //.Replace("{{SubmittedBy}}", staffData.StaffName)
        //                               //.Replace("{{Department}}", staffData.Department)
        //                               //.Replace("{{Designation}}", staffData.Designation)
        //                               .Replace("{{SubmittedBy}}", "test")
        //                               .Replace("{{Department}}", "test")
        //                               .Replace("{{Designation}}", "ets")
        //                               .Replace("{{ApprovalStatus}}", incidentInvestigationApproval.ApproverStatus)
        //                               .Replace("{{ApproverRemarks}}", incidentInvestigationApproval.ApproverRemarks)
        //                               .Replace("{{Incident Closure}}",
        //                                    "<div style='text-align:center; margin-top:20px;'>" +
        //                                    "<a href='" + finalWebsiteURL + "' style='display:inline-block; padding:12px 25px; background-color:#28a745; color:white; text-decoration:none; font-size:16px; font-weight:600; border-radius:8px; border:1px solid #218838; font-family:Lato, sans-serif; box-shadow:0px 4px 6px rgba(0,0,0,0.1); cursor:pointer; text-align:center; width:auto;'>" +
        //                                    "Incident Closure</a></div>")
        //                               .Trim('"');

        //                // Prepare mail parameters
        //                var sendMailParams = new SendMailParams
        //                {
        //                    FacilityId = (int)incidentInvestigationApproval.FacilityId,
        //                    ModuleId = incidentInvestigationApproval.ModuleId,
        //                    MenuId = incidentInvestigationApproval.MenuId,
        //                    TemplateId = notificationTemplates.TemplateId,
        //                    ToUser = toUserList,
        //                    CCMailId = ccMailIds.Any() ? ccMailIds : null,
        //                    MailSubject = notificationTemplates.MailSubject.Replace("{0}", MailData.IncidentNo),
        //                    HTMLTemplate = existingTemplate,
        //                    LoginUserId = (int)incidentInvestigationApproval.LoginUserId,
        //                    ReferenceNo = MailData.IncidentNo
        //                    // Add additional parameters as needed
        //                };

        //                //// Send the mail asynchronously
        //                Task.Run(() => _sendNotification.SendMailNotification(sendMailParams));
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        await _errorLogService.LogErrorAsync(incidentInvestigationApproval.ModuleId, incidentInvestigationApproval.MenuId, "IncidentClosureRequestMailTrigger - Repository", ex.Message, ex.StackTrace, incidentInvestigationApproval.LoginUserId);
        //    }
        //}

        private async Task IncidentClosureRequestMailTrigger(IncidentApproval incidentApproval, ReportIncident reportIncident, string websiteURL2)
        {
            try
            {

                // Passing MailTaskId 
                var MailTaskId = 15;
                var notificationTemplates = (dynamic)await _sendNotification.GetNotificationTemplateAsync(MailTaskId);
                var notificationDetails = await _sendNotification.GetNotificationMailRecipientsDetails(MailTaskId, (int)incidentApproval.FacilityId, incidentApproval.ModuleId, incidentApproval.MenuId, incidentApproval.LoginUserId);

                var staffData = await (from A in _context.IncidentApproval
                                       where A.IncidentApprovalId == incidentApproval.IncidentApprovalId
                                       join U in _context.UserMaster on A.ApproverUserId equals U.UserId
                                       join DE in _context.DesignationMaster on U.DesignationId equals DE.DesignationId
                                       join D in _context.DepartmentMaster on DE.DepartmentId equals D.DepartmentId
                                       where A.IncidentId == reportIncident.IncidentId
                                       select new
                                       {
                                           StaffName = U.UserName,
                                           Department = D.DepartmentName,
                                           Designation = DE.DesignationName
                                       }).FirstOrDefaultAsync();

                if (notificationTemplates != null)
                {
                    var buttonVariables = await _context.NotificationTaskVariable
                       .Where(n => n.MailTaskId == MailTaskId && !string.IsNullOrEmpty(n.ButtonLink))
                       .Select(n => new
                       {
                           n.VariableName,
                           n.ButtonLink
                       }).FirstOrDefaultAsync();

                    var finalWebsiteURL = websiteURL2 + buttonVariables.ButtonLink;

                    var mailSendUsersList = new List<MailSendUsersList>();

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

                        existingTemplate = existingTemplate.Replace("{{IncidentNo}}", incidentApproval.IncidentNo)
                                       .Replace("{{IncidentDetails}}", incidentApproval.IncidentDetail == null ? incidentApproval.SubCategory ?? "-" : incidentApproval.SubCategory + " - " + incidentApproval.IncidentDetail)
                                       .Replace("{{IncidentDate}}", reportIncident.IncidentDateTime.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{ReportedDate}}", reportIncident.ReportingDateTime.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{IncidentDepartment}}", incidentApproval.DepartmentName)
                                       .Replace("{{LocationDetails}}", incidentApproval.LocationDetials)
                                       .Replace("{{SystemDate}}", System.DateTime.Now.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{Task}}", "Merge Incident")
                                       .Replace("{{Purpose}}", "Submission")
                                       .Replace("{{SubmittedOn}}", ((DateTime)incidentApproval.ModifiedDate).ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{SubmittedBy}}", staffData.StaffName)
                                       .Replace("{{Department}}", staffData.Department)
                                       .Replace("{{Designation}}", staffData.Designation)
                                       .Replace("{{ApprovalStatus}}", incidentApproval.ApproverStatus)
                                       .Replace("{{ApproverRemarks}}", incidentApproval.RejectedReason)
                                       .Replace("{{Incident Closure}}",
                                            "<div style='text-align:center; margin-top:20px;'>" +
                                            "<a href='" + finalWebsiteURL + "' style='display:inline-block; padding:12px 25px; background-color:#28a745; color:white; text-decoration:none; font-size:16px; font-weight:600; border-radius:8px; border:1px solid #218838; font-family:Lato, sans-serif; box-shadow:0px 4px 6px rgba(0,0,0,0.1); cursor:pointer; text-align:center; width:auto;'>" +
                                            "Incident Closure</a></div>")
                                       .Trim('"');

                        // Prepare mail parameters
                        var sendMailParams = new SendMailParams
                        {
                            FacilityId = (int)incidentApproval.FacilityId,
                            ModuleId = incidentApproval.ModuleId,
                            MenuId = incidentApproval.MenuId,
                            TemplateId = notificationTemplates.TemplateId,
                            ToUser = toUserList,
                            CCMailId = ccMailIds.Any() ? ccMailIds : null,
                            MailSubject = notificationTemplates.MailSubject.Replace("{0}", reportIncident.IncidentNo),
                            HTMLTemplate = existingTemplate,
                            LoginUserId = (int)incidentApproval.LoginUserId,
                            ReferenceNo = reportIncident.IncidentNo
                            // Add additional parameters as needed
                        };

                        //// Send the mail asynchronously
                        Task.Run(() => _sendNotification.SendMailNotification(sendMailParams));
                    }
                }
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentApproval.ModuleId, incidentApproval.MenuId, "IncidentClosureRequestMailTrigger - Repository", ex.Message, ex.StackTrace, incidentApproval.LoginUserId);
            }
        }

    }
}
