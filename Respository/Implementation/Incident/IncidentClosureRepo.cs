using WebAPI.Helpers.Common.Contracts;
using WebAPI.Helpers.Common;
using WebAPI.Models.Common;
using WebAPI.Respository.Contracts.Common;
using WebAPI.Respository.Contracts.Incident;
using WebAPI.Respository.Contracts.MainMaster;
using WebAPI.Services.Contracts.Common;
using System.Threading.Tasks;
using System;
using WebAPI.Models.Incident;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Linq.Expressions;
using OfficeOpenXml.Utils;
using System.Reflection;
using DocumentFormat.OpenXml.Wordprocessing;
using WebAPI.Models.MainMaster;
using DocumentFormat.OpenXml.Office2010.CustomUI;
using Newtonsoft.Json;

namespace WebAPI.Respository.Implementation.Incident
{
    public class IncidentClosureRepo : IIncidentClosureRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IEventLogService _eventLogService;
        protected ISendNotification _sendNotification;
        protected IStoredProcedureHelper _storedProcedureHelper;
        private readonly IStaffRepo _staffRepository;
        public readonly INotificationCustomMailRecipientRepo _notificationCustomMailRecipientRepository;
        private readonly IMainCategoryQuestionsRepo _mainCategoryQuestionsRepository;
        private readonly ISubCategoryQuestionsRepo _subCategoryQuestionsRepository;
        private readonly IIncidentDetailQuestionsRepo _incidentDetailQuestionsRepository;
        private readonly IIncidentClosure_FormBuilderDataRepo _incidentClosure_FormBuilderDataRepository;
        private readonly IIncidentClosure_ContributingFactorRepo _incidentClosure_ContributingFactorRepository;
        private readonly IIncidentClosure_NegligenceStaffRepo _incidentClosure_NegligenceStaffRepository;
        private readonly IIncidentClosure_ReoccurrenceLogRepo _incidentClosure_ReoccurrenceLogRepository;
        private readonly IIncidentClosure_ActionsRepo _incidentClosure_ActionsRepository;
        private readonly IIncidentClosure_AttachmentRepo _incidentClosure_AttachmentRepository;
        private readonly IIncidentClosure_IncidentRiskLevelRepo _incidentClosure_IncidentRiskLevelRepository;

        public IncidentClosureRepo(AppDbContext context,
            IErrorLogService errorLogService,
            IEventLogService eventLogService,
            ISendNotification sendNotification,
            IStoredProcedureHelper storedProcedureHelper,
            IStaffRepo staffRepository,
            INotificationCustomMailRecipientRepo notificationCustomMailRecipientRepository,
            IMainCategoryQuestionsRepo mainCategoryQuestionsRepository,
            ISubCategoryQuestionsRepo subCategoryQuestionsRepository,
            IIncidentDetailQuestionsRepo incidentDetailQuestionsRepository,
            IIncidentClosure_FormBuilderDataRepo incidentClosure_FormBuilderDataRepository,
            IIncidentClosure_ContributingFactorRepo incidentClosure_ContributingFactorRepository,
            IIncidentClosure_NegligenceStaffRepo incidentClosure_NegligenceStaffRepository,
            IIncidentClosure_ReoccurrenceLogRepo incidentClosure_ReoccurrenceLogRepository,
            IIncidentClosure_ActionsRepo incidentClosure_ActionsRepository,
            IIncidentClosure_AttachmentRepo incidentClosure_AttachmentRepository,
            IIncidentClosure_IncidentRiskLevelRepo incidentClosure_IncidentRiskLevelRepository)
        {
            _context = context;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
            _sendNotification = sendNotification;
            _storedProcedureHelper = storedProcedureHelper;
            _staffRepository = staffRepository;
            _notificationCustomMailRecipientRepository = notificationCustomMailRecipientRepository;
            _mainCategoryQuestionsRepository = mainCategoryQuestionsRepository;
            _subCategoryQuestionsRepository = subCategoryQuestionsRepository;
            _incidentDetailQuestionsRepository = incidentDetailQuestionsRepository;
            _incidentClosure_FormBuilderDataRepository = incidentClosure_FormBuilderDataRepository;
            _incidentClosure_ContributingFactorRepository = incidentClosure_ContributingFactorRepository;
            _incidentClosure_NegligenceStaffRepository = incidentClosure_NegligenceStaffRepository;
            _incidentClosure_ReoccurrenceLogRepository = incidentClosure_ReoccurrenceLogRepository;
            _incidentClosure_ActionsRepository = incidentClosure_ActionsRepository;
            _incidentClosure_AttachmentRepository = incidentClosure_AttachmentRepository;
            _incidentClosure_IncidentRiskLevelRepository = incidentClosure_IncidentRiskLevelRepository;
        }

        #region Listing
        public async Task<object> IncidentClosurePageLoadData(int ModuleId, int MenuId, long LoginUserId, long HeaderFacilityId)
        {
            try
            {
                IncidentClosureListParams incidentClosureListParams = new IncidentClosureListParams();
                incidentClosureListParams.HeaderFacilityId = HeaderFacilityId; incidentClosureListParams.ModuleId = ModuleId; incidentClosureListParams.MenuId = MenuId;
                incidentClosureListParams.LoginUserId = LoginUserId;

                var pending = _context.IncidentClosure.Where(x => x.IsDelete == false && x.ClosureStatus == "Pending" && x.FacilityId == HeaderFacilityId).Count();
                var completed = _context.IncidentClosure.Where(x => x.IsDelete == false && x.ClosureStatus == "Completed" && x.FacilityId == HeaderFacilityId).Count();
                var lastweekrecord = _context.IncidentClosure.Where(x => x.IsDelete == false && (x.ModifiedDate ?? x.CreatedDate) >= DateTime.Now.AddDays(-7).Date && x.FacilityId == HeaderFacilityId).Count();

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
                                                  join S in _context.IncidentSubCategory on M.MainCategoryId equals S.MainCategoryId
                                                  join I in _context.IncidentDetail on S.SubCategoryId equals I.SubCategoryId into details
                                                  from detail in details.DefaultIfEmpty() // Left join for IncidentDetail
                                                  where M.IsDelete == false && M.FacilityId == HeaderFacilityId
                                                  && S.IsDelete == false
                                                  select new
                                                  {
                                                      M.MainCategoryId,
                                                      M.MainCategoryCode,
                                                      M.MainCategory,
                                                      S.SubCategoryId,
                                                      S.SubCategoryCode,
                                                      S.SubCategory,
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

                //-------------DOH part End--------------//

                var incidentNumberList = await (from S in _context.ReportIncident
                                                where S.IsDelete == false
                                                && S.FacilityId == HeaderFacilityId
                                                select new
                                                {
                                                    S.IncidentId,
                                                    S.IncidentNo
                                                }).ToListAsync();

                var departmentList = await (from D in _context.DepartmentMaster
                                          where D.IsDelete == false
                                          select new
                                          {
                                              D.DepartmentId,
                                              D.DepartmentName,
                                          }).OrderBy(x => x.DepartmentName).ToListAsync();

                var consequenceLevel = await (from D in _context.ConsequenceLevel
                                            where D.IsDelete == false
                                            select new
                                            {
                                                D.ConsequenceLevelId,
                                                D.ConsequenceLevel,
                                            }).OrderBy(x => x.ConsequenceLevel).ToListAsync();

                var consequence = await (from D in _context.Consequence
                                              where D.IsDelete == false
                                              select new
                                              {
                                                  D.ConsequenceLevelId,
                                                  D.ConsequenceId,
                                                  D.Consequence
                                              }).OrderBy(x => x.Consequence).ToListAsync();

                var likelihood = await (from D in _context.Likelihood
                                         where D.IsDelete == false
                                         select new
                                         {
                                             D.LikelihoodId,
                                             D.Likelihood,
                                         }).OrderBy(x => x.Likelihood).ToListAsync();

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

                var contributingDepartment = await (from D in _context.DepartmentMaster
                                            where D.IsDelete == false
                                            select new
                                            {
                                                D.DepartmentId,
                                                D.DepartmentName,
                                            }).OrderBy(x => x.DepartmentName).ToListAsync();

                var contributingMainFactor = await (from D in _context.ContributingFactor
                                                    where D.IsDelete == false
                                                    select new
                                                    {
                                                        D.MainFactorId,
                                                        D.ContributingFactor,
                                                        D.ContributingFactorCode,
                                                    }).OrderBy(x => x.ContributingFactor).ToListAsync();

                var contributingSubFactor = await (from D in _context.ContributingSubFactor
                                                    where D.IsDelete == false
                                                    select new
                                                    {
                                                        D.MainFactorId,
                                                        D.SubFactorId,
                                                        D.ContributingSubFactor,
                                                        D.ContributingSubFactorCode,
                                                    }).OrderBy(x => x.ContributingSubFactor).ToListAsync();



                // Construct the final JSON response
                var response = new
                {
                    Pending = pending,
                    Completed = completed,
                    LastWeekRecord = lastweekrecord,
                    IncidentTypeList = incidentTypeList,
                    AffectedcategoryList = affectedcategoryList,
                    IncidentCategoryList = incidentCategoryList,
                    FacilityList = facilityList,
                    SentinelList = sentinelList,
                    IncidentNumberList = incidentNumberList,
                    DepartmentList = departmentList,
                    ConsequenceLevel = consequenceLevel,
                    Consequence = consequence,
                    Likelihood = likelihood,
                    SLAPriority = sLAPriority,
                    HarmLevel = harmLevel,
                    ContributingDepartment = contributingDepartment,
                    ContributingMainFactor = contributingMainFactor,
                    ContributingSubFactor = contributingSubFactor
                };

                return response;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "IncidentClosurePageLoadData - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);
                throw;
            }
        }
        public async Task<PaginatedResponse<IncidentClosurePendingList>> GetClosurePending(IncidentClosureListParams incidentClosureListParams)
        {
            try
            {
                var query = from closure in _context.IncidentClosure
                            where closure.IsDelete == false && closure.ClosureStatus == "Pending"
                            join report in _context.ReportIncident
                            on closure.IncidentId equals report.IncidentId
                            join approval in _context.IncidentApproval
                            on closure.IncidentId equals approval.IncidentId where approval.IsDelete == false
                            select new { Closure = closure, Report = report, Approval = approval };

                if (!string.IsNullOrEmpty(incidentClosureListParams.FacilityIds))
                {
                    var facilityIds = incidentClosureListParams.FacilityIds
                                        .Split(',')
                                        .Select(id => int.Parse(id.Trim()))
                                        .ToList();

                    query = query.Where(x => facilityIds.Contains((int)x.Closure.FacilityId));
                }
                else
                {
                    query = query.Where(x => x.Closure.FacilityId == incidentClosureListParams.HeaderFacilityId);
                }

                if (incidentClosureListParams.IncidentFromDate.HasValue && incidentClosureListParams.IncidentToDate.HasValue)
                {
                    query = query.Where(x => x.Report.IncidentDateTime >= incidentClosureListParams.IncidentFromDate);
                }
                if (incidentClosureListParams.IncidentToDate.HasValue)
                {
                    query = query.Where(x => x.Report.IncidentDateTime <= incidentClosureListParams.IncidentToDate);
                }
                if (incidentClosureListParams.IncidentFromDate.HasValue && incidentClosureListParams.IncidentToDate.HasValue)
                {
                    query = query.Where(x => x.Report.ReportingDateTime >= incidentClosureListParams.ReportFromDate);
                }
                if (incidentClosureListParams.IncidentToDate.HasValue)
                {
                    query = query.Where(x => x.Report.ReportingDateTime <= incidentClosureListParams.ReportToDate);
                }
                if (incidentClosureListParams.IncidentId > 0)
                {
                    query = query.Where(x => x.Closure.IncidentId == incidentClosureListParams.IncidentId);
                }
                if (incidentClosureListParams.AffectedCategoryId > 0)
                {
                    query = query.Where(x => x.Closure.AffectedCategoryId == incidentClosureListParams.AffectedCategoryId);
                }
                if (incidentClosureListParams.MainCategoryId > 0)
                {
                    query = query.Where(x => x.Closure.MainCategoryId == incidentClosureListParams.MainCategoryId);
                }
                if (incidentClosureListParams.SubCategoryId > 0)
                {
                    query = query.Where(x => x.Closure.SubCategoryId == incidentClosureListParams.SubCategoryId);
                }
                if (incidentClosureListParams.IncidentDetailId > 0)
                {
                    query = query.Where(x => x.Closure.IncidentDetailId == incidentClosureListParams.IncidentDetailId);
                }
                if (incidentClosureListParams.IncidentTypeId > 0)
                {
                    query = query.Where(x => x.Closure.IncidentTypeId == incidentClosureListParams.IncidentTypeId);
                }
                if (incidentClosureListParams.DepartmentId > 0)
                {
                    query = query.Where(x => x.Approval.DepartmentId == incidentClosureListParams.DepartmentId);
                }

                var resultQuery = from I in query
                                  join MB in _context.UserMaster on I.Closure.CreatedBy equals MB.UserId
                                  join AP in _context.IncidentApproval on I.Closure.IncidentId equals AP.IncidentId
                                  join RI in _context.ReportIncident on I.Closure.IncidentId equals RI.IncidentId
                                  join D in _context.DepartmentMaster on AP.DepartmentId equals D.DepartmentId
                                  join ITG in _context.IncidentType on I.Closure.IncidentTypeId equals ITG.IncidentTypeId into incTypeGroup
                                  from IT in incTypeGroup.DefaultIfEmpty()
                                  join F in _context.Facility on I.Closure.FacilityId equals F.FacilityId
                                  join C in _context.Company on F.CompanyId equals C.CompanyId
                                  join MCG in _context.MainCategory on I.Closure.MainCategoryId equals (int?)MCG.MainCategoryId into mainGroup
                                  from MC in mainGroup.DefaultIfEmpty()
                                  join SCG in _context.IncidentSubCategory on I.Closure.SubCategoryId equals (int?)SCG.SubCategoryId into subGroup
                                  from SC in subGroup.DefaultIfEmpty()
                                  join ID in _context.IncidentDetail on I.Closure.IncidentDetailId equals (int?)ID.IncidentDetailId into detailsGroup
                                  from incidentDetail in detailsGroup.DefaultIfEmpty() // Left join for IncidentDetail
                                  join AC in _context.AffectedCategory on I.Closure.AffectedCategoryId equals (int?)AC.AffectedCategoryId into AffectedCategoryGroup
                                  from affectedCategory in AffectedCategoryGroup.DefaultIfEmpty() // Left join for Affected Category
                                  join IS in _context.IncidentStatus on RI.IncidentStatusId equals IS.IncidentStatusId
                                  join TT in _context.IncidentClosureTAT on I.Closure.FacilityId equals TT.FacilityId
                                  where TT.MenuId == 30 && TT.SLAPriority == AP.SLAPriority

                                  select new IncidentClosurePendingList
                                  {
                                      IncidentId = I.Closure.IncidentId,
                                      IncidentClosureId = I.Closure.IncidentClosureId,
                                      FacilityName = C.CompanyName + " - " + F.FacilityName,
                                      IncidentNo = RI.IncidentNo,
                                      IncidentDateTime = RI.IncidentDateTime,
                                      IsSentinel = AP.IsSentinel == true ? "Yes" : "No",
                                      AffectedCategory = affectedCategory.AffectedCategory,
                                      AffectedCategoryCode = affectedCategory.AffectedCategoryCode,
                                      MainCategory = MC.MainCategory,
                                      MainCategoryCode = MC.MainCategoryCode,
                                      SubCategory = SC.SubCategory,
                                      SubCategoryCode = SC.SubCategoryCode,
                                      IncidentDetail = I.Closure.IncidentDetailId == 0 || SC.SubCategory == null ? SC.SubCategory ?? I.Closure.OthersName : SC.SubCategory + "-" + incidentDetail.IncidentDetail,
                                      IncidentDetailCode = I.Closure.IncidentDetailId == 0 ? SC.SubCategoryCode : SC.SubCategoryCode + "-" + incidentDetail.IncidentDetailCode,
                                      IncidentType = IT.IncidentTypeName,
                                      DepartmentName = D.DepartmentName,
                                      RequestReceivedDate = I.Closure.CreatedDate,
                                      ReportedDate = RI.ReportingDateTime,
                                      IncidentStatus = IS.DisplayName,
                                      TAT = CalculateWorkingDays(I.Closure.CreatedDate, DateTime.Now, TT.TATCalculationType, TT.ClosureTATDays).TATDays,
                                      TATCompliance = CalculateWorkingDays(I.Closure.CreatedDate, DateTime.Now, TT.TATCalculationType, TT.ClosureTATDays).TATCompliance,
                                      AddedEditedBy = MB.UserName,
                                      AddedEditedDate = I.Closure.CreatedDate,
                                  };


                var resultList = await resultQuery.OrderByDescending(r => r.AddedEditedDate).AsNoTracking().ToListAsync();

                var totalRecords = resultList.Count();

                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<IncidentClosurePendingList>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<IncidentClosurePendingList>()
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)incidentClosureListParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = await resultQuery
                    .Skip((incidentClosureListParams.PageIndex - 1) * incidentClosureListParams.PageSize)
                    .Take(incidentClosureListParams.PageSize)
                    .ToListAsync();

                return new PaginatedResponse<IncidentClosurePendingList>
                {
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    Records = paginatedRecords
                };

            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(incidentClosureListParams.ModuleId, incidentClosureListParams.MenuId, "GetClosurePending - Repository", ex.Message, ex.StackTrace, incidentClosureListParams.LoginUserId);
                throw;
            }
        }
        public async Task<PaginatedResponse<IncidentClosureCompletedList>> GetClosureCompleted(IncidentClosureListParams incidentClosureListParams)
        {
            try
            {
                var query = from closure in _context.IncidentClosure
                            where closure.IsDelete == false && closure.ClosureStatus == "Completed"
                            join report in _context.ReportIncident
                            on closure.IncidentId equals report.IncidentId
                            join approval in _context.IncidentApproval
                            on closure.IncidentId equals approval.IncidentId
                            where approval.IsDelete == false
                            select new { Closure = closure, Report = report, Approval = approval };

                if (!string.IsNullOrEmpty(incidentClosureListParams.FacilityIds))
                {
                    var facilityIds = incidentClosureListParams.FacilityIds
                                        .Split(',')
                                        .Select(id => int.Parse(id.Trim()))
                                        .ToList();

                    query = query.Where(x => facilityIds.Contains((int)x.Closure.FacilityId));
                }
                else
                {
                    query = query.Where(x => x.Closure.FacilityId == incidentClosureListParams.HeaderFacilityId);
                }

                if (incidentClosureListParams.IncidentFromDate.HasValue && incidentClosureListParams.IncidentToDate.HasValue)
                {
                    query = query.Where(x => x.Report.IncidentDateTime >= incidentClosureListParams.IncidentFromDate);
                }
                if (incidentClosureListParams.IncidentToDate.HasValue)
                {
                    query = query.Where(x => x.Report.IncidentDateTime <= incidentClosureListParams.IncidentToDate);
                }
                if (incidentClosureListParams.IncidentFromDate.HasValue && incidentClosureListParams.IncidentToDate.HasValue)
                {
                    query = query.Where(x => x.Report.ReportingDateTime >= incidentClosureListParams.ReportFromDate);
                }
                if (incidentClosureListParams.IncidentToDate.HasValue)
                {
                    query = query.Where(x => x.Report.ReportingDateTime <= incidentClosureListParams.ReportToDate);
                }
                if (incidentClosureListParams.IncidentId > 0)
                {
                    query = query.Where(x => x.Closure.IncidentId == incidentClosureListParams.IncidentId);
                }
                if (incidentClosureListParams.AffectedCategoryId > 0)
                {
                    query = query.Where(x => x.Closure.AffectedCategoryId == incidentClosureListParams.AffectedCategoryId);
                }
                if (incidentClosureListParams.MainCategoryId > 0)
                {
                    query = query.Where(x => x.Closure.MainCategoryId == incidentClosureListParams.MainCategoryId);
                }
                if (incidentClosureListParams.SubCategoryId > 0)
                {
                    query = query.Where(x => x.Closure.SubCategoryId == incidentClosureListParams.SubCategoryId);
                }
                if (incidentClosureListParams.IncidentDetailId > 0)
                {
                    query = query.Where(x => x.Closure.IncidentDetailId == incidentClosureListParams.IncidentDetailId);
                }
                if (incidentClosureListParams.IncidentTypeId > 0)
                {
                    query = query.Where(x => x.Closure.IncidentTypeId == incidentClosureListParams.IncidentTypeId);
                }
                if (incidentClosureListParams.DepartmentId > 0)
                {
                    query = query.Where(x => x.Approval.DepartmentId == incidentClosureListParams.DepartmentId);
                }
                if (incidentClosureListParams.ContributingDepartmentId > 0)
                {
                    query = query.AsEnumerable().Where(x => x.Closure.ContributingDepartmentId.Split(',').Contains(incidentClosureListParams.ContributingDepartmentId.ToString())).AsQueryable(); // Convert back to IQueryable if needed
                }
                if (incidentClosureListParams.IncidentHarmLevelId > 0)
                {
                    query = query.Where(x => x.Closure.IncidentHarmLevelId == incidentClosureListParams.IncidentHarmLevelId);
                }
                if (incidentClosureListParams.IncidentLevelId > 0)
                {
                    query = query.Where(x => x.Closure.IncidentRiskLevelId == incidentClosureListParams.IncidentLevelId);
                }

                var resultQuery = from I in query
                                  join MB in _context.UserMaster on I.Closure.ModifiedBy equals MB.UserId
                                  join AP in _context.IncidentApproval on I.Closure.IncidentId equals AP.IncidentId
                                  join RI in _context.ReportIncident on I.Closure.IncidentId equals RI.IncidentId
                                  join D in _context.DepartmentMaster on AP.DepartmentId equals D.DepartmentId
                                  join ITG in _context.IncidentType on I.Closure.IncidentTypeId equals ITG.IncidentTypeId into incTypeGroup
                                  from IT in incTypeGroup.DefaultIfEmpty()
                                  join F in _context.Facility on I.Closure.FacilityId equals F.FacilityId
                                  join C in _context.Company on F.CompanyId equals C.CompanyId
                                  join MCG in _context.MainCategory on I.Closure.MainCategoryId equals (int?)MCG.MainCategoryId into mainGroup
                                  from MC in mainGroup.DefaultIfEmpty()
                                  join SCG in _context.IncidentSubCategory on I.Closure.SubCategoryId equals (int?)SCG.SubCategoryId into subGroup
                                  from SC in subGroup.DefaultIfEmpty()
                                  join ID in _context.IncidentDetail on I.Closure.IncidentDetailId equals (int?)ID.IncidentDetailId into detailsGroup
                                  from incidentDetail in detailsGroup.DefaultIfEmpty() // Left join for IncidentDetail
                                  join AC in _context.AffectedCategory on I.Closure.AffectedCategoryId equals (int?)AC.AffectedCategoryId into AffectedCategoryGroup
                                  from affectedCategory in AffectedCategoryGroup.DefaultIfEmpty() // Left join for Affected Category
                                  join IS in _context.IncidentStatus on RI.IncidentStatusId equals IS.IncidentStatusId
                                  join IRG in _context.IncidentRiskLevel on I.Closure.IncidentRiskLevelId equals IRG.IncidentRiskLevelId into IRGroup
                                  from IR in IRGroup.DefaultIfEmpty()
                                  join RCAG in _context.IncidentRCA on I.Closure.IncidentClosureId equals RCAG.IncidentClosureId into RCAGroup
                                  from RCA in RCAGroup.DefaultIfEmpty()
                                  join TT in _context.IncidentClosureTAT on I.Closure.FacilityId equals TT.FacilityId
                                  join HLG in _context.IncidentHarmLevel on I.Closure.IncidentHarmLevelId equals HLG.IncidentHarmLevelId into harmGroup
                                  from HL in harmGroup.DefaultIfEmpty()
                                  where TT.MenuId == 30 && TT.SLAPriority == AP.SLAPriority

                                  select new IncidentClosureCompletedList
                                  {
                                      IncidentId = I.Closure.IncidentId,
                                      IncidentClosureId = I.Closure.IncidentClosureId,
                                      FacilityName = C.CompanyName + " - " + F.FacilityName,
                                      IncidentNo = RI.IncidentNo,
                                      IncidentDateTime = RI.IncidentDateTime,
                                      IsSentinel = AP.IsSentinel == true ? "Yes" : "No",
                                      AffectedCategory = affectedCategory.AffectedCategory,
                                      AffectedCategoryCode = affectedCategory.AffectedCategoryCode,
                                      MainCategory = MC.MainCategory,
                                      MainCategoryCode = MC.MainCategoryCode,
                                      SubCategory = SC.SubCategory,
                                      SubCategoryCode = SC.SubCategoryCode,
                                      IncidentDetail = I.Closure.IncidentDetailId == 0 || SC.SubCategory == null ? SC.SubCategory ?? I.Closure.OthersName : SC.SubCategory + "-" + incidentDetail.IncidentDetail,
                                      IncidentDetailCode = I.Closure.IncidentDetailId == 0 ? SC.SubCategoryCode : SC.SubCategoryCode + "-" + incidentDetail.IncidentDetailCode,
                                      IncidentType = IT.IncidentTypeName,
                                      DepartmentName = D.DepartmentName,
                                      ReportedDate = RI.ReportingDateTime,
                                      IncidentStatus = IS.DisplayName,
                                      TAT = I.Closure.ClosureTATDays,
                                      TATCompliance = TT.ClosureTATDays > I.Closure.ClosureTATDays ? "No" : "Yes",
                                      AddedEditedBy = MB.UserName,
                                      AddedEditedDate = (DateTime)I.Closure.ModifiedDate,
                                      ContributingDepartment = I.Closure.ContributingDepartmentId,
                                      IncidentLevel = IR.IncidentRiskLevel ?? "",
                                      RootCauses = I.Closure.IncidentReason,
                                      ColorCode = IR.BackgroundColorCode ?? "",
                                      RCAStatus = RCA.RCAStatus == null ? I.Closure.SkipRCA == true ? "Skipped RCA" : "Not Applicable" : RCA.RCAStatus,
                                      CompletedBy = MB.UserName,
                                      CompletedDate = (DateTime)I.Closure.ModifiedDate,
                                      HarmLevel = HL.IncidentHarmLevel,
                                  };


                var resultList = await resultQuery.OrderByDescending(r => r.AddedEditedDate).AsNoTracking().ToListAsync();

                var processedResults = resultList.Select(r =>
                {
                    var departmentIds = r.ContributingDepartment?.Split(',').Where(x => x != "" && x != null)
                                                      .Select(long.Parse)
                                                      .ToList() ?? new List<long>();

                    // Fetch Incharge based on IDs
                    var contributingDepartment = _context.DepartmentMaster
                                                        .Where(SD => departmentIds.Contains(SD.DepartmentId))
                                                        .Select(SD => SD.DepartmentName)
                                                        .ToList();

                    return new IncidentClosureCompletedList
                    {
                        IncidentId = r.IncidentId,
                        IncidentClosureId = r.IncidentClosureId,
                        FacilityName = r.FacilityName,
                        IncidentNo = r.IncidentNo,
                        IncidentDateTime = r.IncidentDateTime,
                        IsSentinel = r.IsSentinel,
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
                        ReportedDate = r.ReportedDate,
                        IncidentStatus = r.IncidentStatus,
                        TAT = r.TAT,
                        TATCompliance = r.TATCompliance,
                        AddedEditedBy = r.AddedEditedBy,
                        AddedEditedDate = r.AddedEditedDate,
                        IncidentLevel = r.IncidentLevel,
                        RootCauses = r.RootCauses,
                        ColorCode = r.ColorCode,
                        RCAStatus = r.RCAStatus,
                        CompletedBy = r.CompletedBy,
                        CompletedDate = r.CompletedDate,
                        HarmLevel = r.HarmLevel,
                        // Concatenate Incharge name into a single string
                        ContributingDepartment = string.Join(",", contributingDepartment),
                    };
                }).OrderByDescending(x => x.CompletedDate).ToList();

                var totalRecords = processedResults.Count();

                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<IncidentClosureCompletedList>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<IncidentClosureCompletedList>()
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)incidentClosureListParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = processedResults
                    .Skip((incidentClosureListParams.PageIndex - 1) * incidentClosureListParams.PageSize)
                    .Take(incidentClosureListParams.PageSize)
                    .ToList();

                return new PaginatedResponse<IncidentClosureCompletedList>
                {
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    Records = paginatedRecords
                };

            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(incidentClosureListParams.ModuleId, incidentClosureListParams.MenuId, "GetClosureCompleted - Repository", ex.Message, ex.StackTrace, incidentClosureListParams.LoginUserId);
                throw;
            }
        }
        public async Task<PaginatedResponse<IncidentClosureCompletedList>> GetClosureDrafted(IncidentClosureListParams incidentClosureListParams)
        {
            try
            {
                var query = from closure in _context.IncidentClosure
                            where closure.IsDelete == false && closure.ClosureStatus == "Draft"
                            join report in _context.ReportIncident
                            on closure.IncidentId equals report.IncidentId
                            join approval in _context.IncidentApproval
                            on closure.IncidentId equals approval.IncidentId
                            where approval.IsDelete == false
                            select new { Closure = closure, Report = report, Approval = approval };

                if (!string.IsNullOrEmpty(incidentClosureListParams.FacilityIds))
                {
                    var facilityIds = incidentClosureListParams.FacilityIds
                                        .Split(',')
                                        .Select(id => int.Parse(id.Trim()))
                                        .ToList();

                    query = query.Where(x => facilityIds.Contains((int)x.Closure.FacilityId));
                }
                else
                {
                    query = query.Where(x => x.Closure.FacilityId == incidentClosureListParams.HeaderFacilityId);
                }

                if (incidentClosureListParams.IncidentFromDate.HasValue && incidentClosureListParams.IncidentToDate.HasValue)
                {
                    query = query.Where(x => x.Report.IncidentDateTime >= incidentClosureListParams.IncidentFromDate);
                }
                if (incidentClosureListParams.IncidentToDate.HasValue)
                {
                    query = query.Where(x => x.Report.IncidentDateTime <= incidentClosureListParams.IncidentToDate);
                }
                if (incidentClosureListParams.IncidentFromDate.HasValue && incidentClosureListParams.IncidentToDate.HasValue)
                {
                    query = query.Where(x => x.Report.ReportingDateTime >= incidentClosureListParams.ReportFromDate);
                }
                if (incidentClosureListParams.IncidentToDate.HasValue)
                {
                    query = query.Where(x => x.Report.ReportingDateTime <= incidentClosureListParams.ReportToDate);
                }
                if (incidentClosureListParams.IncidentId > 0)
                {
                    query = query.Where(x => x.Closure.IncidentId == incidentClosureListParams.IncidentId);
                }
                if (incidentClosureListParams.AffectedCategoryId > 0)
                {
                    query = query.Where(x => x.Closure.AffectedCategoryId == incidentClosureListParams.AffectedCategoryId);
                }
                if (incidentClosureListParams.MainCategoryId > 0)
                {
                    query = query.Where(x => x.Closure.MainCategoryId == incidentClosureListParams.MainCategoryId);
                }
                if (incidentClosureListParams.SubCategoryId > 0)
                {
                    query = query.Where(x => x.Closure.SubCategoryId == incidentClosureListParams.SubCategoryId);
                }
                if (incidentClosureListParams.IncidentDetailId > 0)
                {
                    query = query.Where(x => x.Closure.IncidentDetailId == incidentClosureListParams.IncidentDetailId);
                }
                if (incidentClosureListParams.IncidentTypeId > 0)
                {
                    query = query.Where(x => x.Closure.IncidentTypeId == incidentClosureListParams.IncidentTypeId);
                }
                if (incidentClosureListParams.DepartmentId > 0)
                {
                    query = query.Where(x => x.Approval.DepartmentId == incidentClosureListParams.DepartmentId);
                }
                //if (incidentClosureListParams.ContributingDepartmentId > 0)
                //{
                //    query = query.AsEnumerable().Where(x => x.Closure.ContributingDepartmentId.Split(',').Contains(incidentClosureListParams.ContributingDepartmentId.ToString()));
                //}
                if (incidentClosureListParams.IncidentHarmLevelId > 0)
                {
                    query = query.Where(x => x.Closure.IncidentHarmLevelId == incidentClosureListParams.IncidentHarmLevelId);
                }
                if (incidentClosureListParams.IncidentLevelId > 0)
                {
                    query = query.Where(x => x.Closure.IncidentRiskLevelId == incidentClosureListParams.IncidentLevelId);
                }

                var resultQuery = from I in query
                                  join MB in _context.UserMaster on I.Closure.ModifiedBy ?? I.Closure.CreatedBy equals MB.UserId
                                  join AP in _context.IncidentApproval on I.Closure.IncidentId equals AP.IncidentId
                                  join RI in _context.ReportIncident on I.Closure.IncidentId equals RI.IncidentId
                                  join D in _context.DepartmentMaster on AP.DepartmentId equals D.DepartmentId
                                  join ITG in _context.IncidentType on I.Closure.IncidentTypeId equals ITG.IncidentTypeId into incTypeGroup
                                  from IT in incTypeGroup.DefaultIfEmpty()
                                  join F in _context.Facility on I.Closure.FacilityId equals F.FacilityId
                                  join C in _context.Company on F.CompanyId equals C.CompanyId
                                  join MCG in _context.MainCategory on I.Closure.MainCategoryId equals (int?)MCG.MainCategoryId into mainGroup
                                  from MC in mainGroup.DefaultIfEmpty()
                                  join SCG in _context.IncidentSubCategory on I.Closure.SubCategoryId equals (int?)SCG.SubCategoryId into subGroup
                                  from SC in subGroup.DefaultIfEmpty()
                                  join ID in _context.IncidentDetail on I.Closure.IncidentDetailId equals (int?)ID.IncidentDetailId into detailsGroup
                                  from incidentDetail in detailsGroup.DefaultIfEmpty() // Left join for IncidentDetail
                                  join AC in _context.AffectedCategory on I.Closure.AffectedCategoryId equals (int?)AC.AffectedCategoryId into AffectedCategoryGroup
                                  from affectedCategory in AffectedCategoryGroup.DefaultIfEmpty() // Left join for Affected Category
                                  join IS in _context.IncidentStatus on RI.IncidentStatusId equals IS.IncidentStatusId
                                  join IRG in _context.IncidentRiskLevel on I.Closure.IncidentRiskLevelId equals IRG.IncidentRiskLevelId into IRGroup
                                  from IR in IRGroup.DefaultIfEmpty()
                                  join RCAG in _context.IncidentRCA on I.Closure.IncidentClosureId equals RCAG.IncidentClosureId into RCAGroup
                                  from RCA in RCAGroup.DefaultIfEmpty()
                                  join TT in _context.IncidentClosureTAT on I.Closure.FacilityId equals TT.FacilityId
                                  join HL in _context.IncidentHarmLevel on I.Closure.IncidentHarmLevelId equals HL.IncidentHarmLevelId
                                  where TT.MenuId == 30 && TT.SLAPriority == AP.SLAPriority

                                  select new IncidentClosureCompletedList
                                  {
                                      IncidentId = I.Closure.IncidentId,
                                      IncidentClosureId = I.Closure.IncidentClosureId,
                                      FacilityName = C.CompanyName + " - " + F.FacilityName,
                                      IncidentNo = RI.IncidentNo,
                                      IncidentDateTime = RI.IncidentDateTime,
                                      IsSentinel = AP.IsSentinel == true ? "Yes" : "No",
                                      AffectedCategory = affectedCategory.AffectedCategory,
                                      AffectedCategoryCode = affectedCategory.AffectedCategoryCode,
                                      MainCategory = MC.MainCategory,
                                      MainCategoryCode = MC.MainCategoryCode,
                                      SubCategory = SC.SubCategory,
                                      SubCategoryCode = SC.SubCategoryCode,
                                      IncidentDetail = I.Closure.IncidentDetailId == 0 || SC.SubCategory == null ? SC.SubCategory ?? I.Closure.OthersName : SC.SubCategory + "-" + incidentDetail.IncidentDetail,
                                      IncidentDetailCode = I.Closure.IncidentDetailId == 0 ? SC.SubCategoryCode : SC.SubCategoryCode + "-" + incidentDetail.IncidentDetailCode,
                                      IncidentType = IT.IncidentTypeName,
                                      DepartmentName = D.DepartmentName,
                                      ReportedDate = RI.ReportingDateTime,
                                      IncidentStatus = IS.DisplayName,
                                      TAT = CalculateWorkingDays(I.Closure.ModifiedDate ?? I.Closure.CreatedDate, DateTime.Now, TT.TATCalculationType, TT.ClosureTATDays).TATDays,
                                      TATCompliance = CalculateWorkingDays(I.Closure.ModifiedDate ?? I.Closure.CreatedDate, DateTime.Now, TT.TATCalculationType, TT.ClosureTATDays).TATCompliance,
                                      AddedEditedBy = MB.UserName,
                                      AddedEditedDate = I.Closure.ModifiedDate ?? I.Closure.CreatedDate,
                                      ContributingDepartment = I.Closure.ContributingDepartmentId,
                                      IncidentLevel = IR.IncidentRiskLevel ?? "",
                                      RootCauses = I.Closure.IncidentReason,
                                      ColorCode = IR.BackgroundColorCode ?? "",
                                      RCAStatus = RCA.RCAStatus == null ? I.Closure.SkipRCA == true ? "Skipped RCA" : "Not Applicable" : RCA.RCAStatus,
                                      CompletedBy = MB.UserName,
                                      CompletedDate = I.Closure.ModifiedDate ?? I.Closure.CreatedDate,
                                      HarmLevel = HL.IncidentHarmLevel,
                                  };


                var resultList = await resultQuery.OrderByDescending(r => r.AddedEditedDate).AsNoTracking().ToListAsync();

                var processedResults = resultList.Select(r =>
                {
                    var departmentIds = r.ContributingDepartment?.Split(',').Where(x => x != "" && x != null)
                                                      .Select(long.Parse)
                                                      .ToList() ?? new List<long>();

                    // Fetch Incharge based on IDs
                    var contributingDepartment = _context.DepartmentMaster
                                                        .Where(SD => departmentIds.Contains(SD.DepartmentId))
                                                        .Select(SD => SD.DepartmentName)
                                                        .ToList();

                    return new IncidentClosureCompletedList
                    {
                        IncidentId = r.IncidentId,
                        IncidentClosureId = r.IncidentClosureId,
                        FacilityName = r.FacilityName,
                        IncidentNo = r.IncidentNo,
                        IncidentDateTime = r.IncidentDateTime,
                        IsSentinel = r.IsSentinel,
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
                        ReportedDate = r.ReportedDate,
                        IncidentStatus = r.IncidentStatus,
                        TAT = r.TAT,
                        TATCompliance = r.TATCompliance,
                        AddedEditedBy = r.AddedEditedBy,
                        AddedEditedDate = r.AddedEditedDate,
                        IncidentLevel = r.IncidentLevel,
                        RootCauses = r.RootCauses,
                        ColorCode = r.ColorCode,
                        RCAStatus = r.RCAStatus,
                        CompletedBy = r.CompletedBy,
                        CompletedDate = r.CompletedDate,
                        HarmLevel = r.HarmLevel,
                        // Concatenate Incharge name into a single string
                        ContributingDepartment = string.Join(",", contributingDepartment),
                    };
                }).OrderByDescending(x => x.CompletedDate).ToList();

                var totalRecords = processedResults.Count();

                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<IncidentClosureCompletedList>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<IncidentClosureCompletedList>()
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)incidentClosureListParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = processedResults
                    .Skip((incidentClosureListParams.PageIndex - 1) * incidentClosureListParams.PageSize)
                    .Take(incidentClosureListParams.PageSize)
                    .ToList();

                return new PaginatedResponse<IncidentClosureCompletedList>
                {
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    Records = paginatedRecords
                };

            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(incidentClosureListParams.ModuleId, incidentClosureListParams.MenuId, "GetClosureDrafted - Repository", ex.Message, ex.StackTrace, incidentClosureListParams.LoginUserId);
                throw;
            }
        }
        public async Task<List<IncidentClosurePendingDownload>> DownloadDataIncidentClosurePending(IncidentClosureListParams incidentClosureListParams)
        {
            try
            {
                // Start building the base query
                var resultList = GetClosurePending(incidentClosureListParams).Result.Records.ToList();

                var processedResults = resultList.Select(r =>
                {
                    return new IncidentClosurePendingDownload
                    {
                        FacilityName = r.FacilityName,
                        IncidentNo = r.IncidentNo,
                        IncidentDateTime = r.IncidentDateTime,
                        IsSentinel = r.IsSentinel,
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
                        ReportedDate = r.ReportedDate,
                        IncidentStatus = r.IncidentStatus,
                        TAT = r.TAT,
                        TATCompliance = r.TATCompliance,
                        AddedEditedBy = r.AddedEditedBy,
                        AddedEditedDate = r.AddedEditedDate,
                        RequestReceivedDate = r.RequestReceivedDate,
                    };
                }).ToList();


                return processedResults.ToList();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentClosureListParams.ModuleId, incidentClosureListParams.MenuId, "DownloadDataIncidentClosurePending - Repository", ex.Message, ex.StackTrace, incidentClosureListParams.LoginUserId);
                throw;
            }
        }
        public async Task<List<IncidentClosureCompletedDownload>> DownloadDataIncidentClosureCompleted(IncidentClosureListParams incidentClosureListParams)
        {
            try
            {
                // Start building the base query
                var resultList = GetClosureCompleted(incidentClosureListParams).Result.Records.ToList();

                var processedResults = resultList.Select(r =>
                {
                    return new IncidentClosureCompletedDownload
                    {
                        FacilityName = r.FacilityName,
                        IncidentNo = r.IncidentNo,
                        IncidentDateTime = r.IncidentDateTime,
                        IsSentinel = r.IsSentinel,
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
                        ReportedDate = r.ReportedDate,
                        IncidentStatus = r.IncidentStatus,
                        TAT = r.TAT,
                        TATCompliance = r.TATCompliance,
                        AddedEditedBy = r.AddedEditedBy,
                        AddedEditedDate = r.AddedEditedDate,
                        ContributingDepartment = r.ContributingDepartment,
                        IncidentLevel = r.IncidentLevel,
                        RootCauses = r.RootCauses,
                        RCAStatus = r.RCAStatus,
                        HarmLevel = r.HarmLevel,
                        CompletedBy = r.CompletedBy,
                        CompletedDate = r.CompletedDate,
                    };
                }).ToList();


                return processedResults.ToList();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentClosureListParams.ModuleId, incidentClosureListParams.MenuId, "DownloadDataIncidentClosurePending - Repository", ex.Message, ex.StackTrace, incidentClosureListParams.LoginUserId);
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
        public async Task<IncidentClosureEntry> GetIncidentClosureEntryData(long IncidentClosureId, int ModuleId, int MenuId, long LoginUserId)
        {
            try
            {
                var query = _context.IncidentClosure.AsQueryable();
                //To check ListingTabNo to fetch Drafted List or To be Resubmitted List

                // Apply optional filters dynamically
                var filters = new List<Expression<Func<IncidentClosure, bool>>>
                {
                    c => c.IsDelete == false &&  c.ClosureStatus == "Pending"
                };

                // Apply all filters to the query
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }

                var resultQuery = from R in query
                                  where R.IncidentClosureId == IncidentClosureId
                                  join I in _context.ReportIncident on R.IncidentId equals I.IncidentId
                                  join IA in _context.IncidentApproval on I.IncidentId equals IA.IncidentId
                                  join D in _context.DepartmentMaster on IA.DepartmentId equals D.DepartmentId
                                  join F in _context.Facility on R.FacilityId equals F.FacilityId
                                  join C in _context.Company on F.CompanyId equals C.CompanyId
                                  join MC in _context.MainCategory on R.MainCategoryId equals MC.MainCategoryId
                                  join SC in _context.IncidentSubCategory on R.SubCategoryId equals SC.SubCategoryId
                                  join ID in _context.IncidentDetail on R.IncidentDetailId equals ID.IncidentDetailId into detailsGroup
                                  from incidentDetail in detailsGroup.DefaultIfEmpty() // Left join for IncidentDetail
                                  join AC in _context.AffectedCategory on R.AffectedCategoryId equals AC.AffectedCategoryId into AffectedCategoryGroup
                                  from affectedCategory in AffectedCategoryGroup.DefaultIfEmpty() // Left join for Affected Category
                                  join IT in _context.IncidentType on R.IncidentTypeId equals IT.IncidentTypeId
                                  join HL in _context.IncidentHarmLevel on R.IncidentHarmLevelId equals HL.IncidentHarmLevelId
                                  join TT in _context.IncidentClosureTAT on R.FacilityId equals TT.FacilityId
                                  where TT.MenuId == 30

                                  select new IncidentClosureEntry
                                  {
                                      IncidentClosureId = R.IncidentClosureId,
                                      IncidentId = R.IncidentId,
                                      IncidentNo = I.IncidentNo,
                                      FacilityId = R.FacilityId,
                                      IncidentTypeId = R.IncidentTypeId,
                                      IncidentType = IT.IncidentTypeName,
                                      ClinicalType = R.ClinicalType,
                                      AffectedCategoryId = R.AffectedCategoryId,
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
                                      IncidentHarmLevel = HL.IncidentHarmLevel,
                                      IncidentHarmLevelId = R.IncidentHarmLevelId,
                                      IncidentClosureTATId = TT.IncidentClosureTATId,
                                      ClosureTATDays = CalculateWorkingDays(R.CreatedDate, DateTime.Now, TT.TATCalculationType, TT.ClosureTATDays).TATDays,
                                      SkipRCA = R.SkipRCA,
                                  };

                var resultList = await resultQuery.FirstOrDefaultAsync();

                if (resultList != null)
                {
                    if (resultList.IncidentDetailId != null)
                    {
                        resultList.reoccurrenceDetails = GetReoccurrenceDetails(resultList.FacilityId, ModuleId, MenuId, LoginUserId, (long)resultList.IncidentDetailId).Result;
                        if (resultList.reoccurrenceDetails.Count > 0)
                        {
                            resultList.IncidentReoccurence = "Yes";
                        }
                        else { resultList.IncidentReoccurence = "No"; }

                        MainCategoryQuestionsParams mainCategoryQuestionsParams = new MainCategoryQuestionsParams();
                        mainCategoryQuestionsParams.MainCategoryId = resultList.MainCategoryId ?? 0; mainCategoryQuestionsParams.MenuId = 30; mainCategoryQuestionsParams.FacilityId = resultList.FacilityId;
                        mainCategoryQuestionsParams.PageModuleId = ModuleId; mainCategoryQuestionsParams.MenuId = MenuId; mainCategoryQuestionsParams.LoginUserId = LoginUserId;

                        resultList.mainCategoryMetaData = _mainCategoryQuestionsRepository.GetFormBuilderData(mainCategoryQuestionsParams).Result;

                        SubCategoryQuestionsParams subCategoryQuestionsParams = new SubCategoryQuestionsParams();
                        subCategoryQuestionsParams.SubCategoryId = resultList.SubCategoryId ?? 0; subCategoryQuestionsParams.MenuId = 30; subCategoryQuestionsParams.FacilityId = resultList.FacilityId;
                        subCategoryQuestionsParams.PageModuleId = ModuleId; subCategoryQuestionsParams.MenuId = MenuId; subCategoryQuestionsParams.LoginUserId = LoginUserId;

                        resultList.subCategoryMetaData = _subCategoryQuestionsRepository.GetFormBuilderData(subCategoryQuestionsParams).Result;

                        IncidentDetailQuestionsParams incidentDetailQuestionsParams = new IncidentDetailQuestionsParams();
                        incidentDetailQuestionsParams.IncidentDetailId = resultList.IncidentDetailId ?? 0; incidentDetailQuestionsParams.MenuId = 30; incidentDetailQuestionsParams.FacilityId = resultList.FacilityId;
                        incidentDetailQuestionsParams.PageModuleId = ModuleId; incidentDetailQuestionsParams.MenuId = MenuId; incidentDetailQuestionsParams.LoginUserId = LoginUserId;

                        resultList.incidentDetailMetaData = _incidentDetailQuestionsRepository.GetFormBuilderData(incidentDetailQuestionsParams).Result;

                        var allDefinitionData = GetAllDefinitionPopup(ModuleId, MenuId, LoginUserId).Result;
                        resultList.jawdaIncidentLevelDefinition = allDefinitionData.jawdaIncidentLevelDefinition;
                        resultList.medicationHarmLevelDefinition = allDefinitionData.medicationHarmLevelDefinition;
                        resultList.LikelihoodDefinition = allDefinitionData.LikelihoodDefinition;
                    }
                }

                return resultList;

            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetIncidentClosureEntryData - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }
        public async Task<IncidentClosureDraft> GetIncidentClosureDraftData(long IncidentClosureId, int ModuleId, int MenuId, long LoginUserId)
        {
            try
            {
                var query = _context.IncidentClosure.AsQueryable();
                //To check ListingTabNo to fetch Drafted List or To be Resubmitted List

                // Apply optional filters dynamically
                var filters = new List<Expression<Func<IncidentClosure, bool>>>
                {
                    c => c.IsDelete == false &&  c.ClosureStatus == "Draft"
                };

                // Apply all filters to the query
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }

                var resultQuery = from R in query
                                  where R.IncidentClosureId == IncidentClosureId
                                  join I in _context.ReportIncident on R.IncidentId equals I.IncidentId
                                  join IA in _context.IncidentApproval on I.IncidentId equals IA.IncidentId
                                  join D in _context.DepartmentMaster on IA.DepartmentId equals D.DepartmentId
                                  join F in _context.Facility on R.FacilityId equals F.FacilityId
                                  join C in _context.Company on F.CompanyId equals C.CompanyId
                                  join MC in _context.MainCategory on R.MainCategoryId equals MC.MainCategoryId
                                  join SC in _context.IncidentSubCategory on R.SubCategoryId equals SC.SubCategoryId
                                  join ID in _context.IncidentDetail on R.IncidentDetailId equals ID.IncidentDetailId into detailsGroup
                                  from incidentDetail in detailsGroup.DefaultIfEmpty() // Left join for IncidentDetail
                                  join AC in _context.AffectedCategory on R.AffectedCategoryId equals AC.AffectedCategoryId into AffectedCategoryGroup
                                  from affectedCategory in AffectedCategoryGroup.DefaultIfEmpty() // Left join for Affected Category
                                  join IT in _context.IncidentType on R.IncidentTypeId equals IT.IncidentTypeId
                                  join HL in _context.IncidentHarmLevel on R.IncidentHarmLevelId equals HL.IncidentHarmLevelId
                                  join jawda in _context.JAWDAIncidentLevel on R.JAWDALevelId equals jawda.JAWDALevelId into JAWDAGroup
                                  from JL in JAWDAGroup.DefaultIfEmpty() // Left join 
                                  join likeHD in _context.Likelihood on R.LikelihoodId equals likeHD.LikelihoodId into likeHDGroup
                                  from LD in likeHDGroup.DefaultIfEmpty() // Left join 
                                  join INCRisk in _context.IncidentRiskLevel on R.IncidentRiskLevelId equals INCRisk.IncidentRiskLevelId into IncRiskGroup
                                  from IRL in IncRiskGroup.DefaultIfEmpty() // Left join 
                                  join CAAFF in _context.CategoryAffected on R.CategoryAffectedId equals CAAFF.CategoryAffectedId into CAAFFGroup
                                  from CA in CAAFFGroup.DefaultIfEmpty() // Left join 
                                  join ConLev in _context.ConsequenceLevel on R.ConsequenceLevelId equals ConLev.ConsequenceLevelId into ConLevGroup
                                  from CL in ConLevGroup.DefaultIfEmpty() // Left join 
                                  join TT in _context.IncidentClosureTAT on R.FacilityId equals TT.FacilityId
                                  where TT.MenuId == 30

                                  select new IncidentClosureDraft
                                  {
                                      IncidentClosureId = R.IncidentClosureId,
                                      IncidentId = R.IncidentId,
                                      IncidentNo = I.IncidentNo,
                                      FacilityId = R.FacilityId,
                                      IncidentTypeId = R.IncidentTypeId,
                                      IncidentType = IT.IncidentTypeName,
                                      ClinicalType = R.ClinicalType,
                                      AffectedCategoryId = R.AffectedCategoryId ?? 0,
                                      AffectedCategory = affectedCategory.AffectedCategory,
                                      AffectedCategoryCode = affectedCategory.AffectedCategoryCode,
                                      MainCategoryId = R.MainCategoryId,
                                      MainCategory = MC.MainCategory,
                                      MainCategoryCode = MC.MainCategoryCode,
                                      SubCategoryId = R.SubCategoryId,
                                      SubCategory = SC.SubCategory,
                                      SubCategoryCode = SC.SubCategoryCode,
                                      IncidentDetailId = R.IncidentDetailId,
                                      IncidentDetail = incidentDetail.IncidentDetail,
                                      IncidentDetailCode = incidentDetail.IncidentDetailCode,
                                      OthersName = R.OthersName,
                                      IncidentHarmLevel = HL.IncidentHarmLevel,
                                      IncidentHarmLevelId = R.IncidentHarmLevelId,
                                      IncidentClosureTATId = TT.IncidentClosureTATId,
                                      ClosureTATDays = CalculateWorkingDays(R.CreatedDate, DateTime.Now, TT.TATCalculationType, TT.ClosureTATDays).TATDays,
                                      SkipRCA = R.SkipRCA,
                                      ContributingDepartmentId = R.ContributingDepartmentId,
                                      JAWDALevelId = R.JAWDALevelId,
                                      JAWDALevel = JL.JAWDALevel,
                                      IncidentReason = R.IncidentReason,
                                      LessonLearned = R.LessonLearned,
                                      TBDCommittee = R.TBDCommittee,
                                      ReportExternalBody = R.ReportExternalBody,
                                      ExternalBody = R.ExternalBody,
                                      Remarks = R.Remarks,
                                      LikelihoodId = R.LikelihoodId,
                                      Likelihood = LD.Likelihood,
                                      IncidentRiskLevelId = R.IncidentRiskLevelId,
                                      IncidentRiskLevel = IRL.IncidentRiskLevel,
                                      CategoryAffectedId = R.CategoryAffectedId,
                                      CategoryAffected = CA.CategoryAffected,
                                      ConsequenceLevelId = R.ConsequenceLevelId,
                                      ConsequenceLevel = CL.ConsequenceLevel,
                                      FishboneAutogenFileName = R.FishboneAutogenFileName,
                                      FishboneAutogenFilePath = R.FishboneAutogenFilePath,
                                      FishboneOriginalFileName = R.FishboneOriginalFileName,
                                      FishboneOriginalFilePath = R.FishboneOriginalFilePath,
                                      IsRCACompleted = R.IsRCACompleted,
                                      IsRCARequired = R.IsRCARequired,
                                  };

                var resultList = await resultQuery.FirstOrDefaultAsync();

                if (resultList != null)
                {
                    if (resultList.ContributingDepartmentId != null)
                    {
                        var contributingDeptIds = resultList.ContributingDepartmentId.Split(",").Select(x => int.Parse(x)).ToList();
                        var contributingDeptNames = _context.DepartmentMaster.Where(x => contributingDeptIds.Contains(x.DepartmentId)).Select(x => x.DepartmentName).ToList();
                        resultList.ContributingDepartments = string.Join("~", contributingDeptNames);
                    }

                    if (resultList.ReportExternalBody == "Yes" && resultList.ExternalBody != null)
                    {
                        var reportExternalIds = resultList.ExternalBody.Split(",").Select(x => int.Parse(x)).ToList();
                        var reportExternalNames = _context.ReportToExternalBody.Where(x => reportExternalIds.Contains(x.ExternalBodyId)).Select(x => x.ExternalBody).ToList();
                        resultList.ExternalBodys = string.Join("~", reportExternalNames);
                    }

                    if (resultList.IncidentDetailId != null)
                    {
                        resultList.reoccurrenceDetails = GetReoccurrenceDetails(resultList.FacilityId, ModuleId, MenuId, LoginUserId, (long)resultList.IncidentDetailId).Result;
                        if (resultList.reoccurrenceDetails.Count > 0)
                        {
                            resultList.IncidentReoccurence = "Yes";
                        }
                        else { resultList.IncidentReoccurence = "No"; }                        
                    }

                    MainCategoryQuestionsParams mainCategoryQuestionsParams = new MainCategoryQuestionsParams();
                    mainCategoryQuestionsParams.MainCategoryId = resultList.MainCategoryId ?? 0; mainCategoryQuestionsParams.MenuId = 30; mainCategoryQuestionsParams.FacilityId = resultList.FacilityId;
                    mainCategoryQuestionsParams.PageModuleId = ModuleId; mainCategoryQuestionsParams.MenuId = MenuId; mainCategoryQuestionsParams.LoginUserId = LoginUserId;

                    resultList.mainCategoryMetaData = _mainCategoryQuestionsRepository.GetFormBuilderData(mainCategoryQuestionsParams).Result;

                    SubCategoryQuestionsParams subCategoryQuestionsParams = new SubCategoryQuestionsParams();
                    subCategoryQuestionsParams.SubCategoryId = resultList.SubCategoryId ?? 0; subCategoryQuestionsParams.MenuId = 30; subCategoryQuestionsParams.FacilityId = resultList.FacilityId;
                    subCategoryQuestionsParams.PageModuleId = ModuleId; subCategoryQuestionsParams.MenuId = MenuId; subCategoryQuestionsParams.LoginUserId = LoginUserId;

                    resultList.subCategoryMetaData = _subCategoryQuestionsRepository.GetFormBuilderData(subCategoryQuestionsParams).Result;

                    IncidentDetailQuestionsParams incidentDetailQuestionsParams = new IncidentDetailQuestionsParams();
                    incidentDetailQuestionsParams.IncidentDetailId = resultList.IncidentDetailId ?? 0; incidentDetailQuestionsParams.MenuId = 30; incidentDetailQuestionsParams.FacilityId = resultList.FacilityId;
                    incidentDetailQuestionsParams.PageModuleId = ModuleId; incidentDetailQuestionsParams.MenuId = MenuId; incidentDetailQuestionsParams.LoginUserId = LoginUserId;

                    resultList.incidentDetailMetaData = _incidentDetailQuestionsRepository.GetFormBuilderData(incidentDetailQuestionsParams).Result;
                    resultList.allQuestionMetaData = _incidentClosure_FormBuilderDataRepository.GetFormBuilderQuestions(resultList.IncidentClosureId, ModuleId, MenuId, LoginUserId).Result;
                    resultList.contributingFactors = _incidentClosure_ContributingFactorRepository.GetContributingFactorList(resultList.IncidentClosureId, ModuleId, MenuId, LoginUserId).Result;

                    if (resultList.ContributingDepartmentId != null)
                    {
                        var splitData = resultList.ContributingDepartmentId.Split(",").Select(x => int.Parse(x)).ToList();
                        var departmentList = _context.DepartmentMaster.Where(x => splitData.Contains(x.DepartmentId)).Select(x => x.DepartmentName).ToList();
                        resultList.ContributingDepartments = string.Join("~", departmentList);
                    }

                    resultList.NegligenceStaffList= _incidentClosure_NegligenceStaffRepository.GetNegligenceStaffList(resultList.IncidentClosureId, ModuleId, MenuId, LoginUserId).Result;
                    resultList.reoccurrenceLog= _incidentClosure_ReoccurrenceLogRepository.GetReoccurrenceLog(resultList.IncidentClosureId, ModuleId, MenuId, LoginUserId).Result;
                    resultList.actionsList= _incidentClosure_ActionsRepository.GetActionsList(resultList.IncidentClosureId, ModuleId, MenuId, LoginUserId).Result;
                    resultList.attachments = _incidentClosure_AttachmentRepository.GetClosureAttachmentList(resultList.IncidentClosureId, ModuleId, MenuId, LoginUserId).Result;
                    resultList.incidentRiskLevelClosure = _incidentClosure_IncidentRiskLevelRepository.GetIncidentRiskLevelClosureList(resultList.IncidentClosureId, ModuleId, MenuId, LoginUserId).Result;

                    var allDefinitionData = GetAllDefinitionPopup(ModuleId, MenuId, LoginUserId).Result;
                    resultList.jawdaIncidentLevelDefinition = allDefinitionData.jawdaIncidentLevelDefinition;
                    resultList.medicationHarmLevelDefinition = allDefinitionData.medicationHarmLevelDefinition;
                    resultList.LikelihoodDefinition = allDefinitionData.LikelihoodDefinition;
                }

                return resultList;

            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetIncidentClosureDraftData - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }
        public async Task<List<ReoccurrenceDetails>> GetReoccurrenceDetails(long FacilityId, int ModuleId, int MenuId, long LoginUserId, long IncidentDetailId)
        {
            try
            {
                var dayLimit = _context.CommonSetupSubMaster.Select(x => x.ReoccurrenceDays).FirstOrDefault();

                var query = _context.ReportIncident.Where(c => c.IsDelete == false && c.IncidentStatusId == 9 && c.FacilityId == FacilityId).AsEnumerable();
                //To check ListingTabNo to fetch Drafted List or To be Resubmitted List

                var resultQuery = from I in query
                                  join IA in _context.IncidentApproval on I.IncidentId equals IA.IncidentId
                                  where IA.IsDelete == false && IA.IsRejected == false
                                  join InIn in _context.IncidentInvestigationMaster on IA.IncidentApprovalId equals InIn.IncidentApprovalId into InvesGroup
                                  where InvesGroup.Any(x => x.IsDelete == false)
                                  from II in InvesGroup.DefaultIfEmpty()
                                  join IC in _context.IncidentClosure on IA.IncidentId equals IC.IncidentId
                                  where IC.IsDelete == false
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

                var resultList = resultQuery.Where(x => x.ReoccurenceDays <= dayLimit).ToList();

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
        public async Task<AllDefinitionPopup> GetAllDefinitionPopup(int ModuleId, int MenuId, long LoginUserId)
        {
            try
            {
                AllDefinitionPopup allDefinitionPopup = new AllDefinitionPopup();

                allDefinitionPopup.jawdaIncidentLevelDefinition = _context.JAWDAIncidentLevel.Where(x => x.IsDelete == false)
                    .Select(x => new DefinitionPopup
                    {
                        Id = x.JAWDALevelId,
                        Name = x.JAWDALevel,
                        Definition = x.Definition,
                    }).ToList();

                allDefinitionPopup.medicationHarmLevelDefinition = _context.IncidentMedicationHarmLevel.Where(x => x.IsDelete == false)
                    .Select(x => new DefinitionPopup
                    {
                        Id = x.IncidentMedicationHarmId,
                        Name = x.IncidentMedicationHarmLevel,
                        Definition = x.MedicationHarmDefinition,
                    }).ToList();

                allDefinitionPopup.LikelihoodDefinition = _context.Likelihood.Where(x => x.IsDelete == false)
                    .Select(x => new DefinitionPopup
                    {
                        Id = x.LikelihoodId,
                        Name = x.Likelihood,
                        Definition = x.LikelihoodDefinition,
                    }).ToList();

                return allDefinitionPopup;
            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetAllDefinitionPopup - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }

        public async Task<IncidentRiskLevelData> GetIncidentRiskLevel(IncidentRiskLevelClosureParams incidentRiskLevelClosureParams)
        {
            try
            {
                IncidentRiskLevelData incidentRiskLevelClosure = new IncidentRiskLevelData();

                var incidentRiskLevelId = _context.IncidentRiskLevelCalculation.Where(x => x.FacilityId == incidentRiskLevelClosureParams.HeaderFacilityId
                && x.ConsequenceLevelId == incidentRiskLevelClosureParams.ConsequenceLevelId && x.LikelihoodId == incidentRiskLevelClosureParams.LikelihoodId)
                    .Select(x => x.IncidentRiskLevelId).FirstOrDefault();

                if (incidentRiskLevelId == 0) 
                {
                    incidentRiskLevelClosure.incidentRiskLevelClosure = null; incidentRiskLevelClosure.Message = "Not Mapping";
                }
                else
                {
                    incidentRiskLevelClosure.incidentRiskLevelClosure = _context.IncidentRiskLevel
                        .Where(x => x.IncidentRiskLevelId == incidentRiskLevelId && x.IsDelete == false
                        )
                        .Select(x => new IncidentRiskLevelClosureCalculation
                        {
                            IncidentRiskLevelId = x.IncidentRiskLevelId,
                            IncidentRiskLevel = x.IncidentRiskLevel,
                            ActionToBeTaken = x.ActionToBeTaken,
                            BackgroundColorCode = x.BackgroundColorCode,
                            IsRCARequired = x.IsRCARequired,
                            RCAStatus = "Not Completed"
                        }).FirstOrDefault();

                    if (incidentRiskLevelClosure.incidentRiskLevelClosure == null) incidentRiskLevelClosure.Message = "Incident Risk Level Not Found";
                }

                return incidentRiskLevelClosure;
            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(incidentRiskLevelClosureParams.ModuleId, incidentRiskLevelClosureParams.MenuId, "GetIncidentRiskLevel - Repository", ex.Message, ex.StackTrace, incidentRiskLevelClosureParams.LoginUserId);
                throw;
            }
        }
        #endregion

        #region View
        public async Task<IncidentClosureView> GetIncidentClosureViewData(long IncidentId, int ModuleId, int MenuId, long LoginUserId)
        {
            try
            {
                var query = _context.IncidentClosure.AsQueryable();
                //To check ListingTabNo to fetch Drafted List or To be Resubmitted List

                // Apply optional filters dynamically
                var filters = new List<Expression<Func<IncidentClosure, bool>>>
                {
                    c => c.IsDelete == false &&  c.ClosureStatus == "Completed"
                };

                // Apply all filters to the query
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }

                var resultQuery = from R in query
                                  where R.IncidentId == IncidentId && R.IsDelete == false
                                  join I in _context.ReportIncident on R.IncidentId equals I.IncidentId
                                  join IA in _context.IncidentApproval on I.IncidentId equals IA.IncidentId
                                  join D in _context.DepartmentMaster on IA.DepartmentId equals D.DepartmentId
                                  join F in _context.Facility on R.FacilityId equals F.FacilityId
                                  join C in _context.Company on F.CompanyId equals C.CompanyId
                                  join MCG in _context.MainCategory on R.MainCategoryId equals MCG.MainCategoryId into mainGroup
                                  from MC in mainGroup.DefaultIfEmpty()
                                  join SCG in _context.IncidentSubCategory on R.SubCategoryId equals SCG.SubCategoryId into subGroup
                                  from SC in subGroup.DefaultIfEmpty()
                                  join ID in _context.IncidentDetail on R.IncidentDetailId equals ID.IncidentDetailId into detailsGroup
                                  from incidentDetail in detailsGroup.DefaultIfEmpty() // Left join for IncidentDetail
                                  join AC in _context.AffectedCategory on R.AffectedCategoryId equals AC.AffectedCategoryId into AffectedCategoryGroup
                                  from affectedCategory in AffectedCategoryGroup.DefaultIfEmpty() // Left join for Affected Category
                                  join ITG in _context.IncidentType on R.IncidentTypeId equals ITG.IncidentTypeId into INCTypeGroup
                                  from IT in INCTypeGroup.DefaultIfEmpty()
                                  join HLG in _context.IncidentHarmLevel on R.IncidentHarmLevelId equals HLG.IncidentHarmLevelId into HarmGroup
                                  from HL in HarmGroup.DefaultIfEmpty()
                                  join jawda in _context.JAWDAIncidentLevel on R.JAWDALevelId equals jawda.JAWDALevelId into JAWDAGroup
                                  from JL in JAWDAGroup.DefaultIfEmpty() // Left join 
                                  join likeHD in _context.Likelihood on R.LikelihoodId equals likeHD.LikelihoodId into likeHDGroup
                                  from LD in likeHDGroup.DefaultIfEmpty() // Left join 
                                  join INCRisk in _context.IncidentRiskLevel on R.IncidentRiskLevelId equals INCRisk.IncidentRiskLevelId into IncRiskGroup
                                  from IRL in IncRiskGroup.DefaultIfEmpty() // Left join 
                                  join CAAFF in _context.CategoryAffected on R.CategoryAffectedId equals CAAFF.CategoryAffectedId into CAAFFGroup
                                  from CA in CAAFFGroup.DefaultIfEmpty() // Left join 
                                  join ConLev in _context.ConsequenceLevel on R.ConsequenceLevelId equals ConLev.ConsequenceLevelId into ConLevGroup
                                  from CL in ConLevGroup.DefaultIfEmpty() // Left join 

                                  select new IncidentClosureView
                                  {
                                      IncidentClosureId = R.IncidentClosureId,
                                      IncidentId = R.IncidentId,
                                      IncidentNo = I.IncidentNo,
                                      FacilityId = R.FacilityId,
                                      IncidentTypeId = R.IncidentTypeId,
                                      IncidentType = IT.IncidentTypeName,
                                      ClinicalType = R.ClinicalType,
                                      AffectedCategoryId = R.AffectedCategoryId ?? 0,
                                      AffectedCategory = affectedCategory.AffectedCategory,
                                      AffectedCategoryCode = affectedCategory.AffectedCategoryCode,
                                      MainCategoryId = R.MainCategoryId,
                                      MainCategory = MC.MainCategory,
                                      MainCategoryCode = MC.MainCategoryCode,
                                      SubCategoryId = R.SubCategoryId,
                                      SubCategory = SC.SubCategory,
                                      SubCategoryCode = SC.SubCategoryCode,
                                      IncidentDetailId = R.IncidentDetailId,
                                      IncidentDetail = incidentDetail.IncidentDetail,
                                      IncidentDetailCode = incidentDetail.IncidentDetailCode,
                                      OthersName = R.OthersName,
                                      IncidentHarmLevel = HL.IncidentHarmLevel,
                                      IncidentHarmLevelId = R.IncidentHarmLevelId,
                                      IncidentClosureTATId = R.IncidentClosureTATId,
                                      ClosureTATDays = R.ClosureTATDays,
                                      SkipRCA = R.SkipRCA,
                                      ContributingDepartmentId = R.ContributingDepartmentId,
                                      JAWDALevelId = R.JAWDALevelId,
                                      JAWDALevel = JL.JAWDALevel,
                                      IncidentReason = R.IncidentReason,
                                      LessonLearned = R.LessonLearned,
                                      TBDCommittee = R.TBDCommittee,
                                      ReportExternalBody = R.ReportExternalBody,
                                      ExternalBody = R.ExternalBody,
                                      Remarks = R.Remarks,
                                      LikelihoodId = R.LikelihoodId,
                                      Likelihood = LD.Likelihood,
                                      IncidentRiskLevelId = R.IncidentRiskLevelId,
                                      IncidentRiskLevel = IRL.IncidentRiskLevel,
                                      CategoryAffectedId = R.CategoryAffectedId,
                                      CategoryAffected = CA.CategoryAffected,
                                      ConsequenceLevelId = R.ConsequenceLevelId,
                                      ConsequenceLevel = CL.ConsequenceLevel,
                                      FishboneAutogenFileName = R.FishboneAutogenFileName,
                                      FishboneAutogenFilePath = R.FishboneAutogenFilePath,
                                      FishboneOriginalFileName = R.FishboneOriginalFileName,
                                      FishboneOriginalFilePath = R.FishboneOriginalFilePath,
                                      IsRCACompleted = R.IsRCACompleted,
                                      IsRCARequired = R.IsRCARequired,
                                  };

                var resultList = await resultQuery.FirstOrDefaultAsync();

                if (resultList != null)
                {
                    if (resultList.ContributingDepartmentId != null)
                    {
                        var contributingDeptIds = resultList.ContributingDepartmentId.Split(",").Select(x => int.Parse(x)).ToList();
                        var contributingDeptNames = _context.DepartmentMaster.Where(x => contributingDeptIds.Contains(x.DepartmentId)).Select(x => x.DepartmentName).ToList();
                        resultList.ContributingDepartments = string.Join("~", contributingDeptNames);
                    }

                    if (resultList.ReportExternalBody == "Yes" && resultList.ExternalBody != null)
                    {
                        var reportExternalIds = resultList.ExternalBody.Split(",").Select(x => int.Parse(x)).ToList();
                        var reportExternalNames = _context.ReportToExternalBody.Where(x => reportExternalIds.Contains(x.ExternalBodyId)).Select(x => x.ExternalBody).ToList();
                        resultList.ExternalBodys = string.Join("~", reportExternalNames);
                    }

                    if (resultList.IncidentDetailId != null)
                    {
                        resultList.reoccurrenceDetails = GetReoccurrenceDetails(resultList.FacilityId, ModuleId, MenuId, LoginUserId, (long)resultList.IncidentDetailId).Result;
                        if (resultList.reoccurrenceDetails.Count > 0)
                        {
                            resultList.IncidentReoccurence = "Yes";
                        }
                        else { resultList.IncidentReoccurence = "No"; }
                    }

                    MainCategoryQuestionsParams mainCategoryQuestionsParams = new MainCategoryQuestionsParams();
                    mainCategoryQuestionsParams.MainCategoryId = resultList.MainCategoryId ?? 0; mainCategoryQuestionsParams.MenuId = 30; mainCategoryQuestionsParams.FacilityId = resultList.FacilityId;
                    mainCategoryQuestionsParams.PageModuleId = ModuleId; mainCategoryQuestionsParams.MenuId = MenuId; mainCategoryQuestionsParams.LoginUserId = LoginUserId;

                    resultList.mainCategoryMetaData = _mainCategoryQuestionsRepository.GetFormBuilderData(mainCategoryQuestionsParams).Result;

                    SubCategoryQuestionsParams subCategoryQuestionsParams = new SubCategoryQuestionsParams();
                    subCategoryQuestionsParams.SubCategoryId = resultList.SubCategoryId ?? 0; subCategoryQuestionsParams.MenuId = 30; subCategoryQuestionsParams.FacilityId = resultList.FacilityId;
                    subCategoryQuestionsParams.PageModuleId = ModuleId; subCategoryQuestionsParams.MenuId = MenuId; subCategoryQuestionsParams.LoginUserId = LoginUserId;

                    resultList.subCategoryMetaData = _subCategoryQuestionsRepository.GetFormBuilderData(subCategoryQuestionsParams).Result;

                    IncidentDetailQuestionsParams incidentDetailQuestionsParams = new IncidentDetailQuestionsParams();
                    incidentDetailQuestionsParams.IncidentDetailId = resultList.IncidentDetailId ?? 0; incidentDetailQuestionsParams.MenuId = 30; incidentDetailQuestionsParams.FacilityId = resultList.FacilityId;
                    incidentDetailQuestionsParams.PageModuleId = ModuleId; incidentDetailQuestionsParams.MenuId = MenuId; incidentDetailQuestionsParams.LoginUserId = LoginUserId;

                    resultList.incidentDetailMetaData = _incidentDetailQuestionsRepository.GetFormBuilderData(incidentDetailQuestionsParams).Result;
                    resultList.allQuestionMetaData = _incidentClosure_FormBuilderDataRepository.GetFormBuilderQuestions(resultList.IncidentClosureId, ModuleId, MenuId, LoginUserId).Result;
                    resultList.contributingFactors = _incidentClosure_ContributingFactorRepository.GetContributingFactorList(resultList.IncidentClosureId, ModuleId, MenuId, LoginUserId).Result;

                    if (resultList.ContributingDepartmentId != null)
                    {
                        var splitData = resultList.ContributingDepartmentId.Split(",").Select(x => int.Parse(x)).ToList();
                        var departmentList = _context.DepartmentMaster.Where(x => splitData.Contains(x.DepartmentId)).Select(x => x.DepartmentName).ToList();
                        resultList.ContributingDepartments = string.Join("~", departmentList);
                    }

                    resultList.NegligenceStaffList = _incidentClosure_NegligenceStaffRepository.GetNegligenceStaffList(resultList.IncidentClosureId, ModuleId, MenuId, LoginUserId).Result;
                    resultList.reoccurrenceLog = _incidentClosure_ReoccurrenceLogRepository.GetReoccurrenceLog(resultList.IncidentClosureId, ModuleId, MenuId, LoginUserId).Result;
                    resultList.actionsList = _incidentClosure_ActionsRepository.GetActionsList(resultList.IncidentClosureId, ModuleId, MenuId, LoginUserId).Result;
                    resultList.attachments = _incidentClosure_AttachmentRepository.GetClosureAttachmentList(resultList.IncidentClosureId, ModuleId, MenuId, LoginUserId).Result;
                    resultList.incidentRiskLevelClosure = _incidentClosure_IncidentRiskLevelRepository.GetIncidentRiskLevelClosureList(resultList.IncidentClosureId, ModuleId, MenuId, LoginUserId).Result;

                    var allDefinitionData = GetAllDefinitionPopup(ModuleId, MenuId, LoginUserId).Result;
                    resultList.jawdaIncidentLevelDefinition = allDefinitionData.jawdaIncidentLevelDefinition;
                    resultList.medicationHarmLevelDefinition = allDefinitionData.medicationHarmLevelDefinition;
                    resultList.LikelihoodDefinition = allDefinitionData.LikelihoodDefinition;
                }

                return resultList;

            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetIncidentClosureViewData - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }

        #endregion

        #region Save
        public async Task<ClosureSave> SaveClosure(ClosureSave closureSave, List<IncidentClosure_Attachment> incidentClosure_Attachment)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    int incidentRiskLevelId = 0;
                    var statusId = _context.IncidentStatus.Where(x => x.IncidentStatus == "Closure Completed").Select(x => x.IncidentStatusId).FirstOrDefault();

                    IncidentClosure incidentClosure = _context.IncidentClosure.Where(x => x.IncidentClosureId == closureSave.IncidentClosureId).FirstOrDefault();

                    if (incidentClosure.IncidentRiskLevelId != null)
                        incidentRiskLevelId = (int)incidentClosure.IncidentRiskLevelId;

                    var reportIncident = _context.ReportIncident.Where(x => x.IncidentId == incidentClosure.IncidentId).FirstOrDefault();
                    var incidentApproval = _context.IncidentApproval.Where(x => x.IncidentId == incidentClosure.IncidentId && x.IsDelete == false).FirstOrDefault();

                    reportIncident.IncidentStatusId = statusId;

                    incidentClosure.IncidentTypeId = closureSave.IncidentTypeId; incidentClosure.IncidentType = closureSave.IncidentType;
                    incidentClosure.ClinicalType = closureSave.ClinicalType; incidentClosure.JAWDALevelId = closureSave.JAWDALevelId;
                    incidentClosure.JAWDALevel = closureSave.JAWDALevel; incidentClosure.AffectedCategoryId = closureSave.AffectedCategoryId;
                    incidentClosure.AffectedCategory = closureSave.AffectedCategory; incidentClosure.MainCategoryId = closureSave.MainCategoryId;
                    incidentClosure.MainCategory = closureSave.MainCategory; incidentClosure.SubCategoryId = closureSave.SubCategoryId;
                    incidentClosure.SubCategory = closureSave.SubCategory; incidentClosure.IncidentDetailId = closureSave.IncidentDetailId;
                    incidentClosure.IncidentDetail = closureSave.IncidentDetail; incidentClosure.OthersName = closureSave.OthersName;
                    incidentClosure.IncidentReason = closureSave.IncidentReason; incidentClosure.LessonLearned = closureSave.LessonLearned;
                    incidentClosure.IncidentHarmLevelId = closureSave.IncidentHarmLevelId; incidentClosure.IncidentHarmLevel = closureSave.IncidentHarmLevel;
                    incidentClosure.ContributingDepartmentId = closureSave.ContributingDepartmentId; incidentClosure.IncidentReoccurence = closureSave.IncidentReoccurence;
                    incidentClosure.TBDCommittee = closureSave.TBDCommittee; incidentClosure.ReportExternalBody = closureSave.ReportExternalBody;
                    incidentClosure.ExternalBody = closureSave.ExternalBody; incidentClosure.Remarks = closureSave.Remarks;
                    incidentClosure.LikelihoodId = closureSave.LikelihoodId; incidentClosure.Likelihood = closureSave.Likelihood;
                    incidentClosure.IncidentRiskLevelId = closureSave.IncidentRiskLevelId; incidentClosure.IncidentRiskLevel = closureSave.IncidentRiskLevel;
                    incidentClosure.ConsequenceLevelId = closureSave.ConsequenceLevelId; incidentClosure.ConsequenceLevel = closureSave.ConsequenceLevel;
                    incidentClosure.IsRCACompleted = closureSave.IsRCACompleted; incidentClosure.IsRCARequired = closureSave.IsRCARequired;
                    incidentClosure.SkipRCA = closureSave.SkipRCA; incidentClosure.ClosureStatus = closureSave.ClosureStatus;
                    incidentClosure.ModifiedBy = closureSave.LoginUserId; incidentClosure.ModifiedDate = DateTime.Now; incidentClosure.IsSentinel = closureSave.IsSentinel;
                    incidentClosure.SLAPriority = closureSave.SLAPriority; incidentClosure.ClosureTATDays = closureSave.ClosureTATDays;
                    incidentClosure.IncidentClosureTATId = closureSave.IncidentClosureTATId; incidentClosure.CategoryAffectedId = closureSave.CategoryAffectedId;
                    incidentClosure.CategoryAffected = closureSave.CategoryAffected; incidentClosure.FishboneAutogenFileName = closureSave.FishboneAutogenFileName;
                    incidentClosure.FishboneAutogenFilePath = closureSave.FishboneAutogenFilePath; incidentClosure.FishboneOriginalFileName = closureSave.FishboneOriginalFileName;
                    incidentClosure.FishboneOriginalFilePath = closureSave.FishboneOriginalFilePath; incidentClosure.FishboneAutogenFileName = closureSave.FishboneAutogenFileName;

                    incidentClosure.LoginUserId = closureSave.LoginUserId;
                    incidentClosure.ModuleId = closureSave.ModuleId;
                    incidentClosure.MenuId = closureSave.MenuId;

                    #region Latest Value
                    bool isLatestUpdate = _context.CommonSetupSubMaster.Select(x => x.IsLatestValueUpdate).FirstOrDefault();
                    if (isLatestUpdate && closureSave.ClosureStatus == "Completed")
                    {
                        reportIncident.IncidentTypeId = incidentClosure.IncidentTypeId; reportIncident.IncidentType = incidentClosure.IncidentType;
                        reportIncident.ClinicalType = incidentClosure.ClinicalType; reportIncident.AffectedCategoryId = incidentClosure.AffectedCategoryId; reportIncident.AffectedCategory = incidentClosure.AffectedCategory;
                        reportIncident.MainCategoryId = (int)incidentClosure.MainCategoryId; reportIncident.MainCategory = incidentClosure.MainCategory; reportIncident.SubCategoryId = (int)incidentClosure.SubCategoryId;
                        reportIncident.SubCategory = incidentClosure.SubCategory; reportIncident.IncidentDetailId = (int)incidentClosure.IncidentDetailId; reportIncident.IncidentDetail = incidentClosure.IncidentDetail;
                        reportIncident.OthersName = incidentClosure.OthersName; reportIncident.IncidentHarmLevelId = incidentClosure.IncidentHarmLevelId;
                        reportIncident.IncidentHarmLevel = incidentClosure.IncidentHarmLevel; reportIncident.IsSentinel = incidentClosure.IsSentinel;

                        incidentApproval.IncidentTypeId = incidentClosure.IncidentTypeId; incidentApproval.IncidentType = incidentClosure.IncidentType;
                        incidentApproval.ClinicalType = incidentClosure.ClinicalType; incidentApproval.AffectedCategoryId = incidentClosure.AffectedCategoryId; incidentApproval.AffectedCategory = incidentClosure.AffectedCategory;
                        incidentApproval.MainCategoryId = incidentClosure.MainCategoryId; incidentApproval.MainCategory = incidentClosure.MainCategory; incidentApproval.SubCategoryId = incidentClosure.SubCategoryId;
                        incidentApproval.SubCategory = incidentClosure.SubCategory; incidentApproval.IncidentDetailId = incidentClosure.IncidentDetailId; incidentApproval.IncidentDetail = incidentClosure.IncidentDetail;
                        incidentApproval.OthersName = incidentClosure.OthersName; incidentApproval.IncidentHarmLevelId = incidentClosure.IncidentHarmLevelId;
                        incidentApproval.IncidentHarmLevel = incidentClosure.IncidentHarmLevel; incidentApproval.IsSentinel = incidentClosure.IsSentinel;
                    }
                    #endregion

                    _context.IncidentClosure.Update(incidentClosure);

                    if (closureSave.ClosureStatus == "Completed")
                    {
                        _context.ReportIncident.Update(reportIncident);
                        _context.IncidentApproval.Update(incidentApproval);
                    }

                    await _context.SaveChangesAsync();

                    #region Sub Tables
                    var oldDataRL = _context.IncidentClosure_ReoccurrenceLog.Where(x => x.IncidentClosureId == closureSave.IncidentClosureId).ToList();

                    foreach (var OD in oldDataRL)
                    {
                        _context.IncidentClosure_ReoccurrenceLog.Remove(OD);
                        await _context.SaveChangesAsync();
                    }

                    foreach (var ND in closureSave.IncidentClosure_ReoccurrenceLog)
                    {
                        IncidentClosure_ReoccurrenceLog newData = new IncidentClosure_ReoccurrenceLog();

                        newData.IncidentNo = ND.IncidentNo; newData.IncidentDetailId = ND.IncidentDetailId; newData.IncidentDetail = ND.IncidentDetail;
                        newData.IncidentDate = ND.IncidentDate; newData.LocationDetails = ND.LocationDetails; newData.IncidentReason = ND.IncidentReason;
                        newData.Recommendation = ND.Recommendation; newData.IsDelete = false; newData.IncidentClosureId = closureSave.IncidentClosureId;

                        _context.IncidentClosure_ReoccurrenceLog.Add(newData);
                        await _context.SaveChangesAsync();
                    }

                    var oldDataCF = _context.IncidentClosure_ContributingFactor.Where(x => x.IncidentClosureId == closureSave.IncidentClosureId).ToList();

                    foreach (var OD in oldDataCF)
                    {
                        _context.IncidentClosure_ContributingFactor.Remove(OD);
                        await _context.SaveChangesAsync();
                    }

                    foreach (var ND in closureSave.IncidentClosure_ContributingFactor)
                    {
                        IncidentClosure_ContributingFactor newData = new IncidentClosure_ContributingFactor();

                        newData.MainFactorId = ND.MainFactorId; newData.SubFactorId = ND.SubFactorId;
                        newData.IsDelete = false; newData.IncidentClosureId = closureSave.IncidentClosureId;

                        _context.IncidentClosure_ContributingFactor.Add(newData);
                        await _context.SaveChangesAsync();
                    }

                    var oldDataIRL = _context.IncidentClosure_IncidentRiskLevel.Where(x => x.IncidentClosureId == closureSave.IncidentClosureId).ToList();

                    foreach (var OD in oldDataIRL)
                    {
                        _context.IncidentClosure_IncidentRiskLevel.Remove(OD);
                        await _context.SaveChangesAsync();
                    }

                    foreach (var ND in closureSave.incidentClosure_IncidentRiskLevel)
                    {
                        IncidentClosure_IncidentRiskLevel newData = new IncidentClosure_IncidentRiskLevel();

                        newData.CategoryAffectedId = ND.CategoryAffectedId; newData.ConsequenceLevelId = ND.ConsequenceLevelId;
                        newData.ConsequenceId = ND.ConsequenceId;
                        newData.IsDelete = false; newData.IncidentClosureId = closureSave.IncidentClosureId;

                        _context.IncidentClosure_IncidentRiskLevel.Add(newData);
                        await _context.SaveChangesAsync();
                    }

                    var oldDataNS = _context.IncidentClosure_NegligenceStaff.Where(x => x.IncidentClosureId == closureSave.IncidentClosureId).ToList();

                    foreach (var OD in oldDataNS)
                    {
                        _context.IncidentClosure_NegligenceStaff.Remove(OD);
                        await _context.SaveChangesAsync();
                    }

                    foreach (var ND in closureSave.IncidentClosure_NegligenceStaff)
                    {
                        IncidentClosure_NegligenceStaff newData = new IncidentClosure_NegligenceStaff();

                        newData.StaffNegligenceId = ND.StaffNegligenceId; newData.UserId = ND.UserId;
                        newData.IsDelete = false; newData.IncidentClosureId = closureSave.IncidentClosureId;

                        _context.IncidentClosure_NegligenceStaff.Add(newData);
                        await _context.SaveChangesAsync();
                    }

                    var oldDataA = _context.IncidentClosure_Actions.Where(x => x.IncidentClosureId == closureSave.IncidentClosureId).ToList();

                    foreach (var OD in oldDataA)
                    {
                        OD.IsDelete = true;
                        _context.IncidentClosure_Actions.Update(OD);
                        await _context.SaveChangesAsync();
                    }

                    foreach (var ND in closureSave.IncidentClosure_Actions)
                    {
                        IncidentClosure_Actions newData = new IncidentClosure_Actions();

                        newData.RowNo = ND.RowNo; newData.TaskAssigned = ND.TaskAssigned; newData.TargetDate = ND.TargetDate;
                        newData.UserId = ND.UserId;
                        newData.IsDelete = false; newData.IncidentClosureId = closureSave.IncidentClosureId;

                        _context.IncidentClosure_Actions.Add(newData);
                        await _context.SaveChangesAsync();
                    }

                    var oldDataFBD = _context.IncidentClosure_FormBuilderData.Where(x => x.IncidentClosureId == closureSave.IncidentClosureId).FirstOrDefault();

                    if (oldDataFBD != null)
                    {
                        if (closureSave.allQuestionMetaData != null)
                        {
                            if (closureSave.allQuestionMetaData.mainCategoryFormData.Count > 0)
                            {
                                oldDataFBD.MainCategoryFormData = JsonConvert.SerializeObject(closureSave.allQuestionMetaData.mainCategoryFormData);
                            }
                            else
                            {
                                oldDataFBD.MainCategoryFormData = null;
                            }

                            if (closureSave.allQuestionMetaData.mainCategoryFormValueData.Count > 0)
                            {
                                oldDataFBD.MainCategoryFormValue = JsonConvert.SerializeObject(closureSave.allQuestionMetaData.mainCategoryFormValueData);
                            }
                            else
                            {
                                oldDataFBD.MainCategoryFormValue = null;
                            }

                            if (closureSave.allQuestionMetaData.subCategoryFormData.Count > 0)
                            {
                                oldDataFBD.SubCategoryFormData = JsonConvert.SerializeObject(closureSave.allQuestionMetaData.subCategoryFormData);
                            }
                            else
                            {
                                oldDataFBD.SubCategoryFormData = null;
                            }

                            if (closureSave.allQuestionMetaData.subCategoryFormValueData.Count > 0)
                            {
                                oldDataFBD.SubCategoryFormValue = JsonConvert.SerializeObject(closureSave.allQuestionMetaData.subCategoryFormValueData);
                            }
                            else
                            {
                                oldDataFBD.SubCategoryFormValue = null;
                            }

                            if (closureSave.allQuestionMetaData.incidentDetailFormData.Count > 0)
                            {
                                oldDataFBD.IncidentDetailFormData = JsonConvert.SerializeObject(closureSave.allQuestionMetaData.incidentDetailFormData);
                            }
                            else
                            {
                                oldDataFBD.IncidentDetailFormData = null;
                            }

                            if (closureSave.allQuestionMetaData.incidentDetailFormValueData.Count > 0)
                            {
                                oldDataFBD.IncidentDetailFormValue = JsonConvert.SerializeObject(closureSave.allQuestionMetaData.incidentDetailFormValueData);
                            }
                            else
                            {
                                oldDataFBD.IncidentDetailFormValue = null;
                            }

                            _context.IncidentClosure_FormBuilderData.Update(oldDataFBD);
                            await _context.SaveChangesAsync();
                        }
                        else
                        {
                            _context.IncidentClosure_FormBuilderData.Remove(oldDataFBD);
                            await _context.SaveChangesAsync();
                        }
                    }
                    else
                    {
                        IncidentClosure_FormBuilderData newData = new IncidentClosure_FormBuilderData();

                        if (closureSave.allQuestionMetaData != null)
                        {
                            if (closureSave.allQuestionMetaData.mainCategoryFormData.Count > 0)
                            {
                                newData.MainCategoryFormData = JsonConvert.SerializeObject(closureSave.allQuestionMetaData.mainCategoryFormData);
                            }

                            if (closureSave.allQuestionMetaData.mainCategoryFormValueData.Count > 0)
                            {
                                newData.MainCategoryFormValue = JsonConvert.SerializeObject(closureSave.allQuestionMetaData.mainCategoryFormValueData);
                            }

                            if (closureSave.allQuestionMetaData.subCategoryFormData.Count > 0)
                            {
                                newData.SubCategoryFormData = JsonConvert.SerializeObject(closureSave.allQuestionMetaData.subCategoryFormData);
                            }

                            if (closureSave.allQuestionMetaData.subCategoryFormValueData.Count > 0)
                            {
                                newData.SubCategoryFormValue = JsonConvert.SerializeObject(closureSave.allQuestionMetaData.subCategoryFormValueData);
                            }

                            if (closureSave.allQuestionMetaData.incidentDetailFormData.Count > 0)
                            {
                                newData.IncidentDetailFormData = JsonConvert.SerializeObject(closureSave.allQuestionMetaData.incidentDetailFormData);
                            }

                            if (closureSave.allQuestionMetaData.incidentDetailFormValueData.Count > 0)
                            {
                                newData.IncidentDetailFormValue = JsonConvert.SerializeObject(closureSave.allQuestionMetaData.incidentDetailFormValueData);
                            }

                            newData.IncidentClosureId = closureSave.IncidentClosureId;
                            _context.IncidentClosure_FormBuilderData.Add(newData);
                            await _context.SaveChangesAsync();
                        }
                    }

                    var oldDataAtt = _context.IncidentClosure_Attachment.Where(x => x.IncidentClosureId == closureSave.IncidentClosureId).ToList();

                    foreach (var OD in oldDataAtt)
                    {
                        _context.IncidentClosure_Attachment.Remove(OD);
                        await _context.SaveChangesAsync();
                    }

                    foreach (var ND in incidentClosure_Attachment)
                    {
                        _context.IncidentClosure_Attachment.Add(ND);
                        await _context.SaveChangesAsync();
                    }
                    #endregion

                    #region RCA
                    if (!incidentClosure.IsFillRCA && (incidentClosure.SkipRCA || !incidentClosure.IsRCARequired || incidentRiskLevelId != closureSave.IncidentRiskLevelId))
                    {
                        var rcaHeader = _context.IncidentRCA.Where(x => x.IncidentClosureId == closureSave.IncidentClosureId).FirstOrDefault();

                        if (rcaHeader != null)
                        {
                            var rcaQues = _context.IncidentRCA_QA.Where(x => x.IsDelete == false && x.RCAId == rcaHeader.RCAId).ToList();

                            foreach (var oldData in rcaQues)
                            {
                                _context.IncidentRCA_QA.Remove(oldData);
                                await _context.SaveChangesAsync();
                            }

                            var rcaEvent = _context.IncidentRCA_EventSequence.Where(x => x.IsDelete == false && x.RCAId == rcaHeader.RCAId).ToList();

                            foreach (var oldData in rcaEvent)
                            {
                                _context.IncidentRCA_EventSequence.Remove(oldData);
                                await _context.SaveChangesAsync();
                            }

                            var rcaAttachment = _context.IncidentRCA_Attachment.Where(x => x.IsDelete == false && x.RCAId == rcaHeader.RCAId).ToList();

                            foreach (var oldData in rcaAttachment)
                            {
                                _context.IncidentRCA_Attachment.Remove(oldData);
                                await _context.SaveChangesAsync();
                            }

                            var rcaActions = _context.IncidentRCA_Actions.Where(x => x.IsDelete == false && x.RCAId == rcaHeader.RCAId).ToList();

                            foreach (var oldData in rcaActions)
                            {
                                _context.IncidentRCA_Actions.Remove(oldData);
                                await _context.SaveChangesAsync();
                            }

                            _context.IncidentRCA.Remove(rcaHeader);
                            await _context.SaveChangesAsync();
                        }

                        if (incidentClosure.IsRCARequired)
                        {
                            IncidentRCA incidentRCA = new IncidentRCA();
                            incidentRCA.IncidentId = incidentClosure.IncidentId; incidentRCA.IncidentClosureId = incidentClosure.IncidentClosureId;
                            incidentRCA.FacilityId = incidentClosure.FacilityId; incidentRCA.RCAEntryDate = DateTime.Now;
                            incidentRCA.RCAStatus = "Pending"; incidentRCA.IsFillRCA = false; incidentRCA.CreatedBy = incidentClosure.LoginUserId;
                            incidentRCA.CreatedDate = DateTime.Now;

                            _context.IncidentRCA.Add(incidentRCA);
                            await _context.SaveChangesAsync();
                        }
                    }
                    #endregion

                    #region Data Auto Complete
                    if (incidentClosure.IsAnyInvestigate && closureSave.ClosureStatus == "Completed")
                    {
                        var investigation = _context.IncidentInvestigationMaster.Where(x => x.IncidentId == incidentClosure.IncidentId
                        && x.IsDelete == false && (x.InvestigationStatus != "Completed" || x.IsRejected == true)).ToList();

                        foreach (var investigate in investigation)
                        {
                            string status = "Auto Completed";

                            var opinions = _context.IncidentOpinion.Where(x => x.IncidentId == investigate.IncidentId
                            && x.RequestorType == "Investigator" && x.RequestedUserId == investigate.InvestigatorId).ToList();

                            foreach (var opinion in opinions)
                            {
                                opinion.OpinionStatus = "Completed"; opinion.ReplyStatus = "Not Responded";

                                _context.IncidentOpinion.Update(opinion);
                                await _context.SaveChangesAsync();
                            }

                            if (investigate.InvestigationStatus == "Rejected") status = "Re-Submission Auto Completed";
                            investigate.InvestigationStatus = status; investigate.ModifiedDate = DateTime.Now; investigate.ModifiedBy = closureSave.LoginUserId;

                            if (investigate.InvestigationStatus == "Rejected")
                            {
                                var invesApproval = _context.IncidentInvestigationApproval.Where(x => x.IncidentInvestigationId == investigate.IncidentInvestigationId
                                && x.IsDelete == false).FirstOrDefault();

                                invesApproval.IsEdited = true;

                                _context.IncidentInvestigationApproval.Update(invesApproval);
                            }
                            else
                            {
                                IncidentInvestigationApproval incidentInvestigationApproval = new IncidentInvestigationApproval();

                                incidentInvestigationApproval.IncidentInvestigationId = investigate.IncidentInvestigationId; incidentInvestigationApproval.IncidentId = investigate.IncidentId;
                                incidentInvestigationApproval.FacilityId = investigate.FacilityId; incidentInvestigationApproval.InvestigatorId = investigate.InvestigatorId;
                                incidentInvestigationApproval.InvestigationApprovalUserId = closureSave.LoginUserId; incidentInvestigationApproval.InvestigationApprovedDate = DateTime.Now;
                                incidentInvestigationApproval.ApproverRemarks = ""; incidentInvestigationApproval.ApproverStatus = "Approved";
                                incidentInvestigationApproval.CreatedBy = closureSave.LoginUserId; incidentInvestigationApproval.CreatedDate = DateTime.Now;
                                incidentInvestigationApproval.ModifiedBy = closureSave.LoginUserId; incidentInvestigationApproval.ModifiedDate = DateTime.Now;

                                _context.IncidentInvestigationApproval.Add(incidentInvestigationApproval);
                            }
                            _context.IncidentInvestigationMaster.Update(investigate);
                            await _context.SaveChangesAsync();
                        }
                    }
                    #endregion

                    // Commit the transaction if everything is successful
                    await transaction.CommitAsync();

                    if (closureSave.ClosureStatus == "Completed")
                    {
                        AdditionalFields additionalFields = new AdditionalFields();

                        var websiteURL = await _context.Facility.Where(f => f.FacilityId == incidentClosure.FacilityId).Select(f => f.WebsiteURL).FirstOrDefaultAsync();
                        var contributingSubIDs = closureSave.IncidentClosure_ContributingFactor.Select(x => x.SubFactorId).ToList();
                        var contributingSubFactors = _context.ContributingSubFactor.Where(x => contributingSubIDs.Contains(x.SubFactorId)).Select(x => x.ContributingSubFactor).ToList();

                        additionalFields.LocationDetails = incidentApproval.LocationDetials;
                        additionalFields.DepartmentName = _context.DepartmentMaster.Where(x => x.DepartmentId == incidentApproval.DepartmentId).Select(x => x.DepartmentName).FirstOrDefault();
                        additionalFields.ContributingFactor = string.Join(",", contributingSubFactors);
                        
                        await IncidentClosureMailTrigger(incidentClosure, reportIncident, additionalFields);
                        await IncidentActionRequestMailTrigger(incidentClosure, reportIncident, additionalFields, websiteURL);
                        await IncidentActionAssignedMailTrigger(incidentClosure, reportIncident, additionalFields);
                    }

                    return closureSave;
                }
                catch (DbUpdateException ex)
                {
                    // Handle any other non-DbUpdateException errors
                    await transaction.RollbackAsync();

                    await _errorLogService.LogErrorAsync(closureSave.ModuleId, closureSave.MenuId, "SaveClosure - Repository", ex.Message, ex.StackTrace, closureSave.LoginUserId);
                    throw;
                }
            }
        }
        public async Task<FillRCAClosureSave> FillRCA(FillRCAClosureSave fillRCASave, List<IncidentClosure_Attachment> incidentClosure_Attachment)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    var statusId = _context.IncidentStatus.Where(x => x.IncidentStatus == "RCA Pending").Select(x => x.IncidentStatusId).FirstOrDefault();

                    IncidentClosure incidentClosure = _context.IncidentClosure.Where(x => x.IncidentClosureId == fillRCASave.IncidentClosureId).FirstOrDefault();

                    var reportIncident = _context.ReportIncident.Where(x => x.IncidentId == incidentClosure.IncidentId).FirstOrDefault();

                    reportIncident.IncidentStatusId = statusId;

                    incidentClosure.IncidentTypeId = fillRCASave.IncidentTypeId; incidentClosure.IncidentType = fillRCASave.IncidentType;
                    incidentClosure.ClinicalType = fillRCASave.ClinicalType; incidentClosure.JAWDALevelId = fillRCASave.JAWDALevelId;
                    incidentClosure.JAWDALevel = fillRCASave.JAWDALevel; incidentClosure.AffectedCategoryId = fillRCASave.AffectedCategoryId;
                    incidentClosure.AffectedCategory = fillRCASave.AffectedCategory; incidentClosure.MainCategoryId = fillRCASave.MainCategoryId;
                    incidentClosure.MainCategory = fillRCASave.MainCategory; incidentClosure.SubCategoryId = fillRCASave.SubCategoryId;
                    incidentClosure.SubCategory = fillRCASave.SubCategory; incidentClosure.IncidentDetailId = fillRCASave.IncidentDetailId;
                    incidentClosure.IncidentDetail = fillRCASave.IncidentDetail; incidentClosure.OthersName = fillRCASave.OthersName;
                    incidentClosure.IncidentReason = fillRCASave.IncidentReason; incidentClosure.LessonLearned = fillRCASave.LessonLearned;
                    incidentClosure.IncidentHarmLevelId = fillRCASave.IncidentHarmLevelId; incidentClosure.IncidentHarmLevel = fillRCASave.IncidentHarmLevel;
                    incidentClosure.ContributingDepartmentId = fillRCASave.ContributingDepartmentId; incidentClosure.IncidentReoccurence = fillRCASave.IncidentReoccurence;
                    incidentClosure.TBDCommittee = fillRCASave.TBDCommittee; incidentClosure.ReportExternalBody = fillRCASave.ReportExternalBody;
                    incidentClosure.ExternalBody = fillRCASave.ExternalBody; incidentClosure.Remarks = fillRCASave.Remarks;
                    incidentClosure.LikelihoodId = fillRCASave.LikelihoodId; incidentClosure.Likelihood = fillRCASave.Likelihood;
                    incidentClosure.IncidentRiskLevelId = fillRCASave.IncidentRiskLevelId; incidentClosure.IncidentRiskLevel = fillRCASave.IncidentRiskLevel;
                    incidentClosure.ConsequenceLevelId = fillRCASave.ConsequenceLevelId; incidentClosure.ConsequenceLevel = fillRCASave.ConsequenceLevel;
                    incidentClosure.IsRCACompleted = false; incidentClosure.IsRCARequired = true;
                    incidentClosure.SkipRCA = false; incidentClosure.ClosureStatus = "Draft";
                    incidentClosure.ModifiedBy = fillRCASave.LoginUserId; incidentClosure.ModifiedDate = DateTime.Now; incidentClosure.IsSentinel = fillRCASave.IsSentinel;
                    incidentClosure.SLAPriority = fillRCASave.SLAPriority; incidentClosure.ClosureTATDays = fillRCASave.ClosureTATDays;
                    incidentClosure.IncidentClosureTATId = fillRCASave.IncidentClosureTATId; incidentClosure.CategoryAffectedId = fillRCASave.CategoryAffectedId;
                    incidentClosure.CategoryAffected = fillRCASave.CategoryAffected; incidentClosure.FishboneAutogenFileName = fillRCASave.FishboneAutogenFileName;
                    incidentClosure.FishboneAutogenFilePath = fillRCASave.FishboneAutogenFilePath; incidentClosure.FishboneOriginalFileName = fillRCASave.FishboneOriginalFileName;
                    incidentClosure.FishboneOriginalFilePath = fillRCASave.FishboneOriginalFilePath; incidentClosure.FishboneAutogenFileName = fillRCASave.FishboneAutogenFileName;

                    incidentClosure.LoginUserId = fillRCASave.LoginUserId;
                    incidentClosure.ModuleId = fillRCASave.ModuleId;
                    incidentClosure.MenuId = fillRCASave.MenuId;

                    _context.IncidentClosure.Update(incidentClosure);
                    _context.ReportIncident.Update(reportIncident);
                    await _context.SaveChangesAsync();

                    #region Sub Tables
                    var oldDataRL = _context.IncidentClosure_ReoccurrenceLog.Where(x => x.IncidentClosureId == fillRCASave.IncidentClosureId).ToList();

                    foreach (var OD in oldDataRL)
                    {
                        _context.IncidentClosure_ReoccurrenceLog.Remove(OD);
                        await _context.SaveChangesAsync();
                    }

                    foreach (var ND in fillRCASave.IncidentClosure_ReoccurrenceLog)
                    {
                        IncidentClosure_ReoccurrenceLog newData = new IncidentClosure_ReoccurrenceLog();

                        newData.IncidentNo = ND.IncidentNo; newData.IncidentDetailId = ND.IncidentDetailId; newData.IncidentDetail = ND.IncidentDetail;
                        newData.IncidentDate = ND.IncidentDate; newData.LocationDetails = ND.LocationDetails; newData.IncidentReason = ND.IncidentReason;
                        newData.Recommendation = ND.Recommendation; newData.IsDelete = false; newData.IncidentClosureId = fillRCASave.IncidentClosureId;

                        _context.IncidentClosure_ReoccurrenceLog.Add(newData);
                        await _context.SaveChangesAsync();
                    }

                    var oldDataCF = _context.IncidentClosure_ContributingFactor.Where(x => x.IncidentClosureId == fillRCASave.IncidentClosureId).ToList();

                    foreach (var OD in oldDataCF)
                    {
                        _context.IncidentClosure_ContributingFactor.Remove(OD);
                        await _context.SaveChangesAsync();
                    }

                    foreach (var ND in fillRCASave.IncidentClosure_ContributingFactor)
                    {
                        IncidentClosure_ContributingFactor newData = new IncidentClosure_ContributingFactor();

                        newData.MainFactorId = ND.MainFactorId; newData.SubFactorId = ND.SubFactorId;
                        newData.IsDelete = false; newData.IncidentClosureId = fillRCASave.IncidentClosureId;

                        _context.IncidentClosure_ContributingFactor.Add(newData);
                        await _context.SaveChangesAsync();
                    }

                    var oldDataIRL = _context.IncidentClosure_IncidentRiskLevel.Where(x => x.IncidentClosureId == fillRCASave.IncidentClosureId).ToList();

                    foreach (var OD in oldDataIRL)
                    {
                        _context.IncidentClosure_IncidentRiskLevel.Remove(OD);
                        await _context.SaveChangesAsync();
                    }

                    foreach (var ND in fillRCASave.incidentClosure_IncidentRiskLevel)
                    {
                        IncidentClosure_IncidentRiskLevel newData = new IncidentClosure_IncidentRiskLevel();

                        newData.CategoryAffectedId = ND.CategoryAffectedId; newData.ConsequenceLevelId = ND.ConsequenceLevelId;
                        newData.ConsequenceId = ND.ConsequenceId;
                        newData.IsDelete = false; newData.IncidentClosureId = fillRCASave.IncidentClosureId;

                        _context.IncidentClosure_IncidentRiskLevel.Add(newData);
                        await _context.SaveChangesAsync();
                    }

                    var oldDataNS = _context.IncidentClosure_NegligenceStaff.Where(x => x.IncidentClosureId == fillRCASave.IncidentClosureId).ToList();

                    foreach (var OD in oldDataNS)
                    {
                        _context.IncidentClosure_NegligenceStaff.Remove(OD);
                        await _context.SaveChangesAsync();
                    }

                    foreach (var ND in fillRCASave.IncidentClosure_NegligenceStaff)
                    {
                        IncidentClosure_NegligenceStaff newData = new IncidentClosure_NegligenceStaff();

                        newData.StaffNegligenceId = ND.StaffNegligenceId; newData.UserId = ND.UserId;
                        newData.IsDelete = false; newData.IncidentClosureId = fillRCASave.IncidentClosureId;

                        _context.IncidentClosure_NegligenceStaff.Add(newData);
                        await _context.SaveChangesAsync();
                    }

                    var oldDataA = _context.IncidentClosure_Actions.Where(x => x.IncidentClosureId == fillRCASave.IncidentClosureId).ToList();

                    foreach (var OD in oldDataA)
                    {
                        OD.IsDelete = true;
                        _context.IncidentClosure_Actions.Update(OD);
                        await _context.SaveChangesAsync();
                    }

                    foreach (var ND in fillRCASave.IncidentClosure_Actions)
                    {
                        IncidentClosure_Actions newData = new IncidentClosure_Actions();

                        newData.RowNo = ND.RowNo; newData.TaskAssigned = ND.TaskAssigned; newData.TargetDate = ND.TargetDate;
                        newData.UserId = ND.UserId;
                        newData.IsDelete = false; newData.IncidentClosureId = fillRCASave.IncidentClosureId;

                        _context.IncidentClosure_Actions.Add(newData);
                        await _context.SaveChangesAsync();
                    }

                    var oldDataFBD = _context.IncidentClosure_FormBuilderData.Where(x => x.IncidentClosureId == fillRCASave.IncidentClosureId).FirstOrDefault();

                    if (oldDataFBD != null)
                    {
                        if (fillRCASave.allQuestionMetaData != null)
                        {
                            if (fillRCASave.allQuestionMetaData.mainCategoryFormData.Count > 0)
                            {
                                oldDataFBD.MainCategoryFormData = JsonConvert.SerializeObject(fillRCASave.allQuestionMetaData.mainCategoryFormData);
                            }
                            else
                            {
                                oldDataFBD.MainCategoryFormData = null;
                            }

                            if (fillRCASave.allQuestionMetaData.mainCategoryFormValueData.Count > 0)
                            {
                                oldDataFBD.MainCategoryFormValue = JsonConvert.SerializeObject(fillRCASave.allQuestionMetaData.mainCategoryFormValueData);
                            }
                            else
                            {
                                oldDataFBD.MainCategoryFormValue = null;
                            }

                            if (fillRCASave.allQuestionMetaData.subCategoryFormData.Count > 0)
                            {
                                oldDataFBD.SubCategoryFormData = JsonConvert.SerializeObject(fillRCASave.allQuestionMetaData.subCategoryFormData);
                            }
                            else
                            {
                                oldDataFBD.SubCategoryFormData = null;
                            }

                            if (fillRCASave.allQuestionMetaData.subCategoryFormValueData.Count > 0)
                            {
                                oldDataFBD.SubCategoryFormValue = JsonConvert.SerializeObject(fillRCASave.allQuestionMetaData.subCategoryFormValueData);
                            }
                            else
                            {
                                oldDataFBD.SubCategoryFormValue = null;
                            }

                            if (fillRCASave.allQuestionMetaData.incidentDetailFormData.Count > 0)
                            {
                                oldDataFBD.IncidentDetailFormData = JsonConvert.SerializeObject(fillRCASave.allQuestionMetaData.incidentDetailFormData);
                            }
                            else
                            {
                                oldDataFBD.IncidentDetailFormData = null;
                            }

                            if (fillRCASave.allQuestionMetaData.incidentDetailFormValueData.Count > 0)
                            {
                                oldDataFBD.IncidentDetailFormValue = JsonConvert.SerializeObject(fillRCASave.allQuestionMetaData.incidentDetailFormValueData);
                            }
                            else
                            {
                                oldDataFBD.IncidentDetailFormValue = null;
                            }

                            _context.IncidentClosure_FormBuilderData.Update(oldDataFBD);
                            await _context.SaveChangesAsync();
                        }
                        else
                        {
                            _context.IncidentClosure_FormBuilderData.Remove(oldDataFBD);
                            await _context.SaveChangesAsync();
                        }
                    }
                    else
                    {
                        IncidentClosure_FormBuilderData newData = new IncidentClosure_FormBuilderData();

                        if (fillRCASave.allQuestionMetaData != null)
                        {
                            if (fillRCASave.allQuestionMetaData.mainCategoryFormData.Count > 0)
                            {
                                newData.MainCategoryFormData = JsonConvert.SerializeObject(fillRCASave.allQuestionMetaData.mainCategoryFormData);
                            }

                            if (fillRCASave.allQuestionMetaData.mainCategoryFormValueData.Count > 0)
                            {
                                newData.MainCategoryFormValue = JsonConvert.SerializeObject(fillRCASave.allQuestionMetaData.mainCategoryFormValueData);
                            }

                            if (fillRCASave.allQuestionMetaData.subCategoryFormData.Count > 0)
                            {
                                newData.SubCategoryFormData = JsonConvert.SerializeObject(fillRCASave.allQuestionMetaData.subCategoryFormData);
                            }

                            if (fillRCASave.allQuestionMetaData.subCategoryFormValueData.Count > 0)
                            {
                                newData.SubCategoryFormValue = JsonConvert.SerializeObject(fillRCASave.allQuestionMetaData.subCategoryFormValueData);
                            }

                            if (fillRCASave.allQuestionMetaData.incidentDetailFormData.Count > 0)
                            {
                                newData.IncidentDetailFormData = JsonConvert.SerializeObject(fillRCASave.allQuestionMetaData.incidentDetailFormData);
                            }

                            if (fillRCASave.allQuestionMetaData.incidentDetailFormValueData.Count > 0)
                            {
                                newData.IncidentDetailFormValue = JsonConvert.SerializeObject(fillRCASave.allQuestionMetaData.incidentDetailFormValueData);
                            }

                            newData.IncidentClosureId = fillRCASave.IncidentClosureId;
                            _context.IncidentClosure_FormBuilderData.Add(newData);
                            await _context.SaveChangesAsync();
                        }
                    }

                    var oldDataAtt = _context.IncidentClosure_Attachment.Where(x => x.IncidentClosureId == fillRCASave.IncidentClosureId).ToList();

                    foreach (var OD in oldDataAtt)
                    {
                        _context.IncidentClosure_Attachment.Remove(OD);
                        await _context.SaveChangesAsync();
                    }

                    foreach (var ND in incidentClosure_Attachment)
                    {
                        _context.IncidentClosure_Attachment.Add(ND);
                        await _context.SaveChangesAsync();
                    }
                    #endregion

                    #region RCA
                    var rcaHeader = _context.IncidentRCA.Where(x => x.IncidentClosureId == fillRCASave.IncidentClosureId).FirstOrDefault();

                    if (rcaHeader != null) 
                    {
                        var rcaQues = _context.IncidentRCA_QA.Where(x => x.IsDelete == false && x.RCAId == rcaHeader.RCAId).ToList();

                        foreach (var oldData in rcaQues)
                        {
                            _context.IncidentRCA_QA.Remove(oldData);
                            await _context.SaveChangesAsync();
                        }

                        var rcaEvent = _context.IncidentRCA_EventSequence.Where(x => x.IsDelete == false && x.RCAId == rcaHeader.RCAId).ToList();

                        foreach (var oldData in rcaEvent)
                        {
                            _context.IncidentRCA_EventSequence.Remove(oldData);
                            await _context.SaveChangesAsync();
                        }

                        var rcaAttachment = _context.IncidentRCA_Attachment.Where(x => x.IsDelete == false && x.RCAId == rcaHeader.RCAId).ToList();

                        foreach (var oldData in rcaAttachment)
                        {
                            _context.IncidentRCA_Attachment.Remove(oldData);
                            await _context.SaveChangesAsync();
                        }

                        var rcaActions = _context.IncidentRCA_Actions.Where(x => x.IsDelete == false && x.RCAId == rcaHeader.RCAId).ToList();

                        foreach (var oldData in rcaActions)
                        {
                            _context.IncidentRCA_Actions.Remove(oldData);
                            await _context.SaveChangesAsync();
                        }

                        _context.IncidentRCA.Remove(rcaHeader);
                        await _context.SaveChangesAsync();
                    }

                    IncidentRCA incidentRCA = new IncidentRCA();
                    incidentRCA.IncidentId = incidentClosure.IncidentId; incidentRCA.IncidentClosureId = incidentClosure.IncidentClosureId;
                    incidentRCA.FacilityId = incidentClosure.FacilityId; incidentRCA.RCAEntryDate = DateTime.Now;
                    incidentRCA.RCAStatus = "Pending"; incidentRCA.IsFillRCA = false; incidentRCA.CreatedBy = incidentClosure.LoginUserId;
                    incidentRCA.CreatedDate = DateTime.Now;

                    _context.IncidentRCA.Add(incidentRCA);
                    await _context.SaveChangesAsync();
                    #endregion

                    // Commit the transaction if everything is successful
                    await transaction.CommitAsync();

                    return fillRCASave;
                }
                catch (DbUpdateException ex)
                {
                    // Handle any other non-DbUpdateException errors
                    await transaction.RollbackAsync();

                    await _errorLogService.LogErrorAsync(fillRCASave.ModuleId, fillRCASave.MenuId, "FillRCA - Repository", ex.Message, ex.StackTrace, fillRCASave.LoginUserId);
                    throw;
                }
            }
        }
        public async Task<EditClosureSave> EditClosure(EditClosureSave closureSave, List<IncidentClosure_Attachment> incidentClosure_Attachment)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    var statusId = _context.IncidentStatus.Where(x => x.IncidentStatus == "RCA Pending").Select(x => x.IncidentStatusId).FirstOrDefault();

                    IncidentClosure incidentClosure = _context.IncidentClosure.Where(x => x.IncidentClosureId == closureSave.IncidentClosureId).FirstOrDefault();

                    var reportIncident = _context.ReportIncident.Where(x => x.IncidentId == incidentClosure.IncidentId).FirstOrDefault();
                    var incidentApproval = _context.IncidentApproval.Where(x => x.IncidentId == incidentClosure.IncidentId && x.IsDelete == false).FirstOrDefault();

                    if (closureSave.IsRecalculateRCA)
                    {
                        reportIncident.IncidentStatusId = statusId;
                        incidentClosure.ClosureStatus = "Draft";
                    }
                    else
                    {
                        incidentClosure.ClosureStatus = "Completed";
                    }

                    incidentClosure.IncidentTypeId = closureSave.IncidentTypeId; incidentClosure.IncidentType = closureSave.IncidentType;
                    incidentClosure.ClinicalType = closureSave.ClinicalType; incidentClosure.JAWDALevelId = closureSave.JAWDALevelId;
                    incidentClosure.JAWDALevel = closureSave.JAWDALevel; incidentClosure.AffectedCategoryId = closureSave.AffectedCategoryId;
                    incidentClosure.AffectedCategory = closureSave.AffectedCategory; incidentClosure.MainCategoryId = closureSave.MainCategoryId;
                    incidentClosure.MainCategory = closureSave.MainCategory; incidentClosure.SubCategoryId = closureSave.SubCategoryId;
                    incidentClosure.SubCategory = closureSave.SubCategory; incidentClosure.IncidentDetailId = closureSave.IncidentDetailId;
                    incidentClosure.IncidentDetail = closureSave.IncidentDetail; incidentClosure.OthersName = closureSave.OthersName;
                    incidentClosure.IncidentReason = closureSave.IncidentReason; incidentClosure.LessonLearned = closureSave.LessonLearned;
                    incidentClosure.IncidentHarmLevelId = closureSave.IncidentHarmLevelId; incidentClosure.IncidentHarmLevel = closureSave.IncidentHarmLevel;
                    incidentClosure.ContributingDepartmentId = closureSave.ContributingDepartmentId; incidentClosure.IncidentReoccurence = closureSave.IncidentReoccurence;
                    incidentClosure.TBDCommittee = closureSave.TBDCommittee; incidentClosure.ReportExternalBody = closureSave.ReportExternalBody;
                    incidentClosure.ExternalBody = closureSave.ExternalBody; incidentClosure.Remarks = closureSave.Remarks;
                    incidentClosure.LikelihoodId = closureSave.LikelihoodId; incidentClosure.Likelihood = closureSave.Likelihood;
                    incidentClosure.IncidentRiskLevelId = closureSave.IncidentRiskLevelId; incidentClosure.IncidentRiskLevel = closureSave.IncidentRiskLevel;
                    incidentClosure.ConsequenceLevelId = closureSave.ConsequenceLevelId; incidentClosure.ConsequenceLevel = closureSave.ConsequenceLevel;
                    incidentClosure.IsRCACompleted = closureSave.IsRCACompleted; incidentClosure.IsRCARequired = closureSave.IsRCARequired;
                    incidentClosure.SkipRCA = closureSave.SkipRCA;
                    incidentClosure.ModifiedBy = closureSave.LoginUserId; incidentClosure.ModifiedDate = DateTime.Now; incidentClosure.IsSentinel = closureSave.IsSentinel;
                    incidentClosure.SLAPriority = closureSave.SLAPriority; incidentClosure.ClosureTATDays = closureSave.ClosureTATDays;
                    incidentClosure.IncidentClosureTATId = closureSave.IncidentClosureTATId; incidentClosure.CategoryAffectedId = closureSave.CategoryAffectedId;
                    incidentClosure.CategoryAffected = closureSave.CategoryAffected; incidentClosure.FishboneAutogenFileName = closureSave.FishboneAutogenFileName;
                    incidentClosure.FishboneAutogenFilePath = closureSave.FishboneAutogenFilePath; incidentClosure.FishboneOriginalFileName = closureSave.FishboneOriginalFileName;
                    incidentClosure.FishboneOriginalFilePath = closureSave.FishboneOriginalFilePath; incidentClosure.FishboneAutogenFileName = closureSave.FishboneAutogenFileName;

                    incidentClosure.LoginUserId = closureSave.LoginUserId;
                    incidentClosure.ModuleId = closureSave.ModuleId;
                    incidentClosure.MenuId = closureSave.MenuId;

                    #region Latest Value
                    bool isLatestUpdate = _context.CommonSetupSubMaster.Select(x => x.IsLatestValueUpdate).FirstOrDefault();
                    if (isLatestUpdate)
                    {
                        reportIncident.IncidentTypeId = incidentClosure.IncidentTypeId; reportIncident.IncidentType = incidentClosure.IncidentType;
                        reportIncident.ClinicalType = incidentClosure.ClinicalType; reportIncident.AffectedCategoryId = incidentClosure.AffectedCategoryId; reportIncident.AffectedCategory = incidentClosure.AffectedCategory;
                        reportIncident.MainCategoryId = (int)incidentClosure.MainCategoryId; reportIncident.MainCategory = incidentClosure.MainCategory; reportIncident.SubCategoryId = (int)incidentClosure.SubCategoryId;
                        reportIncident.SubCategory = incidentClosure.SubCategory; reportIncident.IncidentDetailId = (int)incidentClosure.IncidentDetailId; reportIncident.IncidentDetail = incidentClosure.IncidentDetail;
                        reportIncident.OthersName = incidentClosure.OthersName; reportIncident.IncidentHarmLevelId = incidentClosure.IncidentHarmLevelId;
                        reportIncident.IncidentHarmLevel = incidentClosure.IncidentHarmLevel; reportIncident.IsSentinel = incidentClosure.IsSentinel;

                        incidentApproval.IncidentTypeId = incidentClosure.IncidentTypeId; incidentApproval.IncidentType = incidentClosure.IncidentType;
                        incidentApproval.ClinicalType = incidentClosure.ClinicalType; incidentApproval.AffectedCategoryId = incidentClosure.AffectedCategoryId; incidentApproval.AffectedCategory = incidentClosure.AffectedCategory;
                        incidentApproval.MainCategoryId = incidentClosure.MainCategoryId; incidentApproval.MainCategory = incidentClosure.MainCategory; incidentApproval.SubCategoryId = incidentClosure.SubCategoryId;
                        incidentApproval.SubCategory = incidentClosure.SubCategory; incidentApproval.IncidentDetailId = incidentClosure.IncidentDetailId; incidentApproval.IncidentDetail = incidentClosure.IncidentDetail;
                        incidentApproval.OthersName = incidentClosure.OthersName; incidentApproval.IncidentHarmLevelId = incidentClosure.IncidentHarmLevelId;
                        incidentApproval.IncidentHarmLevel = incidentClosure.IncidentHarmLevel; incidentApproval.IsSentinel = incidentClosure.IsSentinel;
                    }
                    #endregion

                    _context.IncidentClosure.Update(incidentClosure);
                    _context.ReportIncident.Update(reportIncident);
                    _context.IncidentApproval.Update(incidentApproval);
                    await _context.SaveChangesAsync();

                    #region Sub Tables
                    var oldDataRL = _context.IncidentClosure_ReoccurrenceLog.Where(x => x.IncidentClosureId == closureSave.IncidentClosureId).ToList();

                    foreach (var OD in oldDataRL)
                    {
                        _context.IncidentClosure_ReoccurrenceLog.Remove(OD);
                        await _context.SaveChangesAsync();
                    }

                    foreach (var ND in closureSave.IncidentClosure_ReoccurrenceLog)
                    {
                        IncidentClosure_ReoccurrenceLog newData = new IncidentClosure_ReoccurrenceLog();

                        newData.IncidentNo = ND.IncidentNo; newData.IncidentDetailId = ND.IncidentDetailId; newData.IncidentDetail = ND.IncidentDetail;
                        newData.IncidentDate = ND.IncidentDate; newData.LocationDetails = ND.LocationDetails; newData.IncidentReason = ND.IncidentReason;
                        newData.Recommendation = ND.Recommendation; newData.IsDelete = false; newData.IncidentClosureId = closureSave.IncidentClosureId;

                        _context.IncidentClosure_ReoccurrenceLog.Add(newData);
                        await _context.SaveChangesAsync();
                    }

                    var oldDataCF = _context.IncidentClosure_ContributingFactor.Where(x => x.IncidentClosureId == closureSave.IncidentClosureId).ToList();

                    foreach (var OD in oldDataCF)
                    {
                        _context.IncidentClosure_ContributingFactor.Remove(OD);
                        await _context.SaveChangesAsync();
                    }

                    foreach (var ND in closureSave.IncidentClosure_ContributingFactor)
                    {
                        IncidentClosure_ContributingFactor newData = new IncidentClosure_ContributingFactor();

                        newData.MainFactorId = ND.MainFactorId; newData.SubFactorId = ND.SubFactorId;
                        newData.IsDelete = false; newData.IncidentClosureId = closureSave.IncidentClosureId;

                        _context.IncidentClosure_ContributingFactor.Add(newData);
                        await _context.SaveChangesAsync();
                    }

                    var oldDataIRL = _context.IncidentClosure_IncidentRiskLevel.Where(x => x.IncidentClosureId == closureSave.IncidentClosureId).ToList();

                    foreach (var OD in oldDataIRL)
                    {
                        _context.IncidentClosure_IncidentRiskLevel.Remove(OD);
                        await _context.SaveChangesAsync();
                    }

                    foreach (var ND in closureSave.incidentClosure_IncidentRiskLevel)
                    {
                        IncidentClosure_IncidentRiskLevel newData = new IncidentClosure_IncidentRiskLevel();

                        newData.CategoryAffectedId = ND.CategoryAffectedId; newData.ConsequenceLevelId = ND.ConsequenceLevelId;
                        newData.ConsequenceId = ND.ConsequenceId;
                        newData.IsDelete = false; newData.IncidentClosureId = closureSave.IncidentClosureId;

                        _context.IncidentClosure_IncidentRiskLevel.Add(newData);
                        await _context.SaveChangesAsync();
                    }

                    var oldDataNS = _context.IncidentClosure_NegligenceStaff.Where(x => x.IncidentClosureId == closureSave.IncidentClosureId).ToList();

                    foreach (var OD in oldDataNS)
                    {
                        _context.IncidentClosure_NegligenceStaff.Remove(OD);
                        await _context.SaveChangesAsync();
                    }

                    foreach (var ND in closureSave.IncidentClosure_NegligenceStaff)
                    {
                        IncidentClosure_NegligenceStaff newData = new IncidentClosure_NegligenceStaff();

                        newData.StaffNegligenceId = ND.StaffNegligenceId; newData.UserId = ND.UserId;
                        newData.IsDelete = false; newData.IncidentClosureId = closureSave.IncidentClosureId;

                        _context.IncidentClosure_NegligenceStaff.Add(newData);
                        await _context.SaveChangesAsync();
                    }

                    var oldDataA = closureSave.IncidentClosure_Actions.Where(x => x.IsDelete == true).ToList();

                    foreach (var OD in oldDataA)
                    {
                        var action = _context.IncidentClosure_Actions.Where(x => x.ClosureActionId == OD.ClosureActionId).FirstOrDefault();
                        action.IsDelete = true;
                        _context.IncidentClosure_Actions.Update(action);
                        await _context.SaveChangesAsync();
                    }

                    foreach (var ND in closureSave.IncidentClosure_Actions)
                    {
                        if (!ND.IsDelete)
                        {
                            IncidentClosure_Actions newData = new IncidentClosure_Actions();

                            newData.RowNo = ND.RowNo; newData.TaskAssigned = ND.TaskAssigned; newData.TargetDate = ND.TargetDate;
                            newData.UserId = ND.UserId;
                            newData.IsDelete = false; newData.IncidentClosureId = closureSave.IncidentClosureId;

                            _context.IncidentClosure_Actions.Add(newData);
                            await _context.SaveChangesAsync();
                        }
                        else
                        {
                            var actions = await _context.IncidentAction.Where(x => x.ClosureActionId == ND.ClosureActionId).FirstOrDefaultAsync();
                            if (actions != null)
                            {
                                var actionAttachment = await _context.Actions_Attachment.Where(x => x.ActionsId == actions.ActionsId).ToListAsync();

                                foreach (var attachment in actionAttachment)
                                {
                                    attachment.IsDelete = true;
                                    _context.Actions_Attachment.Update(attachment);
                                    await _context.SaveChangesAsync();
                                }

                                var reassignLog = await _context.Actions_ReAssignedActionsLog.Where(x => x.IncidentId == actions.IncidentId).ToListAsync();

                                foreach (var log in reassignLog)
                                {
                                    log.IsDelete = true;
                                    _context.Actions_ReAssignedActionsLog.Update(log);
                                    await _context.SaveChangesAsync();
                                }

                                var rejectedLog = await _context.Actions_RejectedLog.Where(x => x.ActionsId == actions.ActionsId).ToListAsync();

                                foreach (var log in rejectedLog)
                                {
                                    log.IsDelete = true;
                                    _context.Actions_RejectedLog.Update(log);
                                    await _context.SaveChangesAsync();
                                }
                            }
                        }
                    }

                    var oldDataFBD = _context.IncidentClosure_FormBuilderData.Where(x => x.IncidentClosureId == closureSave.IncidentClosureId).FirstOrDefault();

                    if (oldDataFBD != null)
                    {
                        if (closureSave.allQuestionMetaData != null)
                        {
                            if (closureSave.allQuestionMetaData.mainCategoryFormData.Count > 0)
                            {
                                oldDataFBD.MainCategoryFormData = JsonConvert.SerializeObject(closureSave.allQuestionMetaData.mainCategoryFormData);
                            }
                            else
                            {
                                oldDataFBD.MainCategoryFormData = null;
                            }

                            if (closureSave.allQuestionMetaData.mainCategoryFormValueData.Count > 0)
                            {
                                oldDataFBD.MainCategoryFormValue = JsonConvert.SerializeObject(closureSave.allQuestionMetaData.mainCategoryFormValueData);
                            }
                            else
                            {
                                oldDataFBD.MainCategoryFormValue = null;
                            }

                            if (closureSave.allQuestionMetaData.subCategoryFormData.Count > 0)
                            {
                                oldDataFBD.SubCategoryFormData = JsonConvert.SerializeObject(closureSave.allQuestionMetaData.subCategoryFormData);
                            }
                            else
                            {
                                oldDataFBD.SubCategoryFormData = null;
                            }

                            if (closureSave.allQuestionMetaData.subCategoryFormValueData.Count > 0)
                            {
                                oldDataFBD.SubCategoryFormValue = JsonConvert.SerializeObject(closureSave.allQuestionMetaData.subCategoryFormValueData);
                            }
                            else
                            {
                                oldDataFBD.SubCategoryFormValue = null;
                            }

                            if (closureSave.allQuestionMetaData.incidentDetailFormData.Count > 0)
                            {
                                oldDataFBD.IncidentDetailFormData = JsonConvert.SerializeObject(closureSave.allQuestionMetaData.incidentDetailFormData);
                            }
                            else
                            {
                                oldDataFBD.IncidentDetailFormData = null;
                            }

                            if (closureSave.allQuestionMetaData.incidentDetailFormValueData.Count > 0)
                            {
                                oldDataFBD.IncidentDetailFormValue = JsonConvert.SerializeObject(closureSave.allQuestionMetaData.incidentDetailFormValueData);
                            }
                            else
                            {
                                oldDataFBD.IncidentDetailFormValue = null;
                            }

                            _context.IncidentClosure_FormBuilderData.Update(oldDataFBD);
                            await _context.SaveChangesAsync();
                        }
                        else
                        {
                            _context.IncidentClosure_FormBuilderData.Remove(oldDataFBD);
                            await _context.SaveChangesAsync();
                        }
                    }
                    else
                    {
                        IncidentClosure_FormBuilderData newData = new IncidentClosure_FormBuilderData();

                        if (closureSave.allQuestionMetaData != null)
                        {
                            if (closureSave.allQuestionMetaData.mainCategoryFormData.Count > 0)
                            {
                                newData.MainCategoryFormData = JsonConvert.SerializeObject(closureSave.allQuestionMetaData.mainCategoryFormData);
                            }

                            if (closureSave.allQuestionMetaData.mainCategoryFormValueData.Count > 0)
                            {
                                newData.MainCategoryFormValue = JsonConvert.SerializeObject(closureSave.allQuestionMetaData.mainCategoryFormValueData);
                            }

                            if (closureSave.allQuestionMetaData.subCategoryFormData.Count > 0)
                            {
                                newData.SubCategoryFormData = JsonConvert.SerializeObject(closureSave.allQuestionMetaData.subCategoryFormData);
                            }

                            if (closureSave.allQuestionMetaData.subCategoryFormValueData.Count > 0)
                            {
                                newData.SubCategoryFormValue = JsonConvert.SerializeObject(closureSave.allQuestionMetaData.subCategoryFormValueData);
                            }

                            if (closureSave.allQuestionMetaData.incidentDetailFormData.Count > 0)
                            {
                                newData.IncidentDetailFormData = JsonConvert.SerializeObject(closureSave.allQuestionMetaData.incidentDetailFormData);
                            }

                            if (closureSave.allQuestionMetaData.incidentDetailFormValueData.Count > 0)
                            {
                                newData.IncidentDetailFormValue = JsonConvert.SerializeObject(closureSave.allQuestionMetaData.incidentDetailFormValueData);
                            }

                            newData.IncidentClosureId = closureSave.IncidentClosureId;
                            _context.IncidentClosure_FormBuilderData.Add(newData);
                            await _context.SaveChangesAsync();
                        }
                    }

                    var oldDataAtt = _context.IncidentClosure_Attachment.Where(x => x.IncidentClosureId == closureSave.IncidentClosureId).ToList();

                    foreach (var OD in oldDataAtt)
                    {
                        _context.IncidentClosure_Attachment.Remove(OD);
                        await _context.SaveChangesAsync();
                    }

                    foreach (var ND in incidentClosure_Attachment)
                    {
                        _context.IncidentClosure_Attachment.Add(ND);
                        await _context.SaveChangesAsync();
                    }

                    #endregion

                    #region RCA
                    if (!incidentClosure.IsFillRCA && (incidentClosure.SkipRCA || !incidentClosure.IsRCARequired || closureSave.IsRecalculateRCA))
                    {
                        var rcaHeader = _context.IncidentRCA.Where(x => x.IncidentClosureId == closureSave.IncidentClosureId).FirstOrDefault();

                        if (rcaHeader != null)
                        {
                            var rcaQues = _context.IncidentRCA_QA.Where(x => x.IsDelete == false && x.RCAId == rcaHeader.RCAId).ToList();

                            foreach (var oldData in rcaQues)
                            {
                                _context.IncidentRCA_QA.Remove(oldData);
                                await _context.SaveChangesAsync();
                            }

                            var rcaEvent = _context.IncidentRCA_EventSequence.Where(x => x.IsDelete == false && x.RCAId == rcaHeader.RCAId).ToList();

                            foreach (var oldData in rcaEvent)
                            {
                                _context.IncidentRCA_EventSequence.Remove(oldData);
                                await _context.SaveChangesAsync();
                            }

                            var rcaAttachment = _context.IncidentRCA_Attachment.Where(x => x.IsDelete == false && x.RCAId == rcaHeader.RCAId).ToList();

                            foreach (var oldData in rcaAttachment)
                            {
                                _context.IncidentRCA_Attachment.Remove(oldData);
                                await _context.SaveChangesAsync();
                            }

                            var rcaActions = _context.IncidentRCA_Actions.Where(x => x.IsDelete == false && x.RCAId == rcaHeader.RCAId).ToList();

                            foreach (var oldData in rcaActions)
                            {
                                _context.IncidentRCA_Actions.Remove(oldData);
                                await _context.SaveChangesAsync();
                            }

                            _context.IncidentRCA.Remove(rcaHeader);
                            await _context.SaveChangesAsync();
                        }

                        if (incidentClosure.IsRCARequired)
                        {
                            IncidentRCA incidentRCA = new IncidentRCA();
                            incidentRCA.IncidentId = incidentClosure.IncidentId; incidentRCA.IncidentClosureId = incidentClosure.IncidentClosureId;
                            incidentRCA.FacilityId = incidentClosure.FacilityId; incidentRCA.RCAEntryDate = DateTime.Now;
                            incidentRCA.RCAStatus = "Pending"; incidentRCA.IsFillRCA = false; incidentRCA.CreatedBy = incidentClosure.LoginUserId;
                            incidentRCA.CreatedDate = DateTime.Now;

                            _context.IncidentRCA.Add(incidentRCA);
                            await _context.SaveChangesAsync();
                        }
                    }
                    #endregion

                    // Commit the transaction if everything is successful
                    await transaction.CommitAsync();

                    if (incidentClosure.ClosureStatus == "Completed")
                    {
                        AdditionalFields additionalFields = new AdditionalFields();

                        var websiteURL = await _context.Facility.Where(f => f.FacilityId == incidentClosure.FacilityId).Select(f => f.WebsiteURL).FirstOrDefaultAsync();
                        var contributingSubIDs = closureSave.IncidentClosure_ContributingFactor.Select(x => x.SubFactorId).ToList();
                        var contributingSubFactors = _context.ContributingSubFactor.Where(x => contributingSubIDs.Contains(x.SubFactorId)).Select(x => x.ContributingSubFactor).ToList();

                        additionalFields.LocationDetails = incidentApproval.LocationDetials;
                        additionalFields.DepartmentName = _context.DepartmentMaster.Where(x => x.DepartmentId == incidentApproval.DepartmentId).Select(x => x.DepartmentName).FirstOrDefault();
                        additionalFields.ContributingFactor = string.Join(",", contributingSubFactors);

                        await IncidentClosureMailTrigger(incidentClosure, reportIncident, additionalFields);
                        await IncidentActionRequestMailTrigger(incidentClosure, reportIncident, additionalFields, websiteURL);
                        await IncidentActionAssignedMailTrigger(incidentClosure, reportIncident, additionalFields);
                    }

                    return closureSave;
                }
                catch (DbUpdateException ex)
                {
                    // Handle any other non-DbUpdateException errors
                    await transaction.RollbackAsync();

                    await _errorLogService.LogErrorAsync(closureSave.ModuleId, closureSave.MenuId, "EditClosure - Repository", ex.Message, ex.StackTrace, closureSave.LoginUserId);
                    throw;
                }
            }
        }
        #endregion

        #region Notification
        private async Task IncidentClosureMailTrigger(IncidentClosure incidentClosure, ReportIncident reportIncident, AdditionalFields additionalFields)
        {
            try
            {
                int MailTaskId = 29;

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
                    // Define the parameters
                    var parameters = new Dictionary<string, object>
                    {
                        { "@IncidentId", incidentClosure.IncidentId },
                        { "@MailTaskId", incidentClosure },
                        { "@FacilityId", incidentClosure.FacilityId },
                        { "@IncidentClosureId", incidentClosure.IncidentClosureId },
                    };

                    var dataSet = await _storedProcedureHelper.ExecuteStoredProcedureAsync("GetCustomMailUsers_IncidentClosure", parameters);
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

                        existingTemplate = existingTemplate.Replace("{{IncidentNo}}", reportIncident.IncidentNo)
                                       .Replace("{{IncidentDetails}}", incidentClosure.IncidentDetail == null ? incidentClosure.SubCategory ?? incidentClosure.OthersName : incidentClosure.SubCategory + " - " + incidentClosure.IncidentDetail)
                                       .Replace("{{IncidentDate}}", reportIncident.IncidentDateTime.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{ReportedDate}}", reportIncident.ReportingDateTime.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{IncidentDepartment}}", additionalFields.DepartmentName)
                                       .Replace("{{LocationDetails}}", additionalFields.LocationDetails)
                                       .Replace("{{SystemDate}}", DateTime.Now.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{Task}}", "Incident Closure")
                                       .Replace("{{Purpose}}", "Incident Closed")
                                       .Replace("{{ApprovedOn}}", ((DateTime)incidentClosure.ModifiedDate).ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{ApprovedBy}}", staffData.StaffName)
                                       .Replace("{{Department}}", staffData.Department)
                                       .Replace("{{Designation}}", staffData.Designation)
                                       .Replace("{{RootCauses}}", incidentClosure.IncidentReason)
                                       .Replace("{{ContributingFactor}}", additionalFields.ContributingFactor)
                                       .Trim('"');

                        // Prepare mail parameters
                        var sendMailParams = new SendMailParams
                        {
                            FacilityId = (int)incidentClosure.FacilityId,
                            ModuleId = incidentClosure.ModuleId,
                            MenuId = incidentClosure.MenuId,
                            TemplateId = notificationTemplates.TemplateId,
                            ToUser = toUserList,
                            CCMailId = ccMailIds.Any() ? ccMailIds : null,
                            MailSubject = notificationTemplates.MailSubject.Replace("{0}", reportIncident.IncidentNo),
                            HTMLTemplate = existingTemplate,
                            LoginUserId = (int)incidentClosure.LoginUserId,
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
                await _errorLogService.LogErrorAsync(incidentClosure.ModuleId, incidentClosure.MenuId, "IncidentClosureMailTrigger - Repository", ex.Message, ex.StackTrace, incidentClosure.LoginUserId);
            }
        }
        private async Task IncidentActionRequestMailTrigger(IncidentClosure incidentClosure, ReportIncident reportIncident, AdditionalFields additionalFields, string websiteURL)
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

                    var actionsList = await (from A in _context.IncidentClosure_Actions
                                                           join U in _context.UserMaster on A.UserId equals U.UserId
                                                           join DE in _context.DesignationMaster on U.DesignationId equals DE.DesignationId
                                                           join D in _context.DepartmentMaster on DE.DepartmentId equals D.DepartmentId
                                                           where A.IncidentClosureId == incidentClosure.IncidentClosureId && A.IsDelete == false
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

                        existingTemplate = existingTemplate.Replace("{{IncidentNo}}", reportIncident.IncidentNo)
                                       .Replace("{{IncidentDetails}}", incidentClosure.IncidentDetail == null ? incidentClosure.SubCategory ?? incidentClosure.OthersName : incidentClosure.SubCategory + " - " + incidentClosure.IncidentDetail)
                                       .Replace("{{IncidentDate}}", reportIncident.IncidentDateTime.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{ReportedDate}}", reportIncident.ReportingDateTime.ToString("dd-MMM-yyyy HH:mm"))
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
                            ModuleId = incidentClosure.ModuleId,
                            MenuId = incidentClosure.MenuId,
                            TemplateId = notificationTemplates.TemplateId,
                            ToUser = toUserList,
                            CCMailId = ccMailIds.Any() ? ccMailIds : null,
                            MailSubject = notificationTemplates.MailSubject.Replace("{0}", reportIncident.IncidentNo),
                            HTMLTemplate = existingTemplate,
                            LoginUserId = (int)incidentClosure.LoginUserId,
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
        private async Task IncidentActionAssignedMailTrigger(IncidentClosure incidentClosure, ReportIncident reportIncident, AdditionalFields additionalFields)
        {
            try
            {
                int MailTaskId = 31;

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
                                             where A.IncidentClosureId == incidentClosure.IncidentClosureId && A.IsDelete == false
                                             select new
                                             {
                                                 U.UserName,
                                                 Department = D.DepartmentName,
                                                 Designation = DE.DesignationName,
                                                 A.TaskAssigned,
                                                 A.TargetDate
                                             }).ToListAsync();

                    var investigationList = await (from A in _context.IncidentInvestigationMaster
                                                   join U in _context.UserMaster on A.InvestigatorId equals U.UserId
                                                   where A.IncidentId == incidentClosure.IncidentId && A.IsDelete == false
                                                   select new
                                                   {
                                                       A.InvestigatorId,
                                                       U.MailId,
                                                       U.UserName
                                                   }).ToListAsync();

                    if (notification != null)
                    {
                        foreach (var notify in notification)
                        {
                            if (notify.CustomRoles == "Investigators")
                            {
                                foreach (var investigation in investigationList)
                                {
                                    mailSendUsersList.Add(new MailSendUsersList
                                    {
                                        UserName = investigation.UserName,
                                        MailId = investigation.MailId,
                                        SenderType = notify.SenderType,
                                        UserId = investigation.InvestigatorId,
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

                        existingTemplate = existingTemplate.Replace("{{IncidentNo}}", reportIncident.IncidentNo)
                                       .Replace("{{IncidentDetails}}", incidentClosure.IncidentDetail == null ? incidentClosure.SubCategory ?? incidentClosure.OthersName : incidentClosure.SubCategory + " - " + incidentClosure.IncidentDetail)
                                       .Replace("{{IncidentDate}}", reportIncident.IncidentDateTime.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{ReportedDate}}", reportIncident.ReportingDateTime.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{IncidentDepartment}}", additionalFields.DepartmentName)
                                       .Replace("{{LocationDetails}}", additionalFields.LocationDetails)
                                       .Replace("{{SystemDate}}", DateTime.Now.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{Task}}", "Incident Approval")
                                       .Replace("{{Purpose}}", "Submission")
                                       .Replace("{{AssignedOn}}", ((DateTime)incidentClosure.ModifiedDate).ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{AssignedBy}}", staffData.StaffName)
                                       .Replace("{{Department}}", staffData.Department)
                                       .Replace("{{Designation}}", staffData.Designation)
                                       .Replace("{{Table-Actions}}", tableAction)
                                       .Trim('"');

                        // Prepare mail parameters
                        var sendMailParams = new SendMailParams
                        {
                            FacilityId = (int)incidentClosure.FacilityId,
                            ModuleId = incidentClosure.ModuleId,
                            MenuId = incidentClosure.MenuId,
                            TemplateId = notificationTemplates.TemplateId,
                            ToUser = toUserList,
                            CCMailId = ccMailIds.Any() ? ccMailIds : null,
                            MailSubject = notificationTemplates.MailSubject.Replace("{0}", reportIncident.IncidentNo),
                            HTMLTemplate = existingTemplate,
                            LoginUserId = (int)incidentClosure.LoginUserId,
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
                await _errorLogService.LogErrorAsync(incidentClosure.ModuleId, incidentClosure.MenuId, "IncidentActionAssignedMailTrigger - Repository", ex.Message, ex.StackTrace, incidentClosure.LoginUserId);
            }
        }
        #endregion
    }
}
