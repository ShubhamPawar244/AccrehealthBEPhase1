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
using Microsoft.IdentityModel.Tokens;
using Microsoft.Data.OData.Query.SemanticAst;
using WebAPI.Helpers.Common.Contracts;
using WebAPI.Respository.Contracts.Common;
using System.Text.RegularExpressions;

namespace WebAPI.Respository.Implementation.Incident
{
    public class SearchIncidentRepo : ISearchIncidentRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IConfiguration _configuration;
        private readonly IEventLogService _eventLogService;
        protected IStoredProcedureHelper _storedProcedureHelper;
        protected ISendNotification _sendNotification;
        public readonly INotificationCustomMailRecipientRepo _notificationCustomMailRecipientRepository;
        public SearchIncidentRepo(AppDbContext context, IErrorLogService errorLogService, IConfiguration configuration, IEventLogService eventLogService, IStoredProcedureHelper storedProcedureHelper, ISendNotification sendNotification, INotificationCustomMailRecipientRepo notificationCustomMailRecipientRepository)
        {
            _context = context;
            _configuration = configuration;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
            _storedProcedureHelper = storedProcedureHelper;
            _sendNotification = sendNotification;
            _notificationCustomMailRecipientRepository = notificationCustomMailRecipientRepository;
        }

        public async Task<object> PageLoadData(int ModuleId, int MenuId, long LoginUserId, int HeaderFacilityId)
        {
            try
            {

                var facilityList = await (from F in _context.Facility
                                          join C in _context.Company on F.CompanyId equals C.CompanyId
                                          where F.IsDelete == false && F.FacilityId != 1 && F.IsActive == true
                                          select new
                                          {
                                              F.FacilityId,
                                              FacilityName = $"{C.CompanyName}-{F.FacilityName}",
                                              F.FacilityCode
                                          }).ToListAsync();
                var departmentList = await (from D in _context.DepartmentMaster
                                            where D.IsDelete == false && D.FacilityId == HeaderFacilityId
                                            select new
                                            {
                                                D.DepartmentId,
                                                D.DepartmentName
                                            }).ToListAsync();

                var excludedStatusIds = new[] { 1, 2 }; // Define the excluded status IDs
                var incidentNoList = await (from D in _context.ReportIncident
                                        where D.IsDelete == false &&
                                              D.FacilityId == HeaderFacilityId &&
                                              !excludedStatusIds.Contains(D.IncidentStatusId) // Use Contains for NOT IN
                                        select new
                                        {
                                            D.IncidentId,
                                            D.IncidentNo
                                        }).ToListAsync();

                var incidentDetailList = await (from IS in _context.IncidentSubCategory
                                            join ID in _context.IncidentDetail
                                                on IS.SubCategoryId equals ID.SubCategoryId into IncidentDetailsGroup
                                            from ID in IncidentDetailsGroup.DefaultIfEmpty() // Left join for IncidentDetail
                                            where IS.IsDelete == false && IS.FacilityId == HeaderFacilityId
                                                  && (ID == null || (ID.IsDelete == false && ID.FacilityId == HeaderFacilityId))
                                            select new
                                            {
                                                IncidentDetailId = ID != null ? ID.IncidentDetailId : IS.SubCategoryId,
                                                IncidentDetail = ID != null
                                                    ? IS.SubCategory + "/" + ID.IncidentDetail
                                                    : IS.SubCategory
                                            }).ToListAsync();

                var incidentTypeList = await (from D in _context.IncidentType
                                            where D.IsDelete == false && D.FacilityId == HeaderFacilityId
                                            select new
                                            {
                                                D.IncidentTypeId,
                                                D.IncidentTypeName
                                            }).ToListAsync();

                var personInvolvedList = new List<(string Name, string Code)>
                                            {
                                                ("Staff", "StaffInvolved"),
                                                ("Patient", "PatientInvolved"),
                                                ("Family/Relatives", "CompanionInvolved"),
                                                ("Visitor", "VisitorInvolved"),
                                                ("Outsourced Staff", "OutSourcedStaffInvolved"),
                                                ("Others", "OthersInvolved")
                                            };

                var harmLevelList = await (from D in _context.IncidentHarmLevel
                                              where D.IsDelete == false && D.FacilityId == HeaderFacilityId
                                              select new
                                              {
                                                  D.IncidentHarmLevelId,
                                                  D.IncidentHarmLevel
                                              }).ToListAsync();

                var incidentRiskLevelList = await (from D in _context.IncidentRiskLevel
                                           where D.IsDelete == false && D.FacilityId == HeaderFacilityId
                                           select new
                                           {
                                               D.IncidentRiskLevelId,
                                               D.IncidentRiskLevel
                                           }).ToListAsync();

                var dayOfWeekList = new List<object>
                    {
                        new { DayOfWeek = "All" },
                        new { DayOfWeek = "Monday" },
                        new { DayOfWeek = "Tuesday" },
                        new { DayOfWeek = "Wednesday" },
                        new { DayOfWeek = "Thursday" },
                        new { DayOfWeek = "Friday" },
                        new { DayOfWeek = "Saturday" },
                        new { DayOfWeek = "Sunday" }
                    };

                var incidentOverAllStatusList = new List<object>
                    {
                        new { Status = "All" },
                        new { Status = "Open" },
                        new { Status = "In Progress" },
                        new { Status = "Closed" },
                        new { Status = "Rejected" }
                    };

                var incidentDetailStatusList = await (from D in _context.IncidentStatus
                                                   select new
                                                   {
                                                       D.IncidentStatusId,
                                                       D.DisplayName
                                                   }).ToListAsync();
                var yearList = await (from D in _context.ReportIncident
                                      select new
                                      {
                                          Year = D.ReportingDateTime.Year // Accessing the Year property of DateTime
                                      })
                                      .Distinct()
                                      .ToListAsync();

                var overAllTATCompliance = new List<object>
                    {
                        new { Value = "Yes" },
                        new { Value = "No" },

                    };

                var responsibleStaffList = await (from U in _context.UserMaster
                                       join D in _context.DepartmentMaster on U.DepartmentId equals D.DepartmentId
                                       join De in _context.DesignationMaster on U.DesignationId equals De.DesignationId
                                       join F in _context.Facility on U.DefaultFacilityId equals F.FacilityId
                                       where U.IsDelete == false && U.ActiveStatus == "Active"
                                       && F.IsActive == true && F.IsDelete == false && U.DefaultFacilityId == HeaderFacilityId
                                       && !(new int?[] { 1, 2 }.Contains(U.StaffCategoryId))
                                       select new
                                       {
                                           U.UserId,
                                           U.UserName,
                                           U.EmployeeID,
                                           D.DepartmentName,
                                           D.DepartmentId,
                                           De.DesignationName,
                                           De.DesignationId
                                       }).ToListAsync();

                var response = new
                {
                    FacilityList = facilityList,
                    DepartmentList = departmentList,
                    IncidentNoList = incidentNoList,
                    IncidentDetailList = incidentDetailList,
                    IncidentTypeList = incidentTypeList,
                    PatientInvolvedList = personInvolvedList,
                    HarmLevelList = harmLevelList,
                    IncidentRiskLevelList = incidentRiskLevelList,
                    DayOfWeekList = dayOfWeekList,
                    IncidentDetailedStatusList = incidentDetailStatusList,
                    IncidentOverAllStatusList = incidentOverAllStatusList,
                    YearList = yearList,
                    OverAllTATCompliance = overAllTATCompliance,
                    ResponsibleStaffList = responsibleStaffList
                };

                return Task.FromResult((object)response);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "PageLoadData - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);
                throw;
            }
        }

        public async Task<object> AllIncidentTabAccessRights(int ModuleId, int MenuId, long LoginUserId, int HeaderFacilityId)
        {
            try
            {

                // Define the parameters
                var parameters = new Dictionary<string, object>
                    {
                        { "@UserId", LoginUserId },
                        { "@FacilityId", HeaderFacilityId }
                    };

                var dataSet = await _storedProcedureHelper.ExecuteStoredProcedureAsync("IM_SP_SearchIncident_AllIncident_AccessRights", parameters);

                var response = new
                {
                    RightsDetail = dataSet,
                };

                return Task.FromResult((object)response);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "AllIncidentTabAccessRights - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);
                throw;
            }
        }
        public async Task<PaginatedResponse<SubmittedIncidentView>> GetIncidentSubmitted(SubmittedByMeListParams submittedByMeListParams)
        {
            try
            {
                // Start building the base query
                var query = from searchIncident in _context.SearchIncidentView
                            select new { SearchIncident = searchIncident };
                // Apply initial filter for IsDelete
                query = query.Where(x => x.SearchIncident.ReportedUserId == submittedByMeListParams.LoginUserId);

                // FacilityId filter
                if (!string.IsNullOrEmpty(submittedByMeListParams.FacilityId))
                {
                    var facilityIds = submittedByMeListParams.FacilityId
                                      .Split(',')
                                      .Select(id => int.Parse(id.Trim()))
                                      .ToList();

                    query = query.Where(x => facilityIds.Contains((int)x.SearchIncident.FacilityId));
                }
                else
                {
                    query = query.Where(x => x.SearchIncident.FacilityId == submittedByMeListParams.HeaderFacilityId);
                }

                if (submittedByMeListParams.IncidentFromDate.HasValue && submittedByMeListParams.IncidentToDate.HasValue)
                {
                    query = query.Where(x => x.SearchIncident.IncidentDateTime >= submittedByMeListParams.IncidentFromDate
                                             && x.SearchIncident.IncidentDateTime <= submittedByMeListParams.IncidentToDate);
                }
                // IncidentId filter
                if (submittedByMeListParams.IncidentId > 0)
                {
                    query = query.Where(x => x.SearchIncident.IncidentId == submittedByMeListParams.IncidentId);
                }
                if (submittedByMeListParams.IncidentTypeId > 0)
                {
                    query = query.Where(x => x.SearchIncident.IncidentTypeId == submittedByMeListParams.IncidentTypeId);
                }

                if (submittedByMeListParams.IncidentDetailId > 0)
                {
                    query = query.Where(x => x.SearchIncident.IncidentDetailId == submittedByMeListParams.IncidentDetailId);
                }
                if (submittedByMeListParams.IncidentHarmLevelId > 0)
                {
                    query = query.Where(x => x.SearchIncident.IncidentHarmLevelId == submittedByMeListParams.IncidentHarmLevelId);
                }
                if (submittedByMeListParams.IncidentStatusId > 0)
                {
                    query = query.Where(x => x.SearchIncident.IncidentStatusId == submittedByMeListParams.IncidentStatusId);
                }
                if (!string.IsNullOrEmpty(submittedByMeListParams.OverAllIncidentStatus) && submittedByMeListParams.OverAllIncidentStatus != "All")
                {
                    query = query.Where(x => x.SearchIncident.OverAllIncidentStatus == submittedByMeListParams.OverAllIncidentStatus);
                }
                if (submittedByMeListParams.DepartmentId > 0)
                {
                    query = query.Where(x => x.SearchIncident.DepartmentId == submittedByMeListParams.DepartmentId);
                }
                if (submittedByMeListParams.IncidentRiskLevelId > 0)
                {
                    query = query.Where(x => x.SearchIncident.IncidentRiskLevelId == submittedByMeListParams.IncidentRiskLevelId);
                }
                if (!string.IsNullOrEmpty(submittedByMeListParams.PersonInvolved))
                {
                    if (submittedByMeListParams.PersonInvolved.Contains("StaffInvolved"))
                    {
                        query = query.Where(x => x.SearchIncident.StaffInvolved == true);
                    }
                    if (submittedByMeListParams.PersonInvolved.Contains("PatientInvolved"))
                    {
                        query = query.Where(x => x.SearchIncident.PatientInvolved == true);
                    }
                    if (submittedByMeListParams.PersonInvolved.Contains("CompanionInvolved"))
                    {
                        query = query.Where(x => x.SearchIncident.CompanionInvolved == true);
                    }
                    if (submittedByMeListParams.PersonInvolved.Contains("VisitorInvolved"))
                    {
                        query = query.Where(x => x.SearchIncident.VisitorInvolved == true);
                    }
                    if (submittedByMeListParams.PersonInvolved.Contains("OutSourcedStaffInvolved"))
                    {
                        query = query.Where(x => x.SearchIncident.OutSourcedStaffInvolved == true);
                    }
                    if (submittedByMeListParams.PersonInvolved.Contains("OthersInvolved"))
                    {
                        query = query.Where(x => x.SearchIncident.OthersInvolved == true);
                    }

                }
                if (!string.IsNullOrEmpty(submittedByMeListParams.ReportingYear))
                {
                    var yearList = submittedByMeListParams.ReportingYear.Split(',').Select(int.Parse).ToList();
                    query = query.Where(x => yearList.Contains(x.SearchIncident.ReportingYear));
                }
                if (string.IsNullOrEmpty(submittedByMeListParams.ReportingYear))
                {
                    var yearOnly = DateTime.Now.Year;
                    query = query.Where(x => x.SearchIncident.ReportingYear == yearOnly);
                }
                if (!string.IsNullOrEmpty(submittedByMeListParams.DayOfWeek) && submittedByMeListParams.DayOfWeek != "All")
                {
                    query = query.Where(x => x.SearchIncident.DayOfWeek == submittedByMeListParams.DayOfWeek);
                }

                // Additional joins and result projection
                var resultQuery = from q in query
                                  select new SubmittedIncidentView
                                  {                                     
                                      IncidentId = q.SearchIncident.IncidentId,
                                      FacilityName = q.SearchIncident.FacilityName,
                                      IncidentDate = q.SearchIncident.IncidentDateTime,
                                      ReportedDate = q.SearchIncident.ReportingDateTime,
                                      IncidentNumber = q.SearchIncident.IncidentNo,
                                      IsSentinel = q.SearchIncident.IsSentinel== true? "Yes" : "No",
                                      AffectedCategoryCode = q.SearchIncident.AffectedCategoryCode,
                                      AffectedCategory = q.SearchIncident.AffectedCategory,
                                      MainCategoryCode = q.SearchIncident.MainCategoryCode,
                                      MainCategory = q.SearchIncident.MainCategory,
                                      IncidentDetailCode = q.SearchIncident.IncidentDetailCode.IsNullOrEmpty()? q.SearchIncident.SubCategoryCode : q.SearchIncident.IncidentDetailCode,
                                      IncidentDetail = q.SearchIncident.IncidentDetailCode.IsNullOrEmpty() ? q.SearchIncident.SubCategory : q.SearchIncident.IncidentDetail,
                                      IncidentType = q.SearchIncident.IncidentType,
                                      Department = q.SearchIncident.DepartmentName,
                                      IncidentRiskLevel = q.SearchIncident.IncidentRiskLevel,
                                      BackGroundColorCode = q.SearchIncident.BackGroundColorCode,
                                      IncidentHarmLevel = q.SearchIncident.IncidentHarmLevel,
                                      ClosedBy = q.SearchIncident.ClosedBy,
                                      RootCause = q.SearchIncident.RootCause,
                                      LessonLearned = q.SearchIncident.LessonLearned,
                                      ResponsibleStaff = q.SearchIncident.ResponsibleStaff,
                                      RequestReceivedDate = q.SearchIncident.ReportingDateTime,
                                      DetailedIncidentStatus = q.SearchIncident.DetailedIncidentStatus,
                                      OverAllIncidentStatus = q.SearchIncident.OverAllIncidentStatus
                                  };

                // Get total record count
                var totalRecords = await resultQuery.CountAsync();

                // If no records found, return an empty response
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<SubmittedIncidentView>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<SubmittedIncidentView>()
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)submittedByMeListParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = await resultQuery
                    .Skip((submittedByMeListParams.PageIndex - 1) * submittedByMeListParams.PageSize)
                    .Take(submittedByMeListParams.PageSize)
                    .ToListAsync();

                // Return paginated response
                return new PaginatedResponse<SubmittedIncidentView>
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
                    submittedByMeListParams.ModuleId,
                    submittedByMeListParams.MenuId,
                    "GetIncidentSubmitted",
                    ex.Message,
                    ex.StackTrace,
                    submittedByMeListParams.LoginUserId);
                throw;
            }
        }

        public async Task<PaginatedResponse<AllIncidentView>> GetAllIncident(AllIncidentListParams allIncidentListParams)
        {
            try
            {
                // Start building the base query
                var query = from searchIncident in _context.SearchIncidentView
                            select new { SearchIncident = searchIncident };

                // FacilityId filter
                if (!string.IsNullOrEmpty(allIncidentListParams.FacilityId))
                {
                    var facilityIds = allIncidentListParams.FacilityId
                                      .Split(',')
                                      .Select(id => int.Parse(id.Trim()))
                                      .ToList();

                    query = query.Where(x => facilityIds.Contains((int)x.SearchIncident.FacilityId));
                }
                else
                {
                    query = query.Where(x => x.SearchIncident.FacilityId == allIncidentListParams.HeaderFacilityId);
                }

                if (allIncidentListParams.IncidentFromDate.HasValue && allIncidentListParams.IncidentToDate.HasValue)
                {
                    query = query.Where(x => x.SearchIncident.IncidentDateTime >= allIncidentListParams.IncidentFromDate
                                             && x.SearchIncident.IncidentDateTime <= allIncidentListParams.IncidentToDate);
                }
                // IncidentId filter
                if (allIncidentListParams.IncidentId > 0)
                {
                    query = query.Where(x => x.SearchIncident.IncidentId == allIncidentListParams.IncidentId);
                }
                if (allIncidentListParams.IncidentTypeId > 0)
                {
                    query = query.Where(x => x.SearchIncident.IncidentTypeId == allIncidentListParams.IncidentTypeId);
                }

                if (allIncidentListParams.IncidentDetailId > 0)
                {
                    query = query.Where(x => x.SearchIncident.IncidentDetailId == allIncidentListParams.IncidentDetailId);
                }
                if (allIncidentListParams.IncidentHarmLevelId > 0)
                {
                    query = query.Where(x => x.SearchIncident.IncidentHarmLevelId == allIncidentListParams.IncidentHarmLevelId);
                }
                if (allIncidentListParams.IncidentStatusId > 0)
                {
                    query = query.Where(x => x.SearchIncident.IncidentStatusId == allIncidentListParams.IncidentStatusId);
                }
                if (!string.IsNullOrEmpty(allIncidentListParams.OverAllIncidentStatus) && allIncidentListParams.OverAllIncidentStatus != "All")
                {
                    query = query.Where(x => x.SearchIncident.OverAllIncidentStatus == allIncidentListParams.OverAllIncidentStatus);
                }
                if (allIncidentListParams.DepartmentId > 0)
                {
                    query = query.Where(x => x.SearchIncident.DepartmentId == allIncidentListParams.DepartmentId);
                }
                if (allIncidentListParams.IncidentRiskLevelId > 0)
                {
                    query = query.Where(x => x.SearchIncident.IncidentRiskLevelId == allIncidentListParams.IncidentRiskLevelId);
                }
                if (!string.IsNullOrEmpty(allIncidentListParams.PersonInvolved))
                {
                    if (allIncidentListParams.PersonInvolved.Contains("StaffInvolved"))
                    {
                      query = query.Where(x => x.SearchIncident.StaffInvolved == true);
                    }
                    if (allIncidentListParams.PersonInvolved.Contains("PatientInvolved"))
                    {
                        query = query.Where(x => x.SearchIncident.PatientInvolved == true);
                    }
                    if (allIncidentListParams.PersonInvolved.Contains("CompanionInvolved"))
                    {
                        query = query.Where(x => x.SearchIncident.CompanionInvolved == true);
                    }
                    if (allIncidentListParams.PersonInvolved.Contains("VisitorInvolved"))
                    {
                        query = query.Where(x => x.SearchIncident.VisitorInvolved == true);
                    }
                    if (allIncidentListParams.PersonInvolved.Contains("OutSourcedStaffInvolved"))
                    {
                        query = query.Where(x => x.SearchIncident.OutSourcedStaffInvolved == true);
                    }
                    if (allIncidentListParams.PersonInvolved.Contains("OthersInvolved"))
                    {
                        query = query.Where(x => x.SearchIncident.OthersInvolved == true);
                    }

                }
                if (!string.IsNullOrEmpty( allIncidentListParams.ReportingYear ))
                {
                    var yearList = allIncidentListParams.ReportingYear.Split(',').Select(int.Parse).ToList();
                    query = query.Where(x => yearList.Contains(x.SearchIncident.ReportingYear));
                }
                if (string.IsNullOrEmpty(allIncidentListParams.ReportingYear))
                {
                    var yearOnly = DateTime.Now.Year;
                    query = query.Where(x => x.SearchIncident.ReportingYear == yearOnly);
                }
                if (!string.IsNullOrEmpty(allIncidentListParams.DayOfWeek) && allIncidentListParams.DayOfWeek != "All")
                {
                    query = query.Where(x => x.SearchIncident.DayOfWeek == allIncidentListParams.DayOfWeek);
                }
                if (!string.IsNullOrEmpty(allIncidentListParams.ResponsibleStaff))
                {
                     query = query.Where(x => x.SearchIncident.ResponsibleStaff == allIncidentListParams.ResponsibleStaff);
                }
                if (!string.IsNullOrEmpty(allIncidentListParams.OverAllTATCompliance))
                {
                     query = query.Where(x => x.SearchIncident.OverAllTATCompliance == allIncidentListParams.OverAllTATCompliance);
                }

                // Additional joins and result projection
                var resultQuery = from q in query
                                  select new AllIncidentView
                                  {
                                      IncidentId = q.SearchIncident.IncidentId,
                                      FacilityName = q.SearchIncident.FacilityName,
                                      IncidentDate = q.SearchIncident.IncidentDateTime,
                                      ReportedDate = q.SearchIncident.ReportingDateTime,
                                      IncidentNumber = q.SearchIncident.IncidentNo,
                                      IsSentinel = q.SearchIncident.IsSentinel == true ? "Yes" : "No",
                                      AffectedCategoryCode = q.SearchIncident.AffectedCategoryCode,
                                      AffectedCategory = q.SearchIncident.AffectedCategory,
                                      MainCategoryCode = q.SearchIncident.MainCategoryCode,
                                      MainCategory = q.SearchIncident.MainCategory,
                                      IncidentDetailCode = q.SearchIncident.IncidentDetailCode.IsNullOrEmpty() ? q.SearchIncident.SubCategoryCode : q.SearchIncident.IncidentDetailCode,
                                      IncidentDetail = q.SearchIncident.IncidentDetailCode.IsNullOrEmpty() ? q.SearchIncident.SubCategory : q.SearchIncident.IncidentDetail,
                                      IncidentType = q.SearchIncident.IncidentType,
                                      Department = q.SearchIncident.DepartmentName,
                                      IncidentRiskLevel = q.SearchIncident.IncidentRiskLevel,
                                      BackGroundColorCode = q.SearchIncident.BackGroundColorCode,
                                      IncidentHarmLevel = q.SearchIncident.IncidentHarmLevel,
                                      ClosedBy = q.SearchIncident.ClosedBy,
                                      RootCause = q.SearchIncident.RootCause,
                                      LessonLearned = q.SearchIncident.LessonLearned,
                                      ResponsibleStaff = q.SearchIncident.ResponsibleStaff,
                                      RequestReceivedDate = q.SearchIncident.ReportingDateTime,
                                      OverAllTAT = q.SearchIncident.OverAllTAT,
                                      OverAllTATCompliance = q.SearchIncident.OverAllTATCompliance,
                                      SpecificTAT = q.SearchIncident.SpecificTAT,
                                      SpecificTATCompliance = q.SearchIncident.SpecificTATCompliance,
                                      OverAllIncidentStatus = q.SearchIncident.OverAllIncidentStatus,
                                      DetailedIncidentStatus = q.SearchIncident.DetailedIncidentStatus,
                                      ActionCompletionStatus = q.SearchIncident.ActionCompletionStatus
                                  };

                // Get total record count
                var totalRecords = await resultQuery.CountAsync();

                // If no records found, return an empty response
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<AllIncidentView>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<AllIncidentView>()
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)allIncidentListParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = await resultQuery
                    .Skip((allIncidentListParams.PageIndex - 1) * allIncidentListParams.PageSize)
                    .Take(allIncidentListParams.PageSize)
                    .ToListAsync();

                // Return paginated response
                return new PaginatedResponse<AllIncidentView>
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
                    allIncidentListParams.ModuleId,
                    allIncidentListParams.MenuId,
                    "GetAllIncident",
                    ex.Message,
                    ex.StackTrace,
                    allIncidentListParams.LoginUserId);
                throw;
            }
        }

        public async Task<PaginatedResponse<DeletedIncidentView>> GetDeletedIncident(DeletedIncidentListParams deletedIncidentListParams)
        {
            try
            {
                // Start building the base query
                var query = from searchIncident in _context.DeletedIncidentTableView
                            select new { SearchIncident = searchIncident };

                // FacilityId filter
                if (!string.IsNullOrEmpty(deletedIncidentListParams.FacilityId))
                {
                    var facilityIds = deletedIncidentListParams.FacilityId
                                      .Split(',')
                                      .Select(id => int.Parse(id.Trim()))
                                      .ToList();

                    query = query.Where(x => facilityIds.Contains((int)x.SearchIncident.FacilityId));
                }
                else
                {
                    query = query.Where(x => x.SearchIncident.FacilityId == deletedIncidentListParams.HeaderFacilityId);
                }

                if (deletedIncidentListParams.IncidentFromDate.HasValue && deletedIncidentListParams.IncidentToDate.HasValue)
                {
                    query = query.Where(x => x.SearchIncident.IncidentDateTime >= deletedIncidentListParams.IncidentFromDate
                                             && x.SearchIncident.IncidentDateTime <= deletedIncidentListParams.IncidentToDate);
                }
                // IncidentId filter
                if (deletedIncidentListParams.IncidentId > 0)
                {
                    query = query.Where(x => x.SearchIncident.IncidentId == deletedIncidentListParams.IncidentId);
                }
                if (deletedIncidentListParams.IncidentTypeId > 0)
                {
                    query = query.Where(x => x.SearchIncident.IncidentTypeId == deletedIncidentListParams.IncidentTypeId);
                }

                if (deletedIncidentListParams.IncidentDetailId > 0)
                {
                    query = query.Where(x => x.SearchIncident.IncidentDetailId == deletedIncidentListParams.IncidentDetailId);
                }
                if (deletedIncidentListParams.IncidentHarmLevelId > 0)
                {
                    query = query.Where(x => x.SearchIncident.IncidentHarmLevelId == deletedIncidentListParams.IncidentHarmLevelId);
                }
                if (deletedIncidentListParams.DepartmentId > 0)
                {
                    query = query.Where(x => x.SearchIncident.DepartmentId == deletedIncidentListParams.DepartmentId);
                }
                if (deletedIncidentListParams.IncidentRiskLevelId > 0)
                {
                    query = query.Where(x => x.SearchIncident.IncidentRiskLevelId == deletedIncidentListParams.IncidentRiskLevelId);
                }
                if (!string.IsNullOrEmpty(deletedIncidentListParams.PersonInvolved))
                {
                    if (deletedIncidentListParams.PersonInvolved.Contains("StaffInvolved"))
                    {
                        query = query.Where(x => x.SearchIncident.StaffInvolved == true);
                    }
                    if (deletedIncidentListParams.PersonInvolved.Contains("PatientInvolved"))
                    {
                        query = query.Where(x => x.SearchIncident.PatientInvolved == true);
                    }
                    if (deletedIncidentListParams.PersonInvolved.Contains("CompanionInvolved"))
                    {
                        query = query.Where(x => x.SearchIncident.CompanionInvolved == true);
                    }
                    if (deletedIncidentListParams.PersonInvolved.Contains("VisitorInvolved"))
                    {
                        query = query.Where(x => x.SearchIncident.VisitorInvolved == true);
                    }
                    if (deletedIncidentListParams.PersonInvolved.Contains("OutSourcedStaffInvolved"))
                    {
                        query = query.Where(x => x.SearchIncident.OutSourcedStaffInvolved == true);
                    }
                    if (deletedIncidentListParams.PersonInvolved.Contains("OthersInvolved"))
                    {
                        query = query.Where(x => x.SearchIncident.OthersInvolved == true);
                    }

                }
                if (!string.IsNullOrEmpty(deletedIncidentListParams.ReportingYear))
                {
                    var yearList = deletedIncidentListParams.ReportingYear.Split(',').Select(int.Parse).ToList();
                    query = query.Where(x => yearList.Contains(x.SearchIncident.ReportingYear));
                }
                if (string.IsNullOrEmpty(deletedIncidentListParams.ReportingYear))
                {
                    var yearOnly = DateTime.Now.Year;
                    query = query.Where(x => x.SearchIncident.ReportingYear == yearOnly);
                }
                if (!string.IsNullOrEmpty(deletedIncidentListParams.DayOfWeek) && deletedIncidentListParams.DayOfWeek != "All")
                {
                    query = query.Where(x => x.SearchIncident.DayOfWeek == deletedIncidentListParams.DayOfWeek);
                }

                // Additional joins and result projection
                var resultQuery = from q in query
                                  select new DeletedIncidentView
                                  {
                                      DeletedIncidentLogId = q.SearchIncident.DeletedIncidentLogId,
                                      IncidentId = q.SearchIncident.IncidentId,
                                      FacilityName = q.SearchIncident.FacilityName,
                                      IncidentDate = q.SearchIncident.IncidentDateTime,
                                      ReportedDate = q.SearchIncident.ReportingDateTime,
                                      IncidentNumber = q.SearchIncident.IncidentNo,
                                      IsSentinel = q.SearchIncident.IsSentinel == true ? "Yes" : "No",
                                      AffectedCategoryCode = q.SearchIncident.AffectedCategoryCode,
                                      AffectedCategory = q.SearchIncident.AffectedCategory,
                                      MainCategoryCode = q.SearchIncident.MainCategoryCode,
                                      MainCategory = q.SearchIncident.MainCategory,
                                      IncidentDetailCode = q.SearchIncident.IncidentDetailCode.IsNullOrEmpty() ? q.SearchIncident.SubCategoryCode : q.SearchIncident.IncidentDetailCode,
                                      IncidentDetail = q.SearchIncident.IncidentDetailCode.IsNullOrEmpty() ? q.SearchIncident.SubCategory : q.SearchIncident.IncidentDetail,
                                      IncidentType = q.SearchIncident.IncidentType,
                                      Department = q.SearchIncident.DepartmentName,
                                      IncidentRiskLevel = q.SearchIncident.IncidentRiskLevel,
                                      BackGroundColorCode = q.SearchIncident.BackGroundColorCode,
                                      IncidentHarmLevel = q.SearchIncident.IncidentHarmLevel,
                                      ClosedBy = q.SearchIncident.ClosedBy,
                                      ClosedDate = q.SearchIncident.IncidentClosureDate.IsNullOrEmpty() ? "Not Applicable" : q.SearchIncident.IncidentClosureDate.ToString(),
                                      RootCause = q.SearchIncident.RootCause,
                                      LessonLearned = q.SearchIncident.LessonLearned,
                                      RequestReceivedDate = q.SearchIncident.RequestReceivedDate,
                                      DeletedBy = q.SearchIncident.DeletedBy,
                                      DeletedOn = q.SearchIncident.DeletedOn,
                                      DeletedReason = q.SearchIncident.DeletedReason,
                                      DeletedType = q.SearchIncident.DeletedType
                                  };

                // Get total record count
                var totalRecords = await resultQuery.CountAsync();

                // If no records found, return an empty response
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<DeletedIncidentView>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<DeletedIncidentView>()
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)deletedIncidentListParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = await resultQuery
                    .Skip((deletedIncidentListParams.PageIndex - 1) * deletedIncidentListParams.PageSize)
                    .Take(deletedIncidentListParams.PageSize)
                    .ToListAsync();

                // Return paginated response
                return new PaginatedResponse<DeletedIncidentView>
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
                    deletedIncidentListParams.ModuleId,
                    deletedIncidentListParams.MenuId,
                    "GetDeletedIncident",
                    ex.Message,
                    ex.StackTrace,
                    deletedIncidentListParams.LoginUserId);
                throw;
            }
        }

        public async Task<object> GetIncidentNotificationHistory(int ModuleId, int MenuId, long LoginUserId, long IncidentId)
        {
            try
            {
                var IncidentNo = await _context.ReportIncident.Where(r => r.IncidentId == IncidentId).Select(r => r.IncidentNo).FirstOrDefaultAsync();

                // Define the parameters
                var parameters = new Dictionary<string, object>
                    {
                        { "@IncidentId", IncidentId }
                    };

                var dataSet = await _storedProcedureHelper.ExecuteStoredProcedureAsync("GetIncidentHistory", parameters);
                var incidentHistoryList = new List<IncidentHistoryList>();
                if (dataSet.Tables.Count > 0)
                {
                    // First result set
                    var table1 = dataSet.Tables[0];
                    foreach (DataRow row in table1.Rows)
                    {


                        incidentHistoryList.Add(new IncidentHistoryList
                        {
                            Task = row["Task"].ToString(),
                            ResponsibleStaff = row["ResponsibleStaff"].ToString(),
                            Department = row["Department"].ToString(),
                            RequestReceivedDate = row["RequestReceivedDate"].ToString(),
                            CompletedDate = row["CompletedDate"].ToString(),
                        });
                    }
                }

                var rawNotificationList = await (from M in _context.MailLog
                                                 join T in _context.NotificationTemplate on M.TemplateId equals T.TemplateId
                                                 join MT in _context.NotificationTaskList on T.MailTaskId equals MT.MailTaskId
                                                 join CU in _context.UserMaster on M.CreatedBy equals CU.UserId
                                                 where M.IsDelete == false
                                                   && M.ReferenceNo == IncidentNo
                                                   && M.ToUserId != null
                                                   && M.ToUserId != ""
                                                 select new
                                                 {
                                                     Task = MT.MailTask,
                                                     M.MailSubject,
                                                     M.ToMailId, // Keep as a string
                                                     M.ToUserId, // Keep as a string
                                                     SubmittedBy = CU.UserName,
                                                     SentDateTime = M.CreatedDate,
                                                     Remarks = M.ReminderRemarks,
                                                     M.TemplateId
                                                 }).OrderBy(M=> M.TemplateId).ToListAsync();


                // Process the data in-memory to split the ToMailId and ToUserId
                var notificationList = rawNotificationList
                    .SelectMany(notification => notification.ToMailId.Split(',', StringSplitOptions.RemoveEmptyEntries).Select((mailId, index) =>
                    {
                        // Safely parse ToUserId and map to UserName
                        var userIds = notification.ToUserId.Split(',', StringSplitOptions.RemoveEmptyEntries);
                        var userName = index < userIds.Length && int.TryParse(userIds[index], out var userId)
                            ? _context.UserMaster.FirstOrDefault(u => u.UserId == userId)?.UserName ?? "" : "";

                        return new
                        {
                            notification.Task,
                            notification.MailSubject,
                            MailId = mailId,
                            UserName = userName,
                            notification.SubmittedBy,
                            SentDateTime = notification.SentDateTime.HasValue ? notification.SentDateTime.Value.ToString("dd-MM-yyyy HH:mm") : "",
                            notification.Remarks
                        };
                    }))
                    .ToList();

                // Delete Type list of values Dropdown binding
                // Define the parameters for Delete List Type
                var parameters1 = new Dictionary<string, object>
                    {
                        { "@IncidentId", IncidentId }
                    };

                var dataSet1 = await _storedProcedureHelper.ExecuteStoredProcedureAsync("IM_GetDeletionListById", parameters1);
                var deleteTypeList = new List<DeleteTypeList>();
                if (dataSet1.Tables.Count > 0)
                {
                    // First result set
                    var table1 = dataSet1.Tables[0];
                    foreach (DataRow row in table1.Rows)
                    {


                        deleteTypeList.Add(new DeleteTypeList
                        {
                            Task = row["Task"].ToString(),
                            IncidentStatus = row["IncidentStatus"].ToString(),
                            SpecificTableRecordId = (long)row["SpecificTableRecordId"],
                            IncidentId = (long)row["IncidentId"]
                        });
                    }
                }


                var response = new
                {
                    IncidentHistoryList = incidentHistoryList,
                    NotificationList = notificationList,
                    DeleteTypeList = deleteTypeList
                };

                return Task.FromResult((object)response);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetIncidentNotificationHistory - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);
                throw;
            }
        }

        public async Task<DeleteTypeList> DeleteIncident(DeletedIncidentParams deletedIncidentParams)
        {
            try
            {
                var IncidentNo = await _context.ReportIncident.Where(r => r.IncidentId == deletedIncidentParams.DeleteTypeList.IncidentId).Select(r => r.IncidentNo).FirstOrDefaultAsync();

                // Define the parameters
                var parameters = new Dictionary<string, object>
                    {
                        { "@IncidentId", deletedIncidentParams.DeleteTypeList.IncidentId },
                        { "@IncidentStatus", deletedIncidentParams.DeleteTypeList.IncidentStatus },
                        { "@IncidentTask", deletedIncidentParams.DeleteTypeList.Task },
                        { "@SpecificTableRecordId", deletedIncidentParams.DeleteTypeList.SpecificTableRecordId },
                        { "@LoginUserId", deletedIncidentParams.LoginUserId },
                        { "@Remarks", deletedIncidentParams.Remarks }
                    };

                var dataSet = await _storedProcedureHelper.ExecuteStoredProcedureAsync("IM_IncidentDeletionById", parameters);
                var deleteTypeList = new List<DeleteTypeList>();
                var task = "";
                if (dataSet.Tables.Count > 0)
                {
                    // First result set
                    var table1 = dataSet.Tables[0];
                    if (table1.Rows[0]["Status"].ToString() == "Success")
                    {
                        task = "Success";
                    }
                    else
                    {
                        task = "Failed";
                    }
                }

                // Return paginated response
                return new DeleteTypeList
                {
                    Task = task,
                    IncidentStatus = IncidentNo,
                    IncidentId = deletedIncidentParams.DeleteTypeList.IncidentId,
                    SpecificTableRecordId = deletedIncidentParams.DeleteTypeList.SpecificTableRecordId
                };
            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(
                    deletedIncidentParams.ModuleId,
                    deletedIncidentParams.MenuId,
                    "Deleted Incident",
                    ex.Message,
                    ex.StackTrace,
                    deletedIncidentParams.LoginUserId);
                throw;
            }
        }
        public async Task<List<object>> DownloadDataIncidentSubmitted(SubmittedByMeListParams submittedByMeListParams)
        {
            try
            {
                var query = from searchIncident in _context.SearchIncidentView
                            select new { SearchIncident = searchIncident };
                // Apply initial filter for IsDelete
                query = query.Where(x => x.SearchIncident.ReportedUserId == submittedByMeListParams.LoginUserId);

                // FacilityId filter
                if (!string.IsNullOrEmpty(submittedByMeListParams.FacilityId))
                {
                    var facilityIds = submittedByMeListParams.FacilityId
                                      .Split(',')
                                      .Select(id => int.Parse(id.Trim()))
                                      .ToList();

                    query = query.Where(x => facilityIds.Contains((int)x.SearchIncident.FacilityId));
                }
                else
                {
                    query = query.Where(x => x.SearchIncident.FacilityId == submittedByMeListParams.HeaderFacilityId);
                }

                if (submittedByMeListParams.IncidentFromDate.HasValue && submittedByMeListParams.IncidentToDate.HasValue)
                {
                    query = query.Where(x => x.SearchIncident.IncidentDateTime >= submittedByMeListParams.IncidentFromDate
                                             && x.SearchIncident.IncidentDateTime <= submittedByMeListParams.IncidentToDate);
                }
                // IncidentId filter
                if (submittedByMeListParams.IncidentId > 0)
                {
                    query = query.Where(x => x.SearchIncident.IncidentId == submittedByMeListParams.IncidentId);
                }
                if (submittedByMeListParams.IncidentTypeId > 0)
                {
                    query = query.Where(x => x.SearchIncident.IncidentTypeId == submittedByMeListParams.IncidentTypeId);
                }

                if (submittedByMeListParams.IncidentDetailId > 0)
                {
                    query = query.Where(x => x.SearchIncident.IncidentDetailId == submittedByMeListParams.IncidentDetailId);
                }
                if (submittedByMeListParams.IncidentHarmLevelId > 0)
                {
                    query = query.Where(x => x.SearchIncident.IncidentHarmLevelId == submittedByMeListParams.IncidentHarmLevelId);
                }
                if (submittedByMeListParams.IncidentStatusId > 0)
                {
                    query = query.Where(x => x.SearchIncident.IncidentStatusId == submittedByMeListParams.IncidentStatusId);
                }
                if (!string.IsNullOrEmpty(submittedByMeListParams.OverAllIncidentStatus) && submittedByMeListParams.OverAllIncidentStatus != "All")
                {
                    query = query.Where(x => x.SearchIncident.OverAllIncidentStatus == submittedByMeListParams.OverAllIncidentStatus);
                }
                if (submittedByMeListParams.DepartmentId > 0)
                {
                    query = query.Where(x => x.SearchIncident.DepartmentId == submittedByMeListParams.DepartmentId);
                }
                if (submittedByMeListParams.IncidentRiskLevelId > 0)
                {
                    query = query.Where(x => x.SearchIncident.IncidentRiskLevelId == submittedByMeListParams.IncidentRiskLevelId);
                }
                if (!string.IsNullOrEmpty(submittedByMeListParams.PersonInvolved))
                {
                    if (submittedByMeListParams.PersonInvolved.Contains("StaffInvolved"))
                    {
                        query = query.Where(x => x.SearchIncident.StaffInvolved == true);
                    }
                    if (submittedByMeListParams.PersonInvolved.Contains("PatientInvolved"))
                    {
                        query = query.Where(x => x.SearchIncident.PatientInvolved == true);
                    }
                    if (submittedByMeListParams.PersonInvolved.Contains("CompanionInvolved"))
                    {
                        query = query.Where(x => x.SearchIncident.CompanionInvolved == true);
                    }
                    if (submittedByMeListParams.PersonInvolved.Contains("VisitorInvolved"))
                    {
                        query = query.Where(x => x.SearchIncident.VisitorInvolved == true);
                    }
                    if (submittedByMeListParams.PersonInvolved.Contains("OutSourcedStaffInvolved"))
                    {
                        query = query.Where(x => x.SearchIncident.OutSourcedStaffInvolved == true);
                    }
                    if (submittedByMeListParams.PersonInvolved.Contains("OthersInvolved"))
                    {
                        query = query.Where(x => x.SearchIncident.OthersInvolved == true);
                    }

                }
                if (!string.IsNullOrEmpty(submittedByMeListParams.ReportingYear))
                {
                    var yearList = submittedByMeListParams.ReportingYear.Split(',').Select(int.Parse).ToList();
                    query = query.Where(x => yearList.Contains(x.SearchIncident.ReportingYear));
                }
                if (string.IsNullOrEmpty(submittedByMeListParams.ReportingYear))
                {
                    var yearOnly = DateTime.Now.Year;
                    query = query.Where(x => x.SearchIncident.ReportingYear == yearOnly);
                }
                if (!string.IsNullOrEmpty(submittedByMeListParams.DayOfWeek) && submittedByMeListParams.DayOfWeek != "All")
                {
                    query = query.Where(x => x.SearchIncident.DayOfWeek == submittedByMeListParams.DayOfWeek);
                }

                // Additional joins and result projection
                var resultQuery = from q in query
                                  select new 
                                  {
                                      FacilityName = q.SearchIncident.FacilityName,
                                      IncidentDate = q.SearchIncident.IncidentDateTime,
                                      ReportedDate = q.SearchIncident.ReportingDateTime,
                                      IncidentNumber = q.SearchIncident.IncidentNo,
                                      IsSentinel = q.SearchIncident.IsSentinel == true ? "Yes" : "No",
                                      AffectedCategoryCode = q.SearchIncident.AffectedCategoryCode,
                                      AffectedCategory = q.SearchIncident.AffectedCategory,
                                      MainCategoryCode = q.SearchIncident.MainCategoryCode,
                                      MainCategory = q.SearchIncident.MainCategory,
                                      IncidentDetailCode = q.SearchIncident.IncidentDetailCode.IsNullOrEmpty() ? q.SearchIncident.SubCategoryCode : q.SearchIncident.IncidentDetailCode,
                                      IncidentDetail = q.SearchIncident.IncidentDetailCode.IsNullOrEmpty() ? q.SearchIncident.SubCategory : q.SearchIncident.IncidentDetail,
                                      IncidentType = q.SearchIncident.IncidentType,
                                      Department = q.SearchIncident.DepartmentName,
                                      IncidentRiskLevel = q.SearchIncident.IncidentRiskLevel,
                                      IncidentHarmLevel = q.SearchIncident.IncidentHarmLevel,
                                      ClosedBy = q.SearchIncident.ClosedBy,
                                      RootCause = q.SearchIncident.RootCause,
                                      LessonLearned = q.SearchIncident.LessonLearned,
                                      ResponsibleStaff = q.SearchIncident.ResponsibleStaff,
                                      RequestReceivedDate = q.SearchIncident.ReportingDateTime,
                                      DetailedIncidentStatus = q.SearchIncident.DetailedIncidentStatus,
                                      OverAllIncidentStatus = q.SearchIncident.OverAllIncidentStatus
                                  };

                // Fetch the paginated records
                var paginatedRecords = await resultQuery.ToListAsync();


                return paginatedRecords.Cast<object>().ToList();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(submittedByMeListParams.ModuleId, submittedByMeListParams.MenuId, "DownloadDataAllIncident - Repository", ex.Message, ex.StackTrace, submittedByMeListParams.LoginUserId);
                throw;
            }
        }

        public async Task<List<object>> DownloadDataAllIncident(AllIncidentListParams allIncidentListParams)
        {
            try
            {
                // Start building the base query
                var query = from searchIncident in _context.SearchIncidentView
                            select new { SearchIncident = searchIncident };

                // FacilityId filter
                if (!string.IsNullOrEmpty(allIncidentListParams.FacilityId))
                {
                    var facilityIds = allIncidentListParams.FacilityId
                                      .Split(',')
                                      .Select(id => int.Parse(id.Trim()))
                                      .ToList();

                    query = query.Where(x => facilityIds.Contains((int)x.SearchIncident.FacilityId));
                }
                else
                {
                    query = query.Where(x => x.SearchIncident.FacilityId == allIncidentListParams.HeaderFacilityId);
                }

                if (allIncidentListParams.IncidentFromDate.HasValue && allIncidentListParams.IncidentToDate.HasValue)
                {
                    query = query.Where(x => x.SearchIncident.IncidentDateTime >= allIncidentListParams.IncidentFromDate
                                             && x.SearchIncident.IncidentDateTime <= allIncidentListParams.IncidentToDate);
                }
                // IncidentId filter
                if (allIncidentListParams.IncidentId > 0)
                {
                    query = query.Where(x => x.SearchIncident.IncidentId == allIncidentListParams.IncidentId);
                }
                if (allIncidentListParams.IncidentTypeId > 0)
                {
                    query = query.Where(x => x.SearchIncident.IncidentTypeId == allIncidentListParams.IncidentTypeId);
                }

                if (allIncidentListParams.IncidentDetailId > 0)
                {
                    query = query.Where(x => x.SearchIncident.IncidentDetailId == allIncidentListParams.IncidentDetailId);
                }
                if (allIncidentListParams.IncidentHarmLevelId > 0)
                {
                    query = query.Where(x => x.SearchIncident.IncidentHarmLevelId == allIncidentListParams.IncidentHarmLevelId);
                }
                if (allIncidentListParams.IncidentStatusId > 0)
                {
                    query = query.Where(x => x.SearchIncident.IncidentStatusId == allIncidentListParams.IncidentStatusId);
                }
                if (!string.IsNullOrEmpty(allIncidentListParams.OverAllIncidentStatus) && allIncidentListParams.OverAllIncidentStatus != "All")
                {
                    query = query.Where(x => x.SearchIncident.OverAllIncidentStatus == allIncidentListParams.OverAllIncidentStatus);
                }
                if (allIncidentListParams.DepartmentId > 0)
                {
                    query = query.Where(x => x.SearchIncident.DepartmentId == allIncidentListParams.DepartmentId);
                }
                if (allIncidentListParams.IncidentRiskLevelId > 0)
                {
                    query = query.Where(x => x.SearchIncident.IncidentRiskLevelId == allIncidentListParams.IncidentRiskLevelId);
                }
                if (!string.IsNullOrEmpty(allIncidentListParams.PersonInvolved))
                {
                    if (allIncidentListParams.PersonInvolved.Contains("StaffInvolved"))
                    {
                        query = query.Where(x => x.SearchIncident.StaffInvolved == true);
                    }
                    if (allIncidentListParams.PersonInvolved.Contains("PatientInvolved"))
                    {
                        query = query.Where(x => x.SearchIncident.PatientInvolved == true);
                    }
                    if (allIncidentListParams.PersonInvolved.Contains("CompanionInvolved"))
                    {
                        query = query.Where(x => x.SearchIncident.CompanionInvolved == true);
                    }
                    if (allIncidentListParams.PersonInvolved.Contains("VisitorInvolved"))
                    {
                        query = query.Where(x => x.SearchIncident.VisitorInvolved == true);
                    }
                    if (allIncidentListParams.PersonInvolved.Contains("OutSourcedStaffInvolved"))
                    {
                        query = query.Where(x => x.SearchIncident.OutSourcedStaffInvolved == true);
                    }
                    if (allIncidentListParams.PersonInvolved.Contains("OthersInvolved"))
                    {
                        query = query.Where(x => x.SearchIncident.OthersInvolved == true);
                    }

                }
                if (!string.IsNullOrEmpty(allIncidentListParams.ReportingYear))
                {
                    var yearList = allIncidentListParams.ReportingYear.Split(',').Select(int.Parse).ToList();
                    query = query.Where(x => yearList.Contains(x.SearchIncident.ReportingYear));
                }
                if (string.IsNullOrEmpty(allIncidentListParams.ReportingYear))
                {
                    var yearOnly = DateTime.Now.Year;
                    query = query.Where(x => x.SearchIncident.ReportingYear == yearOnly);
                }
                if (!string.IsNullOrEmpty(allIncidentListParams.DayOfWeek) && allIncidentListParams.DayOfWeek != "All")
                {
                    query = query.Where(x => x.SearchIncident.DayOfWeek == allIncidentListParams.DayOfWeek);
                }
                if (!string.IsNullOrEmpty(allIncidentListParams.ResponsibleStaff))
                {
                    query = query.Where(x => x.SearchIncident.ResponsibleStaff == allIncidentListParams.ResponsibleStaff);
                }
                if (!string.IsNullOrEmpty(allIncidentListParams.OverAllTATCompliance))
                {
                    query = query.Where(x => x.SearchIncident.OverAllTATCompliance == allIncidentListParams.OverAllTATCompliance);
                }

                // Additional joins and result projection
                var resultQuery = from q in query
                                  select new 
                                  {
                                      FacilityName = q.SearchIncident.FacilityName,
                                      IncidentDate = q.SearchIncident.IncidentDateTime,
                                      ReportedDate = q.SearchIncident.ReportingDateTime,
                                      IncidentNumber = q.SearchIncident.IncidentNo,
                                      IsSentinel = q.SearchIncident.IsSentinel == true ? "Yes" : "No",
                                      AffectedCategoryCode = q.SearchIncident.AffectedCategoryCode,
                                      AffectedCategory = q.SearchIncident.AffectedCategory,
                                      MainCategoryCode = q.SearchIncident.MainCategoryCode,
                                      MainCategory = q.SearchIncident.MainCategory,
                                      IncidentDetailCode = q.SearchIncident.IncidentDetailCode.IsNullOrEmpty() ? q.SearchIncident.SubCategoryCode : q.SearchIncident.IncidentDetailCode,
                                      IncidentDetail = q.SearchIncident.IncidentDetailCode.IsNullOrEmpty() ? q.SearchIncident.SubCategory : q.SearchIncident.IncidentDetail,
                                      IncidentType = q.SearchIncident.IncidentType,
                                      Department = q.SearchIncident.DepartmentName,
                                      IncidentRiskLevel = q.SearchIncident.IncidentRiskLevel,
                                      IncidentHarmLevel = q.SearchIncident.IncidentHarmLevel,
                                      ClosedBy = q.SearchIncident.ClosedBy,
                                      RootCause = q.SearchIncident.RootCause,
                                      LessonLearned = q.SearchIncident.LessonLearned,
                                      ResponsibleStaff = q.SearchIncident.ResponsibleStaff,
                                      RequestReceivedDate = q.SearchIncident.ReportingDateTime,
                                      OverAllTAT = q.SearchIncident.OverAllTAT,
                                      OverAllTATCompliance = q.SearchIncident.OverAllTATCompliance,
                                      SpecificTAT = q.SearchIncident.SpecificTAT,
                                      SpecificTATCompliance = q.SearchIncident.SpecificTATCompliance,
                                      OverAllIncidentStatus = q.SearchIncident.OverAllIncidentStatus,
                                      DetailedIncidentStatus = q.SearchIncident.DetailedIncidentStatus,
                                      ActionCompletionStatus = q.SearchIncident.ActionCompletionStatus
                                  };

                var paginatedRecords = await resultQuery
                    .ToListAsync();


                return paginatedRecords.Cast<object>().ToList();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(allIncidentListParams.ModuleId, allIncidentListParams.MenuId, "DownloadDataAllIncident - Repository", ex.Message, ex.StackTrace, allIncidentListParams.LoginUserId);
                throw;
            }
        }

        public async Task<List<object>> DownloadDataDeletedIncident(DeletedIncidentListParams deletedIncidentListParams)
        {
            try
            {
                // Start building the base query
                var query = from searchIncident in _context.DeletedIncidentTableView
                            select new { SearchIncident = searchIncident };

                // FacilityId filter
                if (!string.IsNullOrEmpty(deletedIncidentListParams.FacilityId))
                {
                    var facilityIds = deletedIncidentListParams.FacilityId
                                      .Split(',')
                                      .Select(id => int.Parse(id.Trim()))
                                      .ToList();

                    query = query.Where(x => facilityIds.Contains((int)x.SearchIncident.FacilityId));
                }
                else
                {
                    query = query.Where(x => x.SearchIncident.FacilityId == deletedIncidentListParams.HeaderFacilityId);
                }

                if (deletedIncidentListParams.IncidentFromDate.HasValue && deletedIncidentListParams.IncidentToDate.HasValue)
                {
                    query = query.Where(x => x.SearchIncident.IncidentDateTime >= deletedIncidentListParams.IncidentFromDate
                                             && x.SearchIncident.IncidentDateTime <= deletedIncidentListParams.IncidentToDate);
                }
                // IncidentId filter
                if (deletedIncidentListParams.IncidentId > 0)
                {
                    query = query.Where(x => x.SearchIncident.IncidentId == deletedIncidentListParams.IncidentId);
                }
                if (deletedIncidentListParams.IncidentTypeId > 0)
                {
                    query = query.Where(x => x.SearchIncident.IncidentTypeId == deletedIncidentListParams.IncidentTypeId);
                }

                if (deletedIncidentListParams.IncidentDetailId > 0)
                {
                    query = query.Where(x => x.SearchIncident.IncidentDetailId == deletedIncidentListParams.IncidentDetailId);
                }
                if (deletedIncidentListParams.IncidentHarmLevelId > 0)
                {
                    query = query.Where(x => x.SearchIncident.IncidentHarmLevelId == deletedIncidentListParams.IncidentHarmLevelId);
                }
                if (deletedIncidentListParams.DepartmentId > 0)
                {
                    query = query.Where(x => x.SearchIncident.DepartmentId == deletedIncidentListParams.DepartmentId);
                }
                if (deletedIncidentListParams.IncidentRiskLevelId > 0)
                {
                    query = query.Where(x => x.SearchIncident.IncidentRiskLevelId == deletedIncidentListParams.IncidentRiskLevelId);
                }
                if (!string.IsNullOrEmpty(deletedIncidentListParams.PersonInvolved))
                {
                    if (deletedIncidentListParams.PersonInvolved.Contains("StaffInvolved"))
                    {
                        query = query.Where(x => x.SearchIncident.StaffInvolved == true);
                    }
                    if (deletedIncidentListParams.PersonInvolved.Contains("PatientInvolved"))
                    {
                        query = query.Where(x => x.SearchIncident.PatientInvolved == true);
                    }
                    if (deletedIncidentListParams.PersonInvolved.Contains("CompanionInvolved"))
                    {
                        query = query.Where(x => x.SearchIncident.CompanionInvolved == true);
                    }
                    if (deletedIncidentListParams.PersonInvolved.Contains("VisitorInvolved"))
                    {
                        query = query.Where(x => x.SearchIncident.VisitorInvolved == true);
                    }
                    if (deletedIncidentListParams.PersonInvolved.Contains("OutSourcedStaffInvolved"))
                    {
                        query = query.Where(x => x.SearchIncident.OutSourcedStaffInvolved == true);
                    }
                    if (deletedIncidentListParams.PersonInvolved.Contains("OthersInvolved"))
                    {
                        query = query.Where(x => x.SearchIncident.OthersInvolved == true);
                    }

                }
                if (!string.IsNullOrEmpty(deletedIncidentListParams.ReportingYear))
                {
                    var yearList = deletedIncidentListParams.ReportingYear.Split(',').Select(int.Parse).ToList();
                    query = query.Where(x => yearList.Contains(x.SearchIncident.ReportingYear));
                }
                if (string.IsNullOrEmpty(deletedIncidentListParams.ReportingYear))
                {
                    var yearOnly = DateTime.Now.Year;
                    query = query.Where(x => x.SearchIncident.ReportingYear == yearOnly);
                }
                if (!string.IsNullOrEmpty(deletedIncidentListParams.DayOfWeek) && deletedIncidentListParams.DayOfWeek != "All")
                {
                    query = query.Where(x => x.SearchIncident.DayOfWeek == deletedIncidentListParams.DayOfWeek);
                }

                // Additional joins and result projection
                var resultQuery = from q in query
                                  select new DeletedIncidentView
                                  {
                                      FacilityName = q.SearchIncident.FacilityName,
                                      IncidentDate = q.SearchIncident.IncidentDateTime,
                                      ReportedDate = q.SearchIncident.ReportingDateTime,
                                      IncidentNumber = q.SearchIncident.IncidentNo,
                                      IsSentinel = q.SearchIncident.IsSentinel == true ? "Yes" : "No",
                                      AffectedCategoryCode = q.SearchIncident.AffectedCategoryCode,
                                      AffectedCategory = q.SearchIncident.AffectedCategory,
                                      MainCategoryCode = q.SearchIncident.MainCategoryCode,
                                      MainCategory = q.SearchIncident.MainCategory,
                                      IncidentDetailCode = q.SearchIncident.IncidentDetailCode.IsNullOrEmpty() ? q.SearchIncident.SubCategoryCode : q.SearchIncident.IncidentDetailCode,
                                      IncidentDetail = q.SearchIncident.IncidentDetailCode.IsNullOrEmpty() ? q.SearchIncident.SubCategory : q.SearchIncident.IncidentDetail,
                                      IncidentType = q.SearchIncident.IncidentType,
                                      Department = q.SearchIncident.DepartmentName,
                                      IncidentRiskLevel = q.SearchIncident.IncidentRiskLevel,
                                      IncidentHarmLevel = q.SearchIncident.IncidentHarmLevel,
                                      ClosedBy = q.SearchIncident.ClosedBy,
                                      ClosedDate = q.SearchIncident.IncidentClosureDate.IsNullOrEmpty() ? "Not Applicable" : q.SearchIncident.IncidentClosureDate.ToString(),
                                      RootCause = q.SearchIncident.RootCause,
                                      LessonLearned = q.SearchIncident.LessonLearned,
                                      RequestReceivedDate = q.SearchIncident.RequestReceivedDate,
                                      DeletedBy = q.SearchIncident.DeletedBy,
                                      DeletedOn = q.SearchIncident.DeletedOn,
                                      DeletedReason = q.SearchIncident.DeletedReason,
                                      DeletedType = q.SearchIncident.DeletedType
                                  };

                var paginatedRecords = await resultQuery
                    .ToListAsync();

                return paginatedRecords.Cast<object>().ToList();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(deletedIncidentListParams.ModuleId, deletedIncidentListParams.MenuId, "DownloadDataAllIncident - Repository", ex.Message, ex.StackTrace, deletedIncidentListParams.LoginUserId);
                throw;
            }
        }

        public async Task<DeletedIncidentLogView> GetDeletedIncidentLogById(DeletedIncidentLogViewParams deletedIncidentLogViewParams)
        {
            try
            {

                var result = await (from DL in _context.DeletedIncidentLog
                                    join U in _context.UserMaster on DL.DeletedBy equals U.UserId
                                    join DS in _context.DesignationMaster on U.DesignationId equals DS.DesignationId
                                    join DP in _context.DepartmentMaster on DS.DepartmentId equals DP.DepartmentId
                                    where DL.DeletedIncidentLogId == deletedIncidentLogViewParams.DeletedIncidentLogId
                                    select new DeletedIncidentLogView
                                    {
                                        DeletedBy = DL.DeletedBy,
                                        DeletedByName = U.UserName, 
                                        Designation = DS.DesignationName, 
                                        Department = DP.DepartmentName ,
                                        DeletedDate = DL.DeletedDate,
                                        DeletedType = DL.DeletedStatus,
                                        Remarks = DL.DeletedReason,
                                        DeletedIncidentLogId = DL.DeletedIncidentLogId,
                                        IncidentId = DL.IncidentId
                                    }).FirstOrDefaultAsync();


                // Return response
                return result;
               
            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(
                    deletedIncidentLogViewParams.ModuleId,
                    deletedIncidentLogViewParams.MenuId,
                    "GetDeletedIncidentLogById - Repository",
                    ex.Message,
                    ex.StackTrace,
                    deletedIncidentLogViewParams.LoginUserId);
                throw;
            }
        }

        public async Task<object> SendReminderMail(SendReminderMailParams sendReminderMailParams)
        {
            try
            {
                ReportIncident reportIncident = new ReportIncident();
                IncidentApproval incidentApproval = new IncidentApproval();
                var incidentMailSupportingFields = new IncidentMailSupportingFields();
                reportIncident = await _context.ReportIncident.Where(r => r.IncidentId == sendReminderMailParams.IncidentId).FirstOrDefaultAsync();
                reportIncident.ModuleId = sendReminderMailParams.ModuleId;
                reportIncident.MenuId = sendReminderMailParams.MenuId;
                reportIncident.LoginUserId = sendReminderMailParams.LoginUserId;
                var websiteURL = await _context.Facility.Where(f => f.FacilityId == reportIncident.FacilityId).Select(f => f.WebsiteURL).FirstOrDefaultAsync();
                incidentMailSupportingFields.WebsiteURL = websiteURL;
                incidentMailSupportingFields.remarks = sendReminderMailParams.Remarks;

                if (reportIncident.IncidentStatusId == 2)
                {
                    var requiredData = await (from D in _context.DepartmentMaster
                                              join DE in _context.DesignationMaster on D.DepartmentId equals DE.DepartmentId
                                              where DE.DesignationId == reportIncident.ReportingStaffDesignationId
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
                             
                    //get Person Involved details
                    var personInvolved = "";
                    if (reportIncident.StaffInvolved == true)
                    {
                        personInvolved = "Staff";
                    }
                    if (reportIncident.PatientInvolved == true)
                    {
                        personInvolved = personInvolved == "" ? "Patient" : personInvolved + ", Patient";
                    }
                    if (reportIncident.CompanionInvolved == true)
                    {
                        personInvolved = personInvolved == "" ? "Companion" : personInvolved + ", Companion";
                    }
                    if (reportIncident.VisitorInvolved == true)
                    {
                        personInvolved = personInvolved == "" ? "Visitor" : personInvolved + ", Visitor";
                    }
                    if (reportIncident.OutSourcedStaffInvolved == true)
                    {
                        personInvolved = personInvolved == "" ? "Outsourced Staff" : personInvolved + ", Outsourced Staff";
                    }
                    if (reportIncident.OthersInvolved == true)
                    {
                        personInvolved = personInvolved == "" ? "Others" : personInvolved + ", Others";
                    }
                    incidentMailSupportingFields.PersonInvolved = personInvolved;
                    incidentMailSupportingFields.remarks = sendReminderMailParams.Remarks;

                    await ReportIncidentApproveMailTrigger(reportIncident, incidentMailSupportingFields);
                }
                if (reportIncident.IncidentStatusId == 3 || reportIncident.IncidentStatusId == 5 || reportIncident.IncidentStatusId == 6)
                {
                    incidentApproval = await _context.IncidentApproval.Where(r => r.IncidentId == sendReminderMailParams.IncidentId && r.IsDelete == false).FirstOrDefaultAsync();
                    incidentApproval.ModuleId = sendReminderMailParams.ModuleId;
                    incidentApproval.MenuId = sendReminderMailParams.MenuId;
                    await InvestigationRequestMailTrigger(incidentApproval, reportIncident, incidentMailSupportingFields);
                    if (reportIncident.IncidentStatusId == 6)
                    {
                        var requiredApprovalData = await (from I in _context.IncidentInvestigationApproval
                                                  join U in _context.UserMaster on I.InvestigatorId equals U.UserId
                                                  join D in _context.DepartmentMaster on U.DepartmentId equals D.DepartmentId
                                                  join DE in _context.DesignationMaster on U.DesignationId equals DE.DesignationId
                                                  where I.IncidentId == reportIncident.IncidentId && I.IsDelete == false && I.ApproverStatus == "Pending"
                                                  select new
                                                  {
                                                      I.InvestigatorId,
                                                      I.IncidentInvestigationId,
                                                      I.CreatedDate,
                                                      U.UserName,
                                                      D.DepartmentName,
                                                      DE.DesignationName
                                                  }).ToListAsync();

                        if (requiredApprovalData != null)
                        {
                            foreach (var investigationRecord in requiredApprovalData)
                            {
                                incidentMailSupportingFields.PersonInvolved = investigationRecord.UserName;
                                incidentMailSupportingFields.SupportingDate = investigationRecord.CreatedDate;
                                incidentMailSupportingFields.ReportingDepartmentName = investigationRecord.DepartmentName;
                                incidentMailSupportingFields.ReportingDesignationName = investigationRecord.DesignationName;
                                await InvestigationApproveMailTrigger(reportIncident, incidentMailSupportingFields);
                            }
                        }

                    }
                }
                if (reportIncident.IncidentStatusId == 8)
                {
                    incidentApproval = await _context.IncidentApproval.Where(r => r.IncidentId == sendReminderMailParams.IncidentId && r.IsDelete == false).FirstOrDefaultAsync();
                    incidentApproval.ModuleId = sendReminderMailParams.ModuleId;
                    incidentApproval.MenuId = sendReminderMailParams.MenuId;
                    await RootCauseAnalysisRequestMailTrigger(incidentApproval, reportIncident, incidentMailSupportingFields);
                }
                if (reportIncident.IncidentStatusId == 7)
                {
                    incidentApproval = await _context.IncidentApproval.Where(r => r.IncidentId == sendReminderMailParams.IncidentId && r.IsDelete == false).FirstOrDefaultAsync();
                    incidentApproval.ModuleId = sendReminderMailParams.ModuleId;
                    incidentApproval.MenuId = sendReminderMailParams.MenuId;
                    await IncidentClosureRequestMailTrigger(incidentApproval, reportIncident, incidentMailSupportingFields);
                }

                var IsActionPending = await (from A in _context.ReportIncident
                                       join U in _context.IncidentClosure on A.IncidentId equals U.IncidentId
                                       join DE in _context.IncidentClosure_Actions on U.IncidentClosureId equals DE.IncidentClosureId
                                       join D in _context.IncidentAction on DE.ClosureActionId equals D.ClosureActionId
                                       where A.IncidentId == sendReminderMailParams.IncidentId && D.ActionStatus == "Pending" && U.IsDelete== false && D.IsDelete == false
                                       select new
                                       {
                                           A.IncidentId
                                       }).FirstOrDefaultAsync();
                if (IsActionPending != null)
                {
                    IncidentClosure incidentClosure = await _context.IncidentClosure.Where(x => x.IncidentId == sendReminderMailParams.IncidentId && x.IsDelete == false).FirstOrDefaultAsync();
                    AdditionalFields additionalFields = new AdditionalFields();
                    var contributingSubFactors = await (from IC in _context.IncidentClosure_ContributingFactor
                                                        join CF in _context.ContributingSubFactor on IC.SubFactorId equals CF.SubFactorId
                                                        where IC.IncidentClosureId == incidentClosure.IncidentClosureId && IC.IsDelete == false
                                                        select new
                                                        {
                                                            CF.ContributingSubFactor
                                                        }).ToListAsync();

                    additionalFields.LocationDetails = incidentApproval.LocationDetials;
                    additionalFields.DepartmentName = await _context.DepartmentMaster.Where(x => x.DepartmentId == incidentApproval.DepartmentId).Select(x => x.DepartmentName).FirstOrDefaultAsync();
                    additionalFields.ContributingFactor = string.Join(",", contributingSubFactors);
                    await IncidentActionRequestMailTrigger(incidentClosure, reportIncident, additionalFields, incidentMailSupportingFields);
                }

                var response = new
                {
                    IncidentHistoryList = sendReminderMailParams.IncidentId
                };

                return Task.FromResult((object)response);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(sendReminderMailParams.ModuleId, sendReminderMailParams.MenuId, "SendReminderMail - Repository", ex.Message, ex.StackTrace, (int)sendReminderMailParams.LoginUserId);
                throw;
            }
        }

        private async Task ReportIncidentApproveMailTrigger(ReportIncident reportIncident, IncidentMailSupportingFields incidentMailSupportingFields)
        {
            try
            {
                // Passing MailTaskId 
                var MailTaskId = 10;
                dynamic notificationTemplates = (dynamic)await _sendNotification.GetNotificationTemplateAsync(MailTaskId);
                var notificationDetails = await _sendNotification.GetNotificationMailRecipientsDetails(MailTaskId, (int)reportIncident.FacilityId, reportIncident.ModuleId, reportIncident.MenuId, reportIncident.LoginUserId);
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
                        { "@FacilityId", reportIncident.FacilityId }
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
                    if (!reportIncident.MailId.IsNullOrEmpty())
                    {
                        toUserList.Add(new ToUserList
                        {
                            ToUserId = 0,
                            ToMailId = reportIncident.MailId
                        });
                    }
                    string ccMailIdString = string.Join(",", ccMailIds);

                    if (toUserList.Any())
                    {
                        var existingTemplate = !string.IsNullOrEmpty(notificationTemplates.CustomTemplate) ? notificationTemplates.CustomTemplate : notificationTemplates.DefaultTemplate;
                        //Template relavant data fetch
                        var tableImmediateAction = "";
                        if (reportIncident.IsActionTakenTable == true && existingTemplate.Contains("{{Table-ImmediateAction}}"))
                        {
                            var actionTakenTable = await (from A in _context.IncidentActionTaken
                                                          join U in _context.UserMaster on A.ResponsibleStaffId equals U.UserId
                                                          join DE in _context.DesignationMaster on U.DesignationId equals DE.DesignationId
                                                          join D in _context.DepartmentMaster on DE.DepartmentId equals D.DepartmentId
                                                          where A.IncidentId == reportIncident.IncidentId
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
                        // New remarks content to append
                        if(!string.IsNullOrEmpty(incidentMailSupportingFields.remarks)) 
                        { 
                        string RemarksContent = "<br><div style='font-size:inherit; font-family:inherit; color:inherit;'>" +
                                            "Remarks : " + incidentMailSupportingFields.remarks + "<br></div>";
                        // Regular expression to find all occurrences of { { CustomVariable} }
                        Regex regex = new Regex(@"\{\{.*?\}\}");
                        MatchCollection matches = regex.Matches(existingTemplate);

                        if (matches.Count > 0)
                        {
                            // Find the last custom variable
                            Match lastMatch = matches[matches.Count - 1];

                            // Insert new content right after the last variable
                            existingTemplate = existingTemplate.Insert(lastMatch.Index + lastMatch.Length, RemarksContent);
                        }
                        else
                        {
                            // If no custom variables are found, just append at the end
                            existingTemplate += RemarksContent;
                        }
                        }
                        existingTemplate = existingTemplate.Replace("{{IncidentNo}}", reportIncident.IncidentNo)
                                       .Replace("{{BriefDescription}}", reportIncident.BriefDescriptionOfIncident)
                                       .Replace("{{Text-ImmediateAction}}", reportIncident.ActionTaken)
                                       .Replace("{{IncidentDate}}", reportIncident.IncidentDateTime.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{ReportedDate}}", reportIncident.ReportingDateTime.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{IncidentDepartment}}", reportIncident.DepartmentName)
                                       .Replace("{{LocationDetails}}", reportIncident.LocationDetails)
                                       .Replace("{{SubmittedOn}}", reportIncident.ReportingDateTime.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{ReportedBy}}", reportIncident.Anonymous == "No" ? reportIncident.ReportingStaffName : "")
                                       .Replace("{{ReportedByDepartment}}", reportIncident.Anonymous == "No" ? incidentMailSupportingFields.ReportingDepartmentName : "")
                                       .Replace("{{ReportedByDesignation}}", reportIncident.Anonymous == "No" ? incidentMailSupportingFields.ReportingDesignationName : "")
                                       .Replace("{{Table-ImmediateAction}}", tableImmediateAction)
                                       .Replace("{{SystemDate}}", System.DateTime.Now.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{IncidentType}}", reportIncident.IncidentType)
                                       .Replace("{{PersonInvolved}}", incidentMailSupportingFields.PersonInvolved)
                                       .Replace("{{HarmLevel}}", reportIncident.IncidentHarmLevel)
                                       .Trim('"');

                        ccExistingTemplate = existingTemplate;
                        existingTemplate = existingTemplate.Replace("{{ApproveLink}}",
                                            "<div style='text-align:center; margin-top:20px;'>" +
                                            "<a href='" + websiteURL + "' style='display:inline-block; padding:12px 25px; background-color:#28a745; color:white; text-decoration:none; font-size:16px; font-weight:600; border-radius:8px; border:1px solid #218838; font-family:Lato, sans-serif; box-shadow:0px 4px 6px rgba(0,0,0,0.1); cursor:pointer; text-align:center; width:auto;'>" +
                                            "Approve Incident</a></div>");
                        ccExistingTemplate = ccExistingTemplate.Replace("{{ApproveLink}}", "");
                        // Prepare mail parameters
                        var sendMailParamsToUser = new SendMailParams
                        {
                            FacilityId = (int)reportIncident.FacilityId,
                            ModuleId = reportIncident.ModuleId,
                            MenuId = reportIncident.MenuId,
                            TemplateId = notificationTemplates.TemplateId,
                            ToUser = toUserList,
                            CCMailId = null,
                            MailSubject = notificationTemplates.MailSubject.Replace("{0}", reportIncident.IncidentNo),
                            HTMLTemplate = existingTemplate,
                            LoginUserId = (int)reportIncident.LoginUserId,
                            ReferenceNo = reportIncident.IncidentNo
                            // Add additional parameters as needed
                        };
                        var sendMailParamsCCUser = new SendMailParams
                        {
                            FacilityId = (int)reportIncident.FacilityId,
                            ModuleId = reportIncident.ModuleId,
                            MenuId = reportIncident.MenuId,
                            TemplateId = notificationTemplates.TemplateId,
                            ToUser = null,
                            CCMailId = ccMailIds.Any() ? ccMailIds : null,
                            MailSubject = notificationTemplates.MailSubject.Replace("{0}", reportIncident.IncidentNo),
                            HTMLTemplate = ccExistingTemplate,
                            LoginUserId = (int)reportIncident.LoginUserId,
                            ReferenceNo = reportIncident.IncidentNo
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
                await _errorLogService.LogErrorAsync(reportIncident.ModuleId, reportIncident.MenuId, "SearchIncident ApproveMailTrigger - Repository", ex.Message, ex.StackTrace, reportIncident.LoginUserId);
                //throw new InvalidOperationException("Mail not Triggerd");
                // throw new Exception("Mail Issue", ex);
            }
        }

        private async Task InvestigationRequestMailTrigger(IncidentApproval incidentApproval, ReportIncident reportIncident, IncidentMailSupportingFields incidentMailSupportingFields)
        {
            try
            {
                int MailTaskId = 19;

                // Passing MailTaskId 
                var notificationTemplates = (dynamic)await _sendNotification.GetNotificationTemplateAsync(MailTaskId);
                var notificationDetails = await _sendNotification.GetNotificationMailRecipientsDetails(MailTaskId, (int)incidentApproval.FacilityId, incidentApproval.ModuleId, incidentApproval.MenuId, reportIncident.LoginUserId);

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

                    var finalWebsiteURL = incidentMailSupportingFields.WebsiteURL + buttonVariables.ButtonLink;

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

                    var notification = _notificationCustomMailRecipientRepository.GetNotificationCustomMail(MailTaskId).Result.ToList();

                    var incidentInvestigationList = await (from A in _context.IncidentInvestigationMaster
                                                           join U in _context.UserMaster on A.InvestigatorId equals U.UserId
                                                           join DE in _context.DesignationMaster on U.DesignationId equals DE.DesignationId
                                                           join D in _context.DepartmentMaster on DE.DepartmentId equals D.DepartmentId
                                                           where A.IncidentApprovalId == incidentApproval.IncidentApprovalId && A.InvestigationStatus == "Pending" && A.IsDelete == false
                                                           select new
                                                           {
                                                               U.UserName,
                                                               Department = D.DepartmentName,
                                                               Designation = DE.DesignationName,
                                                               A.Comments,
                                                               A.InvestigatorId,
                                                               U.MailId
                                                           }).ToListAsync();
                    if (notification != null)
                    {
                        foreach (var notify in notification)
                        {
                            if (notify.CustomRoles == "Investigators")
                            {
                                foreach (var investigator in incidentInvestigationList)
                                {
                                    mailSendUsersList.Add(new MailSendUsersList
                                    {
                                        UserName = investigator.UserName,
                                        MailId = investigator.MailId,
                                        SenderType = notify.SenderType,
                                        UserId = investigator.InvestigatorId,
                                    });
                                }
                            }
                        }
                    }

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


                        var incidentInvestigationDictList = incidentInvestigationList
                        .Select((row, index) => new Dictionary<string, object>
                        {
                                { "S.No", index + 1 },  // Row number (starting from 1)
                                { "Investigator Name", row.UserName },
                                { "Department", row.Department },
                                { "Designation", row.Designation },
                                { "Comments", row.Comments }
                        }).ToList();

                        var tableInvestigation = "";
                        if (incidentInvestigationDictList.Any())
                        {
                            var htmllinq = new HtmlTableHelperLinqBased();
                            tableInvestigation = htmllinq.GenerateHtmlTable(incidentInvestigationDictList);
                        }
                        if (!string.IsNullOrEmpty(incidentMailSupportingFields.remarks))
                        {
                            // New remarks content to append
                            string RemarksContent = "<br><div style='font-size:inherit; font-family:inherit; color:inherit;'>" +
                                                "Remarks : " + incidentMailSupportingFields.remarks + "<br></div>";
                            // Regular expression to find all occurrences of { { CustomVariable} }
                            Regex regex = new Regex(@"\{\{.*?\}\}");
                            MatchCollection matches = regex.Matches(existingTemplate);

                            if (matches.Count > 0)
                            {
                                // Find the last custom variable
                                Match lastMatch = matches[matches.Count - 1];

                                // Insert new content right after the last variable
                                existingTemplate = existingTemplate.Insert(lastMatch.Index + lastMatch.Length, RemarksContent);
                            }
                            else
                            {
                                // If no custom variables are found, just append at the end
                                existingTemplate += RemarksContent;
                            }
                        }

                        existingTemplate = existingTemplate.Replace("{{IncidentNo}}", incidentApproval.IncidentNo)
                                       .Replace("{{IncidentDetails}}", incidentApproval.IncidentDetail == null ? incidentApproval.SubCategory ?? "-" : incidentApproval.SubCategory + " - " + incidentApproval.IncidentDetail)
                                       .Replace("{{IncidentDate}}", reportIncident.IncidentDateTime.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{ReportedDate}}", reportIncident.ReportingDateTime.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{IncidentDepartment}}", incidentApproval.DepartmentName)
                                       .Replace("{{LocationDetails}}", incidentApproval.LocationDetials)
                                       .Replace("{{SystemDate}}", System.DateTime.Now.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{Task}}", "Incident Approval")
                                       .Replace("{{Purpose}}", "Submission")
                                       .Replace("{{AssignedOn}}", incidentApproval.CreatedDate.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{AssignedBy}}", staffData.StaffName)
                                       .Replace("{{Department}}", staffData.Department)
                                       .Replace("{{Designation}}", staffData.Designation)
                                       .Replace("{{ApprovalStatus}}", incidentApproval.ApproverStatus)
                                       .Replace("{{Table-Investigators}}", tableInvestigation)
                                       .Replace("{{Investigate}}",
                                            "<div style='text-align:center; margin-top:20px;'>" +
                                            "<a href='" + finalWebsiteURL + "' style='display:inline-block; padding:12px 25px; background-color:#28a745; color:white; text-decoration:none; font-size:16px; font-weight:600; border-radius:8px; border:1px solid #218838; font-family:Lato, sans-serif; box-shadow:0px 4px 6px rgba(0,0,0,0.1); cursor:pointer; text-align:center; width:auto;'>" +
                                            "Investigate</a></div>")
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
                            LoginUserId = (int)reportIncident.LoginUserId,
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
                await _errorLogService.LogErrorAsync(incidentApproval.ModuleId, incidentApproval.MenuId, "InvestigationRequestMailTrigger - Repository", ex.Message, ex.StackTrace, incidentApproval.LoginUserId);
            }
        }

        private async Task InvestigationApproveMailTrigger(ReportIncident reportIncident, IncidentMailSupportingFields incidentMailSupportingFields)
        {
            try
            {
                // Passing MailTaskId 
                var MailTaskId = 44;
                var notificationTemplates = (dynamic)await _sendNotification.GetNotificationTemplateAsync(MailTaskId);
                var notificationDetails = await _sendNotification.GetNotificationMailRecipientsDetails(MailTaskId, (int)reportIncident.FacilityId, reportIncident.ModuleId, reportIncident.MenuId, reportIncident.LoginUserId);
              //  var result = _context.ReportIncident.Where(i => i.IncidentId == incidentInvestigationMaster.IncidentId).FirstOrDefault();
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
                        { "@FacilityId", reportIncident.FacilityId }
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
                        // New remarks content to append
                        if (!string.IsNullOrEmpty(incidentMailSupportingFields.remarks))
                        {
                            string RemarksContent = "<br><div style='font-size:inherit; font-family:inherit; color:inherit;'>" +
                                                "Remarks : " + incidentMailSupportingFields.remarks + "<br></div>";
                            // Regular expression to find all occurrences of { { CustomVariable} }
                            Regex regex = new Regex(@"\{\{.*?\}\}");
                            MatchCollection matches = regex.Matches(existingTemplate);

                            if (matches.Count > 0)
                            {
                                // Find the last custom variable
                                Match lastMatch = matches[matches.Count - 1];

                                // Insert new content right after the last variable
                                existingTemplate = existingTemplate.Insert(lastMatch.Index + lastMatch.Length, RemarksContent);
                            }
                            else
                            {
                                // If no custom variables are found, just append at the end
                                existingTemplate += RemarksContent;
                            }
                        }

                        existingTemplate = existingTemplate
                        .Replace("{{IncidentNo}}", reportIncident.IncidentNo ?? "")
                        .Replace("{{IncidentDetails}}", reportIncident.IncidentDetail ?? "")
                        .Replace("{{IncidentDate}}", reportIncident.IncidentDate.ToString("dd-MMM-yyyy HH:mm") ?? "")
                        .Replace("{{ReportedDate}}", reportIncident.ReportDate.ToString("dd-MMM-yyyy") ?? "")
                        .Replace("{{IncidentDepartment}}", reportIncident.DepartmentName ?? "")
                        .Replace("{{LocationDetails}}", reportIncident.LocationDetails ?? "")
                        .Replace("{{Task}}", "Incident Investigation")
                        .Replace("{{Purpose}}", "Submission")
                        .Replace("{{SubmittedOn}}", incidentMailSupportingFields.SupportingDate?.ToString("dd-MMM-yyyy HH:mm") ?? "")
                        .Replace("{{SubmittedBy}}", incidentMailSupportingFields.PersonInvolved ?? "")
                        .Replace("{{Department}}", incidentMailSupportingFields.ReportingDepartmentName ?? "")
                        .Replace("{{Designation}}", incidentMailSupportingFields.ReportingDesignationName ?? "")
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
                            FacilityId = (int)reportIncident.FacilityId,
                            ModuleId = reportIncident.ModuleId,
                            MenuId = reportIncident.MenuId,
                            TemplateId = notificationTemplates.TemplateId,
                            ToUser = toUserList,
                            CCMailId = null,
                            MailSubject = notificationTemplates.MailSubject.Replace("{0}", reportIncident.IncidentNo),
                            HTMLTemplate = existingTemplate,
                            LoginUserId = (int)reportIncident.LoginUserId,
                            ReferenceNo = reportIncident.IncidentNo
                            // Add additional parameters as needed
                        };
                        var sendMailParamsCCUser = new SendMailParams
                        {
                            FacilityId = (int)reportIncident.FacilityId,
                            ModuleId = reportIncident.ModuleId,
                            MenuId = reportIncident.MenuId,
                            TemplateId = notificationTemplates.TemplateId,
                            ToUser = null,
                            CCMailId = ccMailIds.Any() ? ccMailIds : null,
                            MailSubject = notificationTemplates.MailSubject.Replace("{0}", reportIncident.IncidentNo),
                            HTMLTemplate = ccExistingTemplate,
                            LoginUserId = (int)reportIncident.LoginUserId,
                            ReferenceNo = reportIncident.IncidentNo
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
                await _errorLogService.LogErrorAsync(reportIncident.ModuleId, reportIncident.MenuId, "CreateIncidentApproveMailTrigger - Repository", ex.Message, ex.StackTrace, reportIncident.LoginUserId);
                //throw new InvalidOperationException("Mail not Triggerd");
                // throw new Exception("Mail Issue", ex);
            }
        }
        private async Task RootCauseAnalysisRequestMailTrigger(IncidentApproval incidentApproval, ReportIncident reportIncident, IncidentMailSupportingFields incidentMailSupportingFields)
        {
            try
            {
                // Passing MailTaskId 
                var MailTaskId = 22;

                var notificationTemplates = (dynamic)await _sendNotification.GetNotificationTemplateAsync(MailTaskId);
                var notificationDetails = await _sendNotification.GetNotificationMailRecipientsDetails(MailTaskId, (int)incidentApproval.FacilityId, incidentApproval.ModuleId, incidentApproval.MenuId, reportIncident.LoginUserId);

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

                    var finalWebsiteURL = incidentMailSupportingFields.WebsiteURL + buttonVariables.ButtonLink;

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
                        if (!string.IsNullOrEmpty(incidentMailSupportingFields.remarks))
                        {
                            // New remarks content to append
                            string RemarksContent = "<br><div style='font-size:inherit; font-family:inherit; color:inherit;'>" +
                                                "Remarks : " + incidentMailSupportingFields.remarks + "<br></div>";
                            // Regular expression to find all occurrences of { { CustomVariable} }
                            Regex regex = new Regex(@"\{\{.*?\}\}");
                            MatchCollection matches = regex.Matches(existingTemplate);

                            if (matches.Count > 0)
                            {
                                // Find the last custom variable
                                Match lastMatch = matches[matches.Count - 1];

                                // Insert new content right after the last variable
                                existingTemplate = existingTemplate.Insert(lastMatch.Index + lastMatch.Length, RemarksContent);
                            }
                            else
                            {
                                // If no custom variables are found, just append at the end
                                existingTemplate += RemarksContent;
                            }
                        }
                        existingTemplate = existingTemplate.Replace("{{IncidentNo}}", incidentApproval.IncidentNo)
                                       .Replace("{{IncidentDetails}}", incidentApproval.IncidentDetail == null ? incidentApproval.SubCategory ?? "-" : incidentApproval.SubCategory + " - " + incidentApproval.IncidentDetail)
                                       .Replace("{{IncidentDate}}", reportIncident.IncidentDateTime.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{ReportedDate}}", reportIncident.ReportingDateTime.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{IncidentDepartment}}", incidentApproval.DepartmentName)
                                       .Replace("{{LocationDetails}}", incidentApproval.LocationDetials)
                                       .Replace("{{SystemDate}}", System.DateTime.Now.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{Task}}", "Root Cause Analysis")
                                       .Replace("{{Purpose}}", "Submission")
                                       .Replace("{{AssignedOn}}", incidentApproval.CreatedDate.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{AssignedBy}}", staffData.StaffName)
                                       .Replace("{{Department}}", staffData.Department)
                                       .Replace("{{Designation}}", staffData.Designation)
                                       .Replace("{{AssignedTo}}", reportIncident.ReportingEmployeeName)
                                       .Replace("{{RequestRemarks}}", incidentApproval.RequestRemarks)
                                       .Replace("{{RootCauseAnalysis}}",
                                            "<div style='text-align:center; margin-top:20px;'>" +
                                            "<a href='" + finalWebsiteURL + "' style='display:inline-block; padding:12px 25px; background-color:#28a745; color:white; text-decoration:none; font-size:16px; font-weight:600; border-radius:8px; border:1px solid #218838; font-family:Lato, sans-serif; box-shadow:0px 4px 6px rgba(0,0,0,0.1); cursor:pointer; text-align:center; width:auto;'>" +
                                            "Root Cause Analysis</a></div>")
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
                            LoginUserId = (int)reportIncident.LoginUserId,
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
                await _errorLogService.LogErrorAsync(incidentApproval.ModuleId, incidentApproval.MenuId, "RootCauseAnalysisRequestMailTrigger - Repository", ex.Message, ex.StackTrace, reportIncident.LoginUserId);
            }
        }

        private async Task IncidentClosureRequestMailTrigger(IncidentApproval incidentApproval, ReportIncident reportIncident, IncidentMailSupportingFields incidentMailSupportingFields)
        {
            try
            {
                // Passing MailTaskId 
                var MailTaskId = 15;
                var notificationTemplates = (dynamic)await _sendNotification.GetNotificationTemplateAsync(MailTaskId);
                var notificationDetails = await _sendNotification.GetNotificationMailRecipientsDetails(MailTaskId, (int)incidentApproval.FacilityId, incidentApproval.ModuleId, incidentApproval.MenuId, reportIncident.LoginUserId);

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

                    var finalWebsiteURL = incidentMailSupportingFields.WebsiteURL + buttonVariables.ButtonLink;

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
                        // New remarks content to append
                        if (!string.IsNullOrEmpty(incidentMailSupportingFields.remarks))
                        {
                            string RemarksContent = "<br><div style='font-size:inherit; font-family:inherit; color:inherit;'>" +
                                                "Remarks : " + incidentMailSupportingFields.remarks + "<br></div>";
                            // Regular expression to find all occurrences of { { CustomVariable} }
                            Regex regex = new Regex(@"\{\{.*?\}\}");
                            MatchCollection matches = regex.Matches(existingTemplate);

                            if (matches.Count > 0)
                            {
                                // Find the last custom variable
                                Match lastMatch = matches[matches.Count - 1];

                                // Insert new content right after the last variable
                                existingTemplate = existingTemplate.Insert(lastMatch.Index + lastMatch.Length, RemarksContent);
                            }
                            else
                            {
                                // If no custom variables are found, just append at the end
                                existingTemplate += RemarksContent;
                            }
                        }

                        existingTemplate = existingTemplate.Replace("{{IncidentNo}}", incidentApproval.IncidentNo)
                                       .Replace("{{IncidentDetails}}", incidentApproval.IncidentDetail == null ? incidentApproval.SubCategory ?? "-" : incidentApproval.SubCategory + " - " + incidentApproval.IncidentDetail)
                                       .Replace("{{IncidentDate}}", reportIncident.IncidentDateTime.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{ReportedDate}}", reportIncident.ReportingDateTime.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{IncidentDepartment}}", incidentApproval.DepartmentName)
                                       .Replace("{{LocationDetails}}", incidentApproval.LocationDetials)
                                       .Replace("{{SystemDate}}", System.DateTime.Now.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{Task}}", "Incident Closure")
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
                            LoginUserId = (int)reportIncident.LoginUserId,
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
                await _errorLogService.LogErrorAsync(incidentApproval.ModuleId, incidentApproval.MenuId, "IncidentClosureRequestMailTrigger - Repository", ex.Message, ex.StackTrace, reportIncident.LoginUserId);
            }
        }

        private async Task IncidentActionRequestMailTrigger(IncidentClosure incidentClosure, ReportIncident reportIncident, AdditionalFields additionalFields, IncidentMailSupportingFields incidentMailSupportingFields)
        {
            try
            {
                int MailTaskId = 30;

                // Passing MailTaskId 
                var notificationTemplates = (dynamic)await _sendNotification.GetNotificationTemplateAsync(MailTaskId);
                var notificationDetails = await _sendNotification.GetNotificationMailRecipientsDetails(MailTaskId, (int)incidentClosure.FacilityId, incidentClosure.ModuleId, incidentClosure.MenuId, incidentClosure.LoginUserId);

                var staffData = await (from A in _context.IncidentClosure
                                       where A.IncidentClosureId == incidentClosure.IncidentClosureId
                                       join U in _context.UserMaster on A.ModifiedBy equals U.UserId
                                       join DE in _context.DesignationMaster on U.DesignationId equals DE.DesignationId
                                       join D in _context.DepartmentMaster on DE.DepartmentId equals D.DepartmentId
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

                    var finalWebsiteURL = incidentMailSupportingFields.WebsiteURL + buttonVariables.ButtonLink;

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

                    var notification = _notificationCustomMailRecipientRepository.GetNotificationCustomMail(MailTaskId).Result.ToList();

                    var actionsList = await (from A in _context.IncidentClosure_Actions
                                             join U in _context.UserMaster on A.UserId equals U.UserId
                                             join DE in _context.DesignationMaster on U.DesignationId equals DE.DesignationId
                                             join D in _context.DepartmentMaster on DE.DepartmentId equals D.DepartmentId
                                             join AC in _context.IncidentAction on A.IncidentClosureId equals AC.IncidentClosureId
                                             where A.IncidentClosureId == incidentClosure.IncidentClosureId && A.IsDelete == false && AC.ActionStatus == "Pending" && AC.IsDelete == false
                                             select new
                                             {
                                                 U.UserName,
                                                 Department = D.DepartmentName,
                                                 Designation = DE.DesignationName,
                                                 A.TaskAssigned,
                                                 A.TargetDate,
                                                 A.UserId,
                                                 U.MailId
                                             }).ToListAsync();
                    if (notification != null)
                    {
                        foreach (var notify in notification)
                        {
                            if (notify.CustomRoles == "Action Staff")
                            {
                                foreach (var action in actionsList)
                                {
                                    mailSendUsersList.Add(new MailSendUsersList
                                    {
                                        UserName = action.UserName,
                                        MailId = action.MailId,
                                        SenderType = notify.SenderType,
                                        UserId = action.UserId,
                                    });
                                }
                            }
                        }
                    }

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


                        var actionsDictList = actionsList
                        .Select((row, index) => new Dictionary<string, object>
                        {
                                { "S.No", index + 1 },  // Row number (starting from 1)
                                { "Task Assigned", row.TaskAssigned },
                                { "Responsible Staff", row.UserName },
                                { "Department", row.Department },
                                { "Designation", row.Designation },
                                { "Target Date", row.TargetDate }
                        }).ToList();

                        var tableAction = "";
                        if (actionsDictList.Any())
                        {
                            var htmllinq = new HtmlTableHelperLinqBased();
                            tableAction = htmllinq.GenerateHtmlTable(actionsDictList);
                        }

                        // New remarks content to append
                        if (!string.IsNullOrEmpty(incidentMailSupportingFields.remarks))
                        {
                            string RemarksContent = "<br><div style='font-size:inherit; font-family:inherit; color:inherit;'>" +
                                                "Remarks : " + incidentMailSupportingFields.remarks + "<br></div>";
                            // Regular expression to find all occurrences of { { CustomVariable} }
                            Regex regex = new Regex(@"\{\{.*?\}\}");
                            MatchCollection matches = regex.Matches(existingTemplate);

                            if (matches.Count > 0)
                            {
                                // Find the last custom variable
                                Match lastMatch = matches[matches.Count - 1];

                                // Insert new content right after the last variable
                                existingTemplate = existingTemplate.Insert(lastMatch.Index + lastMatch.Length, RemarksContent);
                            }
                            else
                            {
                                // If no custom variables are found, just append at the end
                                existingTemplate += RemarksContent;
                            }
                        }

                        existingTemplate = existingTemplate.Replace("{{IncidentNo}}", reportIncident.IncidentNo)
                                       .Replace("{{IncidentDetails}}", incidentClosure.IncidentDetail == null ? incidentClosure.SubCategory ?? incidentClosure.OthersName : incidentClosure.SubCategory + " - " + incidentClosure.IncidentDetail)
                                       .Replace("{{IncidentDate}}", reportIncident.IncidentDateTime.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{ReportedDate}}", reportIncident.ReportingDateTime.ToString("dd-MMM-yyyy"))
                                       .Replace("{{IncidentDepartment}}", additionalFields.DepartmentName)
                                       .Replace("{{LocationDetails}}", additionalFields.LocationDetails)
                                       .Replace("{{SystemDate}}", DateTime.Now.ToString("dd-MMM-yyyy"))
                                       .Replace("{{Task}}", "Incident Action")
                                       .Replace("{{Purpose}}", "Request for Action")
                                       .Replace("{{AssignedOn}}", ((DateTime)incidentClosure.ModifiedDate).ToString("dd-MMM-yyyy"))
                                       .Replace("{{AssignedBy}}", staffData.StaffName)
                                       .Replace("{{Department}}", staffData.Department)
                                       .Replace("{{Designation}}", staffData.Designation)
                                       .Replace("{{Table-Actions}}", tableAction)
                                       .Replace("{{IncidentAction}}",
                                            "<div style='text-align:center; margin-top:20px;'>" +
                                            "<a href='" + finalWebsiteURL + "' style='display:inline-block; padding:12px 25px; background-color:#28a745; color:white; text-decoration:none; font-size:16px; font-weight:600; border-radius:8px; border:1px solid #218838; font-family:Lato, sans-serif; box-shadow:0px 4px 6px rgba(0,0,0,0.1); cursor:pointer; text-align:center; width:auto;'>" +
                                            "Incident Action</a></div>")
                                       .Trim('"');

                        // Prepare mail parameters
                        var sendMailParams = new SendMailParams
                        {
                            FacilityId = (int)incidentClosure.FacilityId,
                            ModuleId = reportIncident.ModuleId,
                            MenuId = reportIncident.MenuId,
                            TemplateId = notificationTemplates.TemplateId,
                            ToUser = toUserList,
                            CCMailId = ccMailIds.Any() ? ccMailIds : null,
                            MailSubject = notificationTemplates.MailSubject.Replace("{0}", reportIncident.IncidentNo),
                            HTMLTemplate = existingTemplate,
                            LoginUserId = (int)reportIncident.LoginUserId,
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
                await _errorLogService.LogErrorAsync(incidentClosure.ModuleId, incidentClosure.MenuId, "IncidentActionRequestMailTrigger - Repository", ex.Message, ex.StackTrace, incidentClosure.LoginUserId);
            }
        }


    }
}
