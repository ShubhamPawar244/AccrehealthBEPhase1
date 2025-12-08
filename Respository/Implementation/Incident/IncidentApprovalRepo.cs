using WebAPI.Helpers.Common.Contracts;
using WebAPI.Helpers.Common;
using WebAPI.Models.Common;
using WebAPI.Respository.Contracts.Incident;
using WebAPI.Services.Contracts.Common;
using System.Threading.Tasks;
using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Linq.Expressions;
using WebAPI.Models.Incident;
using Microsoft.EntityFrameworkCore.SqlServer.Query.Internal;
using System.Threading;
using WebAPI.Models.MainMaster;
using DocumentFormat.OpenXml.Office2010.CustomUI;
using WebAPI.Respository.Contracts.MainMaster;
using WebAPI.Respository.Contracts.Common;
using static Microsoft.Extensions.Logging.EventSource.LoggingEventSource;

namespace WebAPI.Respository.Implementation.Incident
{
    public class IncidentApprovalRepo : IIncidentApprovalRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IEventLogService _eventLogService;
        private readonly IIncidentApproval_AdditionalNotifyStaffRepo _incidentApproval_AdditionalNotifyStaffRepository;
        private readonly IReportIncidentRepo _reportIncidentRepository;
        private readonly IIncidentOpinionRepo _incidentOpinionRepository;
        protected ISendNotification _sendNotification;
        protected IStoredProcedureHelper _storedProcedureHelper;
        private readonly IStaffRepo _staffRepository;
        private readonly IIncidentApproval_ReoccurrenceLogRepo _incidentApproval_ReoccurrenceLogRepository;
        private readonly IIncidentInvestigator_RejectedAndReAssignedRepo _incidentApproval_RejectedAndReAssignedRepository;
        private readonly IIncidentApproval_ReAssignedOpinionLogRepo _incidentApproval_ReAssignedOpinionLogRepository;
        private readonly IIncidentApproval_RequestedLogRepo _incidentApproval_RequestedLogRepository;
        public readonly INotificationCustomMailRecipientRepo _notificationCustomMailRecipientRepository;
        private readonly IIncidentInvestigationRepo _incidentInvestigationRepository;

        public IncidentApprovalRepo(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService, IIncidentApproval_AdditionalNotifyStaffRepo incidentApproval_AdditionalNotifyStaffRepository, IReportIncidentRepo reportIncidentRepository, IIncidentOpinionRepo incidentOpinionRepository, ISendNotification sendNotification, IStoredProcedureHelper storedProcedureHelper,IStaffRepo staffRepository, IIncidentApproval_ReoccurrenceLogRepo incidentApproval_ReoccurrenceLogRepository, IIncidentInvestigator_RejectedAndReAssignedRepo incidentInvestigator_RejectedAndReAssignedRepository, IIncidentApproval_ReAssignedOpinionLogRepo incidentApproval_ReAssignedOpinionLogRepository, IIncidentApproval_RequestedLogRepo incidentApproval_RequestedLogRepository, INotificationCustomMailRecipientRepo notificationCustomMailRecipientRepository, IIncidentInvestigationRepo incidentInvestigationRepository)
        {
            _context = context;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
            _incidentApproval_AdditionalNotifyStaffRepository = incidentApproval_AdditionalNotifyStaffRepository;
            _reportIncidentRepository = reportIncidentRepository;
            _incidentOpinionRepository = incidentOpinionRepository;
            _sendNotification = sendNotification;
            _storedProcedureHelper = storedProcedureHelper;
            _staffRepository = staffRepository;
            _incidentApproval_ReoccurrenceLogRepository = incidentApproval_ReoccurrenceLogRepository;
            _incidentApproval_RejectedAndReAssignedRepository = incidentInvestigator_RejectedAndReAssignedRepository;
            _incidentApproval_ReAssignedOpinionLogRepository = incidentApproval_ReAssignedOpinionLogRepository;
            _incidentApproval_RequestedLogRepository = incidentApproval_RequestedLogRepository;
            _notificationCustomMailRecipientRepository = notificationCustomMailRecipientRepository;
            _incidentInvestigationRepository = incidentInvestigationRepository;
        }

        #region Listing
        public async Task<object> IncidentApprovalPageLoadData(int ModuleId, int MenuId, long LoginUserId, long HeaderFacilityId)
        {
            try
            {
                IncidentApprovalListParams incidentApprovalListParams = new IncidentApprovalListParams(); 
                incidentApprovalListParams.HeaderFacilityId = HeaderFacilityId; incidentApprovalListParams.ModuleId = ModuleId; incidentApprovalListParams.MenuId = MenuId;
                incidentApprovalListParams.LoginUserId = LoginUserId;

                var pending = GetApprovalPending(incidentApprovalListParams).Result.TotalRecords;
                var completed = GetApprovalCompleted(incidentApprovalListParams).Result.TotalRecords;
                var rejected = GetApprovalRejected(incidentApprovalListParams).Result.TotalRecords;

                incidentApprovalListParams.LastSevenDays = true;

                var lastweekrecord = GetApprovalPending(incidentApprovalListParams).Result.TotalRecords + GetApprovalOpinionPending(incidentApprovalListParams).Result.Count
                    + GetApprovalCompleted(incidentApprovalListParams).Result.TotalRecords + GetApprovalRejected(incidentApprovalListParams).Result.TotalRecords;

                var incidentTypeList = await (from F in _context.IncidentType
                                              where F.IsDelete == false && F.FacilityId == HeaderFacilityId
                                              orderby F.OrderSequence ascending
                                              select new
                                              {
                                                  F.IncidentTypeId,
                                                  F.IncidentTypeName,
                                                  F.TypeDefinition,
                                                  F.NotifyStaffId,
                                                  F.OrderSequence,
                                              }).OrderBy(x => x.IncidentTypeName).ToListAsync();

                //-------------DOH part Start--------------//

                var affectedcategoryList = await (from F in _context.AffectedCategory
                                                  where F.IsDelete == false && F.FacilityId == HeaderFacilityId
                                                  select new
                                                  {
                                                      F.FacilityId,
                                                      F.AffectedCategoryId,
                                                      F.AffectedCategory,
                                                      F.AffectedCategoryCode,
                                                  }).OrderBy(x => x.AffectedCategory).ToListAsync();

                //-------------DOH part End--------------//
                var incidentCategoryList = await (from M in _context.MainCategory
                                                  join A in _context.AffectedCategory on M.AffectedCategoryId equals A.AffectedCategoryId into affectedGroup
                                                  from AF in affectedGroup.DefaultIfEmpty()
                                                  join SG in _context.IncidentSubCategory on M.MainCategoryId equals SG.MainCategoryId into subGroup
                                                  from S in subGroup.DefaultIfEmpty()
                                                  join I in _context.IncidentDetail on S.SubCategoryId equals I.SubCategoryId into details
                                                  from detail in details.DefaultIfEmpty() // Left join for IncidentDetail
                                                  where M.IsDelete == false && M.FacilityId == HeaderFacilityId
                                                  && S.IsDelete == false
                                                  select new
                                                  {
                                                      M.AffectedCategoryId,
                                                      M.MainCategoryId,
                                                      M.MainCategoryCode,
                                                      M.MainCategory,
                                                      SubCategoryId = S != null ? S.SubCategoryId : 0,
                                                      SubCategoryCode = S != null ? S.SubCategoryCode : string.Empty,
                                                      SubCategory = S != null ? S.SubCategory : string.Empty,
                                                      IncidentDetailId = detail != null ? detail.IncidentDetailId : 0,
                                                      IncidentDetailCode = detail != null ? detail.IncidentDetailCode : string.Empty,
                                                      IncidentDetail = detail != null ? detail.IncidentDetail : string.Empty
                                                  }).OrderBy(x => x.MainCategory).ToListAsync();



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
                                            }).OrderBy(x => x.DepartmentName).ToListAsync();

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
                                       }).OrderBy(x => x.UserName).ToListAsync();

                //-------------DOH part Start--------------//
                var sentinelList = await (from S in _context.SentinelEvent
                                          where S.IsDelete == false
                                          // && S.FacilityId == HeaderFacilityId
                                          select new
                                          {
                                              S.SentinelEventId,
                                              S.SentinelDefinition,
                                              S.Inclusion,
                                              S.Exclusion
                                          }).ToListAsync();

                var reactionCodeList = await (from S in _context.ReactionCode
                                              where S.IsDelete == false
                                              select new
                                              {
                                                  S.ReactionId,
                                                  S.ReactionCode,
                                                  S.ReactionName
                                              }).OrderBy(x => x.ReactionName).ToListAsync();

                //-------------DOH part End--------------//

                var incidentNumberList = await (from S in _context.ReportIncident
                                                where S.IsDelete == false
                                                && S.FacilityId == HeaderFacilityId
                                                select new
                                                {
                                                    S.IncidentId,
                                                    S.IncidentNo
                                                }).ToListAsync();

                var sLAPriority = await (from S in _context.CommonListOfValues
                                                where S.IsDelete == false
                                                && S.ListGroupKey == "SLAPriority"
                                                select new
                                                {
                                                    S.ListOfValue,
                                                }).ToListAsync();

                var harmLevel = await (from S in _context.IncidentHarmLevel
                                                where S.IsDelete == false
                                                && S.FacilityId == HeaderFacilityId
                                                select new
                                                {
                                                    S.IncidentHarmLevelId,
                                                    S.IncidentHarmLevel
                                                }).ToListAsync();


                // Construct the final JSON response
                var response = new
                {
                    Pending = pending,
                    Completed = completed,
                    Rejected = rejected,
                    LastWeekRecord = lastweekrecord,
                    IncidentTypeList = incidentTypeList,
                    AffectedcategoryList = affectedcategoryList,
                    IncidentCategoryList = incidentCategoryList,
                    FacilityList = facilityList,
                    DepartmentList = departmentList,
                    StaffList= staffList,
                    SentinelList = sentinelList,
                    ReactionCodeList = reactionCodeList,
                    IncidentNumberList = incidentNumberList,
                    SLAPriority = sLAPriority
                };

                return response;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "IncidentApprovalPageLoadData - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);
                throw;
            }
        }

        public async Task<PaginatedResponse<IncidentApprovalList>> GetApprovalPending(IncidentApprovalListParams incidentApprovalListParams)
        {
            try
            {
                var query = _context.ReportIncident.AsQueryable();
                //To check ListingTabNo to fetch Drafted List or To be Resubmitted List
                
                // Apply optional filters dynamically
                var filters = new List<Expression<Func<ReportIncident, bool>>>
                {
                    c => c.IsDelete == false &&  c.IncidentStatusId == 2          
                };

                if (!string.IsNullOrEmpty(incidentApprovalListParams.FacilityIds))
                {
                    var facilityIds = incidentApprovalListParams.FacilityIds
                                        .Split(',')
                                        .Select(id => int.Parse(id.Trim()))
                                        .ToList();

                    filters.Add(c => facilityIds.Contains((int)c.FacilityId));
                }
                else
                {
                    filters.Add(c => c.FacilityId == incidentApprovalListParams.HeaderFacilityId);
                }

                if (incidentApprovalListParams.IncidentFromDate.HasValue)
                {
                    query = query.Where(x => x.IncidentDateTime >= incidentApprovalListParams.IncidentFromDate);
                }
                if (incidentApprovalListParams.IncidentToDate.HasValue)
                {
                    query = query.Where(x => x.IncidentDateTime <= incidentApprovalListParams.IncidentToDate);
                }
                if (incidentApprovalListParams.IncidentId > 0)
                {
                    query = query.Where(x => x.IncidentId == incidentApprovalListParams.IncidentId);
                }
                if (incidentApprovalListParams.AffectedCategoryId > 0)
                {
                    query = query.Where(x => x.AffectedCategoryId == incidentApprovalListParams.AffectedCategoryId);
                }
                if (incidentApprovalListParams.MainCategoryId > 0)
                {
                    query = query.Where(x => x.MainCategoryId == incidentApprovalListParams.MainCategoryId);
                }
                if (incidentApprovalListParams.SubCategoryId > 0)
                {
                    query = query.Where(x => x.SubCategoryId == incidentApprovalListParams.SubCategoryId);
                }
                if (incidentApprovalListParams.IncidentDetailId > 0)
                {
                    query = query.Where(x => x.IncidentDetailId == incidentApprovalListParams.IncidentDetailId);
                }
                if (incidentApprovalListParams.IncidentTypeId > 0)
                {
                    query = query.Where(x => x.IncidentTypeId == incidentApprovalListParams.IncidentTypeId);
                }
                if (incidentApprovalListParams.ReportedBy > 0)
                {
                    query = query.Where(x => x.ReportedUserId == incidentApprovalListParams.ReportedBy);
                }
                if (incidentApprovalListParams.LastSevenDays)
                {
                    query = query.Where(x => x.ReportingDateTime >= DateTime.Now.AddDays(-7).Date);
                }

                // Apply all filters to the query
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }

                var resultQuery = from I in query
                                  join MB in _context.UserMaster on I.ModifiedBy ?? I.CreatedBy equals MB.UserId
                                  join D in _context.DepartmentMaster on I.DepartmentId equals D.DepartmentId
                                  join F in _context.Facility on I.FacilityId equals F.FacilityId
                                  join C in _context.Company on F.CompanyId equals C.CompanyId
                                  join MCA in _context.MainCategory on I.MainCategoryId equals (int?)MCA.MainCategoryId into mainGroup
                                  from MC in mainGroup.DefaultIfEmpty()
                                  join SCA in _context.IncidentSubCategory on I.SubCategoryId equals (int?)SCA.SubCategoryId into subGroup
                                  from SC in subGroup.DefaultIfEmpty()
                                  join ID in _context.IncidentDetail on I.IncidentDetailId equals (int?)ID.IncidentDetailId into detailsGroup
                                  from incidentDetail in detailsGroup.DefaultIfEmpty() // Left join for IncidentDetail
                                  join AC in _context.AffectedCategory on I.AffectedCategoryId equals (int?)AC.AffectedCategoryId into AffectedCategoryGroup
                                  from affectedCategory in AffectedCategoryGroup.DefaultIfEmpty() // Left join for Affected Category
                                  join IS in _context.IncidentStatus on I.IncidentStatusId equals IS.IncidentStatusId
                                  where !_context.IncidentApproval.Where(IA => IA.IsDelete == false).Select(IA => IA.IncidentId).Contains(I.IncidentId)

                                  select new IncidentApprovalList
                                  {
                                      IncidentId = I.IncidentId,
                                      FacilityName = C.CompanyName + " - " + F.FacilityName,
                                      IncidentNo = I.IncidentNo,
                                      IncidentDateTime = I.IncidentDateTime,
                                      IsSentinel = I.IsSentinel == true ? "Yes" : "No",
                                      AffectedCategory = I.AffectedCategory,
                                      AffectedCategoryCode = affectedCategory.AffectedCategoryCode,
                                      MainCategory = I.MainCategory,
                                      MainCategoryCode = MC.MainCategoryCode,
                                      SubCategory = I.SubCategory,
                                      SubCategoryCode = SC.SubCategoryCode,
                                      IncidentDetail = I.IncidentDetailId == 0 || I.SubCategory == null ? SC.SubCategory ?? I.OthersName : SC.SubCategory + "-" + I.IncidentDetail,
                                      IncidentDetailCode = I.IncidentDetailId == 0 ? SC.SubCategoryCode : SC.SubCategoryCode + "-" + incidentDetail.IncidentDetailCode,
                                      BriefDescriptionOfIncident = I.BriefDescriptionOfIncident,
                                      IncidentType = I.IncidentType,
                                      DepartmentName = D.DepartmentName,
                                      AddedEditedBy = MB.UserName,
                                      AddedEditedDate = I.ModifiedDate ?? I.CreatedDate,
                                      ReportedDate = I.ReportingDateTime,
                                      IncidentStatus = IS.DisplayName,
                                      TAT = null,
                                      TATCompliance = "NA",
                                  };


                var resultList = await resultQuery.AsNoTracking().ToListAsync();

                var opinionPending = await GetApprovalOpinionPending(incidentApprovalListParams);

                resultList = resultList
                    .Union(opinionPending)
                    .OrderByDescending(r => r.AddedEditedDate)
                    .ToList();

                var totalRecords = resultList.Count();

                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<IncidentApprovalList>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<IncidentApprovalList>()
                    };
                }

                if (incidentApprovalListParams.PageIndex == 0) incidentApprovalListParams.PageIndex = 1;
                if (incidentApprovalListParams.PageSize == 0) incidentApprovalListParams.PageSize = totalRecords;

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)incidentApprovalListParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = resultList
                    .Skip((incidentApprovalListParams.PageIndex - 1) * incidentApprovalListParams.PageSize)
                    .Take(incidentApprovalListParams.PageSize)
                    .ToList();

                return new PaginatedResponse<IncidentApprovalList>
                {
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    Records = paginatedRecords
                };

            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(incidentApprovalListParams.ModuleId, incidentApprovalListParams.MenuId, "GetApprovalPending - Repository", ex.Message, ex.StackTrace, incidentApprovalListParams.LoginUserId);
                throw;
            }
        }

        public async Task<List<IncidentApprovalList>> GetApprovalOpinionPending(IncidentApprovalListParams incidentApprovalListParams)
        {
            try
            {
                var query = from approval in _context.IncidentApproval
                            where approval.IsDelete == false && approval.ApproverStatus == "Pending"
                            join report in _context.ReportIncident
                            on approval.IncidentId equals report.IncidentId
                            select new { Approval = approval, Report = report };
                //To check ListingTabNo to fetch Drafted List or To be Resubmitted List

                if (!string.IsNullOrEmpty(incidentApprovalListParams.FacilityIds))
                {
                    var facilityIds = incidentApprovalListParams.FacilityIds
                                        .Split(',')
                                        .Select(id => int.Parse(id.Trim()))
                                        .ToList();

                    query = query.Where(x => facilityIds.Contains((int)x.Approval.FacilityId));
                }
                else
                {
                    query = query.Where(x => x.Approval.FacilityId == incidentApprovalListParams.HeaderFacilityId);
                }

                if (incidentApprovalListParams.IncidentFromDate.HasValue)
                {
                    query = query.Where(x => x.Report.IncidentDateTime >= incidentApprovalListParams.IncidentFromDate);
                }
                if (incidentApprovalListParams.IncidentToDate.HasValue)
                {
                    query = query.Where(x => x.Report.IncidentDateTime <= incidentApprovalListParams.IncidentToDate);
                }
                if (incidentApprovalListParams.IncidentId > 0)
                {
                    query = query.Where(x => x.Approval.IncidentId == incidentApprovalListParams.IncidentId);
                }
                if (incidentApprovalListParams.AffectedCategoryId > 0)
                {
                    query = query.Where(x => x.Approval.AffectedCategoryId == incidentApprovalListParams.AffectedCategoryId);
                }
                if (incidentApprovalListParams.MainCategoryId > 0)
                {
                    query = query.Where(x => x.Approval.MainCategoryId == incidentApprovalListParams.MainCategoryId);
                }
                if (incidentApprovalListParams.SubCategoryId > 0)
                {
                    query = query.Where(x => x.Approval.SubCategoryId == incidentApprovalListParams.SubCategoryId);
                }
                if (incidentApprovalListParams.IncidentDetailId > 0)
                {
                    query = query.Where(x => x.Approval.IncidentDetailId == incidentApprovalListParams.IncidentDetailId);
                }
                if (incidentApprovalListParams.IncidentTypeId > 0)
                {
                    query = query.Where(x => x.Approval.IncidentTypeId == incidentApprovalListParams.IncidentTypeId);
                }
                if (incidentApprovalListParams.ReportedBy > 0)
                {
                    query = query.Where(x => x.Report.ReportedUserId == incidentApprovalListParams.ReportedBy);
                }
                if (incidentApprovalListParams.LastSevenDays)
                {
                    query = query.Where(x => x.Approval.CreatedDate >= DateTime.Now.AddDays(-7).Date);
                }

                var resultQuery = from I in query
                                  join MB in _context.UserMaster on I.Approval.ModifiedBy ?? I.Approval.CreatedBy equals MB.UserId
                                  join D in _context.DepartmentMaster on I.Approval.DepartmentId equals D.DepartmentId
                                  join F in _context.Facility on I.Approval.FacilityId equals F.FacilityId
                                  join C in _context.Company on F.CompanyId equals C.CompanyId
                                  join MC in _context.MainCategory on I.Approval.MainCategoryId equals (int?)MC.MainCategoryId
                                  join SC in _context.IncidentSubCategory on I.Approval.SubCategoryId equals (int?)SC.SubCategoryId
                                  join ID in _context.IncidentDetail on I.Approval.IncidentDetailId equals (int?)ID.IncidentDetailId into detailsGroup
                                  from incidentDetail in detailsGroup.DefaultIfEmpty() // Left join for IncidentDetail
                                  join AC in _context.AffectedCategory on I.Approval.AffectedCategoryId equals (int?)AC.AffectedCategoryId into AffectedCategoryGroup
                                  from affectedCategory in AffectedCategoryGroup.DefaultIfEmpty() // Left join for Affected Category
                                  join IS in _context.IncidentStatus on I.Report.IncidentStatusId equals IS.IncidentStatusId
                                  join TT in _context.IncidentClosureTAT on I.Approval.FacilityId equals TT.FacilityId
                                  where TT.MenuId == 26 && TT.SLAPriority == I.Approval.SLAPriority

                                  select new IncidentApprovalList
                                  {
                                      IncidentId = I.Approval.IncidentId,
                                      FacilityName = C.CompanyName + " - " + F.FacilityName,
                                      IncidentNo = I.Report.IncidentNo,
                                      IncidentDateTime = I.Report.IncidentDateTime,
                                      IsSentinel = I.Approval.IsSentinel == true ? "Yes" : "No",
                                      AffectedCategory = affectedCategory.AffectedCategory,
                                      AffectedCategoryCode = affectedCategory.AffectedCategoryCode,
                                      MainCategory = I.Approval.MainCategory,
                                      MainCategoryCode = MC.MainCategoryCode,
                                      SubCategory = I.Approval.SubCategory,
                                      SubCategoryCode = SC.SubCategoryCode,
                                      IncidentDetail = I.Approval.IncidentDetailId == 0 || SC.SubCategory == null ? SC.SubCategory ?? I.Approval.OthersName : SC.SubCategory + "-" + incidentDetail.IncidentDetail,
                                      IncidentDetailCode = I.Approval.IncidentDetailId == 0 ? SC.SubCategoryCode : SC.SubCategoryCode + "-" + incidentDetail.IncidentDetailCode,
                                      BriefDescriptionOfIncident = I.Report.BriefDescriptionOfIncident,
                                      IncidentType = I.Approval.IncidentType,
                                      DepartmentName = D.DepartmentName,
                                      AddedEditedBy = MB.UserName,
                                      AddedEditedDate = I.Approval.ModifiedDate ?? I.Approval.CreatedDate,
                                      ReportedDate = I.Report.ReportingDateTime,
                                      IncidentStatus = IS.DisplayName + "-" + "Opinion Requested",
                                      TAT = CalculateWorkingDays(I.Approval.CreatedDate, DateTime.Now, TT.TATCalculationType, TT.ClosureTATDays).TATDays,
                                      TATCompliance = CalculateWorkingDays(I.Approval.CreatedDate, DateTime.Now, TT.TATCalculationType, TT.ClosureTATDays).TATCompliance,
                                  };


                return await resultQuery.AsNoTracking().OrderByDescending(r => r.AddedEditedDate).ToListAsync();
            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(incidentApprovalListParams.ModuleId, incidentApprovalListParams.MenuId, "GetApprovalPending - Repository", ex.Message, ex.StackTrace, incidentApprovalListParams.LoginUserId);
                throw;
            }
        }

        public async Task<PaginatedResponse<IncidentApprovalList>> GetApprovalCompleted(IncidentApprovalListParams incidentApprovalListParams)
        {
            try
            {
                var query = from approval in _context.IncidentApproval where approval.ApproverStatus != "Pending" && approval.IsDelete == false && (approval.IsRejected == false || approval.IsRejected == null)
                            join report in _context.ReportIncident
                            on approval.IncidentId equals report.IncidentId
                            select new { Approval = approval, Report = report };

                if (!string.IsNullOrEmpty(incidentApprovalListParams.FacilityIds))
                {
                    var facilityIds = incidentApprovalListParams.FacilityIds
                                        .Split(',')
                                        .Select(id => int.Parse(id.Trim()))
                                        .ToList();

                    query = query.Where(x => facilityIds.Contains((int)x.Approval.FacilityId));
                }
                else
                {
                    query = query.Where(x => x.Approval.FacilityId == incidentApprovalListParams.HeaderFacilityId);
                }

                if (incidentApprovalListParams.IncidentFromDate.HasValue)
                {
                    query = query.Where(x => x.Report.IncidentDateTime >= incidentApprovalListParams.IncidentFromDate);
                }
                if (incidentApprovalListParams.IncidentToDate.HasValue)
                {
                    query = query.Where(x => x.Report.IncidentDateTime <= incidentApprovalListParams.IncidentToDate);
                }
                if (incidentApprovalListParams.IncidentId > 0)
                {
                    query = query.Where(x => x.Approval.IncidentId == incidentApprovalListParams.IncidentId);
                }
                if (incidentApprovalListParams.AffectedCategoryId > 0)
                {
                    query = query.Where(x => x.Approval.AffectedCategoryId == incidentApprovalListParams.AffectedCategoryId);
                }
                if (incidentApprovalListParams.MainCategoryId > 0)
                {
                    query = query.Where(x => x.Approval.MainCategoryId == incidentApprovalListParams.MainCategoryId);
                }
                if (incidentApprovalListParams.SubCategoryId > 0)
                {
                    query = query.Where(x => x.Approval.SubCategoryId == incidentApprovalListParams.SubCategoryId);
                }
                if (incidentApprovalListParams.IncidentDetailId > 0)
                {
                    query = query.Where(x => x.Approval.IncidentDetailId == incidentApprovalListParams.IncidentDetailId);
                }
                if (incidentApprovalListParams.IncidentTypeId > 0)
                {
                    query = query.Where(x => x.Approval.IncidentTypeId == incidentApprovalListParams.IncidentTypeId);
                }
                if (incidentApprovalListParams.ApprovalBy > 0)
                {
                    query = query.Where(x => x.Approval.CreatedBy == incidentApprovalListParams.ApprovalBy || x.Approval.ModifiedBy == incidentApprovalListParams.ApprovalBy);
                }
                if (incidentApprovalListParams.ApprovalFromDate.HasValue)
                {
                    query = query.Where(x => x.Approval.ApprovalDate >= incidentApprovalListParams.ApprovalFromDate);
                }
                if (incidentApprovalListParams.ApprovalToDate.HasValue)
                {
                    query = query.Where(x => x.Approval.ApprovalDate <= incidentApprovalListParams.ApprovalToDate);
                }
                if (incidentApprovalListParams.LastSevenDays)
                {
                    query = query.Where(x => x.Approval.CreatedDate >= DateTime.Now.AddDays(-7).Date);
                }

                var resultQuery = from IA in query
                                  join I in _context.ReportIncident on IA.Approval.IncidentId equals I.IncidentId
                                  join MB in _context.UserMaster on IA.Approval.ModifiedBy ?? IA.Approval.CreatedBy equals MB.UserId
                                  join D in _context.DepartmentMaster on IA.Approval.DepartmentId equals D.DepartmentId
                                  join F in _context.Facility on IA.Approval.FacilityId equals F.FacilityId
                                  join C in _context.Company on F.CompanyId equals C.CompanyId
                                  join MainCat in _context.MainCategory on IA.Approval.MainCategoryId equals (int?)MainCat.MainCategoryId into mainGroup
                                  from MC in mainGroup.DefaultIfEmpty()
                                  join SubCat in _context.IncidentSubCategory on IA.Approval.SubCategoryId equals (int?)SubCat.SubCategoryId into subGroup
                                  from SC in subGroup.DefaultIfEmpty()
                                  join ID in _context.IncidentDetail on IA.Approval.IncidentDetailId equals (int?)ID.IncidentDetailId into detailsGroup
                                  from incidentDetail in detailsGroup.DefaultIfEmpty() // Left join for IncidentDetail
                                  join AC in _context.AffectedCategory on IA.Approval.AffectedCategoryId equals (int?)AC.AffectedCategoryId into AffectedCategoryGroup
                                  from affectedCategory in AffectedCategoryGroup.DefaultIfEmpty() // Left join for Affected Category
                                  join IS in _context.IncidentStatus on I.IncidentStatusId equals IS.IncidentStatusId
                                  join TT in _context.IncidentClosureTAT on IA.Approval.FacilityId equals TT.FacilityId
                                  where TT.MenuId == 26 && TT.SLAPriority == IA.Approval.SLAPriority

                                  select new IncidentApprovalList
                                  {
                                      IncidentId = I.IncidentId,
                                      FacilityName = C.CompanyName + " - " + F.FacilityName,
                                      IncidentNo = I.IncidentNo,
                                      IncidentDateTime = I.IncidentDateTime,
                                      IsSentinel = IA.Approval.IsSentinel == true ? "Yes" : "No",
                                      AffectedCategory = affectedCategory.AffectedCategory,
                                      AffectedCategoryCode = affectedCategory.AffectedCategoryCode,
                                      MainCategory = IA.Approval.MainCategory,
                                      MainCategoryCode = MC.MainCategoryCode,
                                      SubCategory = IA.Approval.SubCategory,
                                      SubCategoryCode = SC.SubCategoryCode,
                                      IncidentDetail = IA.Approval.IncidentDetailId == 0 || SC.SubCategory == null ? SC.SubCategory ?? IA.Approval.OthersName : SC.SubCategory + "-" + incidentDetail.IncidentDetail,
                                      IncidentDetailCode = IA.Approval.IncidentDetailId == 0 ? SC.SubCategoryCode : SC.SubCategoryCode + "-" + incidentDetail.IncidentDetailCode,
                                      BriefDescriptionOfIncident = I.BriefDescriptionOfIncident,
                                      IncidentType = IA.Approval.IncidentType,
                                      DepartmentName = D.DepartmentName,
                                      AddedEditedBy = MB.UserName,
                                      AddedEditedDate = IA.Approval.ModifiedDate ?? IA.Approval.CreatedDate,
                                      ReportedDate = I.ReportingDateTime,
                                      IncidentStatus = IS.DisplayName,
                                      TAT = IA.Approval.ClosureTATDays,
                                      TATCompliance = TT.ClosureTATDays > IA.Approval.ClosureTATDays ? "No" : "Yes",
                                      Remarks = I.Remarks,
                                      ApprovalStatus = IA.Approval.ApproverStatus
                                  };


                var resultList = await resultQuery.OrderByDescending(r => r.AddedEditedDate).ToListAsync();

                var totalRecords = await resultQuery.CountAsync();

                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<IncidentApprovalList>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<IncidentApprovalList>()
                    };
                }

                if (incidentApprovalListParams.PageIndex == 0) incidentApprovalListParams.PageIndex = 1;
                if (incidentApprovalListParams.PageSize == 0) incidentApprovalListParams.PageSize = totalRecords;

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)incidentApprovalListParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = await resultQuery
                    .Skip((incidentApprovalListParams.PageIndex - 1) * incidentApprovalListParams.PageSize)
                    .Take(incidentApprovalListParams.PageSize)
                    .ToListAsync();

                return new PaginatedResponse<IncidentApprovalList>
                {
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    Records = paginatedRecords
                };

            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(incidentApprovalListParams.ModuleId, incidentApprovalListParams.MenuId, "GetApprovalCompleted - Repository", ex.Message, ex.StackTrace, incidentApprovalListParams.LoginUserId);
                throw;
            }
        }

        public async Task<PaginatedResponse<IncidentApprovalList>> GetApprovalRejected(IncidentApprovalListParams incidentApprovalListParams)
        {
            try
            {
                var query = from approval in _context.IncidentApproval
                            where approval.IsDelete == false && approval.IsRejected == true && approval.IsEdited == false
                            join report in _context.ReportIncident
                            on approval.IncidentId equals report.IncidentId
                            select new { Approval = approval, Report = report };

                if (!string.IsNullOrEmpty(incidentApprovalListParams.FacilityIds))
                {
                    var facilityIds = incidentApprovalListParams.FacilityIds
                                        .Split(',')
                                        .Select(id => int.Parse(id.Trim()))
                                        .ToList();

                    query = query.Where(x => facilityIds.Contains((int)x.Approval.FacilityId));
                }
                else
                {
                    query = query.Where(x => x.Approval.FacilityId == incidentApprovalListParams.HeaderFacilityId);
                }

                if (incidentApprovalListParams.IncidentFromDate.HasValue)
                {
                    query = query.Where(x => x.Report.IncidentDateTime >= incidentApprovalListParams.IncidentFromDate);
                }
                if (incidentApprovalListParams.IncidentToDate.HasValue)
                {
                    query = query.Where(x => x.Report.IncidentDateTime <= incidentApprovalListParams.IncidentToDate);
                }
                if (incidentApprovalListParams.IncidentId > 0)
                {
                    query = query.Where(x => x.Approval.IncidentId == incidentApprovalListParams.IncidentId);
                }
                if (incidentApprovalListParams.AffectedCategoryId > 0)
                {
                    query = query.Where(x => x.Approval.AffectedCategoryId == incidentApprovalListParams.AffectedCategoryId);
                }
                if (incidentApprovalListParams.MainCategoryId > 0)
                {
                    query = query.Where(x => x.Approval.MainCategoryId == incidentApprovalListParams.MainCategoryId);
                }
                if (incidentApprovalListParams.SubCategoryId > 0)
                {
                    query = query.Where(x => x.Approval.SubCategoryId == incidentApprovalListParams.SubCategoryId);
                }
                if (incidentApprovalListParams.IncidentDetailId > 0)
                {
                    query = query.Where(x => x.Approval.IncidentDetailId == incidentApprovalListParams.IncidentDetailId);
                }
                if (incidentApprovalListParams.IncidentTypeId > 0)
                {
                    query = query.Where(x => x.Approval.IncidentTypeId == incidentApprovalListParams.IncidentTypeId);
                }
                if (incidentApprovalListParams.ApprovalBy > 0)
                {
                    query = query.Where(x => x.Approval.CreatedBy == incidentApprovalListParams.ApprovalBy || x.Approval.ModifiedBy == incidentApprovalListParams.ApprovalBy);
                }
                if (incidentApprovalListParams.ApprovalFromDate.HasValue)
                {
                    query = query.Where(x => x.Approval.ApprovalDate >= incidentApprovalListParams.ApprovalFromDate);
                }
                if (incidentApprovalListParams.ApprovalToDate.HasValue)
                {
                    query = query.Where(x => x.Approval.ApprovalDate <= incidentApprovalListParams.ApprovalToDate);
                }
                if (incidentApprovalListParams.LastSevenDays)
                {
                    query = query.Where(x => x.Approval.ModifiedDate >= DateTime.Now.AddDays(-7).Date);
                }

                var resultQuery = from IA in query
                                  join I in _context.ReportIncident on IA.Approval.IncidentId equals I.IncidentId
                                  join MB in _context.UserMaster on IA.Approval.ModifiedBy ?? IA.Approval.CreatedBy equals MB.UserId
                                  join D in _context.DepartmentMaster on IA.Approval.DepartmentId equals D.DepartmentId
                                  join F in _context.Facility on IA.Approval.FacilityId equals F.FacilityId
                                  join C in _context.Company on F.CompanyId equals C.CompanyId
                                  join MC in _context.MainCategory on IA.Approval.MainCategoryId equals (int?)MC.MainCategoryId
                                  join SC in _context.IncidentSubCategory on IA.Approval.SubCategoryId equals (int?)SC.SubCategoryId
                                  join ID in _context.IncidentDetail on IA.Approval.IncidentDetailId equals (int?)ID.IncidentDetailId into detailsGroup
                                  from incidentDetail in detailsGroup.DefaultIfEmpty() // Left join for IncidentDetail
                                  join AC in _context.AffectedCategory on IA.Approval.AffectedCategoryId equals (int?)AC.AffectedCategoryId into AffectedCategoryGroup
                                  from affectedCategory in AffectedCategoryGroup.DefaultIfEmpty() // Left join for Affected Category
                                  join IS in _context.IncidentStatus on I.IncidentStatusId equals IS.IncidentStatusId
                                  select new IncidentApprovalList
                                  {
                                      IncidentId = I.IncidentId,
                                      FacilityName = C.CompanyName + " - " + F.FacilityName,
                                      IncidentNo = I.IncidentNo,
                                      IncidentDateTime = I.IncidentDateTime,
                                      IsSentinel = IA.Approval.IsSentinel == true ? "Yes" : "No",
                                      AffectedCategory = affectedCategory.AffectedCategory,
                                      AffectedCategoryCode = affectedCategory.AffectedCategoryCode,
                                      MainCategory = IA.Approval.MainCategory,
                                      MainCategoryCode = MC.MainCategoryCode,
                                      SubCategory = IA.Approval.SubCategory,
                                      SubCategoryCode = SC.SubCategoryCode,
                                      IncidentDetail = IA.Approval.IncidentDetailId == 0 || SC.SubCategory == null ? SC.SubCategory ?? IA.Approval.OthersName : SC.SubCategory + "-" + incidentDetail.IncidentDetail,
                                      IncidentDetailCode = IA.Approval.IncidentDetailId == 0 ? SC.SubCategoryCode : SC.SubCategoryCode + "-" + incidentDetail.IncidentDetailCode,
                                      BriefDescriptionOfIncident = I.BriefDescriptionOfIncident,
                                      IncidentType = IA.Approval.IncidentType,
                                      DepartmentName = D.DepartmentName,
                                      AddedEditedBy = MB.UserName,
                                      AddedEditedDate = IA.Approval.ModifiedDate ?? IA.Approval.CreatedDate,
                                      ReportedDate = I.ReportingDateTime,
                                      IncidentStatus = IS.DisplayName
                                  };


                var resultList = await resultQuery.OrderByDescending(r => r.AddedEditedDate).ToListAsync();

                var totalRecords = await resultQuery.CountAsync();

                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<IncidentApprovalList>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<IncidentApprovalList>()
                    };
                }

                if (incidentApprovalListParams.PageIndex == 0) incidentApprovalListParams.PageIndex = 1;
                if (incidentApprovalListParams.PageSize == 0) incidentApprovalListParams.PageSize = totalRecords;

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)incidentApprovalListParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = await resultQuery
                    .Skip((incidentApprovalListParams.PageIndex - 1) * incidentApprovalListParams.PageSize)
                    .Take(incidentApprovalListParams.PageSize)
                    .ToListAsync();

                return new PaginatedResponse<IncidentApprovalList>
                {
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    Records = paginatedRecords
                };

            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(incidentApprovalListParams.ModuleId, incidentApprovalListParams.MenuId, "GetApprovalRejected - Repository", ex.Message, ex.StackTrace, incidentApprovalListParams.LoginUserId);
                throw;
            }
        }

        public async Task<List<IncidentApprovalPendingDownload>> DownloadDataIncidentApprovalPending(IncidentApprovalListParams incidentApprovalListParams)
        {
            try
            {
                // Start building the base query
                var resultList = GetApprovalPending(incidentApprovalListParams).Result.Records.ToList();

                var processedResults = resultList.Select(r =>
                {
                    return new IncidentApprovalPendingDownload
                    {
                        FacilityName = r.FacilityName,
                        IncidentDate = r.IncidentDateTime,
                        ReportedDate = r.ReportedDate,
                        IncidentNumber = r.IncidentNo,
                        AffectedCategory = r.AffectedCategory,
                        AffectedCategoryCode = r.AffectedCategoryCode,
                        MainCategory = r.MainCategory,
                        MainCategoryCode = r.MainCategoryCode,
                        SubCategory = r.SubCategory,
                        SubCategoryCode = r.SubCategoryCode,
                        IncidentDetail = r.IncidentDetail,
                        IncidentDetailCode = r.IncidentDetailCode,
                        BriefDescriptionOfIncident = r.BriefDescriptionOfIncident,
                        IncidentType = r.IncidentType,
                        DepartmentName = r.DepartmentName,
                        ReportedBy = r.AddedEditedBy,
                        IncidentStatus = r.IncidentStatus,
                        TAT = r.TAT,
                        TATCompliance = r.TATCompliance,
                    };
                }).ToList();


                return processedResults.ToList();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentApprovalListParams.ModuleId, incidentApprovalListParams.MenuId, "DownloadDataIncidentApprovalPending - Repository", ex.Message, ex.StackTrace, incidentApprovalListParams.LoginUserId);
                throw;
            }
        }

        public async Task<List<IncidentApprovalCompletedDownload>> DownloadDataIncidentApprovalCompleted(IncidentApprovalListParams incidentApprovalListParams)
        {
            try
            {
                // Start building the base query
                var resultList = GetApprovalCompleted(incidentApprovalListParams).Result.Records;

                var processedResults = resultList.Select(r =>
                {
                    return new IncidentApprovalCompletedDownload
                    {
                        FacilityName = r.FacilityName,
                        IncidentDate = r.IncidentDateTime,
                        ReportedDate = r.ReportedDate,
                        IncidentNumber = r.IncidentNo,
                        AffectedCategory = r.AffectedCategory,
                        AffectedCategoryCode = r.AffectedCategoryCode,
                        MainCategory = r.MainCategory,
                        MainCategoryCode = r.MainCategoryCode,
                        SubCategory = r.SubCategory,
                        SubCategoryCode = r.SubCategoryCode,
                        IncidentDetail = r.IncidentDetail,
                        IncidentDetailCode = r.IncidentDetailCode,
                        BriefDescriptionOfIncident = r.BriefDescriptionOfIncident,
                        IncidentType = r.IncidentType,
                        DepartmentName = r.DepartmentName,
                        ApprovedRejectedBy = r.AddedEditedBy,
                        ApprovedRejectedDate = r.AddedEditedDate,
                        TAT = r.TAT,
                        TATCompliance = r.TATCompliance,
                        Remarks = r.Remarks,
                        ApprovalStatus = r.ApprovalStatus,
                        IncidentStatus = r.IncidentStatus,
                    };
                }).ToList();


                return processedResults.ToList();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentApprovalListParams.ModuleId, incidentApprovalListParams.MenuId, "DownloadDataIncidentApprovalCompleted - Repository", ex.Message, ex.StackTrace, incidentApprovalListParams.LoginUserId);
                throw;
            }
        }

        public async Task<List<IncidentApprovalRejectedDownload>> DownloadDataIncidentApprovalRejected(IncidentApprovalListParams incidentApprovalListParams)
        {
            try
            {
                // Start building the base query
                var resultList = GetApprovalRejected(incidentApprovalListParams).Result.Records;

                var processedResults = resultList.Select(r =>
                {
                    return new IncidentApprovalRejectedDownload
                    {
                        FacilityName = r.FacilityName,
                        IncidentDate = r.IncidentDateTime,
                        ReportedDate = r.ReportedDate,
                        IncidentNumber = r.IncidentNo,
                        AffectedCategory = r.AffectedCategory,
                        AffectedCategoryCode = r.AffectedCategoryCode,
                        MainCategory = r.MainCategory,
                        MainCategoryCode = r.MainCategoryCode,
                        SubCategory = r.SubCategory,
                        SubCategoryCode = r.SubCategoryCode,
                        IncidentDetail = r.IncidentDetail,
                        IncidentDetailCode = r.IncidentDetailCode,
                        IncidentType = r.IncidentType,
                        DepartmentName = r.DepartmentName,
                        ApprovedBy = r.AddedEditedBy,
                        ApprovedDate = r.AddedEditedDate,
                        ApprovalStatus = r.ApprovalStatus,
                        IncidentStatus = r.IncidentStatus
                    };
                }).ToList();


                return processedResults.ToList();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentApprovalListParams.ModuleId, incidentApprovalListParams.MenuId, "DownloadDataIncidentApprovalRejected - Repository", ex.Message, ex.StackTrace, incidentApprovalListParams.LoginUserId);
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
                if (workingDays < TATDays) { tATData.TATCompliance = "No"; }
                else { tATData.TATCompliance = "Yes"; }
            }
            catch (Exception ex)
            {
                throw;
            }
            return tATData;
        }
        #endregion

        #region Detail
        public async Task<IncidentApprovalEntry> GetIncidentApprovalEntryData(long IncidentId, int ModuleId, int MenuId, long LoginUserId)
        {
            try
            {
                var query = _context.ReportIncident.AsQueryable();
                //To check ListingTabNo to fetch Drafted List or To be Resubmitted List

                // Apply optional filters dynamically
                var filters = new List<Expression<Func<ReportIncident, bool>>>
                {
                    c => c.IsDelete == false &&  c.IncidentStatusId == 2 
                };

                // Apply all filters to the query
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }

                var resultQuery = from I in query where I.IncidentId == IncidentId
                                  join IncApp in _context.IncidentApproval on I.IncidentId equals IncApp.IncidentId into IncidentApprovalGroup
                                  from IA in IncidentApprovalGroup.DefaultIfEmpty()
                                  join D in _context.DepartmentMaster on IA.DepartmentId ?? I.DepartmentId equals D.DepartmentId
                                  join F in _context.Facility on I.FacilityId equals F.FacilityId
                                  join C in _context.Company on F.CompanyId equals C.CompanyId
                                  join MC in _context.MainCategory on IA.MainCategoryId ?? (long)I.MainCategoryId equals MC.MainCategoryId
                                  join SC in _context.IncidentSubCategory on IA.SubCategoryId ?? (long)I.SubCategoryId equals SC.SubCategoryId
                                  join ID in _context.IncidentDetail on IA.IncidentDetailId ?? (long)I.IncidentDetailId equals ID.IncidentDetailId into detailsGroup
                                  from incidentDetail in detailsGroup.DefaultIfEmpty() // Left join for IncidentDetail
                                  join AC in _context.AffectedCategory on IA.AffectedCategoryId ?? (int)I.AffectedCategoryId equals AC.AffectedCategoryId into AffectedCategoryGroup
                                  from affectedCategory in AffectedCategoryGroup.DefaultIfEmpty() // Left join for Affected Category

                                  select new IncidentApprovalEntry
                                  {
                                      IncidentId = I.IncidentId,
                                      FacilityName = C.CompanyName + " - " + F.FacilityName,
                                      IncidentNo = I.IncidentNo,
                                      IsSentinel = IA.IsSentinel ?? I.IsSentinel == true ? "Yes" : "No",
                                      AffectedCategoryId = affectedCategory.AffectedCategoryId,
                                      AffectedCategory = affectedCategory.AffectedCategory,
                                      AffectedCategoryCode = affectedCategory.AffectedCategoryCode,
                                      MainCategoryId = MC.MainCategoryId,
                                      MainCategory = MC.MainCategory,
                                      MainCategoryCode = MC.MainCategoryCode,
                                      SubCategoryId = SC.SubCategoryId,
                                      SubCategory = SC.SubCategory,
                                      SubCategoryCode = SC.SubCategoryCode,
                                      IncidentDetailId = incidentDetail.IncidentDetailId,
                                      IncidentDetail = I.IncidentDetailId == 0 || SC.SubCategory == null ? SC.SubCategory ?? I.OthersName : SC.SubCategory + "-" + incidentDetail.IncidentDetail,
                                      IncidentDetailCode = I.IncidentDetailId == 0 ? SC.SubCategoryCode : SC.SubCategoryCode + "-" + incidentDetail.IncidentDetailCode,
                                      IncidentTypeId = IA.IncidentTypeId ?? I.IncidentTypeId,
                                      IncidentType = IA.IncidentType ?? I.IncidentType,
                                      DepartmentName = D.DepartmentName,
                                      ClinicalType = IA.ClinicalType ?? I.ClinicalType,
                                      DepartmentId = D.DepartmentId,
                                      IncidentHarmLevel = IA.IncidentHarmLevel ?? I.IncidentHarmLevel,
                                      IncidentHarmLevelId = IA.IncidentHarmLevelId ?? I.IncidentHarmLevelId,
                                      LocationDetials = IA.LocationDetials ?? I.LocationDetails,
                                      IncidentApprovalId = IA.IncidentApprovalId == null ? 0 : IA.IncidentApprovalId,
                                      AdditionalStaffNotify = IA.AdditionalStaffNotify ?? "No",
                                      FacilityId = (long)I.FacilityId
                                  };

                var resultList = await resultQuery.FirstOrDefaultAsync();

                if (resultList != null)
                {
                    resultList.incidentApproval_AdditionalNotifyStaff = _incidentApproval_AdditionalNotifyStaffRepository.GetAdditionalNotifiedStaffs(resultList.IncidentApprovalId).Result;
                    resultList.incidentOpinions = _incidentOpinionRepository.GetIncidentApprovalOpinion(IncidentId, LoginUserId, ModuleId, MenuId).Result;
                    if (resultList.IncidentDetailId != null)
                        resultList.reoccurrenceDetails = GetReoccurrenceDetails(resultList.FacilityId, ModuleId, MenuId, LoginUserId, (long)resultList.IncidentDetailId).Result;
                    resultList.mergeIncidentList = _reportIncidentRepository.GetMergeIncidentList(ModuleId, MenuId, LoginUserId).Result;

                    var closureTAT = _context.IncidentClosureTAT.Where(x => x.FacilityId == resultList.FacilityId && x.MenuId == 26).FirstOrDefault();
                    if (closureTAT != null)
                    {
                        resultList.IncidentClosureTATId = closureTAT.IncidentClosureTATId; resultList.ClosureTATDays = closureTAT.ClosureTATDays;
                    }
                }

                return resultList;

            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetIncidentApprovalEntryData - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }
        public async Task<List<ReoccurrenceDetails>> GetReoccurrenceDetails(long FacilityId, int ModuleId, int MenuId, long LoginUserId, long IncidentDetailId)
        {
            try
            {
                var dayLimit = _context.CommonSetupSubMaster.Select(x => x.ReoccurrenceDays).FirstOrDefault();

                var query = _context.ReportIncident.Where(c=> c.IsDelete == false && c.IncidentStatusId == 9 && c.FacilityId == FacilityId && c.IncidentDetailId != null).AsEnumerable();
                //To check ListingTabNo to fetch Drafted List or To be Resubmitted List

                var resultQuery = from I in query
                                  join IA in _context.IncidentApproval on I.IncidentId equals IA.IncidentId
                                  where IA.IsDelete == false && IA.IsRejected == false
                                  join IC in _context.IncidentClosure on IA.IncidentId equals IC.IncidentId
                                  where IC.IsDelete == false && IC.IncidentClosureDate != null
                                  join ID in _context.IncidentDetail on IC.IncidentDetailId equals ID.IncidentDetailId

                                  select new ReoccurrenceDetails
                                  {
                                      IncidentId = I.IncidentId,
                                      IncidentNo = I.IncidentNo,
                                      IncidentDetailId = ID.IncidentDetailId,
                                      IncidentDetail = ID.IncidentDetail,
                                      IncidentDetailCode = ID.IncidentDetailCode,
                                      LocationDetails = IA.LocationDetials,
                                      IncidentDate = I.IncidentDateTime,
                                      SubmittedDate = (DateTime)IC.IncidentClosureDate,
                                      ReoccurenceDays = (DateTime.Now - (DateTime)IC.IncidentClosureDate).Days,
                                  };

                var resultList = resultQuery.Where(x=>x.ReoccurenceDays <= dayLimit).ToList();

                var processedResults = resultList.Select(r =>
                {
                    // Fetch Incharge based on IDs
                    var incidentReason = _context.IncidentInvestigationMaster
                                                        .Where(SD => SD.IncidentId == r.IncidentId && SD.IsDelete == false && SD.IsRejected == false)
                                                        .Select(SD => SD.IncidentReason)
                                                        .ToList();

                    var recommendations = _context.IncidentInvestigationMaster
                                                        .Where(SD => SD.IncidentId == r.IncidentId && SD.IsDelete == false && SD.IsRejected == false)
                                                        .Select(SD => SD.Recommendation)
                                                        .ToList();

                    return new ReoccurrenceDetails
                    {
                        IncidentId = r.IncidentId,
                        IncidentNo = r.IncidentNo,
                        IncidentDetailId = r.IncidentDetailId,
                        IncidentDetail = r.IncidentDetail,
                        IncidentDetailCode = r.IncidentDetailCode,
                        LocationDetails = r.LocationDetails,
                        IncidentDate = r.IncidentDate,
                        SubmittedDate = r.SubmittedDate,
                        ReoccurenceDays = r.ReoccurenceDays,
                        IncidentReason = string.Join(",", incidentReason),
                        Recommendation = string.Join(",", recommendations),
                    };
                }).OrderByDescending(x => x.SubmittedDate).ToList();

                return processedResults;

            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetReoccurrenceDetails - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }
        public async Task<PaginatedResponse<IncidentCategoryList>> GetIncidentCategoryList(IncidentCategoryParams incidentCategoryParams)
        {
            try
            {
                var query = _context.MainCategory.AsQueryable();

                if (incidentCategoryParams.AffectedCategoryId != null && incidentCategoryParams.AffectedCategoryId > 0)
                    query = query.Where(x => x.AffectedCategoryId == incidentCategoryParams.AffectedCategoryId);

                var incidentCategoryList = from M in query
                                           join S in _context.IncidentSubCategory on M.MainCategoryId equals S.MainCategoryId
                                           join I in _context.IncidentDetail on S.SubCategoryId equals I.SubCategoryId into details
                                           from detail in details.DefaultIfEmpty() // Left join for IncidentDetail
                                           where M.IsDelete == false && M.FacilityId == incidentCategoryParams.HeaderFacilityId
                                           && S.IsDelete == false
                                           select new IncidentCategoryList
                                           {
                                               MainCategoryId = M.MainCategoryId,
                                               MainCategoryCode = M.MainCategoryCode,
                                               MainCategory = M.MainCategory,
                                               SubCategoryId = S.SubCategoryId,
                                               SubCategory = S.SubCategory,
                                               SubCategoryCode = S.SubCategoryCode,
                                               IncidentDetailId = detail.IncidentDetailId,
                                               IncidentDetail = detail.IncidentDetail,
                                               IncidentDetailCode = detail.IncidentDetailCode,
                                           };

                var keyword = incidentCategoryParams.keyword?.Trim().ToLower();
                incidentCategoryList = incidentCategoryList.Where(p =>
                                            string.IsNullOrWhiteSpace(keyword) ||
                                            (p.MainCategory.ToLower().Contains(keyword) == true) ||
                                            (p.MainCategoryCode.ToLower().Contains(keyword) == true) ||
                                            (p.SubCategoryCode.ToLower().Contains(keyword) == true) ||
                                            (p.SubCategory.ToLower().Contains(keyword) == true) ||
                                            (p.IncidentDetail.ToLower().Contains(keyword) == true) ||
                                            (p.IncidentDetailCode.ToLower().Contains(keyword) == true));

                var totalRecords = incidentCategoryList.Count();

                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<IncidentCategoryList>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<IncidentCategoryList>()
                    };
                }

                if (incidentCategoryParams.PageIndex == 0) incidentCategoryParams.PageIndex = 1;
                if (incidentCategoryParams.PageSize == 0) incidentCategoryParams.PageSize = totalRecords;

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)incidentCategoryParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = await incidentCategoryList
                    .Skip((incidentCategoryParams.PageIndex - 1) * incidentCategoryParams.PageSize)
                    .Take(incidentCategoryParams.PageSize)
                    .ToListAsync();

                return new PaginatedResponse<IncidentCategoryList>
                {
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    Records = paginatedRecords
                };
            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(incidentCategoryParams.ModuleId, incidentCategoryParams.MenuId, "GetIncidentCategoryList - Repository", ex.Message, ex.StackTrace, incidentCategoryParams.LoginUserId);
                throw;
            }
        }
        #endregion

        #region Merge Incident
        public async Task<IncidentApproval> MergeIncidentData(MergeIncidentSave mergeIncidentSave)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    var statusId = _context.IncidentStatus.Where(x => x.IncidentStatus == "Merged").Select(x => x.IncidentStatusId).FirstOrDefault();

                    var reportIncident = _context.ReportIncident.Where(x => x.IncidentId == mergeIncidentSave.IncidentId).FirstOrDefault();                    

                    reportIncident.IncidentStatusId = statusId;

                    IncidentApproval incidentApproval = new IncidentApproval();
                    incidentApproval.IncidentId = mergeIncidentSave.IncidentId;
                    incidentApproval.FacilityId= mergeIncidentSave.FacilityId; incidentApproval.ApproverUserId = mergeIncidentSave.ApproverUserId;
                    incidentApproval.ApprovalDate = null; incidentApproval.IncidentTypeId= mergeIncidentSave.IncidentTypeId; incidentApproval.IncidentType = mergeIncidentSave.IncidentType;
                    incidentApproval.ClinicalType = mergeIncidentSave.ClinicalType; incidentApproval.AffectedCategoryId = mergeIncidentSave.AffectedCategoryId; incidentApproval.AffectedCategory = mergeIncidentSave.AffectedCategory;
                    incidentApproval.MainCategoryId = mergeIncidentSave.MainCategoryId; incidentApproval.MainCategory = mergeIncidentSave.MainCategory; incidentApproval.SubCategoryId = mergeIncidentSave.SubCategoryId;
                    incidentApproval.SubCategory = mergeIncidentSave.SubCategory; incidentApproval.IncidentDetailId = mergeIncidentSave.IncidentDetailId; incidentApproval.IncidentDetail = mergeIncidentSave.IncidentDetail;
                    incidentApproval.DepartmentId = mergeIncidentSave.DepartmentId; incidentApproval.DepartmentName = mergeIncidentSave.DepartmentName; incidentApproval.IncidentHarmLevelId = mergeIncidentSave.IncidentHarmLevelId;
                    incidentApproval.IncidentHarmLevel = mergeIncidentSave.IncidentHarmLevel; incidentApproval.IncidentReoccurence = mergeIncidentSave.IncidentReoccurence; incidentApproval.IncidentClosureTATId = mergeIncidentSave.IncidentClosureTATId;
                    incidentApproval.ClosureTATDays = mergeIncidentSave.ClosureTATDays; incidentApproval.LocationDetials = mergeIncidentSave.LocationDetials; incidentApproval.ApproverStatus = mergeIncidentSave.ApproverStatus;
                    incidentApproval.CreatedBy = mergeIncidentSave.LoginUserId; incidentApproval.CreatedDate = DateTime.Now; incidentApproval.ModifiedBy = mergeIncidentSave.LoginUserId; incidentApproval.ModifiedDate = DateTime.Now;
                    incidentApproval.IsDelete = false; incidentApproval.IsSentinel = mergeIncidentSave.IsSentinel; incidentApproval.IsRejected = false; incidentApproval.SLAPriority = mergeIncidentSave.SLAPriority;
                    incidentApproval.MergedIncidentId = mergeIncidentSave.MergedIncidentId; incidentApproval.OthersName = mergeIncidentSave.OthersName;
                    
                    incidentApproval.LoginUserId = mergeIncidentSave.LoginUserId;
                    incidentApproval.ModuleId = mergeIncidentSave.ModuleId;
                    incidentApproval.MenuId = mergeIncidentSave.MenuId;

                    bool isLatestUpdate = _context.CommonSetupSubMaster.Select(x => x.IsLatestValueUpdate).FirstOrDefault();
                    if (isLatestUpdate)
                    {
                        reportIncident.IncidentTypeId = incidentApproval.IncidentTypeId; reportIncident.IncidentType = incidentApproval.IncidentType;
                        reportIncident.ClinicalType = incidentApproval.ClinicalType; reportIncident.AffectedCategoryId = incidentApproval.AffectedCategoryId; reportIncident.AffectedCategory = incidentApproval.AffectedCategory;
                        reportIncident.MainCategoryId = (int)incidentApproval.MainCategoryId; reportIncident.MainCategory = incidentApproval.MainCategory; reportIncident.SubCategoryId = (int)incidentApproval.SubCategoryId;
                        reportIncident.SubCategory = incidentApproval.SubCategory; reportIncident.IncidentDetailId = (int)incidentApproval.IncidentDetailId; reportIncident.IncidentDetail = incidentApproval.IncidentDetail;
                        reportIncident.OthersName = incidentApproval.OthersName; reportIncident.IncidentHarmLevelId = incidentApproval.IncidentHarmLevelId;
                        reportIncident.IncidentHarmLevel = incidentApproval.IncidentHarmLevel; reportIncident.IsSentinel = incidentApproval.IsSentinel;
                    }

                    _context.ReportIncident.Update(reportIncident);
                    _context.IncidentApproval.Add(incidentApproval);
                    await _context.SaveChangesAsync();

                    foreach (var reoccurence in mergeIncidentSave.incidentApproval_ReoccurrenceLog)
                    {
                        reoccurence.IsDelete = false; reoccurence.IncidentApprovalId = incidentApproval.IncidentApprovalId;
                        _context.IncidentApproval_ReoccurrenceLog.Add(reoccurence);
                        await _context.SaveChangesAsync();
                    }

                    foreach (var additional in mergeIncidentSave.incidentApproval_AdditionalNotifyStaff)
                    {
                        additional.IncidentApprovalId = incidentApproval.IncidentApprovalId; additional.IsDelete = false;
                        _context.IncidentApproval_AdditionalNotifyStaff.Add(additional);
                        await _context.SaveChangesAsync();
                    }

                    // Commit the transaction if everything is successful
                    await transaction.CommitAsync();

                    await MergeIncidentMailTrigger(incidentApproval, reportIncident);

                    return incidentApproval;
                }
                catch (DbUpdateException ex)
                {
                    // Rollback the transaction in case of an error
                    await transaction.RollbackAsync();

                    // Log the error
                    await _errorLogService.LogErrorAsync(mergeIncidentSave.ModuleId, mergeIncidentSave.MenuId, "Merge Incident Data - Repository", ex.Message, ex.StackTrace, mergeIncidentSave.LoginUserId);

                    throw;
                }
            }
        }
        
        #endregion

        #region Request More Information
        public async Task<IncidentApproval> RequestMoreInformationIncident(RequestIncidentSave requestIncidentSave)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    var statusId = _context.IncidentStatus.Where(x => x.IncidentStatus == "Requested").Select(x => x.IncidentStatusId).FirstOrDefault();

                    var reportIncident = _context.ReportIncident.Where(x => x.IncidentId == requestIncidentSave.IncidentId).FirstOrDefault();

                    reportIncident.IncidentStatusId = statusId;

                    IncidentApproval incidentApproval = new IncidentApproval();

                    incidentApproval.IncidentId = requestIncidentSave.IncidentId;
                    incidentApproval.FacilityId = requestIncidentSave.FacilityId; incidentApproval.ApproverUserId = requestIncidentSave.ApproverUserId;
                    incidentApproval.ApprovalDate = null; incidentApproval.IncidentReoccurence = "No"; incidentApproval.IncidentClosureTATId = requestIncidentSave.IncidentClosureTATId;
                    incidentApproval.ClosureTATDays = requestIncidentSave.ClosureTATDays; incidentApproval.ApproverStatus = requestIncidentSave.ApproverStatus;
                    incidentApproval.CreatedBy = requestIncidentSave.LoginUserId; incidentApproval.CreatedDate = DateTime.Now; incidentApproval.ModifiedBy = requestIncidentSave.LoginUserId; incidentApproval.ModifiedDate = DateTime.Now;
                    incidentApproval.IsDelete = false; incidentApproval.IsRejected = false; incidentApproval.RequestRemarks = requestIncidentSave.RequestRemarks;
                    incidentApproval.DepartmentId = requestIncidentSave.DepartmentId; incidentApproval.DepartmentName = requestIncidentSave.DepartmentName;

                    incidentApproval.LoginUserId = requestIncidentSave.LoginUserId;
                    incidentApproval.ModuleId = requestIncidentSave.ModuleId;
                    incidentApproval.MenuId = requestIncidentSave.MenuId;

                    IncidentApproval_RequestedLog incidentApproval_RequestedLog = new IncidentApproval_RequestedLog();
                    incidentApproval_RequestedLog.IncidentId = requestIncidentSave.IncidentId; incidentApproval_RequestedLog.RequestedUserId = requestIncidentSave.ApproverUserId;
                    incidentApproval_RequestedLog.RequestedRemarks = requestIncidentSave.RequestRemarks; incidentApproval_RequestedLog.RequestedDate = DateTime.Now;

                    _context.ReportIncident.Update(reportIncident);
                    _context.IncidentApproval.Add(incidentApproval);
                    _context.IncidentApproval_RequestedLog.Add(incidentApproval_RequestedLog);

                    await _context.SaveChangesAsync();

                    foreach (var reoccurence in requestIncidentSave.incidentApproval_ReoccurrenceLog)
                    {
                        reoccurence.IsDelete = false; reoccurence.IncidentApprovalId = incidentApproval.IncidentApprovalId;
                        _context.IncidentApproval_ReoccurrenceLog.Add(reoccurence);
                        await _context.SaveChangesAsync();
                    }

                    foreach (var additional in requestIncidentSave.incidentApproval_AdditionalNotifyStaff)
                    {
                        additional.IncidentApprovalId = incidentApproval.IncidentApprovalId; additional.IsDelete = false;
                        _context.IncidentApproval_AdditionalNotifyStaff.Add(additional);
                        await _context.SaveChangesAsync();
                    }

                    // Commit the transaction if everything is successful
                    await transaction.CommitAsync();

                    var websiteURL = await _context.Facility.Where(f => f.FacilityId == incidentApproval.FacilityId).Select(f => f.WebsiteURL).FirstOrDefaultAsync();                    

                    await RequestMoreMailTrigger(incidentApproval, reportIncident, websiteURL);

                    return incidentApproval;
                }
                catch (DbUpdateException ex)
                {
                    // Rollback the transaction in case of an error
                    await transaction.RollbackAsync();

                    // Log the error
                    await _errorLogService.LogErrorAsync(requestIncidentSave.ModuleId, requestIncidentSave.MenuId, "Request More Information Incident - Repository", ex.Message, ex.StackTrace, requestIncidentSave.LoginUserId);

                    throw;
                }
            }
        }        
        #endregion

        #region Skip Investigation
        public async Task<IncidentApproval> SkipInvestigation(SkipIncidentSave skipIncidentSave)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    var statusId = _context.IncidentStatus.Where(x => x.IncidentStatus == "Awaiting Closure").Select(x => x.IncidentStatusId).FirstOrDefault();

                    var reportIncident = _context.ReportIncident.Where(x => x.IncidentId == skipIncidentSave.IncidentId).FirstOrDefault();

                    reportIncident.IncidentStatusId = statusId;

                    IncidentApproval incidentApproval = new IncidentApproval();

                    incidentApproval.IncidentId = skipIncidentSave.IncidentId;
                    incidentApproval.FacilityId = skipIncidentSave.FacilityId; incidentApproval.ApproverUserId = skipIncidentSave.ApproverUserId;
                    incidentApproval.ApprovalDate = DateTime.Now; incidentApproval.IncidentTypeId = skipIncidentSave.IncidentTypeId; incidentApproval.IncidentType = skipIncidentSave.IncidentType;
                    incidentApproval.ClinicalType = skipIncidentSave.ClinicalType; incidentApproval.AffectedCategoryId = skipIncidentSave.AffectedCategoryId; incidentApproval.AffectedCategory = skipIncidentSave.AffectedCategory;
                    incidentApproval.MainCategoryId = skipIncidentSave.MainCategoryId; incidentApproval.MainCategory = skipIncidentSave.MainCategory; incidentApproval.SubCategoryId = skipIncidentSave.SubCategoryId;
                    incidentApproval.SubCategory = skipIncidentSave.SubCategory; incidentApproval.IncidentDetailId = skipIncidentSave.IncidentDetailId; incidentApproval.IncidentDetail = skipIncidentSave.IncidentDetail;
                    incidentApproval.DepartmentId = skipIncidentSave.DepartmentId; incidentApproval.DepartmentName = skipIncidentSave.DepartmentName; incidentApproval.IncidentHarmLevelId = skipIncidentSave.IncidentHarmLevelId;
                    incidentApproval.IncidentHarmLevel = skipIncidentSave.IncidentHarmLevel; incidentApproval.IncidentReoccurence = skipIncidentSave.IncidentReoccurence; incidentApproval.IncidentClosureTATId = skipIncidentSave.IncidentClosureTATId;
                    incidentApproval.ClosureTATDays = skipIncidentSave.ClosureTATDays; incidentApproval.LocationDetials = skipIncidentSave.LocationDetials; incidentApproval.ApproverStatus = skipIncidentSave.ApproverStatus;
                    incidentApproval.CreatedBy = skipIncidentSave.LoginUserId; incidentApproval.CreatedDate = DateTime.Now; incidentApproval.ModifiedBy = skipIncidentSave.LoginUserId; incidentApproval.ModifiedDate = DateTime.Now;
                    incidentApproval.IsDelete = false; incidentApproval.IsSentinel = skipIncidentSave.IsSentinel; incidentApproval.IsRejected = false; incidentApproval.SLAPriority = skipIncidentSave.SLAPriority;
                    incidentApproval.OthersName = skipIncidentSave.OthersName;

                    incidentApproval.LoginUserId = skipIncidentSave.LoginUserId;
                    incidentApproval.ModuleId = skipIncidentSave.ModuleId;
                    incidentApproval.MenuId = skipIncidentSave.MenuId;

                    bool isLatestUpdate = _context.CommonSetupSubMaster.Select(x => x.IsLatestValueUpdate).FirstOrDefault();
                    if (isLatestUpdate)
                    {
                        reportIncident.IncidentTypeId = incidentApproval.IncidentTypeId; reportIncident.IncidentType = incidentApproval.IncidentType;
                        reportIncident.ClinicalType = incidentApproval.ClinicalType; reportIncident.AffectedCategoryId = incidentApproval.AffectedCategoryId; reportIncident.AffectedCategory = incidentApproval.AffectedCategory;
                        reportIncident.MainCategoryId = (int)incidentApproval.MainCategoryId; reportIncident.MainCategory = incidentApproval.MainCategory; reportIncident.SubCategoryId = (int)incidentApproval.SubCategoryId;
                        reportIncident.SubCategory = incidentApproval.SubCategory; reportIncident.IncidentDetailId = (int)incidentApproval.IncidentDetailId; reportIncident.IncidentDetail = incidentApproval.IncidentDetail;
                        reportIncident.OthersName = incidentApproval.OthersName; reportIncident.IncidentHarmLevelId = incidentApproval.IncidentHarmLevelId;
                        reportIncident.IncidentHarmLevel = incidentApproval.IncidentHarmLevel; reportIncident.IsSentinel = incidentApproval.IsSentinel;
                    }

                    IncidentClosure incidentClosure = new IncidentClosure();
                    incidentClosure.IncidentId = skipIncidentSave.IncidentId; incidentClosure.FacilityId = skipIncidentSave.FacilityId;
                    incidentClosure.IncidentTypeId = skipIncidentSave.IncidentTypeId; incidentClosure.IncidentType = skipIncidentSave.IncidentType;
                    incidentClosure.ClinicalType = skipIncidentSave.ClinicalType; incidentClosure.AffectedCategoryId = skipIncidentSave.AffectedCategoryId; incidentClosure.AffectedCategory = skipIncidentSave.AffectedCategory;
                    incidentClosure.MainCategoryId = skipIncidentSave.MainCategoryId; incidentClosure.MainCategory = skipIncidentSave.MainCategory; incidentClosure.SubCategoryId = skipIncidentSave.SubCategoryId;
                    incidentClosure.SubCategory = skipIncidentSave.SubCategory; incidentClosure.IncidentDetailId = skipIncidentSave.IncidentDetailId; incidentClosure.IncidentDetail = skipIncidentSave.IncidentDetail;
                    incidentClosure.IncidentHarmLevelId = skipIncidentSave.IncidentHarmLevelId;
                    incidentClosure.IncidentHarmLevel = skipIncidentSave.IncidentHarmLevel; incidentClosure.IncidentReoccurence = skipIncidentSave.IncidentReoccurence; incidentClosure.IncidentClosureTATId = skipIncidentSave.IncidentClosureTATId;
                    incidentClosure.ClosureTATDays = skipIncidentSave.ClosureTATDays; incidentClosure.ClosureStatus = "Pending";
                    incidentClosure.CreatedBy = skipIncidentSave.LoginUserId; incidentClosure.CreatedDate = DateTime.Now; 
                    incidentClosure.IsDelete = false; incidentClosure.IsSentinel = (bool)skipIncidentSave.IsSentinel;
                    incidentClosure.IsFillRCA = false; incidentClosure.IsAnyInvestigate = false;

                    _context.ReportIncident.Update(reportIncident);
                    _context.IncidentApproval.Add(incidentApproval);
                    _context.IncidentClosure.Add(incidentClosure);

                    await _context.SaveChangesAsync();

                    foreach (var reoccurence in skipIncidentSave.incidentApproval_ReoccurrenceLog)
                    {
                        reoccurence.IsDelete = false; reoccurence.IncidentApprovalId = incidentApproval.IncidentApprovalId;
                        _context.IncidentApproval_ReoccurrenceLog.Add(reoccurence);
                        await _context.SaveChangesAsync();
                    }

                    foreach (var additional in skipIncidentSave.incidentApproval_AdditionalNotifyStaff)
                    {
                        additional.IncidentApprovalId = incidentApproval.IncidentApprovalId; additional.IsDelete = false;
                        _context.IncidentApproval_AdditionalNotifyStaff.Add(additional);
                        await _context.SaveChangesAsync();
                    }

                    // Commit the transaction if everything is successful
                    await transaction.CommitAsync();

                    await IncidentApprovalCreationMailTrigger(incidentApproval, reportIncident);
                    await ApprovalStatusIncidentMailTrigger(incidentApproval, reportIncident, "Submission");

                    var websiteURL = await _context.Facility.Where(f => f.FacilityId == incidentApproval.FacilityId).Select(f => f.WebsiteURL).FirstOrDefaultAsync();

                    await IncidentClosureRequestMailTrigger(incidentApproval, reportIncident, websiteURL);

                    return incidentApproval;
                }
                catch (DbUpdateException ex)
                {
                    // Rollback the transaction in case of an error
                    await transaction.RollbackAsync();

                    // Log the error
                    await _errorLogService.LogErrorAsync(skipIncidentSave.ModuleId, skipIncidentSave.MenuId, "Skip Investigation - Repository", ex.Message, ex.StackTrace, skipIncidentSave.LoginUserId);

                    throw;
                }
            }
        }
        #endregion

        #region Opinions
        public async Task<List<IncidentOpinion>> CreateRequestOpinion(OpinionRequestSave opinionRequestSave)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    List<IncidentOpinion> incidentOpinions = new List<IncidentOpinion>();

                    IncidentApproval incidentApproval = new IncidentApproval();

                    incidentApproval.IncidentId = opinionRequestSave.IncidentId;
                    incidentApproval.FacilityId = opinionRequestSave.FacilityId; incidentApproval.ApproverUserId = opinionRequestSave.ApproverUserId;
                    incidentApproval.ApprovalDate = null; incidentApproval.IncidentTypeId = opinionRequestSave.IncidentTypeId; incidentApproval.IncidentType = opinionRequestSave.IncidentType;
                    incidentApproval.ClinicalType = opinionRequestSave.ClinicalType; incidentApproval.AffectedCategoryId = opinionRequestSave.AffectedCategoryId; incidentApproval.AffectedCategory = opinionRequestSave.AffectedCategory;
                    incidentApproval.MainCategoryId = opinionRequestSave.MainCategoryId; incidentApproval.MainCategory = opinionRequestSave.MainCategory; incidentApproval.SubCategoryId = opinionRequestSave.SubCategoryId;
                    incidentApproval.SubCategory = opinionRequestSave.SubCategory; incidentApproval.IncidentDetailId = opinionRequestSave.IncidentDetailId; incidentApproval.IncidentDetail = opinionRequestSave.IncidentDetail;
                    incidentApproval.DepartmentId = opinionRequestSave.DepartmentId; incidentApproval.DepartmentName = opinionRequestSave.DepartmentName; incidentApproval.IncidentHarmLevelId = opinionRequestSave.IncidentHarmLevelId;
                    incidentApproval.IncidentHarmLevel = opinionRequestSave.IncidentHarmLevel; incidentApproval.IncidentReoccurence = opinionRequestSave.IncidentReoccurence; incidentApproval.IncidentClosureTATId = opinionRequestSave.IncidentClosureTATId;
                    incidentApproval.ClosureTATDays = opinionRequestSave.ClosureTATDays; incidentApproval.LocationDetials = opinionRequestSave.LocationDetials; incidentApproval.ApproverStatus = "Pending";
                    incidentApproval.CreatedBy = opinionRequestSave.LoginUserId; incidentApproval.CreatedDate = DateTime.Now; incidentApproval.ModifiedBy = opinionRequestSave.LoginUserId; incidentApproval.ModifiedDate = DateTime.Now;
                    incidentApproval.IsDelete = false; incidentApproval.IsSentinel = opinionRequestSave.IsSentinel; incidentApproval.IsRejected = false; incidentApproval.SLAPriority = opinionRequestSave.SLAPriority;

                    incidentApproval.LoginUserId = opinionRequestSave.LoginUserId;
                    incidentApproval.ModuleId = opinionRequestSave.ModuleId;
                    incidentApproval.MenuId = opinionRequestSave.MenuId;

                    if (opinionRequestSave.IncidentApprovalId == 0)
                    {
                        _context.IncidentApproval.Add(incidentApproval);
                    }
                    else { _context.IncidentApproval.Update(incidentApproval); }
                    await _context.SaveChangesAsync();

                    var oldReoccurence = _context.IncidentApproval_ReoccurrenceLog.Where(x => x.IncidentApprovalId == opinionRequestSave.IncidentApprovalId).ToList();

                    foreach (var reoccurence in oldReoccurence)
                    {
                        _context.IncidentApproval_ReoccurrenceLog.Remove(reoccurence);
                        await _context.SaveChangesAsync();
                    }

                    foreach (var reoccurence in opinionRequestSave.incidentApproval_ReoccurrenceLog)
                    {
                        reoccurence.IsDelete = false; reoccurence.IncidentApprovalId = incidentApproval.IncidentApprovalId;
                        _context.IncidentApproval_ReoccurrenceLog.Add(reoccurence);
                        await _context.SaveChangesAsync();
                    }                    

                    var oldAdditionalNotifyStaff = _context.IncidentApproval_AdditionalNotifyStaff.Where(x => x.IncidentApprovalId == opinionRequestSave.IncidentApprovalId).ToList();

                    foreach (var additional in oldAdditionalNotifyStaff)
                    {
                        _context.IncidentApproval_AdditionalNotifyStaff.Remove(additional);
                        await _context.SaveChangesAsync();
                    }

                    foreach (var additional in opinionRequestSave.incidentApproval_AdditionalNotifyStaff)
                    {
                        additional.IncidentApprovalId = incidentApproval.IncidentApprovalId; additional.IsDelete = false;
                        _context.IncidentApproval_AdditionalNotifyStaff.Add(additional);
                        await _context.SaveChangesAsync();
                    }

                    foreach (var opinion in opinionRequestSave.OpinionLists)
                    {
                        IncidentOpinion incidentOpinion = new IncidentOpinion();

                        var count = await _context.IncidentOpinion.CountAsync();
                        var incrementIncidentOpinion = count + 1;
                        var distinctOpinionPrefixes = await _context.IncidentReferenceNo
                             .Select(x => x.OpinionPrefix)
                             .Distinct()
                             .ToListAsync();

                        incidentOpinion.OpinionNo = distinctOpinionPrefixes.First() + "-" + "I" + "-" + incrementIncidentOpinion;
                        incidentOpinion.RequestedUserId = opinionRequestSave.LoginUserId;
                        incidentOpinion.RequestedDate = DateTime.Now;
                        incidentOpinion.RequestorType = "Quality User";
                        incidentOpinion.IncidentId = opinionRequestSave.IncidentId;
                        incidentOpinion.FacilityId = opinionRequestSave.FacilityId;
                        incidentOpinion.RequestorComments = opinion.Comments;
                        incidentOpinion.OpinionUserId = opinion.UserId; incidentOpinion.IsDelete = false;
                        incidentOpinion.OpinionStatus = "Pending";

                        _context.IncidentOpinion.Add(incidentOpinion);
                        await _context.SaveChangesAsync();

                        incidentOpinions.Add(incidentOpinion);
                    }

                    // Commit the transaction if everything is successful
                    await transaction.CommitAsync();

                    var websiteURL = await _context.Facility.Where(f => f.FacilityId == incidentApproval.FacilityId).Select(f => f.WebsiteURL).FirstOrDefaultAsync();
                    var reportIncident = await _context.ReportIncident.Where(x => x.IncidentId == incidentApproval.IncidentId).FirstOrDefaultAsync();

                    await OpinionRequestMailTrigger(incidentApproval, reportIncident, opinionRequestSave.OpinionLists, websiteURL);

                    return incidentOpinions;
                }
                catch (DbUpdateException ex)
                {
                    // Handle any other non-DbUpdateException errors
                    await transaction.RollbackAsync();

                    await _errorLogService.LogErrorAsync(opinionRequestSave.ModuleId, opinionRequestSave.MenuId, "CreateRequestOpinion - Repository", ex.Message, ex.StackTrace, opinionRequestSave.LoginUserId);
                    throw;
                }
            }
        }
        public async Task<List<IncidentOpinion>> ReassignOpinions(ReassignOpinionSave reassignOpinionSave)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    var incidentApproval = _context.IncidentApproval.Where(x => x.IncidentApprovalId == reassignOpinionSave.IncidentApprovalId).FirstOrDefault();

                    List<IncidentOpinion> incidentOpinions = new List<IncidentOpinion>();

                    var opinionList = _context.IncidentOpinion.Where(x => x.IncidentId == reassignOpinionSave.IncidentId && x.RequestorType == "Quality User").ToList();

                    foreach (var opinionData in reassignOpinionSave.opinionList)
                    {
                        var opinion = opinionList.Where(x => x.OpinionId == opinionData.Id).FirstOrDefault();
                        opinion.OpinionUserId = opinionData.UserId; opinion.Comments = opinionData.Comments;
                        _context.IncidentOpinion.Update(opinion);

                        IncidentApproval_ReAssignedOpinionLog reassignLog = new IncidentApproval_ReAssignedOpinionLog();
                        reassignLog.IncidentApprovalId = reassignOpinionSave.IncidentApprovalId; reassignLog.OpinionId = opinionData.Id;
                        reassignLog.OpinionUserId = opinionData.PrevUserId; reassignLog.ReAssignedOpinionUserId = opinionData.UserId;
                        reassignLog.ReAssignedRemarks = reassignOpinionSave.ReassignRemarks; reassignLog.CreatedBy = reassignOpinionSave.LoginUserId;
                        reassignLog.CreatedDate = DateTime.Now;

                        _context.IncidentApproval_ReAssignedOpinionLog.Add(reassignLog);

                        await _context.SaveChangesAsync();
                        incidentOpinions.Add(opinion);
                    }
                    incidentApproval.ModifiedBy = reassignOpinionSave.LoginUserId; incidentApproval.ModifiedDate = DateTime.Now;

                    _context.IncidentApproval.Update(incidentApproval);
                    await _context.SaveChangesAsync();

                    // Commit the transaction if everything is successful
                    await transaction.CommitAsync();

                    var websiteURL = await _context.Facility.Where(f => f.FacilityId == incidentApproval.FacilityId).Select(f => f.WebsiteURL).FirstOrDefaultAsync();
                    var reportIncident = await _context.ReportIncident.Where(x => x.IncidentId == incidentApproval.IncidentId).FirstOrDefaultAsync();
                    
                    await ReAssignOpinionMailTrigger(incidentApproval, reportIncident, reassignOpinionSave.opinionList, reassignOpinionSave.ReassignRemarks);
                    await ReAssignOpinionRequestMailTrigger(incidentApproval, reportIncident, reassignOpinionSave.opinionList, websiteURL);

                    return incidentOpinions;
                }
                catch (Exception ex)
                {
                    // Handle any other non-DbUpdateException errors
                    await transaction.RollbackAsync();

                    // Log the error
                    await _errorLogService.LogErrorAsync(reassignOpinionSave.ModuleId, reassignOpinionSave.MenuId, "Reassign Opinions - Repository", ex.Message, ex.StackTrace, reassignOpinionSave.LoginUserId);

                    throw;
                }
            }
        }
        #endregion

        #region Investigators
        public async Task<List<IncidentApprovalInvestigators>> AssignInvestigator(AssignInvestigatorSave assignInvestigatorSave)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    var statusId = _context.IncidentStatus.Where(x => x.IncidentStatus == "Assigned").Select(x => x.IncidentStatusId).FirstOrDefault();

                    var reportIncident = _context.ReportIncident.Where(x => x.IncidentId == assignInvestigatorSave.IncidentId).FirstOrDefault();

                    reportIncident.IncidentStatusId = statusId;

                    List<IncidentApprovalInvestigators> incidentInvestigationList = new List<IncidentApprovalInvestigators>();

                    IncidentApproval incidentApproval = new IncidentApproval();

                    incidentApproval.IncidentId = assignInvestigatorSave.IncidentId;
                    incidentApproval.FacilityId = assignInvestigatorSave.FacilityId; incidentApproval.ApproverUserId = assignInvestigatorSave.ApproverUserId;
                    incidentApproval.ApprovalDate = DateTime.Now; incidentApproval.IncidentTypeId = assignInvestigatorSave.IncidentTypeId; incidentApproval.IncidentType = assignInvestigatorSave.IncidentType;
                    incidentApproval.ClinicalType = assignInvestigatorSave.ClinicalType; incidentApproval.AffectedCategoryId = assignInvestigatorSave.AffectedCategoryId; incidentApproval.AffectedCategory = assignInvestigatorSave.AffectedCategory;
                    incidentApproval.MainCategoryId = assignInvestigatorSave.MainCategoryId; incidentApproval.MainCategory = assignInvestigatorSave.MainCategory; incidentApproval.SubCategoryId = assignInvestigatorSave.SubCategoryId;
                    incidentApproval.SubCategory = assignInvestigatorSave.SubCategory; incidentApproval.IncidentDetailId = assignInvestigatorSave.IncidentDetailId; incidentApproval.IncidentDetail = assignInvestigatorSave.IncidentDetail;
                    incidentApproval.DepartmentId = assignInvestigatorSave.DepartmentId; incidentApproval.DepartmentName = assignInvestigatorSave.DepartmentName; incidentApproval.IncidentHarmLevelId = assignInvestigatorSave.IncidentHarmLevelId;
                    incidentApproval.IncidentHarmLevel = assignInvestigatorSave.IncidentHarmLevel; incidentApproval.IncidentReoccurence = assignInvestigatorSave.IncidentReoccurence; incidentApproval.IncidentClosureTATId = assignInvestigatorSave.IncidentClosureTATId;
                    incidentApproval.ClosureTATDays = assignInvestigatorSave.ClosureTATDays; incidentApproval.LocationDetials = assignInvestigatorSave.LocationDetials; incidentApproval.ApproverStatus = "Assigned";
                    incidentApproval.CreatedBy = assignInvestigatorSave.LoginUserId; incidentApproval.CreatedDate = DateTime.Now; incidentApproval.ModifiedBy = assignInvestigatorSave.LoginUserId; incidentApproval.ModifiedDate = DateTime.Now;
                    incidentApproval.IsDelete = false; incidentApproval.IsSentinel = assignInvestigatorSave.IsSentinel; incidentApproval.IsRejected = false; incidentApproval.SLAPriority = assignInvestigatorSave.SLAPriority;
                    incidentApproval.IncidentApprovalId = assignInvestigatorSave.IncidentApprovalId; incidentApproval.OthersName = assignInvestigatorSave.OthersName;

                    incidentApproval.LoginUserId = assignInvestigatorSave.LoginUserId;
                    incidentApproval.ModuleId = assignInvestigatorSave.ModuleId;
                    incidentApproval.MenuId = assignInvestigatorSave.MenuId;

                    bool isLatestUpdate = _context.CommonSetupSubMaster.Select(x => x.IsLatestValueUpdate).FirstOrDefault();
                    if (isLatestUpdate)
                    {
                        reportIncident.IncidentTypeId = incidentApproval.IncidentTypeId; reportIncident.IncidentType = incidentApproval.IncidentType;
                        reportIncident.ClinicalType = incidentApproval.ClinicalType; reportIncident.AffectedCategoryId = incidentApproval.AffectedCategoryId; reportIncident.AffectedCategory = incidentApproval.AffectedCategory;
                        reportIncident.MainCategoryId = (int)incidentApproval.MainCategoryId; reportIncident.MainCategory = incidentApproval.MainCategory; reportIncident.SubCategoryId = (int)incidentApproval.SubCategoryId;
                        reportIncident.SubCategory = incidentApproval.SubCategory; reportIncident.IncidentDetailId = (int)incidentApproval.IncidentDetailId; reportIncident.IncidentDetail = incidentApproval.IncidentDetail;
                        reportIncident.OthersName = incidentApproval.OthersName; reportIncident.IncidentHarmLevelId = incidentApproval.IncidentHarmLevelId;
                        reportIncident.IncidentHarmLevel = incidentApproval.IncidentHarmLevel; reportIncident.IsSentinel = incidentApproval.IsSentinel;
                    }

                    if (assignInvestigatorSave.IncidentApprovalId == 0)
                    {
                        _context.IncidentApproval.Add(incidentApproval);
                    }
                    else { _context.IncidentApproval.Update(incidentApproval); }
                    _context.ReportIncident.Update(reportIncident);
                    await _context.SaveChangesAsync();

                    var oldReoccurence = _context.IncidentApproval_ReoccurrenceLog.Where(x => x.IncidentApprovalId == assignInvestigatorSave.IncidentApprovalId).ToList();

                    foreach (var reoccurence in oldReoccurence)
                    {
                        _context.IncidentApproval_ReoccurrenceLog.Remove(reoccurence);
                        await _context.SaveChangesAsync();
                    }

                    foreach (var reoccurence in assignInvestigatorSave.incidentApproval_ReoccurrenceLog)
                    {
                        reoccurence.IsDelete = false; reoccurence.IncidentApprovalId = incidentApproval.IncidentApprovalId;
                        _context.IncidentApproval_ReoccurrenceLog.Add(reoccurence);
                        await _context.SaveChangesAsync();
                    }

                    var oldAdditionalNotifyStaff = _context.IncidentApproval_AdditionalNotifyStaff.Where(x => x.IncidentApprovalId == assignInvestigatorSave.IncidentApprovalId).ToList();

                    foreach (var additional in oldAdditionalNotifyStaff)
                    {
                        _context.IncidentApproval_AdditionalNotifyStaff.Remove(additional);
                        await _context.SaveChangesAsync();
                    }

                    foreach (var additional in assignInvestigatorSave.incidentApproval_AdditionalNotifyStaff)
                    {
                        additional.IncidentApprovalId = incidentApproval.IncidentApprovalId; additional.IsDelete = false;
                        _context.IncidentApproval_AdditionalNotifyStaff.Add(additional);
                        await _context.SaveChangesAsync();
                    }

                    int lno = 0;
                    foreach (var investigator in assignInvestigatorSave.investigatorList)
                    {
                        lno += 1;
                        IncidentApprovalInvestigators assignedInvestigator = new IncidentApprovalInvestigators();
                        IncidentInvestigationMaster incidentInvestigation = new IncidentInvestigationMaster();

                        assignedInvestigator.IncidentApprovalId = incidentApproval.IncidentApprovalId; assignedInvestigator.IsDelete = false;
                        assignedInvestigator.RowNo = lno; assignedInvestigator.UserId = investigator.UserId;
                        assignedInvestigator.Comments = investigator.Comments; assignedInvestigator.IsNew = false;
                        _context.IncidentApprovalInvestigators.Add(assignedInvestigator);

                        await _context.SaveChangesAsync();

                        incidentInvestigation.IncidentId = assignInvestigatorSave.IncidentId; incidentInvestigation.FacilityId = assignInvestigatorSave.FacilityId;
                        incidentInvestigation.IncidentApprovalId = incidentApproval.IncidentApprovalId; incidentInvestigation.InvestigatorId = investigator.UserId;
                        incidentInvestigation.AsssignedDate = DateTime.Now; incidentInvestigation.AssignedBy = assignInvestigatorSave.LoginUserId;
                        incidentInvestigation.CreatedBy = assignInvestigatorSave.LoginUserId; incidentInvestigation.CreatedDate = DateTime.Now;
                        incidentInvestigation.InvestigationStatus = "Pending"; incidentInvestigation.AssignedInvestigatorsId = assignedInvestigator.AssignedInvestigatorsId;

                        _context.IncidentInvestigationMaster.Add(incidentInvestigation);

                        await _context.SaveChangesAsync();

                        incidentInvestigationList.Add(assignedInvestigator);
                    }

                    // Commit the transaction if everything is successful
                    await transaction.CommitAsync();

                    await IncidentApprovalCreationMailTrigger(incidentApproval, reportIncident);
                    await ApprovalStatusIncidentMailTrigger(incidentApproval, reportIncident, "Submission");

                    var websiteURL = await _context.Facility.Where(f => f.FacilityId == incidentApproval.FacilityId).Select(f => f.WebsiteURL).FirstOrDefaultAsync();

                    await InvestigationRequestMailTrigger(incidentApproval, reportIncident, websiteURL, false);

                    return incidentInvestigationList;
                }
                catch (DbUpdateException ex)
                {
                    // Handle any other non-DbUpdateException errors
                    await transaction.RollbackAsync();

                    await _errorLogService.LogErrorAsync(assignInvestigatorSave.ModuleId, assignInvestigatorSave.MenuId, "AssignInvestigator - Repository", ex.Message, ex.StackTrace, assignInvestigatorSave.LoginUserId);
                    throw;
                }
            }
        }

        public async Task<List<IncidentApprovalInvestigators>> AdditionalInvestigators(AdditionalInvestigatorSave additionalInvestigatorSave)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    var incidentApproval = _context.IncidentApproval.Where(x => x.IncidentApprovalId == additionalInvestigatorSave.IncidentApprovalId).FirstOrDefault();

                    List<IncidentApprovalInvestigators> incidentApprovalInvestigators = new List<IncidentApprovalInvestigators>();

                    var lno = _context.IncidentApprovalInvestigators.Where(x => x.IncidentApprovalId == additionalInvestigatorSave.IncidentApprovalId && x.IsDelete == false).Select(x => x.RowNo).Max();

                    foreach (var investigator in additionalInvestigatorSave.investigatorList)
                    {
                        lno += 1;
                        IncidentApprovalInvestigators assignedInvestigator = new IncidentApprovalInvestigators();
                        assignedInvestigator.IncidentApprovalId = additionalInvestigatorSave.IncidentApprovalId; assignedInvestigator.IsDelete = false;
                        assignedInvestigator.RowNo = lno; assignedInvestigator.UserId = investigator.UserId;
                        assignedInvestigator.Comments = investigator.Comments; assignedInvestigator.IsNew = true;
                        _context.IncidentApprovalInvestigators.Add(assignedInvestigator);

                        IncidentInvestigationMaster incidentInvestigation = new IncidentInvestigationMaster();
                        incidentInvestigation.IncidentId = additionalInvestigatorSave.IncidentId; incidentInvestigation.FacilityId = additionalInvestigatorSave.FacilityId;
                        incidentInvestigation.IncidentApprovalId = additionalInvestigatorSave.IncidentApprovalId; incidentInvestigation.InvestigatorId = investigator.UserId;
                        incidentInvestigation.AsssignedDate = DateTime.Now; incidentInvestigation.AssignedBy = additionalInvestigatorSave.LoginUserId;
                        incidentInvestigation.CreatedBy = additionalInvestigatorSave.LoginUserId; incidentInvestigation.CreatedDate = DateTime.Now;
                        incidentInvestigation.InvestigationStatus = "Pending"; incidentInvestigation.AssignedInvestigatorsId = assignedInvestigator.AssignedInvestigatorsId;

                        _context.IncidentInvestigationMaster.Add(incidentInvestigation);

                        await _context.SaveChangesAsync();
                        incidentApprovalInvestigators.Add(assignedInvestigator);
                    }
                    incidentApproval.ModifiedBy = additionalInvestigatorSave.LoginUserId; incidentApproval.ModifiedDate = DateTime.Now;

                    _context.IncidentApproval.Update(incidentApproval);
                    await _context.SaveChangesAsync();

                    // Commit the transaction if everything is successful
                    await transaction.CommitAsync();

                    var websiteURL = await _context.Facility.Where(f => f.FacilityId == incidentApproval.FacilityId).Select(f => f.WebsiteURL).FirstOrDefaultAsync();

                    var reportIncident = _context.ReportIncident.Where(x => x.IncidentId == incidentApproval.IncidentId).FirstOrDefault();

                    await AdditionalInvestigationMailTrigger(incidentApproval, reportIncident, websiteURL);
                    await InvestigationRequestMailTrigger(incidentApproval, reportIncident, websiteURL, true);

                    return incidentApprovalInvestigators;
                }
                catch (Exception ex)
                {
                    // Handle any other non-DbUpdateException errors
                    await transaction.RollbackAsync();

                    // Log the error
                    await _errorLogService.LogErrorAsync(additionalInvestigatorSave.ModuleId, additionalInvestigatorSave.MenuId, "Additional Investigators - Repository", ex.Message, ex.StackTrace, additionalInvestigatorSave.LoginUserId);

                    throw;
                }
            }
        }

        public async Task<List<IncidentApprovalInvestigators>> ReassignInvestigators(ReassignInvestigatorSave reassignInvestigatorSave)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    var incidentApproval = _context.IncidentApproval.Where(x => x.IncidentApprovalId == reassignInvestigatorSave.IncidentApprovalId).FirstOrDefault();

                    List<IncidentApprovalInvestigators> incidentApprovalInvestigators = new List<IncidentApprovalInvestigators>();

                    var assignedInvestigatorList = _context.IncidentApprovalInvestigators.Where(x => x.IncidentApprovalId == reassignInvestigatorSave.IncidentApprovalId).ToList();
                    var investigatorList = _context.IncidentInvestigationMaster.Where(x => x.IncidentApprovalId == reassignInvestigatorSave.IncidentApprovalId).ToList();

                    foreach (var investigator in reassignInvestigatorSave.investigatorList)
                    {                        
                        var assignedInvestigator = assignedInvestigatorList.Where(x => x.AssignedInvestigatorsId == investigator.Id).FirstOrDefault();
                        assignedInvestigator.UserId = investigator.UserId; assignedInvestigator.Comments = investigator.Comments;
                        _context.IncidentApprovalInvestigators.Update(assignedInvestigator);

                        var incidentInvestigation = investigatorList.Where(x => x.InvestigatorId == investigator.PrevUserId).FirstOrDefault();
                        incidentInvestigation.InvestigatorId = investigator.UserId; 
                        _context.IncidentInvestigationMaster.Update(incidentInvestigation);

                        if (reassignInvestigatorSave.IsReplace)
                        {
                            var reassignLog = _context.IncidentInvestigator_RejectedAndReAssigned.Where(x => x.IncidentApprovalId == reassignInvestigatorSave.IncidentApprovalId
                            && x.IsAssigned == false && x.IncidentInvestigationId == incidentInvestigation.IncidentInvestigationId).FirstOrDefault();

                            reassignLog.AssignedBy = reassignInvestigatorSave.LoginUserId; reassignLog.ReAssignedInvestigatorId = investigator.UserId;
                            reassignLog.InvestigatorReAssignedDate = DateTime.Now; reassignLog.ReAssigneRemarks = reassignInvestigatorSave.ReassignRemarks;

                            _context.IncidentInvestigator_RejectedAndReAssigned.Update(reassignLog);

                            incidentApproval.IsEdited = true;
                        }
                        else
                        {
                            IncidentInvestigator_RejectedAndReAssigned reassignLog = new IncidentInvestigator_RejectedAndReAssigned();
                            reassignLog.IncidentInvestigationId = incidentInvestigation.IncidentInvestigationId; reassignLog.FacilityId = reassignInvestigatorSave.FacilityId;
                            reassignLog.IncidentApprovalId = reassignInvestigatorSave.IncidentApprovalId; reassignLog.AssignedBy = reassignInvestigatorSave.LoginUserId;
                            reassignLog.ReAssignedInvestigatorId = investigator.UserId; reassignLog.InvestigatorReAssignedDate = DateTime.Now;
                            reassignLog.ReAssigneRemarks = reassignInvestigatorSave.ReassignRemarks; reassignLog.CreatedBy = reassignInvestigatorSave.LoginUserId;
                            reassignLog.CreatedDate = DateTime.Now; reassignLog.RejectedInvestigatorId = investigator.PrevUserId; reassignLog.IsDelete = false;
                            reassignLog.IsAssigned = true;

                            _context.IncidentInvestigator_RejectedAndReAssigned.Add(reassignLog);
                        }

                        await _context.SaveChangesAsync();
                        incidentApprovalInvestigators.Add(assignedInvestigator);
                    }
                    incidentApproval.ModifiedBy = reassignInvestigatorSave.LoginUserId; incidentApproval.ModifiedDate = DateTime.Now;

                    _context.IncidentApproval.Update(incidentApproval);
                    await _context.SaveChangesAsync();

                    // Commit the transaction if everything is successful
                    await transaction.CommitAsync();

                    var reportIncident = _context.ReportIncident.Where(x => x.IncidentId == incidentApproval.IncidentId).FirstOrDefault();

                    await ReAssignInvestigationMailTrigger(incidentApproval, reportIncident, reassignInvestigatorSave.investigatorList, reassignInvestigatorSave.ReassignRemarks);
                    await ApprovalStatusIncidentMailTrigger(incidentApproval, reportIncident, "Investigation");

                    return incidentApprovalInvestigators;
                }
                catch (Exception ex)
                {
                    // Handle any other non-DbUpdateException errors
                    await transaction.RollbackAsync();

                    // Log the error
                    await _errorLogService.LogErrorAsync(reassignInvestigatorSave.ModuleId, reassignInvestigatorSave.MenuId, "Reassign Investigators - Repository", ex.Message, ex.StackTrace, reassignInvestigatorSave.LoginUserId);

                    throw;
                }
            }
        }

        public async Task<List<IncidentApprovalInvestigators>> DeleteInvestigators(DeleteInvestigatorSave deleteInvestigatorSave)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    var incidentApproval = _context.IncidentApproval.Where(x => x.IncidentApprovalId == deleteInvestigatorSave.IncidentApprovalId).FirstOrDefault();
                    List<IncidentApprovalInvestigators> incidentApprovalInvestigators = new List<IncidentApprovalInvestigators>();

                    incidentApproval.ModifiedBy = deleteInvestigatorSave.LoginUserId; incidentApproval.ModifiedDate = DateTime.Now;
                    _context.IncidentApproval.Update(incidentApproval);

                    foreach (var investigator in deleteInvestigatorSave.UserIds)
                    {                       
                        var assignedInvestigation = _context.IncidentApprovalInvestigators.Where(x => x.IncidentApprovalId == deleteInvestigatorSave.IncidentApprovalId && x.UserId == investigator && x.IsDelete == false).FirstOrDefault();
                        assignedInvestigation.IsDelete = true;
                        _context.IncidentApprovalInvestigators.Update(assignedInvestigation);

                        var investigation = _context.IncidentInvestigationMaster.Where(x => x.IncidentApprovalId == deleteInvestigatorSave.IncidentApprovalId && x.InvestigatorId == investigator && x.IsDelete == false).FirstOrDefault();
                        investigation.IsDelete = true;
                        _context.IncidentInvestigationMaster.Update(investigation);

                        var investigationAttachment = _context.InvestigationAttachment.Where(x => x.IncidentInvestigationId == investigation.IncidentInvestigationId && x.IsDelete == false).ToList();

                        foreach (var attachment in investigationAttachment)
                        {
                            attachment.IsDelete = true;
                            _context.InvestigationAttachment.Update(attachment);
                            await _context.SaveChangesAsync();
                        }

                        var investigationActions = _context.InvestigationActionTaken.Where(x => x.IncidentInvestigationId == investigation.IncidentInvestigationId && x.IsDelete == false).ToList();

                        foreach (var actions in investigationActions)
                        {
                            actions.IsDelete = true;
                            _context.InvestigationActionTaken.Update(actions);
                            await _context.SaveChangesAsync();
                        }

                        var investigationLog = _context.IncidentInvestigator_RejectedAndReAssigned.Where(x => x.IncidentInvestigationId == investigation.IncidentInvestigationId && x.IsDelete == false).ToList();

                        foreach (var log in investigationLog)
                        {
                            log.IsDelete = true;
                            _context.IncidentInvestigator_RejectedAndReAssigned.Update(log);
                            await _context.SaveChangesAsync();
                        }

                        var investigationOpinion = _context.IncidentOpinion.Where(x => x.IncidentId == investigation.IncidentId && x.RequestedUserId == investigation.InvestigatorId && x.RequestorType == "Investigator" && x.IsDelete == false).ToList();

                        foreach (var opinion in investigationOpinion)
                        {
                            opinion.IsDelete = true;
                            _context.IncidentOpinion.Update(opinion);
                            await _context.SaveChangesAsync();
                        }

                        var investigationOpinionLog = _context.InvestigationReAssigned.Where(x => x.IncidentInvestigationId == investigation.IncidentInvestigationId && x.IsDelete == false).ToList();

                        foreach (var log in investigationOpinionLog)
                        {
                            log.IsDelete = true;
                            _context.InvestigationReAssigned.Update(log);
                            await _context.SaveChangesAsync();
                        }

                        var investigationEventLog = _context.InvestigationEventSequence.Where(x => x.IncidentInvestigationId == investigation.IncidentInvestigationId && x.IsDelete == false).ToList();

                        foreach (var log in investigationEventLog)
                        {
                            log.IsDelete = true;
                            _context.InvestigationEventSequence.Update(log);
                            await _context.SaveChangesAsync();
                        }

                        var investigationApproval = _context.IncidentInvestigationApproval.Where(x => x.IncidentInvestigationId == investigation.IncidentInvestigationId && x.IsDelete == false).FirstOrDefault();

                        if (investigationApproval != null)
                        {
                            investigationApproval.IsDelete = true;
                            _context.IncidentInvestigationApproval.Update(investigationApproval);
                        }

                        IncidentApproval_DeleteInvestigatorLog deleteLog = new IncidentApproval_DeleteInvestigatorLog();
                        deleteLog.IncidentApprovalId = deleteInvestigatorSave.IncidentApprovalId;
                        deleteLog.IncidentId = deleteInvestigatorSave.IncidentId;
                        deleteLog.FacilityId = deleteInvestigatorSave.FacilityId;
                        deleteLog.IncidentInvestigationId = investigation.IncidentInvestigationId;
                        if (investigationApproval != null)
                        {
                            deleteLog.InvestigationApprovalId = investigationApproval.InvestigationApprovalId;
                        }
                        else { deleteLog.InvestigationApprovalId = null; }
                        deleteLog.InvestigatorId = investigator;
                        deleteLog.CreatedBy = deleteInvestigatorSave.LoginUserId; deleteLog.CreatedDate = DateTime.Now;
                        deleteLog.OpinionId = string.Join(",", investigationOpinion.Select(x => x.OpinionId).ToList());

                        _context.IncidentApproval_DeleteInvestigatorLog.Add(deleteLog);
                        await _context.SaveChangesAsync();
                    }
                    var reportIncident = _context.ReportIncident.Where(x => x.IncidentId == deleteInvestigatorSave.IncidentId).FirstOrDefault();
                    var assignedInvestigationList = _context.IncidentApprovalInvestigators.Where(x => x.IncidentApprovalId == deleteInvestigatorSave.IncidentApprovalId && x.IsDelete == false).Select(x => x.UserId).ToList();

                    string statusName = ""; bool IsInvesApp = false, IsInvesComp = false, IsInvesPend = false;
                    foreach (var UserId in assignedInvestigationList)
                    {
                        int InvestigationApprovalCount = _context.IncidentInvestigationApproval.Where(x => x.IncidentId == deleteInvestigatorSave.IncidentId && x.InvestigatorId == UserId && x.ApproverStatus == "Pending" && x.IsDelete == false).Count();
                        int InvestigationPending = _context.IncidentInvestigationMaster.Where(x => x.IncidentId == deleteInvestigatorSave.IncidentId && x.InvestigatorId == UserId && x.InvestigationStatus == "Pending" && x.IsDelete == false).Count();
                        int InvestigationCompleted = _context.IncidentInvestigationMaster.Where(x => x.IncidentId == deleteInvestigatorSave.IncidentId && x.InvestigatorId == UserId && x.InvestigationStatus == "Completed" && x.IsDelete == false).Count();
                        if (InvestigationApprovalCount > 0) { IsInvesApp = true; }
                        else if (InvestigationCompleted > 0) { IsInvesComp = true; }
                        else if (InvestigationPending > 0) { IsInvesPend = true; }
                    }

                    if (IsInvesApp) { statusName = "Approval in Progress"; }
                    else if (IsInvesComp) { statusName = "In Progress"; }
                    else if (IsInvesPend) { statusName = "Assigned"; }
                    else
                    {
                        int InvestigationApprovalCount = _context.IncidentInvestigationApproval.Where(x => x.IncidentId == deleteInvestigatorSave.IncidentId && x.ApproverStatus == "Approved" && x.IsDelete == false).Count();
                        int ClosureCount = _context.IncidentClosure.Where(x => x.IncidentId == deleteInvestigatorSave.IncidentId && x.IsDelete == false).Count();
                        bool IsAnyInvestigation = _context.CommonSetupSubMaster.Select(x => x.IsAnyInvestigationComplete).FirstOrDefault();

                        if (((!IsAnyInvestigation && assignedInvestigationList.Count() == InvestigationApprovalCount)
                            || (IsAnyInvestigation && InvestigationApprovalCount > 0)) && ClosureCount == 0)
                        {
                            statusName = "Awaiting Closure";
                            IncidentClosure incidentClosure = new IncidentClosure();
                            incidentClosure.IncidentId = incidentApproval.IncidentId; incidentClosure.FacilityId = incidentApproval.FacilityId;
                            incidentClosure.IncidentTypeId = incidentApproval.IncidentTypeId; incidentClosure.IncidentType = incidentApproval.IncidentType;
                            incidentClosure.ClinicalType = incidentApproval.ClinicalType; incidentClosure.AffectedCategoryId = incidentApproval.AffectedCategoryId; incidentClosure.AffectedCategory = incidentApproval.AffectedCategory;
                            incidentClosure.MainCategoryId = incidentApproval.MainCategoryId; incidentClosure.MainCategory = incidentApproval.MainCategory; incidentClosure.SubCategoryId = incidentApproval.SubCategoryId;
                            incidentClosure.SubCategory = incidentApproval.SubCategory; incidentClosure.IncidentDetailId = incidentApproval.IncidentDetailId; incidentClosure.IncidentDetail = incidentApproval.IncidentDetail;
                            incidentClosure.IncidentHarmLevelId = incidentApproval.IncidentHarmLevelId;
                            incidentClosure.IncidentHarmLevel = incidentApproval.IncidentHarmLevel; incidentClosure.IncidentReoccurence = incidentApproval.IncidentReoccurence; incidentClosure.IncidentClosureTATId = incidentApproval.IncidentClosureTATId;
                            incidentClosure.ClosureTATDays = incidentApproval.ClosureTATDays; incidentClosure.ClosureStatus = "Pending";
                            incidentClosure.CreatedBy = incidentApproval.LoginUserId; incidentClosure.CreatedDate = DateTime.Now;
                            incidentClosure.IsDelete = false; incidentClosure.IsSentinel = (bool)incidentApproval.IsSentinel;

                            _context.IncidentClosure.Add(incidentClosure);
                        }
                    }

                    reportIncident.IncidentStatusId = _context.IncidentStatus.Where(x => x.IncidentStatus == statusName).Select(x => x.IncidentStatusId).FirstOrDefault();
                    _context.ReportIncident.Update(reportIncident);
                    await _context.SaveChangesAsync();

                    // Commit the transaction if everything is successful
                    await transaction.CommitAsync();

                    //await RequestMoreMailTrigger(incidentApproval, reportIncident);

                    return incidentApprovalInvestigators;
                }
                catch (Exception ex)
                {
                    // Handle any other non-DbUpdateException errors
                    await transaction.RollbackAsync();

                    // Log the error
                    await _errorLogService.LogErrorAsync(deleteInvestigatorSave.ModuleId, deleteInvestigatorSave.MenuId, "Reassign Investigators - Repository", ex.Message, ex.StackTrace, deleteInvestigatorSave.LoginUserId);

                    throw;
                }
            }
        }
        #endregion

        #region Approval Reject
        public async Task<IncidentApproval> IncidentApprovalRejection(ApprovalRejectSave approvalRejectSave)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    var statusId = _context.IncidentStatus.Where(x => x.IncidentStatus == "Rejected").Select(x => x.IncidentStatusId).FirstOrDefault();

                    var reportIncident = _context.ReportIncident.Where(x => x.IncidentId == approvalRejectSave.IncidentId).FirstOrDefault();

                    reportIncident.IncidentStatusId = statusId;

                    IncidentApproval incidentApproval = new IncidentApproval();

                    incidentApproval.IncidentId = approvalRejectSave.IncidentId;
                    incidentApproval.FacilityId = approvalRejectSave.FacilityId; incidentApproval.ApproverUserId = approvalRejectSave.ApproverUserId;
                    incidentApproval.ApprovalDate = null; incidentApproval.IncidentTypeId = approvalRejectSave.IncidentTypeId; incidentApproval.IncidentType = approvalRejectSave.IncidentType;
                    incidentApproval.ClinicalType = approvalRejectSave.ClinicalType; incidentApproval.AffectedCategoryId = approvalRejectSave.AffectedCategoryId; incidentApproval.AffectedCategory = approvalRejectSave.AffectedCategory;
                    incidentApproval.MainCategoryId = approvalRejectSave.MainCategoryId; incidentApproval.MainCategory = approvalRejectSave.MainCategory; incidentApproval.SubCategoryId = approvalRejectSave.SubCategoryId;
                    incidentApproval.SubCategory = approvalRejectSave.SubCategory; incidentApproval.IncidentDetailId = approvalRejectSave.IncidentDetailId; incidentApproval.IncidentDetail = approvalRejectSave.IncidentDetail;
                    incidentApproval.DepartmentId = approvalRejectSave.DepartmentId; incidentApproval.DepartmentName = approvalRejectSave.DepartmentName; incidentApproval.IncidentHarmLevelId = approvalRejectSave.IncidentHarmLevelId;
                    incidentApproval.IncidentHarmLevel = approvalRejectSave.IncidentHarmLevel; incidentApproval.IncidentReoccurence = approvalRejectSave.IncidentReoccurence; incidentApproval.IncidentClosureTATId = approvalRejectSave.IncidentClosureTATId;
                    incidentApproval.ClosureTATDays = approvalRejectSave.ClosureTATDays; incidentApproval.LocationDetials = approvalRejectSave.LocationDetials; incidentApproval.ApproverStatus = "Rejected";
                    incidentApproval.CreatedBy = approvalRejectSave.LoginUserId; incidentApproval.CreatedDate = DateTime.Now; incidentApproval.ModifiedBy = approvalRejectSave.LoginUserId; incidentApproval.ModifiedDate = DateTime.Now;
                    incidentApproval.IsDelete = false; incidentApproval.IsSentinel = approvalRejectSave.IsSentinel; incidentApproval.IsRejected = false; incidentApproval.SLAPriority = approvalRejectSave.SLAPriority;
                    incidentApproval.RejectedReason = approvalRejectSave.RejectedReason; incidentApproval.OthersName = approvalRejectSave.OthersName;

                    incidentApproval.LoginUserId = approvalRejectSave.LoginUserId;
                    incidentApproval.ModuleId = approvalRejectSave.ModuleId;
                    incidentApproval.MenuId = approvalRejectSave.MenuId;

                    bool isLatestUpdate = _context.CommonSetupSubMaster.Select(x => x.IsLatestValueUpdate).FirstOrDefault();
                    if (isLatestUpdate)
                    {
                        reportIncident.IncidentTypeId = incidentApproval.IncidentTypeId; reportIncident.IncidentType = incidentApproval.IncidentType;
                        reportIncident.ClinicalType = incidentApproval.ClinicalType; reportIncident.AffectedCategoryId = incidentApproval.AffectedCategoryId; reportIncident.AffectedCategory = incidentApproval.AffectedCategory;
                        reportIncident.MainCategoryId = (int)incidentApproval.MainCategoryId; reportIncident.MainCategory = incidentApproval.MainCategory; reportIncident.SubCategoryId = (int)incidentApproval.SubCategoryId;
                        reportIncident.SubCategory = incidentApproval.SubCategory; reportIncident.IncidentDetailId = (int)incidentApproval.IncidentDetailId; reportIncident.IncidentDetail = incidentApproval.IncidentDetail;
                        reportIncident.OthersName = incidentApproval.OthersName; reportIncident.IncidentHarmLevelId = incidentApproval.IncidentHarmLevelId;
                        reportIncident.IncidentHarmLevel = incidentApproval.IncidentHarmLevel; reportIncident.IsSentinel = incidentApproval.IsSentinel;
                    }

                    _context.IncidentApproval.Add(incidentApproval);
                    _context.ReportIncident.Update(reportIncident);
                    await _context.SaveChangesAsync();

                    foreach (var reoccurence in approvalRejectSave.incidentApproval_ReoccurrenceLog)
                    {
                        reoccurence.IsDelete = false; reoccurence.IncidentApprovalId = incidentApproval.IncidentApprovalId;
                        _context.IncidentApproval_ReoccurrenceLog.Add(reoccurence);
                        await _context.SaveChangesAsync();
                    }

                    foreach (var additional in approvalRejectSave.incidentApproval_AdditionalNotifyStaff)
                    {
                        additional.IncidentApprovalId = incidentApproval.IncidentApprovalId; additional.IsDelete = false;
                        _context.IncidentApproval_AdditionalNotifyStaff.Add(additional);
                        await _context.SaveChangesAsync();
                    }

                    await IncidentApprovalCreationMailTrigger(incidentApproval, reportIncident);
                    await ApprovalStatusIncidentMailTrigger(incidentApproval, reportIncident, "Submission");

                    // Commit the transaction if everything is successful
                    await transaction.CommitAsync();

                    return incidentApproval;
                }
                catch (DbUpdateException ex)
                {
                    // Handle any other non-DbUpdateException errors
                    await transaction.RollbackAsync();

                    await _errorLogService.LogErrorAsync(approvalRejectSave.ModuleId, approvalRejectSave.MenuId, "IncidentApprovalRejection - Repository", ex.Message, ex.StackTrace, approvalRejectSave.LoginUserId);
                    throw;
                }
            }
        }
        #endregion

        #region Fill RCA
        public async Task<IncidentApproval> FillRCA(FillRCASave fillRCASave)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    var statusId = _context.IncidentStatus.Where(x => x.IncidentStatus == "RCA Pending").Select(x => x.IncidentStatusId).FirstOrDefault();

                    var reportIncident = _context.ReportIncident.Where(x => x.IncidentId == fillRCASave.IncidentId).FirstOrDefault();

                    reportIncident.IncidentStatusId = statusId;

                    IncidentApproval incidentApproval = new IncidentApproval();

                    incidentApproval.IncidentId = fillRCASave.IncidentId;
                    incidentApproval.FacilityId = fillRCASave.FacilityId; incidentApproval.ApproverUserId = fillRCASave.ApproverUserId;
                    incidentApproval.ApprovalDate = DateTime.Now; incidentApproval.IncidentTypeId = fillRCASave.IncidentTypeId; incidentApproval.IncidentType = fillRCASave.IncidentType;
                    incidentApproval.ClinicalType = fillRCASave.ClinicalType; incidentApproval.AffectedCategoryId = fillRCASave.AffectedCategoryId; incidentApproval.AffectedCategory = fillRCASave.AffectedCategory;
                    incidentApproval.MainCategoryId = fillRCASave.MainCategoryId; incidentApproval.MainCategory = fillRCASave.MainCategory; incidentApproval.SubCategoryId = fillRCASave.SubCategoryId;
                    incidentApproval.SubCategory = fillRCASave.SubCategory; incidentApproval.IncidentDetailId = fillRCASave.IncidentDetailId; incidentApproval.IncidentDetail = fillRCASave.IncidentDetail;
                    incidentApproval.DepartmentId = fillRCASave.DepartmentId; incidentApproval.DepartmentName = fillRCASave.DepartmentName; incidentApproval.IncidentHarmLevelId = fillRCASave.IncidentHarmLevelId;
                    incidentApproval.IncidentHarmLevel = fillRCASave.IncidentHarmLevel; incidentApproval.IncidentReoccurence = fillRCASave.IncidentReoccurence; incidentApproval.IncidentClosureTATId = fillRCASave.IncidentClosureTATId;
                    incidentApproval.ClosureTATDays = fillRCASave.ClosureTATDays; incidentApproval.LocationDetials = fillRCASave.LocationDetials; incidentApproval.ApproverStatus = fillRCASave.ApproverStatus;
                    incidentApproval.CreatedBy = fillRCASave.LoginUserId; incidentApproval.CreatedDate = DateTime.Now; incidentApproval.ModifiedBy = fillRCASave.LoginUserId; incidentApproval.ModifiedDate = DateTime.Now;
                    incidentApproval.IsDelete = false; incidentApproval.IsSentinel = fillRCASave.IsSentinel; incidentApproval.IsRejected = false; incidentApproval.SLAPriority = fillRCASave.SLAPriority;
                    incidentApproval.OthersName = fillRCASave.OthersName;

                    incidentApproval.LoginUserId = fillRCASave.LoginUserId;
                    incidentApproval.ModuleId = fillRCASave.ModuleId;
                    incidentApproval.MenuId = fillRCASave.MenuId;

                    bool isLatestUpdate = _context.CommonSetupSubMaster.Select(x => x.IsLatestValueUpdate).FirstOrDefault();
                    if (isLatestUpdate)
                    {
                        reportIncident.IncidentTypeId = incidentApproval.IncidentTypeId; reportIncident.IncidentType = incidentApproval.IncidentType;
                        reportIncident.ClinicalType = incidentApproval.ClinicalType; reportIncident.AffectedCategoryId = incidentApproval.AffectedCategoryId; reportIncident.AffectedCategory = incidentApproval.AffectedCategory;
                        reportIncident.MainCategoryId = (int)incidentApproval.MainCategoryId; reportIncident.MainCategory = incidentApproval.MainCategory; reportIncident.SubCategoryId = (int)incidentApproval.SubCategoryId;
                        reportIncident.SubCategory = incidentApproval.SubCategory; reportIncident.IncidentDetailId = (int)incidentApproval.IncidentDetailId; reportIncident.IncidentDetail = incidentApproval.IncidentDetail;
                        reportIncident.OthersName = incidentApproval.OthersName; reportIncident.IncidentHarmLevelId = incidentApproval.IncidentHarmLevelId;
                        reportIncident.IncidentHarmLevel = incidentApproval.IncidentHarmLevel; reportIncident.IsSentinel = incidentApproval.IsSentinel;
                    }

                    IncidentClosure incidentClosure = new IncidentClosure();
                    incidentClosure.IncidentId = fillRCASave.IncidentId; incidentClosure.FacilityId = fillRCASave.FacilityId;
                    incidentClosure.IncidentTypeId = fillRCASave.IncidentTypeId; incidentClosure.IncidentType = fillRCASave.IncidentType;
                    incidentClosure.ClinicalType = fillRCASave.ClinicalType; incidentClosure.AffectedCategoryId = fillRCASave.AffectedCategoryId; incidentClosure.AffectedCategory = fillRCASave.AffectedCategory;
                    incidentClosure.MainCategoryId = fillRCASave.MainCategoryId; incidentClosure.MainCategory = fillRCASave.MainCategory; incidentClosure.SubCategoryId = fillRCASave.SubCategoryId;
                    incidentClosure.SubCategory = fillRCASave.SubCategory; incidentClosure.IncidentDetailId = fillRCASave.IncidentDetailId; incidentClosure.IncidentDetail = fillRCASave.IncidentDetail;
                    incidentClosure.IncidentHarmLevelId = fillRCASave.IncidentHarmLevelId;
                    incidentClosure.IncidentHarmLevel = fillRCASave.IncidentHarmLevel; incidentClosure.IncidentReoccurence = fillRCASave.IncidentReoccurence; incidentClosure.IncidentClosureTATId = fillRCASave.IncidentClosureTATId;
                    incidentClosure.ClosureTATDays = fillRCASave.ClosureTATDays; incidentClosure.ClosureStatus = "Draft";
                    incidentClosure.CreatedBy = fillRCASave.LoginUserId; incidentClosure.CreatedDate = DateTime.Now;
                    incidentClosure.IsDelete = false; incidentClosure.IsSentinel = (bool)fillRCASave.IsSentinel; incidentClosure.OthersName = fillRCASave.OthersName;
                    incidentClosure.IsFillRCA = true; incidentClosure.IsAnyInvestigate = false;

                    _context.ReportIncident.Update(reportIncident);
                    _context.IncidentApproval.Add(incidentApproval);
                    _context.IncidentClosure.Add(incidentClosure);
                    await _context.SaveChangesAsync();

                    IncidentRCA incidentRCA = new IncidentRCA();
                    incidentRCA.IncidentId = fillRCASave.IncidentId; incidentRCA.IncidentClosureId = incidentClosure.IncidentClosureId;
                    incidentRCA.FacilityId = fillRCASave.FacilityId; incidentRCA.RCAEntryDate = DateTime.Now;
                    incidentRCA.RCAStatus = "Pending"; incidentRCA.IsFillRCA = true; incidentRCA.CreatedBy = fillRCASave.LoginUserId;
                    incidentRCA.CreatedDate = DateTime.Now;

                    _context.IncidentRCA.Add(incidentRCA);

                    await _context.SaveChangesAsync();

                    foreach (var reoccurence in fillRCASave.incidentApproval_ReoccurrenceLog)
                    {
                        reoccurence.IsDelete = false; reoccurence.IncidentApprovalId = incidentApproval.IncidentApprovalId;
                        _context.IncidentApproval_ReoccurrenceLog.Add(reoccurence);
                        await _context.SaveChangesAsync();
                    }

                    foreach (var additional in fillRCASave.incidentApproval_AdditionalNotifyStaff)
                    {
                        additional.IncidentApprovalId = incidentApproval.IncidentApprovalId; additional.IsDelete = false;
                        _context.IncidentApproval_AdditionalNotifyStaff.Add(additional);
                        await _context.SaveChangesAsync();
                    }

                    // Commit the transaction if everything is successful
                    await transaction.CommitAsync();

                    await IncidentApprovalCreationMailTrigger(incidentApproval, reportIncident);
                    await ApprovalStatusIncidentMailTrigger(incidentApproval, reportIncident, "Submission");

                    var websiteURL = await _context.Facility.Where(f => f.FacilityId == incidentApproval.FacilityId).Select(f => f.WebsiteURL).FirstOrDefaultAsync();

                    await RootCauseAnalysisRequestMailTrigger(incidentApproval, reportIncident, websiteURL);


                    return incidentApproval;
                }
                catch (DbUpdateException ex)
                {
                    // Rollback the transaction in case of an error
                    await transaction.RollbackAsync();

                    // Log the error
                    await _errorLogService.LogErrorAsync(fillRCASave.ModuleId, fillRCASave.MenuId, "Fill RCA - Repository", ex.Message, ex.StackTrace, fillRCASave.LoginUserId);

                    throw;
                }
            }
        }
        #endregion

        #region View
        public async Task<IncidentApprovalAccordion> GetIncidentApprovalViewData(long IncidentId, int ModuleId, int MenuId, long LoginUserId)
        {
            try
            {
                var query = _context.IncidentApproval.AsQueryable();
                //To check ListingTabNo to fetch Drafted List or To be Resubmitted List

                // Apply optional filters dynamically
                var filters = new List<Expression<Func<IncidentApproval, bool>>>
                {
                    c => c.IsDelete == false &&  c.ApproverStatus != "Pending"
                };

                // Apply all filters to the query
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }

                var resultQuery = from IA in query
                                  where IA.IncidentId == IncidentId
                                  join I in _context.ReportIncident on IA.IncidentId equals I.IncidentId
                                  join D in _context.DepartmentMaster on IA.DepartmentId ?? I.DepartmentId equals D.DepartmentId
                                  join F in _context.Facility on I.FacilityId equals F.FacilityId
                                  join C in _context.Company on F.CompanyId equals C.CompanyId
                                  join MC in _context.MainCategory on IA.MainCategoryId ?? (long)I.MainCategoryId equals MC.MainCategoryId
                                  join SC in _context.IncidentSubCategory on IA.SubCategoryId ?? (long)I.SubCategoryId equals SC.SubCategoryId
                                  join ID in _context.IncidentDetail on IA.IncidentDetailId ?? (long)I.IncidentDetailId equals ID.IncidentDetailId into detailsGroup
                                  from incidentDetail in detailsGroup.DefaultIfEmpty() // Left join for IncidentDetail
                                  join AC in _context.AffectedCategory on IA.AffectedCategoryId ?? (int)I.AffectedCategoryId equals AC.AffectedCategoryId into AffectedCategoryGroup
                                  from affectedCategory in AffectedCategoryGroup.DefaultIfEmpty() // Left join for Affected Category
                                  join IS in _context.IncidentStatus on I.IncidentStatusId equals IS.IncidentStatusId
                                  join MB in _context.UserMaster on IA.ModifiedBy ?? IA.CreatedBy equals MB.UserId
                                  select new IncidentApprovalAccordion
                                  {
                                      IncidentId = I.IncidentId,
                                      FacilityName = C.CompanyName + " - " + F.FacilityName,
                                      IncidentNo = I.IncidentNo,
                                      IsSentinel = IA.IsSentinel ?? I.IsSentinel == true ? "Yes" : "No",
                                      AffectedCategoryId = affectedCategory.AffectedCategoryId,
                                      AffectedCategory = affectedCategory.AffectedCategory,
                                      AffectedCategoryCode = affectedCategory.AffectedCategoryCode,
                                      MainCategoryId = MC.MainCategoryId,
                                      MainCategory = MC.MainCategory,
                                      MainCategoryCode = MC.MainCategoryCode,
                                      SubCategoryId = SC.SubCategoryId,
                                      SubCategory = SC.SubCategory,
                                      SubCategoryCode = SC.SubCategoryCode,
                                      IncidentDetailId = incidentDetail.IncidentDetailId,
                                      IncidentDetail = I.IncidentDetailId == 0 || SC.SubCategory == null ? SC.SubCategory ?? I.OthersName : SC.SubCategory + "-" + incidentDetail.IncidentDetail,
                                      IncidentDetailCode = I.IncidentDetailId == 0 ? SC.SubCategoryCode : SC.SubCategoryCode + "-" + incidentDetail.IncidentDetailCode,
                                      IncidentTypeId = IA.IncidentTypeId ?? I.IncidentTypeId,
                                      IncidentType = IA.IncidentType ?? I.IncidentType,
                                      DepartmentName = D.DepartmentName,
                                      ClinicalType = IA.ClinicalType ?? I.ClinicalType,
                                      DepartmentId = D.DepartmentId,
                                      IncidentHarmLevel = IA.IncidentHarmLevel ?? I.IncidentHarmLevel,
                                      IncidentHarmLevelId = IA.IncidentHarmLevelId ?? I.IncidentHarmLevelId,
                                      LocationDetials = IA.LocationDetials ?? I.LocationDetails,
                                      IncidentApprovalId = IA.IncidentApprovalId == null ? 0 : IA.IncidentApprovalId,
                                      AdditionalStaffNotify = IA.AdditionalStaffNotify ?? "No",
                                      FacilityId = (long)I.FacilityId,
                                      ApproverStatus = IA.ApproverStatus,
                                      ApprovedDateTime = IA.ModifiedDate ?? IA.CreatedDate,
                                      IncidentStatus = IS.DisplayName,
                                      ApprovalRemarks = IA.RejectedReason ?? IA.RequestRemarks,
                                      ApprovedBy = MB.UserName
                                  };

                var resultList = await resultQuery.FirstOrDefaultAsync();

                if (resultList != null)
                {
                    resultList.incidentApproval_AdditionalNotifyStaff = _incidentApproval_AdditionalNotifyStaffRepository.GetAdditionalNotifiedStaffs(resultList.IncidentApprovalId).Result;
                    resultList.incidentOpinions = _incidentOpinionRepository.GetIncidentApprovalOpinion(IncidentId, LoginUserId, ModuleId, MenuId).Result;
                    resultList.reoccurrenceList = _incidentApproval_ReoccurrenceLogRepository.GetReoccurenceList(resultList.IncidentApprovalId).Result;
                    resultList.rejectedHistory = _incidentApproval_RejectedAndReAssignedRepository.GetRejectedHistory(resultList.IncidentApprovalId).Result;
                    resultList.reassignInvestigatorHistory= _incidentApproval_RejectedAndReAssignedRepository.GetReAssignInvestigatorHistory(resultList.IncidentApprovalId).Result;
                    resultList.reassignOpinionHistory = _incidentApproval_ReAssignedOpinionLogRepository.GetReAssignedOpinionHistory(resultList.IncidentApprovalId).Result;
                    resultList.requestedHistory = _incidentApproval_RequestedLogRepository.GetRequestedHistory(resultList.IncidentId).Result;
                    resultList.replaceHistory = _incidentApproval_RejectedAndReAssignedRepository.GetReplaceHistory(resultList.IncidentApprovalId).Result;
                    resultList.assignedInvestigatorList = _incidentInvestigationRepository.GetInvestigationHistory(resultList.IncidentApprovalId, LoginUserId, ModuleId, MenuId).Result;
                }

                return resultList;

            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetIncidentApprovalEntryData - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }
        #endregion

        #region Notification
        private async Task IncidentApprovalCreationMailTrigger(IncidentApproval incidentApproval, ReportIncident reportIncident)
        {
            try
            {
                int MailTaskId = 17;

                // Passing MailTaskId 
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
                                           Designation = DE.DesignationName,
                                           MailId = U.MailId
                                       }).FirstOrDefaultAsync();

                if (notificationTemplates != null)
                {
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

                    if (notification != null)
                    {
                        foreach (var notify in notification)
                        {
                            if (notify.CustomRoles == "Submitted User")
                            {
                                mailSendUsersList.Add(new MailSendUsersList
                                {
                                    UserName = staffData.StaffName,
                                    MailId = staffData.MailId,
                                    SenderType = notify.SenderType,
                                    UserId = incidentApproval.ApproverUserId
                                });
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
                                       .Replace("{{Remarks}}", incidentApproval.RejectedReason ?? "-")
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
                await _errorLogService.LogErrorAsync(incidentApproval.ModuleId, incidentApproval.MenuId, "IncidentApprovalCreationMailTrigger - Repository", ex.Message, ex.StackTrace, incidentApproval.LoginUserId);
            }
        }
        private async Task MergeIncidentMailTrigger(IncidentApproval incidentApproval, ReportIncident reportIncident)
        {
            try
            {
                int MailTaskId = 13;

                // Passing MailTaskId 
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
                    // Define the parameters
                    var parameters = new Dictionary<string, object>
                    {
                        { "@IncidentId", incidentApproval.IncidentId },
                        { "@MailTaskId", MailTaskId },
                        { "@FacilityId", incidentApproval.FacilityId },
                        { "@MergedIncidentId", incidentApproval.MergedIncidentId },
                    };

                    var dataSet = await _storedProcedureHelper.ExecuteStoredProcedureAsync("GetCustomMailUsers_IncidentMerge", parameters);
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

                        existingTemplate = existingTemplate.Replace("{{IncidentNo}}", incidentApproval.IncidentNo)
                                       .Replace("{{IncidentDetails}}", incidentApproval.IncidentDetail == null ? incidentApproval.SubCategory ?? "-" : incidentApproval.SubCategory + " - " + incidentApproval.IncidentDetail)
                                       .Replace("{{IncidentDate}}", reportIncident.IncidentDateTime.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{ReportedDate}}", reportIncident.ReportingDateTime.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{IncidentDepartment}}", incidentApproval.DepartmentName)
                                       .Replace("{{LocationDetails}}", incidentApproval.LocationDetials)
                                       .Replace("{{SystemDate}}", System.DateTime.Now.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{Task}}", "Merge Incident")
                                       .Replace("{{Purpose}}", "Submission")
                                       .Replace("{{MergedOn}}", incidentApproval.CreatedDate.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{MergedBy}}", staffData.StaffName)
                                       .Replace("{{Department}}", staffData.Department)
                                       .Replace("{{Designation}}", staffData.Designation)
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
                await _errorLogService.LogErrorAsync(incidentApproval.ModuleId, incidentApproval.MenuId, "MergeIncidentMailTrigger - Repository", ex.Message, ex.StackTrace, incidentApproval.LoginUserId);
            }
        }
        private async Task RequestMoreMailTrigger(IncidentApproval incidentApproval, ReportIncident reportIncident, string websiteURL)
        {
            try
            {
                // Passing MailTaskId 
                var MailTaskId = 14;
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

                    var finalWebsiteURL = websiteURL + buttonVariables.ButtonLink;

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

                    if (notification != null)
                    {
                        foreach (var notify in notification)
                        {
                            if (notify.CustomRoles == "Incident Reporter")
                            {
                                mailSendUsersList.Add(new MailSendUsersList
                                {
                                    UserName = reportIncident.ReportingEmployeeName,
                                    MailId = reportIncident.MailId,
                                    SenderType = notify.SenderType,
                                    UserId = (long)reportIncident.ReportedUserId
                                });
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

                        existingTemplate = existingTemplate.Replace("{{IncidentNo}}", incidentApproval.IncidentNo)
                                       .Replace("{{IncidentDetails}}", incidentApproval.IncidentDetail == null ? incidentApproval.SubCategory ?? "-" : incidentApproval.SubCategory + " - " + incidentApproval.IncidentDetail)
                                       .Replace("{{IncidentDate}}", reportIncident.IncidentDateTime.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{ReportedDate}}", reportIncident.ReportingDateTime.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{IncidentDepartment}}", incidentApproval.DepartmentName)
                                       .Replace("{{LocationDetails}}", incidentApproval.LocationDetials)
                                       .Replace("{{SystemDate}}", System.DateTime.Now.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{Task}}", "Merge Incident")
                                       .Replace("{{AssignedOn}}", incidentApproval.CreatedDate.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{AssignedBy}}", staffData.StaffName)
                                       .Replace("{{Department}}", staffData.Department)
                                       .Replace("{{Designation}}", staffData.Designation)
                                       .Replace("{{AssignedTo}}", reportIncident.ReportingEmployeeName)
                                       .Replace("{{RequestRemarks}}", incidentApproval.RequestRemarks)
                                       .Replace("{{IncidentResubmit}}",
                                            "<div style='text-align:center; margin-top:20px;'>" +
                                            "<a href='" + finalWebsiteURL + "' style='display:inline-block; padding:12px 25px; background-color:#28a745; color:white; text-decoration:none; font-size:16px; font-weight:600; border-radius:8px; border:1px solid #218838; font-family:Lato, sans-serif; box-shadow:0px 4px 6px rgba(0,0,0,0.1); cursor:pointer; text-align:center; width:auto;'>" +
                                            "Incident Resubmit</a></div>")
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
                await _errorLogService.LogErrorAsync(incidentApproval.ModuleId, incidentApproval.MenuId, "RequestMoreMailTrigger - Repository", ex.Message, ex.StackTrace, incidentApproval.LoginUserId);
            }
        }
        private async Task IncidentClosureRequestMailTrigger(IncidentApproval incidentApproval, ReportIncident reportIncident, string websiteURL)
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

                    var finalWebsiteURL = websiteURL + buttonVariables.ButtonLink;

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
        private async Task ApprovalStatusIncidentMailTrigger(IncidentApproval incidentApproval, ReportIncident reportIncident, string purpose)
        {
            try
            {
                int MailTaskId = 18;

                // Passing MailTaskId 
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
                    // Define the parameters
                    var parameters = new Dictionary<string, object>
                    {
                        { "@IncidentId", incidentApproval.IncidentId },
                        { "@MailTaskId", MailTaskId },
                        { "@FacilityId", incidentApproval.FacilityId },
                        { "@ApproverStatus", incidentApproval.ApproverStatus },
                    };

                    var dataSet = await _storedProcedureHelper.ExecuteStoredProcedureAsync("GetCustomMailUsers_IncidentApproval", parameters);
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

                        existingTemplate = existingTemplate.Replace("{{IncidentNo}}", incidentApproval.IncidentNo)
                                       .Replace("{{IncidentDetails}}", incidentApproval.IncidentDetail == null ? incidentApproval.SubCategory ?? "-" : incidentApproval.SubCategory + " - " + incidentApproval.IncidentDetail)
                                       .Replace("{{IncidentDate}}", reportIncident.IncidentDateTime.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{ReportedDate}}", reportIncident.ReportingDateTime.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{IncidentDepartment}}", incidentApproval.DepartmentName)
                                       .Replace("{{LocationDetails}}", incidentApproval.LocationDetials)
                                       .Replace("{{SystemDate}}", System.DateTime.Now.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{Task}}", "Incident Approval")
                                       .Replace("{{Purpose}}", purpose)
                                       .Replace("{{AssignedOn}}", incidentApproval.CreatedDate.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{AssignedBy}}", staffData.StaffName)
                                       .Replace("{{Department}}", staffData.Department)
                                       .Replace("{{Designation}}", staffData.Designation)
                                       .Replace("{{ApprovalStatus}}", incidentApproval.ApproverStatus)
                                       .Replace("{{Remarks}}", incidentApproval.RejectedReason ?? "-")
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
                await _errorLogService.LogErrorAsync(incidentApproval.ModuleId, incidentApproval.MenuId, "IncidentApprovalCreationMailTrigger - Repository", ex.Message, ex.StackTrace, incidentApproval.LoginUserId);
            }
        }
        private async Task InvestigationRequestMailTrigger(IncidentApproval incidentApproval, ReportIncident reportIncident, string websiteURL, bool IsNew)
        {
            try
            {
                int MailTaskId = 19;

                // Passing MailTaskId 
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

                    var finalWebsiteURL = websiteURL + buttonVariables.ButtonLink;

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

                    var incidentInvestigationList = await (from A in _context.IncidentApprovalInvestigators
                                                           join U in _context.UserMaster on A.UserId equals U.UserId
                                                           join DE in _context.DesignationMaster on U.DesignationId equals DE.DesignationId
                                                           join D in _context.DepartmentMaster on DE.DepartmentId equals D.DepartmentId
                                                           where A.IncidentApprovalId == incidentApproval.IncidentApprovalId && A.IsNew == IsNew && A.IsDelete == false
                                                           select new
                                                           {
                                                               U.UserName,
                                                               Department = D.DepartmentName,
                                                               Designation = DE.DesignationName,
                                                               A.Comments,
                                                               A.UserId,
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
                                        UserId = investigator.UserId,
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
                                       .Replace("{{Remarks}}", incidentApproval.RejectedReason ?? "-")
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
                await _errorLogService.LogErrorAsync(incidentApproval.ModuleId, incidentApproval.MenuId, "InvestigationRequestMailTrigger - Repository", ex.Message, ex.StackTrace, incidentApproval.LoginUserId);
            }
        }
        private async Task AdditionalInvestigationMailTrigger(IncidentApproval incidentApproval, ReportIncident reportIncident, string websiteURL)
        {
            try
            {
                int MailTaskId = 20;

                // Passing MailTaskId 
                var notificationTemplates = (dynamic)await _sendNotification.GetNotificationTemplateAsync(MailTaskId);
                var notificationDetails = await _sendNotification.GetNotificationMailRecipientsDetails(MailTaskId, (int)incidentApproval.FacilityId, incidentApproval.ModuleId, incidentApproval.MenuId, incidentApproval.LoginUserId);

                var staffData = await (from A in _context.IncidentApproval
                                       where A.IncidentApprovalId == incidentApproval.IncidentApprovalId
                                       join U in _context.UserMaster on A.ModifiedBy equals U.UserId
                                       join DE in _context.DesignationMaster on U.DesignationId equals DE.DesignationId
                                       join D in _context.DepartmentMaster on DE.DepartmentId equals D.DepartmentId
                                       where A.IncidentId == reportIncident.IncidentId
                                       select new
                                       {
                                           StaffName = U.UserName,
                                           Department = D.DepartmentName,
                                           Designation = DE.DesignationName,
                                           MailId = U.MailId,
                                           UserId = U.UserId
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

                    var finalWebsiteURL = websiteURL + buttonVariables.ButtonLink;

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

                    var incidentInvestigationList = await (from A in _context.IncidentApprovalInvestigators
                                                           join U in _context.UserMaster on A.UserId equals U.UserId
                                                           join DE in _context.DesignationMaster on U.DesignationId equals DE.DesignationId
                                                           join D in _context.DepartmentMaster on DE.DepartmentId equals D.DepartmentId
                                                           where A.IncidentApprovalId == incidentApproval.IncidentApprovalId && A.IsNew == true && A.IsDelete == false
                                                           select new
                                                           {
                                                               U.UserName,
                                                               Department = D.DepartmentName,
                                                               Designation = DE.DesignationName,
                                                               A.Comments,
                                                               A.UserId,
                                                               U.MailId
                                                           }).ToListAsync();

                    if (notification != null)
                    {
                        foreach (var notify in notification)
                        {
                            if (notify.CustomRoles == "Submitted User")
                            {
                                mailSendUsersList.Add(new MailSendUsersList
                                {
                                    UserName = staffData.StaffName,
                                    MailId = staffData.MailId,
                                    SenderType = notify.SenderType,
                                    UserId = staffData.UserId,
                                });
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

                        existingTemplate = existingTemplate.Replace("{{IncidentNo}}", incidentApproval.IncidentNo)
                                       .Replace("{{IncidentDetails}}", incidentApproval.IncidentDetail == null ? incidentApproval.SubCategory ?? "-" : incidentApproval.SubCategory + " - " + incidentApproval.IncidentDetail)
                                       .Replace("{{IncidentDate}}", reportIncident.IncidentDateTime.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{ReportedDate}}", reportIncident.ReportingDateTime.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{IncidentDepartment}}", incidentApproval.DepartmentName)
                                       .Replace("{{LocationDetails}}", incidentApproval.LocationDetials)
                                       .Replace("{{SystemDate}}", System.DateTime.Now.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{Task}}", "Incident Approval")
                                       .Replace("{{Purpose}}", "Submission")
                                       .Replace("{{AssignedOn}}", ((DateTime)incidentApproval.ModifiedDate).ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{AssignedBy}}", staffData.StaffName)
                                       .Replace("{{Department}}", staffData.Department)
                                       .Replace("{{Designation}}", staffData.Designation)
                                       .Replace("{{Table-Investigators}}", tableInvestigation)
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
                await _errorLogService.LogErrorAsync(incidentApproval.ModuleId, incidentApproval.MenuId, "AdditionalInvestigationMailTrigger - Repository", ex.Message, ex.StackTrace, incidentApproval.LoginUserId);
            }
        }
        private async Task ReAssignInvestigationMailTrigger(IncidentApproval incidentApproval, ReportIncident reportIncident, List<ReassignUserList> reassignUserList, string remarks)
        {
            try
            {
                int MailTaskId = 21;

                // Passing MailTaskId 
                var notificationTemplates = (dynamic)await _sendNotification.GetNotificationTemplateAsync(MailTaskId);
                var notificationDetails = await _sendNotification.GetNotificationMailRecipientsDetails(MailTaskId, (int)incidentApproval.FacilityId, incidentApproval.ModuleId, incidentApproval.MenuId, incidentApproval.LoginUserId);

                var staffData = await (from A in _context.IncidentApproval
                                       where A.IncidentApprovalId == incidentApproval.IncidentApprovalId
                                       join U in _context.UserMaster on A.ModifiedBy equals U.UserId
                                       join DE in _context.DesignationMaster on U.DesignationId equals DE.DesignationId
                                       join D in _context.DepartmentMaster on DE.DepartmentId equals D.DepartmentId
                                       where A.IncidentId == reportIncident.IncidentId
                                       select new
                                       {
                                           StaffName = U.UserName,
                                           Department = D.DepartmentName,
                                           Designation = DE.DesignationName,
                                           U.MailId,
                                           U.UserId
                                       }).FirstOrDefaultAsync();

                if (notificationTemplates != null)
                {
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

                    var incidentInvestigationList = (from A in reassignUserList
                         join P in _context.UserMaster.AsEnumerable() on A.PrevUserId equals P.UserId
                         join U in _context.UserMaster.AsEnumerable() on A.UserId equals U.UserId
                         join DE in _context.DesignationMaster.AsEnumerable() on U.DesignationId equals DE.DesignationId
                         join D in _context.DepartmentMaster.AsEnumerable() on DE.DepartmentId equals D.DepartmentId
                         select new
                         {
                             PrevUserName = P.UserName,
                             Remarks = remarks,
                             NewUserName = U.UserName,
                             Department = D.DepartmentName,
                             Designation = DE.DesignationName,
                             A.Comments
                         }
                     ).ToList();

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
                                { "Previous Investigator Name", row.PrevUserName },
                                { "Remarks", row.Remarks },
                                { "Investigator Name", row.NewUserName },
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

                        existingTemplate = existingTemplate.Replace("{{IncidentNo}}", incidentApproval.IncidentNo)
                                       .Replace("{{IncidentDetails}}", incidentApproval.IncidentDetail == null ? incidentApproval.SubCategory ?? "-" : incidentApproval.SubCategory + " - " + incidentApproval.IncidentDetail)
                                       .Replace("{{IncidentDate}}", reportIncident.IncidentDateTime.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{ReportedDate}}", reportIncident.ReportingDateTime.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{IncidentDepartment}}", incidentApproval.DepartmentName)
                                       .Replace("{{LocationDetails}}", incidentApproval.LocationDetials)
                                       .Replace("{{SystemDate}}", System.DateTime.Now.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{Task}}", "Incident Approval")
                                       .Replace("{{Purpose}}", "Submission")
                                       .Replace("{{Re-AssignedOn}}", ((DateTime)incidentApproval.ModifiedDate).ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{Re-AssignedBy}}", staffData.StaffName)
                                       .Replace("{{Department}}", staffData.Department)
                                       .Replace("{{Designation}}", staffData.Designation)
                                       .Replace("{{Table-Investigators}}", tableInvestigation)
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
                await _errorLogService.LogErrorAsync(incidentApproval.ModuleId, incidentApproval.MenuId, "ReAssignInvestigationMailTrigger - Repository", ex.Message, ex.StackTrace, incidentApproval.LoginUserId);
            }
        }
        private async Task RootCauseAnalysisRequestMailTrigger(IncidentApproval incidentApproval, ReportIncident reportIncident, string websiteURL)
        {
            try
            {
                // Passing MailTaskId 
                var MailTaskId = 22;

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

                    var finalWebsiteURL = websiteURL + buttonVariables.ButtonLink;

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
                                       .Replace("{{ReportedDate}}", reportIncident.ReportingDateTime.ToString("dd-MMM-yyyy  HH:mm"))
                                       .Replace("{{IncidentDepartment}}", incidentApproval.DepartmentName)
                                       .Replace("{{LocationDetails}}", incidentApproval.LocationDetials)
                                       .Replace("{{SystemDate}}", System.DateTime.Now.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{Task}}", "Merge Incident")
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
                await _errorLogService.LogErrorAsync(incidentApproval.ModuleId, incidentApproval.MenuId, "RootCauseAnalysisRequestMailTrigger - Repository", ex.Message, ex.StackTrace, incidentApproval.LoginUserId);
            }
        }
        private async Task OpinionRequestMailTrigger(IncidentApproval incidentApproval, ReportIncident reportIncident, List<ResponsibleUserList> responsibleUserList, string websiteURL)
        {
            try
            {
                int MailTaskId = 32;

                // Passing MailTaskId 
                var notificationTemplates = (dynamic)await _sendNotification.GetNotificationTemplateAsync(MailTaskId);
                var notificationDetails = await _sendNotification.GetNotificationMailRecipientsDetails(MailTaskId, (int)incidentApproval.FacilityId, incidentApproval.ModuleId, incidentApproval.MenuId, incidentApproval.LoginUserId);

                var staffData = await (from A in _context.IncidentApproval
                                       where A.IncidentApprovalId == incidentApproval.IncidentApprovalId
                                       join U in _context.UserMaster on A.ModifiedBy equals U.UserId
                                       join DE in _context.DesignationMaster on U.DesignationId equals DE.DesignationId
                                       join D in _context.DepartmentMaster on DE.DepartmentId equals D.DepartmentId
                                       select new
                                       {
                                           StaffName = U.UserName,
                                           Department = D.DepartmentName,
                                           Designation = DE.DesignationName,
                                           U.MailId,
                                           U.UserId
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

                    var finalWebsiteURL = websiteURL + buttonVariables.ButtonLink;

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

                    var opinionList = (from A in responsibleUserList
                                                     join U in _context.UserMaster.AsEnumerable() on A.UserId equals U.UserId
                                                     select new
                                                     {
                                                         U.UserName,
                                                         U.MailId,
                                                         U.UserId,
                                                         A.Comments,
                                                     }).ToList();

                    var notification = _notificationCustomMailRecipientRepository.GetNotificationCustomMail(MailTaskId).Result.ToList();

                    if (notification != null)
                    {
                        foreach (var notify in notification)
                        {
                            if (notify.CustomRoles == "Opinion Staff")
                            {
                                foreach (var action in opinionList)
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
                                                   .Replace("{{Task}}", "Opinion Request")
                                                   .Replace("{{Purpose}}", "Request for Opinion")
                                                   .Replace("{{OpinionRequestedOn}}", ((DateTime)incidentApproval.ModifiedDate).ToString("dd-MMM-yyyy HH:mm"))
                                                   .Replace("{{OpinionRequestedBy}}", staffData.StaffName)
                                                   .Replace("{{Department}}", staffData.Department)
                                                   .Replace("{{Designation}}", staffData.Designation)
                                                   .Replace("{{Comments}}", action.Comments)
                                                   .Replace("{{IncidentOpinion}}",
                                                        "<div style='text-align:center; margin-top:20px;'>" +
                                                        "<a href='" + finalWebsiteURL + "' style='display:inline-block; padding:12px 25px; background-color:#28a745; color:white; text-decoration:none; font-size:16px; font-weight:600; border-radius:8px; border:1px solid #218838; font-family:Lato, sans-serif; box-shadow:0px 4px 6px rgba(0,0,0,0.1); cursor:pointer; text-align:center; width:auto;'>" +
                                                        "Incident Opinion</a></div>")
                                                   .Trim('"');

                                    // Prepare mail parameters
                                    var sendMailParams = new SendMailParams
                                    {
                                        FacilityId = (int)incidentApproval.FacilityId,
                                        ModuleId = incidentApproval.ModuleId,
                                        MenuId = incidentApproval.MenuId,
                                        TemplateId = notificationTemplates.TemplateId,
                                        ToUser = new List<ToUserList>
                                        {
                                            new ToUserList { ToMailId = action.MailId, ToUserId = action.UserId }
                                        },
                                        CCMailId = null,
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


                        existingTemplate = existingTemplate.Replace("{{IncidentNo}}", incidentApproval.IncidentNo)
                                                   .Replace("{{IncidentDetails}}", incidentApproval.IncidentDetail == null ? incidentApproval.SubCategory ?? "-" : incidentApproval.SubCategory + " - " + incidentApproval.IncidentDetail)
                                                   .Replace("{{IncidentDate}}", reportIncident.IncidentDateTime.ToString("dd-MMM-yyyy HH:mm"))
                                                   .Replace("{{ReportedDate}}", reportIncident.ReportingDateTime.ToString("dd-MMM-yyyy HH:mm"))
                                                   .Replace("{{IncidentDepartment}}", incidentApproval.DepartmentName)
                                                   .Replace("{{LocationDetails}}", incidentApproval.LocationDetials)
                                                   .Replace("{{SystemDate}}", System.DateTime.Now.ToString("dd-MMM-yyyy HH:mm"))
                                                   .Replace("{{Task}}", "Opinion Request")
                                                   .Replace("{{Purpose}}", "Request for Opinion")
                                                   .Replace("{{OpinionRequestedOn}}", ((DateTime)incidentApproval.ModifiedDate).ToString("dd-MMM-yyyy HH:mm"))
                                                   .Replace("{{OpinionRequestedBy}}", staffData.StaffName)
                                                   .Replace("{{Department}}", staffData.Department)
                                                   .Replace("{{Designation}}", staffData.Designation)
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
                await _errorLogService.LogErrorAsync(incidentApproval.ModuleId, incidentApproval.MenuId, "OpinionRequestMailTrigger - Repository", ex.Message, ex.StackTrace, incidentApproval.LoginUserId);
            }
        }
        private async Task ReAssignOpinionMailTrigger(IncidentApproval incidentApproval, ReportIncident reportIncident, List<ReassignUserList> reassignUserList, string remarks)
        {
            try
            {
                int MailTaskId = 33;

                // Passing MailTaskId 
                var notificationTemplates = (dynamic)await _sendNotification.GetNotificationTemplateAsync(MailTaskId);
                var notificationDetails = await _sendNotification.GetNotificationMailRecipientsDetails(MailTaskId, (int)incidentApproval.FacilityId, incidentApproval.ModuleId, incidentApproval.MenuId, incidentApproval.LoginUserId);

                var staffData = await (from A in _context.IncidentApproval
                                       where A.IncidentApprovalId == incidentApproval.IncidentApprovalId
                                       join U in _context.UserMaster on A.ModifiedBy equals U.UserId
                                       join DE in _context.DesignationMaster on U.DesignationId equals DE.DesignationId
                                       join D in _context.DepartmentMaster on DE.DepartmentId equals D.DepartmentId
                                       select new
                                       {
                                           StaffName = U.UserName,
                                           Department = D.DepartmentName,
                                           Designation = DE.DesignationName,
                                           U.MailId,
                                           U.UserId
                                       }).FirstOrDefaultAsync();

                if (notificationTemplates != null)
                {
                    var mailSendUsersList = new List<MailSendUsersList>();

                    var notification = _notificationCustomMailRecipientRepository.GetNotificationCustomMail(MailTaskId).Result.ToList();

                    if (notification != null)
                    {
                        foreach (var notify in notification)
                        {
                            if (notify.CustomRoles == "Submitted User")
                            {
                                mailSendUsersList.Add(new MailSendUsersList
                                {
                                    UserName = staffData.StaffName,
                                    MailId = staffData.MailId,
                                    SenderType = notify.SenderType,
                                    UserId = incidentApproval.ApproverUserId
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

                    var opinionList = (from A in reassignUserList
                                                     join P in _context.UserMaster.AsEnumerable() on A.PrevUserId equals P.UserId
                                                     join U in _context.UserMaster.AsEnumerable() on A.UserId equals U.UserId
                                                     join DE in _context.DesignationMaster.AsEnumerable() on U.DesignationId equals DE.DesignationId
                                                     join D in _context.DepartmentMaster.AsEnumerable() on DE.DepartmentId equals D.DepartmentId
                                                     join O in _context.IncidentOpinion.AsEnumerable() on A.Id equals O.OpinionId
                                                     select new
                                                     {
                                                         O.OpinionNo,
                                                         PrevUserName = P.UserName,
                                                         Remarks = remarks,
                                                         NewUserName = U.UserName,
                                                         Department = D.DepartmentName,
                                                         Designation = DE.DesignationName,
                                                         A.Comments
                                                     }
                     ).ToList();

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


                        var opinionDictList = opinionList
                        .Select((row, index) => new Dictionary<string, object>
                        {
                                { "S.No", index + 1 },  // Row number (starting from 1)
                                { "Opinion Id", row.OpinionNo },
                                { "Previous Respondent Name", row.PrevUserName },
                                { "Remarks", row.Remarks },
                                { "Respondent Name", row.NewUserName },
                                { "Department", row.Department },
                                { "Designation", row.Designation },
                                { "Comments", row.Comments }
                        }).ToList();

                        var tableOpinion = "";
                        if (opinionDictList.Any())
                        {
                            var htmllinq = new HtmlTableHelperLinqBased();
                            tableOpinion = htmllinq.GenerateHtmlTable(opinionDictList);
                        }

                        existingTemplate = existingTemplate.Replace("{{IncidentNo}}", incidentApproval.IncidentNo)
                                       .Replace("{{IncidentDetails}}", incidentApproval.IncidentDetail == null ? incidentApproval.SubCategory ?? "-" : incidentApproval.SubCategory + " - " + incidentApproval.IncidentDetail)
                                       .Replace("{{IncidentDate}}", reportIncident.IncidentDateTime.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{ReportedDate}}", reportIncident.ReportingDateTime.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{IncidentDepartment}}", incidentApproval.DepartmentName)
                                       .Replace("{{LocationDetails}}", incidentApproval.LocationDetials)
                                       .Replace("{{SystemDate}}", System.DateTime.Now.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{Task}}", "Re-Assign")
                                       .Replace("{{Purpose}}", "Opinion Respondent(s)")
                                       .Replace("{{Re-AssignedOn}}", ((DateTime)incidentApproval.ModifiedDate).ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{Re-AssignedBy}}", staffData.StaffName)
                                       .Replace("{{Department}}", staffData.Department)
                                       .Replace("{{Designation}}", staffData.Designation)
                                       .Replace("{{Table-Opinion}}", tableOpinion)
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
                await _errorLogService.LogErrorAsync(incidentApproval.ModuleId, incidentApproval.MenuId, "ReAssignOpinionMailTrigger - Repository", ex.Message, ex.StackTrace, incidentApproval.LoginUserId);
            }
        }
        private async Task ReAssignOpinionRequestMailTrigger(IncidentApproval incidentApproval, ReportIncident reportIncident, List<ReassignUserList> reassignUserList, string websiteURL)
        {
            try
            {
                int MailTaskId = 32;

                // Passing MailTaskId 
                var notificationTemplates = (dynamic)await _sendNotification.GetNotificationTemplateAsync(MailTaskId);
                var notificationDetails = await _sendNotification.GetNotificationMailRecipientsDetails(MailTaskId, (int)incidentApproval.FacilityId, incidentApproval.ModuleId, incidentApproval.MenuId, incidentApproval.LoginUserId);

                var staffData = await (from A in _context.IncidentApproval
                                       where A.IncidentApprovalId == incidentApproval.IncidentApprovalId
                                       join U in _context.UserMaster on A.ModifiedBy equals U.UserId
                                       join DE in _context.DesignationMaster on U.DesignationId equals DE.DesignationId
                                       join D in _context.DepartmentMaster on DE.DepartmentId equals D.DepartmentId
                                       select new
                                       {
                                           StaffName = U.UserName,
                                           Department = D.DepartmentName,
                                           Designation = DE.DesignationName,
                                           U.MailId,
                                           U.UserId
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

                    var finalWebsiteURL = websiteURL + buttonVariables.ButtonLink;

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

                    var opinionList = (from A in reassignUserList
                                       join U in _context.UserMaster.AsEnumerable() on A.UserId equals U.UserId
                                       select new
                                       {
                                           U.UserName,
                                           U.MailId,
                                           U.UserId,
                                           A.Comments,
                                       }).ToList();

                    var notification = _notificationCustomMailRecipientRepository.GetNotificationCustomMail(MailTaskId).Result.ToList();

                    if (notification != null)
                    {
                        foreach (var notify in notification)
                        {
                            if (notify.CustomRoles == "Opinion Staff")
                            {
                                foreach (var action in opinionList)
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
                                                   .Replace("{{Task}}", "Opinion Request")
                                                   .Replace("{{Purpose}}", "Request for Opinion")
                                                   .Replace("{{OpinionRequestedOn}}", ((DateTime)incidentApproval.ModifiedDate).ToString("dd-MMM-yyyy HH:mm"))
                                                   .Replace("{{OpinionRequestedBy}}", staffData.StaffName)
                                                   .Replace("{{Department}}", staffData.Department)
                                                   .Replace("{{Designation}}", staffData.Designation)
                                                   .Replace("{{Comments}}", action.Comments)
                                                   .Replace("{{IncidentOpinion}}",
                                                        "<div style='text-align:center; margin-top:20px;'>" +
                                                        "<a href='" + finalWebsiteURL + "' style='display:inline-block; padding:12px 25px; background-color:#28a745; color:white; text-decoration:none; font-size:16px; font-weight:600; border-radius:8px; border:1px solid #218838; font-family:Lato, sans-serif; box-shadow:0px 4px 6px rgba(0,0,0,0.1); cursor:pointer; text-align:center; width:auto;'>" +
                                                        "Incident Opinion</a></div>")
                                                   .Trim('"');

                                    // Prepare mail parameters
                                    var sendMailParams = new SendMailParams
                                    {
                                        FacilityId = (int)incidentApproval.FacilityId,
                                        ModuleId = incidentApproval.ModuleId,
                                        MenuId = incidentApproval.MenuId,
                                        TemplateId = notificationTemplates.TemplateId,
                                        ToUser = new List<ToUserList>
                                        {
                                            new ToUserList { ToMailId = action.MailId, ToUserId = action.UserId }
                                        },
                                        CCMailId = null,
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


                        existingTemplate = existingTemplate.Replace("{{IncidentNo}}", incidentApproval.IncidentNo)
                                                   .Replace("{{IncidentDetails}}", incidentApproval.IncidentDetail == null ? incidentApproval.SubCategory ?? "-" : incidentApproval.SubCategory + " - " + incidentApproval.IncidentDetail)
                                                   .Replace("{{IncidentDate}}", reportIncident.IncidentDateTime.ToString("dd-MMM-yyyy HH:mm"))
                                                   .Replace("{{ReportedDate}}", reportIncident.ReportingDateTime.ToString("dd-MMM-yyyy HH:mm"))
                                                   .Replace("{{IncidentDepartment}}", incidentApproval.DepartmentName)
                                                   .Replace("{{LocationDetails}}", incidentApproval.LocationDetials)
                                                   .Replace("{{SystemDate}}", System.DateTime.Now.ToString("dd-MMM-yyyy HH:mm"))
                                                   .Replace("{{Task}}", "Opinion Request")
                                                   .Replace("{{Purpose}}", "Request for Opinion")
                                                   .Replace("{{OpinionRequestedOn}}", ((DateTime)incidentApproval.ModifiedDate).ToString("dd-MMM-yyyy HH:mm"))
                                                   .Replace("{{OpinionRequestedBy}}", staffData.StaffName)
                                                   .Replace("{{Department}}", staffData.Department)
                                                   .Replace("{{Designation}}", staffData.Designation)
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
                await _errorLogService.LogErrorAsync(incidentApproval.ModuleId, incidentApproval.MenuId, "OpinionRequestMailTrigger - Repository", ex.Message, ex.StackTrace, incidentApproval.LoginUserId);
            }
        }
        #endregion
    }
}
