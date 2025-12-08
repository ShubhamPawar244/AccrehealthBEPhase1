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
using WebAPI.Helpers.Common.Contracts;
namespace WebAPI.Respository.Implementation.Incident
{
    public class IncidentOpinionRepo : IIncidentOpinionRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IConfiguration _configuration;
        private readonly IEventLogService _eventLogService;
        protected ISendNotification _sendNotification;
        protected IStoredProcedureHelper _storedProcedureHelper;
        public IncidentOpinionRepo(AppDbContext context, IErrorLogService errorLogService, IConfiguration configuration, IEventLogService eventLogService, ISendNotification sendNotification, IStoredProcedureHelper storedProcedureHelper)
        {
            _context = context;
            _configuration = configuration;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
            _sendNotification = sendNotification;
            _storedProcedureHelper = storedProcedureHelper;
        }
        public async Task<object> PageLoadOpinionData(int ModuleId, int MenuId, long LoginUserId, int HeaderFacilityId)
        {
            try
            {
                var pending = _context.IncidentOpinion
                       .Where(i => i.OpinionStatus == "Pending" && i.FacilityId == HeaderFacilityId && i.IsDelete == false)
                       .Count();
                var completed = _context.IncidentOpinion
                       .Where(i => i.OpinionStatus == "Completed" && i.FacilityId == HeaderFacilityId && i.IsDelete == false)
                       .Count();
                var IncidentNumberPending= (from incident in _context.ReportIncident
                                            join opinion in _context.IncidentOpinion
                                            on incident.IncidentId equals opinion.IncidentId
                                            where opinion.OpinionStatus == "Pending" && incident.IsDelete == false
                                            select new
                                            {
                                                incident.IncidentId,
                                                incident.IncidentNo
                                            })
              .Distinct()
              .ToList();

                var IncidentNumberCompleted = (from incident in _context.ReportIncident
                                             join opinion in _context.IncidentOpinion
                                             on incident.IncidentId equals opinion.IncidentId
                                             where opinion.OpinionStatus == "Completed" && incident.IsDelete == false
                                             select new
                                             {
                                                 incident.IncidentId,
                                                 incident.IncidentNo
                                             })
             .Distinct()
             .ToList();

                var IncidentDetailPending= (from incident in _context.ReportIncident
                                            join opinion in _context.IncidentOpinion
                                            on incident.IncidentId equals opinion.IncidentId
                                            where opinion.OpinionStatus == "Pending" && incident.IsDelete == false
                                            select new
                                            {
                                                incident.IncidentDetailId,
                                                incident.IncidentDetail
                                            })
              .Distinct()
              .ToList();

                var IncidentDetailCompleted = (from incident in _context.ReportIncident
                                             join opinion in _context.IncidentOpinion
                                             on incident.IncidentId equals opinion.IncidentId
                                             where opinion.OpinionStatus == "Completed" && incident.IsDelete == false
                                             select new
                                             {
                                                 incident.IncidentDetailId,
                                                 incident.IncidentDetail
                                             })
             .Distinct()
             .ToList();

                var requestedBy= (from opinion in _context.ReportIncident
                                  join user in _context.UserMaster
                                  on opinion.ReportedUserId equals user.UserId
                                  where opinion.IsDelete == false
                                  select new
                                  {
                                      opinion.ReportedUserId,
                                      user.UserName
                                  })
              .Distinct()
              .ToList();

                var response = new
                {
                    Pending = pending,
                    Completed = completed,
                    IncidentNumberPending = IncidentNumberPending,
                    IncidentNumberCompleted = IncidentNumberCompleted,
                    IncidentDetailPending = IncidentDetailPending,
                    IncidentDetailCompleted = IncidentDetailCompleted,
                    requestedBy = requestedBy

                };

                return Task.FromResult((object)response);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "PageLoadData - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);
                throw;
            }
        }

        public async Task<PaginatedResponse<IncidentOpinion>> GetIncidentOpinionPending(IncidentOpinionListParams  incidentOpinionListParams)
        {
            try
            {
                // Start building the base query
                var query = from opinion in _context.IncidentOpinion
                            join report in _context.ReportIncident
                            on opinion.IncidentId equals report.IncidentId
                            select new { Opinion = opinion, Report = report };

                // Apply initial filter for IsDelete
                query = query.Where(x => x.Opinion.IsDelete == false);

                // FacilityId filter
                if (!string.IsNullOrEmpty(incidentOpinionListParams.FacilityId))
                {
                    var facilityIds = incidentOpinionListParams.FacilityId
                                      .Split(',')
                                      .Select(id => int.Parse(id.Trim()))
                                      .ToList();

                    query = query.Where(x => facilityIds.Contains((int)x.Opinion.FacilityId));
                }
                else
                {
                    query = query.Where(x => x.Opinion.FacilityId == incidentOpinionListParams.HeaderFacilityId);
                }

                if (incidentOpinionListParams.IncidentFromDate.HasValue && incidentOpinionListParams.IncidentToDate.HasValue)
                {
                    query = query.Where(x => x.Report.IncidentDateTime >= incidentOpinionListParams.IncidentFromDate
                                             && x.Report.IncidentDateTime <= incidentOpinionListParams.IncidentToDate);
                }
                // IncidentId filter
                if (incidentOpinionListParams.IncidentId > 0)
                {
                    query = query.Where(x => x.Opinion.IncidentId == incidentOpinionListParams.IncidentId);
                }

                if (incidentOpinionListParams.IncidentDetailId > 0)
                {
                    query = query.Where(x => x.Report.IncidentDetailId == incidentOpinionListParams.IncidentDetailId);
                }

                if (incidentOpinionListParams.RequestedUserId > 0)
                {
                    query = query.Where(x => x.Opinion.RequestedUserId == incidentOpinionListParams.RequestedUserId);
                }

                // Additional joins and result projection
                var resultQuery = from q in query
                                  join UserMaster in _context.UserMaster
                                  on q.Opinion.RequestedUserId equals UserMaster.UserId
                                  join Facility in _context.Facility
                                  on q.Opinion.FacilityId equals Facility.FacilityId
                                  join Company in _context.Company
                                  on Facility.CompanyId equals Company.CompanyId
                                  where q.Opinion.OpinionStatus == "Pending" && q.Opinion.IsDelete == false
                                  select new IncidentOpinion
                                  {
                                      //IncidentInvestigationId = q.Investigation.IncidentInvestigationId,
                                      //IncidentId = q.Investigation.IncidentId,
                                      //FacilityId = q.Investigation.FacilityId,
                                      //IncidentApprovalId = q.Investigation.IncidentApprovalId,
                                      //InvestigatorId = q.Investigation.InvestigatorId,
                                      OpinionNo = q.Opinion.OpinionNo,
                                      OpinionId=q.Opinion.OpinionId,
                                      IncidentId=q.Opinion.IncidentId,
                                      FacilityId=q.Opinion.FacilityId,
                                      FacilityName = Company.CompanyName + '-' + Facility.FacilityName,
                                      IncidentDate = q.Report.IncidentDateTime.Date,
                                      IncidentNumber = q.Report.IncidentNo,
                                      IncidentDetail = q.Report.IncidentDetail,
                                      InformationRequested=q.Opinion.RequestorComments,
                                      RequestorType=q.Opinion.RequestorType,
                                      RequestorName=UserMaster.UserName,
                                      RequestedDate = q.Opinion.RequestedDate.Date,
                                      ReplyStatus=q.Opinion.OpinionStatus
                                  };

                // Get total record count
                var totalRecords = await resultQuery.CountAsync();

                // If no records found, return an empty response
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<IncidentOpinion>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<IncidentOpinion>()
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)incidentOpinionListParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = await resultQuery
                    .Skip((incidentOpinionListParams.PageIndex - 1) * incidentOpinionListParams.PageSize)
                    .Take(incidentOpinionListParams.PageSize)
                    .ToListAsync();

                // Return paginated response
                return new PaginatedResponse<IncidentOpinion>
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
                    incidentOpinionListParams.ModuleId,
                    incidentOpinionListParams.MenuId,
                    "GetIncidentOpinion",
                    ex.Message,
                    ex.StackTrace,
                    incidentOpinionListParams.LoginUserId);
                throw;
            }
        }

        public async Task<PaginatedResponse<IncidentOpinion>> GetIncidentOpinionComplete(IncidentOpinionListParams incidentOpinionListParams)
        {
            try
            {
                // Start building the base query
                var query = from opinion in _context.IncidentOpinion
                            join report in _context.ReportIncident
                            on opinion.IncidentId equals report.IncidentId
                            select new { Opinion = opinion, Report = report };

                // Apply initial filter for IsDelete
                query = query.Where(x => x.Opinion.IsDelete == false);

                // FacilityId filter
                if (!string.IsNullOrEmpty(incidentOpinionListParams.FacilityId))
                {
                    var facilityIds = incidentOpinionListParams.FacilityId
                                      .Split(',')
                                      .Select(id => int.Parse(id.Trim()))
                                      .ToList();

                    query = query.Where(x => facilityIds.Contains((int)x.Opinion.FacilityId));
                }
                else
                {
                    query = query.Where(x => x.Opinion.FacilityId == incidentOpinionListParams.HeaderFacilityId);
                }

                if (incidentOpinionListParams.IncidentFromDate.HasValue && incidentOpinionListParams.IncidentToDate.HasValue)
                {
                    query = query.Where(x => x.Report.IncidentDateTime >= incidentOpinionListParams.IncidentFromDate
                                             && x.Report.IncidentDateTime <= incidentOpinionListParams.IncidentToDate);
                }
                // IncidentId filter
                if (incidentOpinionListParams.IncidentId > 0)
                {
                    query = query.Where(x => x.Opinion.IncidentId == incidentOpinionListParams.IncidentId);
                }

                if (incidentOpinionListParams.IncidentDetailId > 0)
                {
                    query = query.Where(x => x.Report.IncidentDetailId == incidentOpinionListParams.IncidentDetailId);
                }

                if (incidentOpinionListParams.RequestedUserId > 0)
                {
                    query = query.Where(x => x.Opinion.RequestedUserId == incidentOpinionListParams.RequestedUserId);
                }

                // Additional joins and result projection
                var resultQuery = from q in query
                                  join UserMaster in _context.UserMaster
                                  on q.Opinion.RequestedUserId equals UserMaster.UserId
                                  join Facility in _context.Facility
                                  on q.Opinion.FacilityId equals Facility.FacilityId
                                  join Company in _context.Company
                                  on Facility.CompanyId equals Company.CompanyId
                                  where q.Opinion.OpinionStatus == "Completed" && q.Opinion.IsDelete == false
                                  select new IncidentOpinion
                                  {
                                      //IncidentInvestigationId = q.Investigation.IncidentInvestigationId,
                                      //IncidentId = q.Investigation.IncidentId,
                                      //FacilityId = q.Investigation.FacilityId,
                                      //IncidentApprovalId = q.Investigation.IncidentApprovalId,
                                      //InvestigatorId = q.Investigation.InvestigatorId,
                                      OpinionNo = q.Opinion.OpinionNo,
                                      OpinionId = q.Opinion.OpinionId,
                                      IncidentId = q.Opinion.IncidentId,
                                      FacilityId = q.Opinion.FacilityId,
                                      FacilityName = Company.CompanyName + '-' + Facility.FacilityName,
                                      IncidentDate = q.Report.IncidentDateTime.Date,
                                      IncidentNumber = q.Report.IncidentNo,
                                      IncidentDetail = q.Report.IncidentDetail,
                                      InformationRequested = q.Opinion.RequestorComments,
                                      RequestorType = q.Opinion.RequestorType,
                                      RequestorName = UserMaster.UserName,
                                      RequestedDate = q.Opinion.RequestedDate.Date,
                                      ReplyStatus = q.Opinion.OpinionStatus
                                  };

                // Get total record count
                var totalRecords = await resultQuery.CountAsync();

                // If no records found, return an empty response
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<IncidentOpinion>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<IncidentOpinion>()
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)incidentOpinionListParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = await resultQuery
                    .Skip((incidentOpinionListParams.PageIndex - 1) * incidentOpinionListParams.PageSize)
                    .Take(incidentOpinionListParams.PageSize)
                    .ToListAsync();

                // Return paginated response
                return new PaginatedResponse<IncidentOpinion>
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
                    incidentOpinionListParams.ModuleId,
                    incidentOpinionListParams.MenuId,
                    "GetIncidentOpinion",
                    ex.Message,
                    ex.StackTrace,
                    incidentOpinionListParams.LoginUserId);
                throw;
            }
        }

        public async Task<List<object>> DownloadDataIncidentOpinionPending(IncidentOpinionListParams incidentOpinionListParams)
        {
            try
            {
                // Start building the base query
                var query = from opinion in _context.IncidentOpinion
                            join report in _context.ReportIncident
                            on opinion.IncidentId equals report.IncidentId
                            select new { Opinion = opinion, Report = report };

                // Apply initial filter for IsDelete
                query = query.Where(x => x.Opinion.IsDelete == false);

                // FacilityId filter
                if (!string.IsNullOrEmpty(incidentOpinionListParams.FacilityId))
                {
                    var facilityIds = incidentOpinionListParams.FacilityId
                                      .Split(',')
                                      .Select(id => int.Parse(id.Trim()))
                                      .ToList();

                    query = query.Where(x => facilityIds.Contains((int)x.Opinion.FacilityId));
                }
                else
                {
                    query = query.Where(x => x.Opinion.FacilityId == incidentOpinionListParams.HeaderFacilityId);
                }

                if (incidentOpinionListParams.IncidentFromDate.HasValue && incidentOpinionListParams.IncidentToDate.HasValue)
                {
                    query = query.Where(x => x.Report.IncidentDateTime >= incidentOpinionListParams.IncidentFromDate
                                             && x.Report.IncidentDateTime <= incidentOpinionListParams.IncidentToDate);
                }
                // IncidentId filter
                if (incidentOpinionListParams.IncidentId > 0)
                {
                    query = query.Where(x => x.Opinion.IncidentId == incidentOpinionListParams.IncidentId);
                }

                if (incidentOpinionListParams.IncidentDetailId > 0)
                {
                    query = query.Where(x => x.Report.IncidentDetailId == incidentOpinionListParams.IncidentDetailId);
                }

                if (incidentOpinionListParams.RequestedUserId > 0)
                {
                    query = query.Where(x => x.Opinion.RequestedUserId == incidentOpinionListParams.RequestedUserId);
                }

                // Additional joins and result projection
                var resultQuery = from q in query
                                  join UserMaster in _context.UserMaster
                                  on q.Opinion.RequestedUserId equals UserMaster.UserId
                                  where q.Opinion.OpinionStatus == "Pending" && q.Opinion.IsDelete == false
                                  select new IncidentOpinion
                                  {
                                      //IncidentInvestigationId = q.Investigation.IncidentInvestigationId,
                                      //IncidentId = q.Investigation.IncidentId,
                                      //FacilityId = q.Investigation.FacilityId,
                                      //IncidentApprovalId = q.Investigation.IncidentApprovalId,
                                      //InvestigatorId = q.Investigation.InvestigatorId,
                                      OpinionNo = q.Opinion.OpinionNo,
                                      IncidentDate = q.Report.IncidentDateTime.Date,
                                      IncidentNumber = q.Report.IncidentNo,
                                      IncidentDetail = q.Report.IncidentDetail,
                                      InformationRequested = q.Opinion.RequestorComments,
                                      RequestorType = q.Opinion.RequestorType,
                                      RequestorName = UserMaster.UserName,
                                      RequestedDate = q.Opinion.RequestedDate.Date,
                                      ReplyStatus = q.Opinion.OpinionStatus
                                  };

                var resultList = await resultQuery.ToListAsync();

                return resultList.Cast<object>().ToList();

            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(
                    incidentOpinionListParams.ModuleId,
                    incidentOpinionListParams.MenuId,
                    "GetIncidentOpinion",
                    ex.Message,
                    ex.StackTrace,
                    incidentOpinionListParams.LoginUserId);
                throw;
            }
        }

        public async Task<List<object>> DownloadDataIncidentOpinionComplete(IncidentOpinionListParams incidentOpinionListParams)
        {
            try
            {
                // Start building the base query
                var query = from opinion in _context.IncidentOpinion
                            join report in _context.ReportIncident
                            on opinion.IncidentId equals report.IncidentId
                            select new { Opinion = opinion, Report = report };

                // Apply initial filter for IsDelete
                query = query.Where(x => x.Opinion.IsDelete == false);

                // FacilityId filter
                if (!string.IsNullOrEmpty(incidentOpinionListParams.FacilityId))
                {
                    var facilityIds = incidentOpinionListParams.FacilityId
                                      .Split(',')
                                      .Select(id => int.Parse(id.Trim()))
                                      .ToList();

                    query = query.Where(x => facilityIds.Contains((int)x.Opinion.FacilityId));
                }
                else
                {
                    query = query.Where(x => x.Opinion.FacilityId == incidentOpinionListParams.HeaderFacilityId);
                }

                if (incidentOpinionListParams.IncidentFromDate.HasValue && incidentOpinionListParams.IncidentToDate.HasValue)
                {
                    query = query.Where(x => x.Report.IncidentDateTime >= incidentOpinionListParams.IncidentFromDate
                                             && x.Report.IncidentDateTime <= incidentOpinionListParams.IncidentToDate);
                }
                // IncidentId filter
                if (incidentOpinionListParams.IncidentId > 0)
                {
                    query = query.Where(x => x.Opinion.IncidentId == incidentOpinionListParams.IncidentId);
                }

                if (incidentOpinionListParams.IncidentDetailId > 0)
                {
                    query = query.Where(x => x.Report.IncidentDetailId == incidentOpinionListParams.IncidentDetailId);
                }

                if (incidentOpinionListParams.RequestedUserId > 0)
                {
                    query = query.Where(x => x.Opinion.RequestedUserId == incidentOpinionListParams.RequestedUserId);
                }

                // Additional joins and result projection
                var resultQuery = from q in query
                                  join UserMaster in _context.UserMaster
                                  on q.Opinion.RequestedUserId equals UserMaster.UserId
                                  where q.Opinion.OpinionStatus == "Pending" && q.Opinion.IsDelete == false
                                  select new IncidentOpinion
                                  {
                                      //IncidentInvestigationId = q.Investigation.IncidentInvestigationId,
                                      //IncidentId = q.Investigation.IncidentId,
                                      //FacilityId = q.Investigation.FacilityId,
                                      //IncidentApprovalId = q.Investigation.IncidentApprovalId,
                                      //InvestigatorId = q.Investigation.InvestigatorId,
                                      OpinionNo = q.Opinion.OpinionNo,
                                      IncidentDate = q.Report.IncidentDateTime.Date,
                                      IncidentNumber = q.Report.IncidentNo,
                                      IncidentDetail = q.Report.IncidentDetail,
                                      InformationRequested = q.Opinion.RequestorComments,
                                      RequestorType = q.Opinion.RequestorType,
                                      RequestorName = UserMaster.UserName,
                                      RequestedDate = q.Opinion.RequestedDate.Date,
                                      ReplyStatus = q.Opinion.OpinionStatus
                                  };
                var resultList = await resultQuery.ToListAsync();

                return resultList.Cast<object>().ToList();

            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(
                    incidentOpinionListParams.ModuleId,
                    incidentOpinionListParams.MenuId,
                    "GetIncidentOpinion",
                    ex.Message,
                    ex.StackTrace,
                    incidentOpinionListParams.LoginUserId);
                throw;
            }

        }

        public async Task<IncidentDetailView> GetIncidentOpinionpendingById(long IncidentId, long LoginUserId, int ModuleId, int MenuId)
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
                        incidentPatientInvolved = (from a in _context.IncidentPatientInvolved
                                                   join b in _context.UserMaster on a.PhysicianUserId equals b.UserId
                                                   join c in _context.DepartmentMaster on b.DepartmentId equals c.DepartmentId
                                                   join d in _context.DesignationMaster on b.DesignationId equals d.DesignationId
                                                   where a.IncidentId == IncidentId && a.IsDelete == false
                                                   select new IncidentPatientInvolved
                                                   {
                                                       PatientInvolvedId = a.PatientInvolvedId,
                                                       PatientId = a.PatientId,
                                                       IncidentId = a.IncidentId,
                                                       PatientName = a.PatientName,
                                                       RowNo = a.RowNo,
                                                       Age = a.Age,
                                                       Gender = a.Gender,
                                                       DepartmentId = a.DepartmentId,
                                                       RoomNo = a.RoomNo,
                                                       PhysicianUserId = a.PhysicianUserId,
                                                       Diagnosis = a.Diagnosis,
                                                       VisitId = a.VisitId,
                                                       IsPhysicianNotified = a.IsPhysicianNotified,
                                                       NotifiedPhysicianUserId = a.NotifiedPhysicianUserId,
                                                       PhysicianName=b.UserName,
                                                       PhysicianDepartment=c.DepartmentName,
                                                       PhysicianDesignation=d.DesignationName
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
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetIncidentOpinionById - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);
                throw;
            }
        }

        public async Task<IncidentApprovalView> GetIncidentApprovalById(long IncidentId, long LoginUserId, int ModuleId, int MenuId)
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
                var incidentAssignedInvestigators = await(
                    from a in _context.IncidentApprovalInvestigators
                    join b in _context.UserMaster on a.UserId equals b.UserId
                    join c in _context.DepartmentMaster on b.DepartmentId equals c.DepartmentId
                    join d in _context.DesignationMaster on b.DesignationId equals d.DesignationId
                    join e in _context.IncidentInvestigationMaster on a.IncidentApprovalId equals e.IncidentApprovalId
                    where !a.IsDelete
                    select new IncidentApprovalInvestigators
                    {
                        UserName = b.UserName,
                        DepartmentName = c.DepartmentName,
                        DesignationName = d.DesignationName,
                        AssignedBy = b.UserName,
                        Comments=e.Comments,
                        AssignOn=e.AsssignedDate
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

        public async Task<IncidentOpinion> GetIncidentOpinionCompletedById(long OpinionId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {

                // Fetching incident approval data
                var result =
    (from opinion in _context.IncidentOpinion
    join requestedUser in _context.UserMaster on opinion.RequestedUserId equals requestedUser.UserId
    join requestorDept in _context.DepartmentMaster on requestedUser.DepartmentId equals requestorDept.DepartmentId
    join opinionUser in _context.UserMaster on opinion.OpinionUserId equals opinionUser.UserId
    join opinionDept in _context.DepartmentMaster on opinionUser.DepartmentId equals opinionDept.DepartmentId
    join designation in _context.DesignationMaster on opinionUser.DesignationId equals designation.DesignationId
    where opinion.IsDelete == false && opinion.OpinionId == OpinionId
     select new IncidentOpinion
    {
         FacilityId=opinion.FacilityId,
         RequestedUserId=opinion.RequestedUserId,
        OpinionId=opinion.OpinionId,
         IncidentId=opinion.IncidentId,
        OpinionNo = opinion.OpinionNo,
        RequestedDate = opinion.RequestedDate,
        Comments = opinion.RequestorComments,
        EmployeeID = requestedUser.EmployeeID,
        EmployeeName = requestedUser.UserName,
        DepartmentName = requestorDept.DepartmentName,
        Response = opinion.OpinionComments,
        SubmittedBy = opinionUser.UserName,
        SubmittedByDepartment = opinionDept.DepartmentName,
        DesignationName = designation.DesignationName,
        SubmittedDate = opinion.ResponseDate
    }).FirstOrDefault();

                return result;
            }
            catch (Exception ex)
            {
                // Log the error and rethrow if necessary
                await _errorLogService.LogErrorAsync(
                    ModuleId,
                    MenuId,
                    "GetIncidentOpinionCompletedById - Repository",
                    ex.Message,
                    ex.StackTrace,
                    (int)LoginUserId
                );
                throw;
            }
        }

        public async Task<IncidentOpinion> GetIncidentOpinionPendingtabById(long OpinionId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {

                // Fetching incident approval data
                var result =
    (from opinion in _context.IncidentOpinion
     join requestedUser in _context.UserMaster on opinion.RequestedUserId equals requestedUser.UserId
     join requestorDept in _context.DepartmentMaster on requestedUser.DepartmentId equals requestorDept.DepartmentId
     join opinionUser in _context.UserMaster on opinion.OpinionUserId equals opinionUser.UserId
     join opinionDept in _context.DepartmentMaster on opinionUser.DepartmentId equals opinionDept.DepartmentId
     join designation in _context.DesignationMaster on opinionUser.DesignationId equals designation.DesignationId
     where opinion.IsDelete == false && opinion.OpinionId == OpinionId
     select new IncidentOpinion
     {
         FacilityId = opinion.FacilityId,
         RequestedUserId = opinion.RequestedUserId,
         OpinionUserId= requestedUser.UserId,
         OpinionId = opinion.OpinionId,
         IncidentId = opinion.IncidentId,
         OpinionNo = opinion.OpinionNo,
         RequestedDate = opinion.RequestedDate,
         Comments = opinion.RequestorComments,
         EmployeeID = requestedUser.EmployeeID,
         EmployeeName = requestedUser.UserName,
         DepartmentName = requestorDept.DepartmentName,
         Response = opinion.OpinionComments,
         SubmittedBy = opinionUser.UserName,
         SubmittedByDepartment = opinionDept.DepartmentName,
         DesignationName = designation.DesignationName,
         SubmittedDate = opinion.ResponseDate
     }).FirstOrDefault();

                return result;
            }
            catch (Exception ex)
            {
                // Log the error and rethrow if necessary
                await _errorLogService.LogErrorAsync(
                    ModuleId,
                    MenuId,
                    "GetIncidentOpinionCompletedById - Repository",
                    ex.Message,
                    ex.StackTrace,
                    (int)LoginUserId
                );
                throw;
            }
        }

        public async Task<IncidentOpinion> UpdateOpinionPending(IncidentOpinion incidentOpinion)
        {
            var existingTab = await _context.IncidentOpinion.FindAsync(incidentOpinion.OpinionId);

            if (existingTab == null)
            {
                return null; // Facility not found
            }

            var oldtabdata = existingTab.Clone();  //Cloning original for comparison

            // Update the values from the provided facility object
            _context.Entry(existingTab).CurrentValues.SetValues(incidentOpinion);

            // Set metadata for tracking
            existingTab.ResponseDate = DateTime.Now;
            existingTab.OpinionStatus = "Completed";
            existingTab.OpinionComments = incidentOpinion.OpinionComments;
            existingTab.IsDelete = false;
            try
            {
                await _context.SaveChangesAsync();
                long eventId = _eventLogService.LogEvent(incidentOpinion.OpinionId, "", incidentOpinion.ModuleId, incidentOpinion.MenuId, "Update", $"Submit Opinion Button Clicked for {incidentOpinion.OpinionNo}", incidentOpinion.LoginUserId);
                _context.AddAuditLogs(eventId, incidentOpinion.OpinionId, "", incidentOpinion.ModuleId, incidentOpinion.MenuId, incidentOpinion.LoginUserId, oldtabdata, incidentOpinion);

                incidentOpinion.IncidentId = incidentOpinion.IncidentId;
                incidentOpinion.IncidentNumber = incidentOpinion.IncidentNumber;

                if (incidentOpinion.OpinionStatus == "Pending")
                {
                    var incidentMailSupportingFields = new IncidentMailSupportingFields();
                    var requiredData = await (from D in _context.DepartmentMaster
                                              join DE in _context.DesignationMaster on D.DepartmentId equals DE.DepartmentId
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

                    var websiteURL = await _context.Facility
                        .Where(f => f.FacilityId == incidentOpinion.FacilityId)
                        .Select(f => f.WebsiteURL)
                        .FirstOrDefaultAsync();

                    incidentMailSupportingFields.WebsiteURL = websiteURL;

                    await IncidentOpinionCreationMailTrigger(incidentOpinion, incidentMailSupportingFields);
                    
                }
                return incidentOpinion;
            }

            catch (DbUpdateConcurrencyException ex)
            {

                await _errorLogService.LogErrorAsync(incidentOpinion.ModuleId, incidentOpinion.MenuId, "SubmitOpinion - Repository", ex.Message, ex.StackTrace, incidentOpinion.LoginUserId);
                throw;
            }
        }

        private async Task IncidentOpinionCreationMailTrigger(IncidentOpinion incidentOpinion, IncidentMailSupportingFields incidentMailSupportingFields)
        {
            try
            {
                // Passing MailTaskId 
                var MailTaskId = 35;
                var notificationTemplates = (dynamic)await _sendNotification.GetNotificationTemplateAsync(MailTaskId);
                var notificationDetails = await _sendNotification.GetNotificationMailRecipientsDetails(MailTaskId, (int)incidentOpinion.FacilityId, incidentOpinion.ModuleId, incidentOpinion.MenuId, incidentOpinion.LoginUserId);
                var result = _context.ReportIncident.Where(i => i.IncidentId == incidentOpinion.IncidentId).FirstOrDefault();
                if (notificationTemplates != null)
                {

                    // Define the parameters
                    var parameters = new Dictionary<string, object>
                    {
                        { "@IncidentId", incidentOpinion.IncidentId },
                        { "@MailTaskId", MailTaskId },
                        { "@FacilityId", incidentOpinion.FacilityId }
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
                        if (incidentOpinion.IsDelete == false && existingTemplate.Contains("{{Table-ImmediateAction}}"))
                        {
                            var actionTakenTable = await (from A in _context.IncidentActionTaken
                                                          join U in _context.UserMaster on A.ResponsibleStaffId equals U.UserId
                                                          join DE in _context.DesignationMaster on U.DesignationId equals DE.DesignationId
                                                          join D in _context.DepartmentMaster on DE.DepartmentId equals D.DepartmentId
                                                          where A.IncidentId == incidentOpinion.IncidentId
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
    .Replace("{{IncidentDepartment}}", result.DepartmentName ?? "")
    .Replace("{{LocationDetails}}", "Not Applicable")
    .Replace("{{Task}}", "Incident Investigation")
    .Replace("{{Purpose}}", "Submission")
    .Replace("{{SubmittedOn}}", incidentOpinion.ResponseDate?.ToString("dd-MMM-yyyy HH:mm") ?? "")
    .Replace("{{SubmittedBy}}", result.DesignationName ?? "")
    .Replace("{{Department/Speciality}}", result.DepartmentName ?? "")
    .Replace("{{Designation}}", result.DesignationName ?? "")
    .Replace("{{Comments}}", result.DesignationName ?? "")
    .Trim();
                        // Prepare mail parameters
                        var sendMailParams = new SendMailParams
                        {
                            FacilityId = (int)incidentOpinion.FacilityId,
                            ModuleId = incidentOpinion.ModuleId,
                            MenuId = incidentOpinion.MenuId,
                            TemplateId = notificationTemplates.TemplateId,
                            ToUser = toUserList,
                            CCMailId = ccMailIds.Any() ? ccMailIds : null,
                            MailSubject = notificationTemplates.MailSubject.Replace("{0}", result.IncidentNo),
                            HTMLTemplate = existingTemplate,
                            LoginUserId = (int)incidentOpinion.LoginUserId,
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
                await _errorLogService.LogErrorAsync(incidentOpinion.ModuleId, incidentOpinion.MenuId, "IncidentOpinionCreationMailTrigger - Repository", ex.Message, ex.StackTrace, incidentOpinion.LoginUserId);
                //throw new InvalidOperationException("Mail not Triggerd");
                // throw new Exception("Mail Issue", ex);
            }
        }

        #region Incident Approval
        public async Task<List<IncidentApprovalOpinion>> GetIncidentApprovalOpinion(long IncidentId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                // Fetching assigned investigators data
                var incidentAssignedOpinions = await (
                    from a in _context.IncidentOpinion
                    where a.IncidentId == IncidentId && a.RequestorType == "Quality User" && !a.IsDelete
                    join b in _context.UserMaster on a.OpinionUserId equals b.UserId
                    join c in _context.DepartmentMaster on b.DepartmentId equals c.DepartmentId
                    join d in _context.DesignationMaster on b.DesignationId equals d.DesignationId
                    join F in _context.Facility on b.DefaultFacilityId equals F.FacilityId
                    join CP in _context.Company on F.CompanyId equals CP.CompanyId
                    select new IncidentApprovalOpinion
                    {
                        OpinionId = a.OpinionId,
                        OpinionNo = a.OpinionNo,
                        IncidentId = a.IncidentId,
                        RequestedUserId = a.RequestedUserId,
                        RequestedDate = a.RequestedDate,
                        RequestorComments = a.RequestorComments,
                        OpinionUserId = a.OpinionUserId,
                        FacilityName = CP.CompanyName + " - " + F.FacilityName,
                        OpinionUserName = b.UserName,
                        Department = c.DepartmentName,
                        Designation = d.DesignationName,
                        ResponseDate = a.ResponseDate,
                        OpinionComments = a.OpinionComments,
                        OpinionStatus = a.OpinionStatus
                    }
                ).ToListAsync();

                return incidentAssignedOpinions;
            }
            catch (Exception ex)
            {
                // Log the error and rethrow if necessary
                await _errorLogService.LogErrorAsync(
                    ModuleId,
                    MenuId,
                    "GetIncidentApprovalOpinion - Repository",
                    ex.Message,
                    ex.StackTrace,
                    (int)LoginUserId
                );
                throw;
            }
        }
        #endregion
    }
}
