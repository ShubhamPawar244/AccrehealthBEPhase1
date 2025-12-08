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

namespace WebAPI.Respository.Implementation.Incident
{
    public class IncidentRCARepo : IIncidentRCARepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IEventLogService _eventLogService;
        protected IIncidentRCA_DefaultContentRepo _incidentRCA_DefaultContentRepository;
        protected IIncidentRCAQuestionsRepo _incidentRCAQuestionsRepository;
        protected IIncidentRCA_EventSequenceRepo _incidentRCA_EventSequenceRepository;
        protected IIncidentRCA_QARepo _incidentRCA_QARepository;
        protected IIncidentRCA_ActionsRepo _incidentRCA_ActionsRepository;
        protected IIncidentRCA_AttachmentRepo _incidentRCA_AttachmentRepository;
        protected ISendNotification _sendNotification;
        protected IStoredProcedureHelper _storedProcedureHelper;
        private readonly IStaffRepo _staffRepository;
        public readonly INotificationCustomMailRecipientRepo _notificationCustomMailRecipientRepository;

        public IncidentRCARepo(AppDbContext context,
            IErrorLogService errorLogService,
            IEventLogService eventLogService,
            IIncidentRCA_DefaultContentRepo incidentRCA_DefaultContentRepository,
            IIncidentRCAQuestionsRepo incidentRCAQuestionsRepository,
            IIncidentRCA_EventSequenceRepo incidentRCA_EventSequenceRepository,
            IIncidentRCA_QARepo incidentRCA_QARepository,
            IIncidentRCA_ActionsRepo incidentRCA_ActionsRepository,
            IIncidentRCA_AttachmentRepo incidentRCA_AttachmentRepository,
            ISendNotification sendNotification,
            IStoredProcedureHelper storedProcedureHelper,
            IStaffRepo staffRepository,
            INotificationCustomMailRecipientRepo notificationCustomMailRecipientRepository)
        {
            _context = context;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
            _incidentRCA_DefaultContentRepository = incidentRCA_DefaultContentRepository;
            _incidentRCAQuestionsRepository = incidentRCAQuestionsRepository;
            _incidentRCA_EventSequenceRepository = incidentRCA_EventSequenceRepository;
            _incidentRCA_QARepository = incidentRCA_QARepository;
            _incidentRCA_ActionsRepository = incidentRCA_ActionsRepository;
            _incidentRCA_AttachmentRepository = incidentRCA_AttachmentRepository;
            _sendNotification = sendNotification;
            _storedProcedureHelper = storedProcedureHelper;
            _staffRepository = staffRepository;
            _notificationCustomMailRecipientRepository = notificationCustomMailRecipientRepository;
        }

        #region Listing
        public async Task<object> IncidentRCAPageLoadData(int ModuleId, int MenuId, long LoginUserId, long HeaderFacilityId)
        {
            try
            {
                IncidentRCAListParams incidentRCAListParams = new IncidentRCAListParams();
                incidentRCAListParams.HeaderFacilityId = HeaderFacilityId; incidentRCAListParams.ModuleId = ModuleId; incidentRCAListParams.MenuId = MenuId;
                incidentRCAListParams.LoginUserId = LoginUserId;

                var pending = _context.IncidentRCA.Where(x => x.IsDelete == false && x.RCAStatus == "Pending" && x.FacilityId == HeaderFacilityId).Count();
                var completed = _context.IncidentRCA.Where(x => x.IsDelete == false && x.RCAStatus == "Completed" && x.FacilityId == HeaderFacilityId).Count();
                var lastweekrecord = _context.IncidentRCA.Where(x => x.IsDelete == false && (x.ModfiedDate ?? x.CreatedDate) >= DateTime.Now.AddDays(-7).Date && x.FacilityId == HeaderFacilityId).Count();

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


                var incidentRiskLevel = await (from S in _context.IncidentRiskLevel
                                               where S.IsDelete == false
                                               && S.FacilityId == HeaderFacilityId
                                               select new
                                               {
                                                   S.IncidentRiskLevelId,
                                                   S.IncidentRiskLevel
                                               }).ToListAsync();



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
                    IncidentRiskLevel = incidentRiskLevel,
                };

                return response;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "IncidentRCAPageLoadData - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);
                throw;
            }
        }

        public async Task<PaginatedResponse<IncidentRCAList>> GetRCAPending(IncidentRCAListParams incidentRCAListParams)
        {
            try
            {
                var query = from rca in _context.IncidentRCA
                            where rca.IsDelete == false && rca.RCAStatus == "Pending"
                            join closure in _context.IncidentClosure
                            on rca.IncidentClosureId equals closure.IncidentClosureId
                            select new { RCA = rca, Closure = closure };

                if (!string.IsNullOrEmpty(incidentRCAListParams.FacilityIds))
                {
                    var facilityIds = incidentRCAListParams.FacilityIds
                                        .Split(',')
                                        .Select(id => int.Parse(id.Trim()))
                                        .ToList();

                    query = query.Where(x => facilityIds.Contains((int)x.RCA.FacilityId));
                }
                else
                {
                    query = query.Where(x => x.RCA.FacilityId == incidentRCAListParams.HeaderFacilityId);
                }

                if (incidentRCAListParams.IncidentId > 0)
                {
                    query = query.Where(x => x.RCA.IncidentId == incidentRCAListParams.IncidentId);
                }
                if (incidentRCAListParams.AffectedCategoryId > 0)
                {
                    query = query.Where(x => x.Closure.AffectedCategoryId == incidentRCAListParams.AffectedCategoryId);
                }
                if (incidentRCAListParams.MainCategoryId > 0)
                {
                    query = query.Where(x => x.Closure.MainCategoryId == incidentRCAListParams.MainCategoryId);
                }
                if (incidentRCAListParams.SubCategoryId > 0)
                {
                    query = query.Where(x => x.Closure.SubCategoryId == incidentRCAListParams.SubCategoryId);
                }
                if (incidentRCAListParams.IncidentDetailId > 0)
                {
                    query = query.Where(x => x.Closure.IncidentDetailId == incidentRCAListParams.IncidentDetailId);
                }
                if (incidentRCAListParams.IncidentTypeId > 0)
                {
                    query = query.Where(x => x.Closure.IncidentTypeId == incidentRCAListParams.IncidentTypeId);
                }
                if (incidentRCAListParams.IncidentRiskLevelId > 0)
                {
                    query = query.Where(x => x.Closure.IncidentRiskLevelId == incidentRCAListParams.IncidentRiskLevelId);
                }

                var resultQuery = from I in query
                                  join MB in _context.UserMaster on I.RCA.CreatedBy equals MB.UserId
                                  join AP in _context.IncidentApproval on I.Closure.IncidentId equals AP.IncidentId
                                  join RI in _context.ReportIncident on I.Closure.IncidentId equals RI.IncidentId
                                  join D in _context.DepartmentMaster on AP.DepartmentId equals D.DepartmentId
                                  join ITG in _context.IncidentType on I.Closure.IncidentTypeId equals ITG.IncidentTypeId into incTypeGroup
                                  from IT in incTypeGroup.DefaultIfEmpty()
                                  join F in _context.Facility on I.RCA.FacilityId equals F.FacilityId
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
                                  join TT in _context.IncidentClosureTAT on I.RCA.FacilityId equals TT.FacilityId
                                  join IR in _context.IncidentRiskLevel on I.Closure.IncidentRiskLevelId equals IR.IncidentRiskLevelId into RiskLevelGroup
                                  from IRL in RiskLevelGroup.DefaultIfEmpty()
                                  where TT.MenuId == 31 && TT.SLAPriority == AP.SLAPriority

                                  select new IncidentRCAList
                                  {
                                      IncidentId = I.RCA.IncidentId,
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
                                      CompletedBy = MB.UserName,
                                      CompletedDate = I.Closure.CreatedDate,
                                      ReportedDate = RI.ReportingDateTime,
                                      IncidentStatus = IS.DisplayName,
                                      TAT = CalculateWorkingDays(I.RCA.CreatedDate, DateTime.Now, TT.TATCalculationType, TT.ClosureTATDays).TATDays,
                                      TATCompliance = CalculateWorkingDays(I.RCA.CreatedDate, DateTime.Now, TT.TATCalculationType, TT.ClosureTATDays).TATCompliance,
                                      IncidentLevel = IRL.IncidentRiskLevel ?? "",
                                      IncidentLevelColor = IRL.BackgroundColorCode,
                                      AddedEditedBy = MB.UserName,
                                      AddedEditedDate = I.Closure.CreatedDate,
                                      RCAId = I.RCA.RCAId
                                  };


                var resultList = await resultQuery.OrderByDescending(r => r.CompletedDate).AsNoTracking().ToListAsync();

                var totalRecords = resultList.Count();

                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<IncidentRCAList>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<IncidentRCAList>()
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)incidentRCAListParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = await resultQuery
                    .Skip((incidentRCAListParams.PageIndex - 1) * incidentRCAListParams.PageSize)
                    .Take(incidentRCAListParams.PageSize)
                    .ToListAsync();

                return new PaginatedResponse<IncidentRCAList>
                {
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    Records = paginatedRecords
                };

            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(incidentRCAListParams.ModuleId, incidentRCAListParams.MenuId, "GetRCAPending - Repository", ex.Message, ex.StackTrace, incidentRCAListParams.LoginUserId);
                throw;
            }
        }

        public async Task<PaginatedResponse<IncidentRCAList>> GetRCACompleted(IncidentRCAListParams incidentRCAListParams)
        {
            try
            {
                var query = from rca in _context.IncidentRCA
                            where rca.IsDelete == false && rca.RCAStatus == "Completed"
                            join closure in _context.IncidentClosure
                            on rca.IncidentClosureId equals closure.IncidentClosureId
                            select new { RCA = rca, Closure = closure };

                if (!string.IsNullOrEmpty(incidentRCAListParams.FacilityIds))
                {
                    var facilityIds = incidentRCAListParams.FacilityIds
                                        .Split(',')
                                        .Select(id => int.Parse(id.Trim()))
                                        .ToList();

                    query = query.Where(x => facilityIds.Contains((int)x.RCA.FacilityId));
                }
                else
                {
                    query = query.Where(x => x.RCA.FacilityId == incidentRCAListParams.HeaderFacilityId);
                }

                if (incidentRCAListParams.IncidentId > 0)
                {
                    query = query.Where(x => x.RCA.IncidentId == incidentRCAListParams.IncidentId);
                }
                if (incidentRCAListParams.AffectedCategoryId > 0)
                {
                    query = query.Where(x => x.Closure.AffectedCategoryId == incidentRCAListParams.AffectedCategoryId);
                }
                if (incidentRCAListParams.MainCategoryId > 0)
                {
                    query = query.Where(x => x.Closure.MainCategoryId == incidentRCAListParams.MainCategoryId);
                }
                if (incidentRCAListParams.SubCategoryId > 0)
                {
                    query = query.Where(x => x.Closure.SubCategoryId == incidentRCAListParams.SubCategoryId);
                }
                if (incidentRCAListParams.IncidentDetailId > 0)
                {
                    query = query.Where(x => x.Closure.IncidentDetailId == incidentRCAListParams.IncidentDetailId);
                }
                if (incidentRCAListParams.IncidentTypeId > 0)
                {
                    query = query.Where(x => x.Closure.IncidentTypeId == incidentRCAListParams.IncidentTypeId);
                }
                if (incidentRCAListParams.IncidentRiskLevelId > 0)
                {
                    query = query.Where(x => x.Closure.IncidentRiskLevelId == incidentRCAListParams.IncidentRiskLevelId);
                }

                var resultQuery = from I in query
                                  join MB in _context.UserMaster on I.RCA.ModifiedBy equals MB.UserId
                                  join AP in _context.IncidentApproval on I.Closure.IncidentId equals AP.IncidentId
                                  join RI in _context.ReportIncident on I.Closure.IncidentId equals RI.IncidentId
                                  join D in _context.DepartmentMaster on AP.DepartmentId equals D.DepartmentId
                                  join ITG in _context.IncidentType on I.Closure.IncidentTypeId equals ITG.IncidentTypeId into incTypeGroup
                                  from IT in incTypeGroup.DefaultIfEmpty()
                                  join F in _context.Facility on I.RCA.FacilityId equals F.FacilityId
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
                                  join TT in _context.IncidentClosureTAT on I.RCA.FacilityId equals TT.FacilityId
                                  join IR in _context.IncidentRiskLevel on I.Closure.IncidentRiskLevelId equals IR.IncidentRiskLevelId into RiskLevelGroup
                                  from IRL in RiskLevelGroup.DefaultIfEmpty()
                                  where TT.MenuId == 31 && TT.SLAPriority == AP.SLAPriority

                                  select new IncidentRCAList
                                  {
                                      IncidentId = I.RCA.IncidentId,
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
                                      CompletedBy = MB.UserName,
                                      CompletedDate = I.Closure.ModifiedDate,
                                      ReportedDate = RI.ReportingDateTime,
                                      IncidentStatus = IS.DisplayName,
                                      TAT = I.RCA.ClosureTATDays,
                                      TATCompliance = TT.ClosureTATDays > I.RCA.ClosureTATDays ? "No" : "Yes",
                                      IncidentLevel = IRL.IncidentRiskLevel ?? "",
                                      IncidentLevelColor = IRL.BackgroundColorCode,
                                      AddedEditedBy = MB.UserName,
                                      AddedEditedDate = (DateTime)I.RCA.ModfiedDate,
                                      RCAId = I.RCA.RCAId
                                  };


                var resultList = await resultQuery.OrderByDescending(r => r.CompletedDate).AsNoTracking().ToListAsync();

                var totalRecords = resultList.Count();

                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<IncidentRCAList>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<IncidentRCAList>()
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)incidentRCAListParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = await resultQuery
                    .Skip((incidentRCAListParams.PageIndex - 1) * incidentRCAListParams.PageSize)
                    .Take(incidentRCAListParams.PageSize)
                    .ToListAsync();

                return new PaginatedResponse<IncidentRCAList>
                {
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    Records = paginatedRecords
                };

            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(incidentRCAListParams.ModuleId, incidentRCAListParams.MenuId, "GetRCACompleted - Repository", ex.Message, ex.StackTrace, incidentRCAListParams.LoginUserId);
                throw;
            }
        }

        public async Task<PaginatedResponse<IncidentRCAList>> GetRCADrafted(IncidentRCAListParams incidentRCAListParams)
        {
            try
            {
                var query = from rca in _context.IncidentRCA
                            where rca.IsDelete == false && rca.RCAStatus == "Draft"
                            join closure in _context.IncidentClosure
                            on rca.IncidentClosureId equals closure.IncidentClosureId
                            select new { RCA = rca, Closure = closure };

                if (!string.IsNullOrEmpty(incidentRCAListParams.FacilityIds))
                {
                    var facilityIds = incidentRCAListParams.FacilityIds
                                        .Split(',')
                                        .Select(id => int.Parse(id.Trim()))
                                        .ToList();

                    query = query.Where(x => facilityIds.Contains((int)x.RCA.FacilityId));
                }
                else
                {
                    query = query.Where(x => x.RCA.FacilityId == incidentRCAListParams.HeaderFacilityId);
                }

                if (incidentRCAListParams.IncidentId > 0)
                {
                    query = query.Where(x => x.RCA.IncidentId == incidentRCAListParams.IncidentId);
                }
                if (incidentRCAListParams.AffectedCategoryId > 0)
                {
                    query = query.Where(x => x.Closure.AffectedCategoryId == incidentRCAListParams.AffectedCategoryId);
                }
                if (incidentRCAListParams.MainCategoryId > 0)
                {
                    query = query.Where(x => x.Closure.MainCategoryId == incidentRCAListParams.MainCategoryId);
                }
                if (incidentRCAListParams.SubCategoryId > 0)
                {
                    query = query.Where(x => x.Closure.SubCategoryId == incidentRCAListParams.SubCategoryId);
                }
                if (incidentRCAListParams.IncidentDetailId > 0)
                {
                    query = query.Where(x => x.Closure.IncidentDetailId == incidentRCAListParams.IncidentDetailId);
                }
                if (incidentRCAListParams.IncidentTypeId > 0)
                {
                    query = query.Where(x => x.Closure.IncidentTypeId == incidentRCAListParams.IncidentTypeId);
                }
                if (incidentRCAListParams.IncidentRiskLevelId > 0)
                {
                    query = query.Where(x => x.Closure.IncidentRiskLevelId == incidentRCAListParams.IncidentRiskLevelId);
                }

                var resultQuery = from I in query
                                  join MB in _context.UserMaster on I.RCA.ModifiedBy equals MB.UserId
                                  join AP in _context.IncidentApproval on I.Closure.IncidentId equals AP.IncidentId
                                  join RI in _context.ReportIncident on I.Closure.IncidentId equals RI.IncidentId
                                  join D in _context.DepartmentMaster on AP.DepartmentId equals D.DepartmentId
                                  join ITG in _context.IncidentType on I.Closure.IncidentTypeId equals ITG.IncidentTypeId into incTypeGroup
                                  from IT in incTypeGroup.DefaultIfEmpty()
                                  join F in _context.Facility on I.RCA.FacilityId equals F.FacilityId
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
                                  join TT in _context.IncidentClosureTAT on I.RCA.FacilityId equals TT.FacilityId
                                  join IR in _context.IncidentRiskLevel on I.Closure.IncidentRiskLevelId equals IR.IncidentRiskLevelId into RiskLevelGroup
                                  from IRL in RiskLevelGroup.DefaultIfEmpty()
                                  where TT.MenuId == 31 && TT.SLAPriority == AP.SLAPriority

                                  select new IncidentRCAList
                                  {
                                      IncidentId = I.RCA.IncidentId,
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
                                      CompletedBy = MB.UserName,
                                      CompletedDate = I.Closure.ModifiedDate,
                                      ReportedDate = RI.ReportingDateTime,
                                      IncidentStatus = IS.DisplayName,
                                      TAT = CalculateWorkingDays(I.RCA.CreatedDate, I.RCA.RCAEntryDate, TT.TATCalculationType, TT.ClosureTATDays).TATDays,
                                      TATCompliance = CalculateWorkingDays(I.RCA.CreatedDate, I.RCA.RCAEntryDate, TT.TATCalculationType, TT.ClosureTATDays).TATCompliance,
                                      IncidentLevel = IRL.IncidentRiskLevel ?? "",
                                      IncidentLevelColor = IRL.BackgroundColorCode,
                                      AddedEditedBy = MB.UserName,
                                      AddedEditedDate = (DateTime)I.RCA.ModfiedDate,
                                      RCAId = I.RCA.RCAId
                                  };


                var resultList = await resultQuery.OrderByDescending(r => r.CompletedDate).AsNoTracking().ToListAsync();

                var totalRecords = resultList.Count();

                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<IncidentRCAList>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<IncidentRCAList>()
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)incidentRCAListParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = await resultQuery
                    .Skip((incidentRCAListParams.PageIndex - 1) * incidentRCAListParams.PageSize)
                    .Take(incidentRCAListParams.PageSize)
                    .ToListAsync();

                return new PaginatedResponse<IncidentRCAList>
                {
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    Records = paginatedRecords
                };

            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(incidentRCAListParams.ModuleId, incidentRCAListParams.MenuId, "GetRCADrafted - Repository", ex.Message, ex.StackTrace, incidentRCAListParams.LoginUserId);
                throw;
            }
        }

        public async Task<List<IncidentRCAPendingDownload>> DownloadDataIncidentRCAPending(IncidentRCAListParams incidentRCAListParams)
        {
            try
            {
                // Start building the base query
                var resultList = GetRCAPending(incidentRCAListParams).Result.Records.ToList();

                var processedResults = resultList.Select(r =>
                {
                    return new IncidentRCAPendingDownload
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
                        IncidentLevel = r.IncidentLevel,
                        IncidentLevelColor = r.IncidentLevelColor,
                        AddedEditedBy = r.AddedEditedBy,
                        AddedEditedDate = r.AddedEditedDate
                    };
                }).ToList();


                return processedResults.ToList();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentRCAListParams.ModuleId, incidentRCAListParams.MenuId, "DownloadDataIncidentRCAPending - Repository", ex.Message, ex.StackTrace, incidentRCAListParams.LoginUserId);
                throw;
            }
        }

        public async Task<List<IncidentRCACompletedDownload>> DownloadDataIncidentRCACompleted(IncidentRCAListParams incidentRCAListParams)
        {
            try
            {
                // Start building the base query
                var resultList = GetRCACompleted(incidentRCAListParams).Result.Records.ToList();

                var processedResults = resultList.Select(r =>
                {
                    return new IncidentRCACompletedDownload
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
                        IncidentLevel = r.IncidentLevel,
                        IncidentLevelColor = r.IncidentLevelColor,
                        CompletedBy = r.CompletedBy,
                        CompletedDate = r.CompletedDate,
                        AddedEditedBy = r.AddedEditedBy,
                        AddedEditedDate = r.AddedEditedDate
                    };
                }).ToList();


                return processedResults.ToList();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentRCAListParams.ModuleId, incidentRCAListParams.MenuId, "DownloadDataIncidentRCACompleted - Repository", ex.Message, ex.StackTrace, incidentRCAListParams.LoginUserId);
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
        #endregion

        #region Detail
        public async Task<IncidentRCAEntry> GetIncidentRCAEntryData(long RCAId, int ModuleId, int MenuId, long LoginUserId)
        {
            try
            {
                var query = _context.IncidentRCA.AsQueryable();
                //To check ListingTabNo to fetch Drafted List or To be Resubmitted List

                // Apply optional filters dynamically
                var filters = new List<Expression<Func<IncidentRCA, bool>>>
                {
                    c => c.IsDelete == false &&  c.RCAStatus == "Pending"
                };

                // Apply all filters to the query
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }

                var resultQuery = from R in query where R.RCAId == RCAId
                                  join I in _context.ReportIncident on R.IncidentId equals I.IncidentId
                                  join IA in _context.IncidentApproval on I.IncidentId equals IA.IncidentId
                                                           
                                  select new IncidentRCAEntry
                                  {
                                      RCAId = R.RCAId,
                                      IncidentId = R.IncidentId,
                                      IncidentNo = I.IncidentNo,
                                      IncidentApprovalId = IA.IncidentApprovalId,
                                      FacilityId = R.FacilityId,
                                      IncidentClosureId = R.IncidentClosureId,
                                      RCAStatus = R.RCAStatus,
                                      IsFillRCA = R.IsFillRCA,
                                      Introduction = _incidentRCA_DefaultContentRepository.GetRCADefaultContent(ModuleId,MenuId,R.FacilityId,LoginUserId, "Introduction").Result,
                                      ActionPlan = _incidentRCA_DefaultContentRepository.GetRCADefaultContent(ModuleId,MenuId,R.FacilityId,LoginUserId, "Action Plan").Result
                                  };

                var resultList = await resultQuery.FirstOrDefaultAsync();

                if (resultList != null)
                {
                    resultList.rcaQuestions = _incidentRCAQuestionsRepository.GetRCAQuestions(ModuleId, MenuId, resultList.FacilityId, LoginUserId).Result;
                }

                return resultList;

            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetIncidentRCAEntryData - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }

        public async Task<IncidentRCADraftEntry> GetIncidentRCADraftData(long RCAId, int ModuleId, int MenuId, long LoginUserId)
        {
            try
            {
                var query = _context.IncidentRCA.AsQueryable();
                //To check ListingTabNo to fetch Drafted List or To be Resubmitted List

                // Apply optional filters dynamically
                var filters = new List<Expression<Func<IncidentRCA, bool>>>
                {
                    c => c.IsDelete == false &&  c.RCAStatus == "Draft"
                };

                // Apply all filters to the query
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }

                var resultQuery = from R in query
                                  where R.RCAId == RCAId
                                  join I in _context.ReportIncident on R.IncidentId equals I.IncidentId
                                  join IA in _context.IncidentApproval on I.IncidentId equals IA.IncidentId

                                  select new IncidentRCADraftEntry
                                  {
                                      RCAId = R.RCAId,
                                      IncidentId = R.IncidentId,
                                      IncidentNo = I.IncidentNo,
                                      IncidentApprovalId = IA.IncidentApprovalId,
                                      FacilityId = R.FacilityId,
                                      IncidentClosureId = R.IncidentClosureId,
                                      RCAStatus = R.RCAStatus,
                                      IsFillRCA = R.IsFillRCA,
                                      Introduction = _incidentRCA_DefaultContentRepository.GetRCADefaultContent(ModuleId, MenuId, R.FacilityId, LoginUserId, "Introduction").Result,
                                      ActionPlan = _incidentRCA_DefaultContentRepository.GetRCADefaultContent(ModuleId, MenuId, R.FacilityId, LoginUserId, "Action Plan").Result,
                                      TeamMembers = R.TeamMembers,
                                      MailNotifyStaffId = R.MailNotifyStaffId,
                                      FishboneAutogenFileName = R.FishboneAutogenFileName,
                                      FishboneAutogenFilePath = R.FishboneAutogenFilePath,
                                      FishboneOriginalFileName = R.FishboneOriginalFileName,
                                      FishboneOriginalFilePath = R.FishboneOriginalFilePath,
                                  };

                var resultList = await resultQuery.FirstOrDefaultAsync();

                if (resultList != null)
                {
                    resultList.teamMembersRCA = GetTeamMembersList(RCAId, ModuleId, MenuId, LoginUserId).Result;
                    resultList.RCAEventSequence = _incidentRCA_EventSequenceRepository.GetEventSequenceList(RCAId, ModuleId, MenuId, LoginUserId).Result;
                    resultList.rCAQuestionAnswers = _incidentRCA_QARepository.GetRCAQuestionAnswerList(RCAId, ModuleId, MenuId, LoginUserId).Result;
                    resultList.rcaActions = _incidentRCA_ActionsRepository.GetRCAActionsList(RCAId, ModuleId, MenuId, LoginUserId).Result;
                    resultList.mailToStaffs = GetMailToStaffList(RCAId, ModuleId, MenuId, LoginUserId).Result;
                    resultList.incidentRCA_Attachments= _incidentRCA_AttachmentRepository.GetRCAAttachmentList(RCAId, ModuleId, MenuId, LoginUserId).Result;
                }

                return resultList;

            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetIncidentRCADraftData - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }

        public async Task<List<TeamMembersRCA>> GetTeamMembersList(long RCAId, int ModuleId, int MenuId, long LoginUserId)
        {
            try
            {
                var query = _context.IncidentRCA.Where(x => x.RCAId == RCAId)
                             .Select(x => x.TeamMembers).FirstOrDefault();

                // Split the TeamMembers string into an array
                var teamMemberIds = query?.Split(",") ?? Array.Empty<string>();

                // Convert the teamMemberIds to the appropriate type (e.g., int or long if UserId is not a string)
                var convertedIds = teamMemberIds.Select(id => long.Parse(id)).ToList(); // Adjust type if needed

                // Query the database for the team member details
                var resultQuery = from AD in _context.UserMaster
                                  join D in _context.DepartmentMaster on AD.DepartmentId equals D.DepartmentId
                                  join DS in _context.DesignationMaster on AD.DesignationId equals DS.DesignationId
                                  where convertedIds.Contains(AD.UserId) // Filter by the teamMemberIds
                                  select new TeamMembersRCA
                                  {
                                      UserName = AD.UserName,
                                      Department = D.DepartmentName,
                                      Designation = DS.DesignationName,
                                      UserId = AD.UserId, // Convert to string if needed
                                  };

                // Execute the query and return the results
                var teamMembers = await resultQuery.ToListAsync();

                return teamMembers;
            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetTeamMembersList - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }

        public async Task<List<MailToStaff>> GetMailToStaffList(long RCAId, int ModuleId, int MenuId, long LoginUserId)
        {
            try
            {
                var query = _context.IncidentRCA.Where(x => x.RCAId == RCAId)
                             .Select(x => x.MailNotifyStaffId).FirstOrDefault();

                // Split the TeamMembers string into an array
                var mailToStaffIds = query?.Split(",") ?? Array.Empty<string>();

                // Convert the teamMemberIds to the appropriate type (e.g., int or long if UserId is not a string)
                var convertedIds = mailToStaffIds.Select(id => long.Parse(id)).ToList(); // Adjust type if needed

                // Query the database for the team member details
                var resultQuery = from AD in _context.UserMaster
                                  join D in _context.DepartmentMaster on AD.DepartmentId equals D.DepartmentId
                                  join DS in _context.DesignationMaster on AD.DesignationId equals DS.DesignationId
                                  where convertedIds.Contains(AD.UserId) // Filter by the teamMemberIds
                                  select new MailToStaff
                                  {
                                      UserName = AD.UserName,
                                      Department = D.DepartmentName,
                                      Designation = DS.DesignationName,
                                      UserId = AD.UserId, // Convert to string if needed
                                  };

                // Execute the query and return the results
                var mailToStaffs = await resultQuery.ToListAsync();

                return mailToStaffs;
            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetMailToStaffList - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }
        #endregion

        #region Save
        public async Task<RCASave> SaveRCA(RCASave rcaSave, List<IncidentRCA_Attachment> incidentRCA_Attachment)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    var statusId = _context.IncidentStatus.Where(x => x.IncidentStatus == "Awaiting Closure").Select(x => x.IncidentStatusId).FirstOrDefault();

                    var reportIncident = _context.ReportIncident.Where(x => x.IncidentId == rcaSave.IncidentId).FirstOrDefault();
                    var incidentClosure = _context.IncidentClosure.Where(x => x.IncidentClosureId == rcaSave.IncidentClosureId).FirstOrDefault();

                    reportIncident.IncidentStatusId = statusId;

                    IncidentRCA incidentRCA = _context.IncidentRCA.Where(x => x.RCAId == rcaSave.RCAId).FirstOrDefault();

                    incidentRCA.TeamMembers = rcaSave.TeamMembers; incidentRCA.MailNotifyStaffId = rcaSave.MailNotifyStaffId;
                    incidentRCA.RCAStatus = rcaSave.RCAStatus; incidentRCA.FishboneAutogenFileName = rcaSave.FishboneAutogenFileName;
                    incidentRCA.FishboneAutogenFilePath = rcaSave.FishboneAutogenFilePath; incidentRCA.FishboneOriginalFilePath = rcaSave.FishboneOriginalFilePath;
                    incidentRCA.FishboneOriginalFileName = rcaSave.FishboneOriginalFileName; incidentRCA.ModifiedBy = rcaSave.LoginUserId;
                    incidentRCA.ModfiedDate = DateTime.Now; incidentRCA.IncidentClosureTATId = rcaSave.IncidentClosureTATId; incidentRCA.ClosureTATDays = rcaSave.ClosureTATDays;

                    incidentRCA.LoginUserId = rcaSave.LoginUserId;
                    incidentRCA.ModuleId = rcaSave.ModuleId;
                    incidentRCA.MenuId = rcaSave.MenuId;

                    _context.IncidentRCA.Update(incidentRCA);
                    if (rcaSave.RCAStatus == "Completed")
                    {
                        incidentClosure.IsRCACompleted = true;
                        _context.ReportIncident.Update(reportIncident);
                        _context.IncidentClosure.Update(incidentClosure);
                    }
                    await _context.SaveChangesAsync();

                    var oldEventSequence = _context.IncidentRCA_EventSequence.Where(x => x.RCAId == rcaSave.RCAId).ToList();

                    foreach (var oldData in oldEventSequence)
                    {
                        _context.IncidentRCA_EventSequence.Remove(oldData);
                        await _context.SaveChangesAsync();
                    }

                    foreach (var existData in rcaSave.eventSequenceSave)
                    {
                        IncidentRCA_EventSequence newData = new IncidentRCA_EventSequence();

                        newData.EventDate = existData.EventDate; newData.EventActivity = existData.EventActivity;
                        newData.IsDelete = false; newData.RCAId = rcaSave.RCAId; newData.OrderNo = existData.OrderNo;

                        _context.IncidentRCA_EventSequence.Add(newData);
                        await _context.SaveChangesAsync();
                    }

                    var oldQuestionAnswer = _context.IncidentRCA_QA.Where(x => x.RCAId == rcaSave.RCAId).ToList();

                    foreach (var oldData in oldQuestionAnswer)
                    {
                        _context.IncidentRCA_QA.Remove(oldData);
                        await _context.SaveChangesAsync();
                    }

                    foreach (var existData in rcaSave.rcaQuestionAnswerSave)
                    {
                        IncidentRCA_QA newData = new IncidentRCA_QA();

                        newData.RCAQuestionstId = existData.RCAQuestionsId; newData.RootCause = existData.RootCause;
                        newData.RootCauseFinding = existData.RootCauseFinding; newData.IsNotApplicable = existData.IsNotApplicable;
                        newData.IsDelete = false; newData.RCAId = rcaSave.RCAId;

                        _context.IncidentRCA_QA.Add(newData);
                        await _context.SaveChangesAsync();
                    }

                    var oldActions = _context.IncidentRCA_Actions.Where(x => x.RCAId == rcaSave.RCAId).ToList();

                    foreach (var oldData in oldActions)
                    {
                        _context.IncidentRCA_Actions.Remove(oldData);
                        await _context.SaveChangesAsync();
                    }

                    foreach (var existData in rcaSave.rcaActionsSave)
                    {
                        IncidentRCA_Actions newData = new IncidentRCA_Actions();

                        newData.RowNo = existData.RowNo; newData.AssignedTask = existData.AssignedTask; newData.RootCauseFinding = existData.RootCauseFinding;
                        newData.RootCauseReference = existData.RootCauseReference; newData.UserId = existData.UserId; newData.TargetDate = existData.TargetDate;
                        newData.IsManuallyAdded = existData.IsManuallyAdded; newData.RootCause = existData.RootCause; newData.ExistingControl = existData.ExistingControl;
                        newData.EffectivenessMeasure = existData.EffectivenessMeasure; newData.IsDelete = false; newData.RCAId = rcaSave.RCAId;

                        _context.IncidentRCA_Actions.Add(newData);
                        await _context.SaveChangesAsync();
                    }

                    var oldAttachment = _context.IncidentRCA_Attachment.Where(x => x.RCAId == rcaSave.RCAId).ToList();

                    foreach (var oldData in oldAttachment)
                    {
                        _context.IncidentRCA_Attachment.Remove(oldData);
                        await _context.SaveChangesAsync();
                    }

                    foreach (var existData in incidentRCA_Attachment)
                    {
                        _context.IncidentRCA_Attachment.Add(existData);
                        await _context.SaveChangesAsync();
                    }

                    // Commit the transaction if everything is successful
                    await transaction.CommitAsync();

                    if (rcaSave.RCAStatus == "Completed")
                    {
                        var incidentApproval = _context.IncidentApproval.Where(x=>x.IncidentId == rcaSave.IncidentId && x.IsDelete == false && x.IsRejected == false).FirstOrDefault();
                        await RootCauseAnalysisMailTrigger(incidentApproval, reportIncident, incidentRCA);

                        var websiteURL = await _context.Facility.Where(f => f.FacilityId == rcaSave.FacilityId).Select(f => f.WebsiteURL).FirstOrDefaultAsync();

                        await IncidentClosureRequestMailTrigger(incidentApproval, reportIncident, websiteURL, incidentRCA);
                    }

                    return rcaSave;
                }
                catch (DbUpdateException ex)
                {
                    // Handle any other non-DbUpdateException errors
                    await transaction.RollbackAsync();

                    await _errorLogService.LogErrorAsync(rcaSave.ModuleId, rcaSave.MenuId, "SaveRCA - Repository", ex.Message, ex.StackTrace, rcaSave.LoginUserId);
                    throw;
                }
            }
        }

        public async Task<PreviewRCASave> PreviewSaveRCA(PreviewRCASave rcaSave, List<IncidentRCA_Attachment> incidentRCA_Attachment)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    IncidentRCA incidentRCA = _context.IncidentRCA.Where(x => x.RCAId == rcaSave.RCAId).FirstOrDefault();

                    incidentRCA.TeamMembers = rcaSave.TeamMembers; incidentRCA.MailNotifyStaffId = rcaSave.MailNotifyStaffId;
                    incidentRCA.RCAStatus = "Draft"; incidentRCA.FishboneAutogenFileName = rcaSave.FishboneAutogenFileName;
                    incidentRCA.FishboneAutogenFilePath = rcaSave.FishboneAutogenFilePath; incidentRCA.FishboneOriginalFilePath = rcaSave.FishboneOriginalFilePath;
                    incidentRCA.FishboneOriginalFileName = rcaSave.FishboneOriginalFileName; incidentRCA.ModifiedBy = rcaSave.LoginUserId;
                    incidentRCA.ModfiedDate = DateTime.Now; incidentRCA.IncidentClosureTATId = rcaSave.IncidentClosureTATId; incidentRCA.ClosureTATDays = rcaSave.ClosureTATDays;

                    incidentRCA.LoginUserId = rcaSave.LoginUserId;
                    incidentRCA.ModuleId = rcaSave.ModuleId;
                    incidentRCA.MenuId = rcaSave.MenuId;

                    _context.IncidentRCA.Update(incidentRCA);
                    await _context.SaveChangesAsync();

                    var oldEventSequence = _context.IncidentRCA_EventSequence.Where(x => x.RCAId == rcaSave.RCAId).ToList();

                    foreach (var oldData in oldEventSequence)
                    {
                        _context.IncidentRCA_EventSequence.Remove(oldData);
                        await _context.SaveChangesAsync();
                    }

                    foreach (var existData in rcaSave.eventSequenceSave)
                    {
                        IncidentRCA_EventSequence newData = new IncidentRCA_EventSequence();

                        newData.EventDate = existData.EventDate; newData.EventActivity = existData.EventActivity;
                        newData.IsDelete = false; newData.RCAId = rcaSave.RCAId; newData.OrderNo = existData.OrderNo;

                        _context.IncidentRCA_EventSequence.Add(newData);
                        await _context.SaveChangesAsync();
                    }

                    var oldQuestionAnswer = _context.IncidentRCA_QA.Where(x => x.RCAId == rcaSave.RCAId).ToList();

                    foreach (var oldData in oldQuestionAnswer)
                    {
                        _context.IncidentRCA_QA.Remove(oldData);
                        await _context.SaveChangesAsync();
                    }

                    foreach (var existData in rcaSave.rcaQuestionAnswerSave)
                    {
                        IncidentRCA_QA newData = new IncidentRCA_QA();

                        newData.RCAQuestionstId = existData.RCAQuestionsId; newData.RootCause = existData.RootCause;
                        newData.RootCauseFinding = existData.RootCauseFinding; newData.IsNotApplicable = existData.IsNotApplicable;
                        newData.IsDelete = false; newData.RCAId = rcaSave.RCAId;

                        _context.IncidentRCA_QA.Add(newData);
                        await _context.SaveChangesAsync();
                    }

                    var oldActions = _context.IncidentRCA_Actions.Where(x => x.RCAId == rcaSave.RCAId).ToList();

                    foreach (var oldData in oldActions)
                    {
                        _context.IncidentRCA_Actions.Remove(oldData);
                        await _context.SaveChangesAsync();
                    }

                    foreach (var existData in rcaSave.rcaActionsSave)
                    {
                        IncidentRCA_Actions newData = new IncidentRCA_Actions();

                        newData.RowNo = existData.RowNo; newData.AssignedTask = existData.AssignedTask; newData.RootCauseFinding = existData.RootCauseFinding;
                        newData.RootCauseReference = existData.RootCauseReference; newData.UserId = existData.UserId; newData.TargetDate = existData.TargetDate;
                        newData.IsManuallyAdded = existData.IsManuallyAdded; newData.RootCause = existData.RootCause; newData.ExistingControl = existData.ExistingControl;
                        newData.EffectivenessMeasure = existData.EffectivenessMeasure; newData.IsDelete = false; newData.RCAId = rcaSave.RCAId;

                        _context.IncidentRCA_Actions.Add(newData);
                        await _context.SaveChangesAsync();
                    }

                    var oldAttachment = _context.IncidentRCA_Attachment.Where(x => x.RCAId == rcaSave.RCAId).ToList();

                    foreach (var oldData in oldAttachment)
                    {
                        _context.IncidentRCA_Attachment.Remove(oldData);
                        await _context.SaveChangesAsync();
                    }

                    foreach (var existData in incidentRCA_Attachment)
                    {
                        _context.IncidentRCA_Attachment.Add(existData);
                        await _context.SaveChangesAsync();
                    }

                    // Commit the transaction if everything is successful
                    await transaction.CommitAsync();

                    return rcaSave;
                }
                catch (DbUpdateException ex)
                {
                    // Handle any other non-DbUpdateException errors
                    await transaction.RollbackAsync();

                    await _errorLogService.LogErrorAsync(rcaSave.ModuleId, rcaSave.MenuId, "PreviewSaveRCA - Repository", ex.Message, ex.StackTrace, rcaSave.LoginUserId);
                    throw;
                }
            }
        }
        #endregion

        #region Notification
        private async Task RootCauseAnalysisMailTrigger(IncidentApproval incidentApproval, ReportIncident reportIncident, IncidentRCA incidentRCA)
        {
            try
            {
                int MailTaskId = 25;

                // Passing MailTaskId 
                var notificationTemplates = (dynamic)await _sendNotification.GetNotificationTemplateAsync(MailTaskId);
                var notificationDetails = await _sendNotification.GetNotificationMailRecipientsDetails(MailTaskId, (int)incidentRCA.FacilityId, incidentRCA.ModuleId, incidentRCA.MenuId, incidentRCA.LoginUserId);

                var staffData = await (from A in _context.IncidentRCA
                                       where A.RCAId == incidentRCA.RCAId
                                       join U in _context.UserMaster on A.ModifiedBy equals U.UserId
                                       join DE in _context.DesignationMaster on U.DesignationId equals DE.DesignationId
                                       join D in _context.DepartmentMaster on DE.DepartmentId equals D.DepartmentId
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
                                       .Replace("{{Task}}", "Root Cause Analysis")
                                       .Replace("{{Purpose}}", "Submission")
                                       .Replace("{{SubmittedOn}}", ((DateTime)incidentRCA.ModfiedDate).ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{SubmittedBy}}", staffData.StaffName)
                                       .Replace("{{Department}}", staffData.Department)
                                       .Replace("{{Designation}}", staffData.Designation)
                                       .Trim('"');

                        // Prepare mail parameters
                        var sendMailParams = new SendMailParams
                        {
                            FacilityId = (int)incidentRCA.FacilityId,
                            ModuleId = incidentRCA.ModuleId,
                            MenuId = incidentRCA.MenuId,
                            TemplateId = notificationTemplates.TemplateId,
                            ToUser = toUserList,
                            CCMailId = ccMailIds.Any() ? ccMailIds : null,
                            MailSubject = notificationTemplates.MailSubject.Replace("{0}", reportIncident.IncidentNo),
                            HTMLTemplate = existingTemplate,
                            LoginUserId = (int)incidentRCA.LoginUserId,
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
                await _errorLogService.LogErrorAsync(incidentRCA.ModuleId, incidentRCA.MenuId, "RootCauseAnalysisMailTrigger - Repository", ex.Message, ex.StackTrace, incidentRCA.LoginUserId);
            }
        }

        private async Task IncidentClosureRequestMailTrigger(IncidentApproval incidentApproval, ReportIncident reportIncident, string websiteURL, IncidentRCA incidentRCA)
        {
            try
            {
                // Passing MailTaskId 
                var MailTaskId = 26;
                var notificationTemplates = (dynamic)await _sendNotification.GetNotificationTemplateAsync(MailTaskId);
                var notificationDetails = await _sendNotification.GetNotificationMailRecipientsDetails(MailTaskId, (int)incidentRCA.FacilityId, incidentRCA.ModuleId, incidentRCA.MenuId, incidentRCA.LoginUserId);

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
                                       .Replace("{{Task}}", "Root Cause Analysis")
                                       .Replace("{{Purpose}}", "Submission")
                                       .Replace("{{Incident Closure}}",
                                            "<div style='text-align:center; margin-top:20px;'>" +
                                            "<a href='" + finalWebsiteURL + "' style='display:inline-block; padding:12px 25px; background-color:#28a745; color:white; text-decoration:none; font-size:16px; font-weight:600; border-radius:8px; border:1px solid #218838; font-family:Lato, sans-serif; box-shadow:0px 4px 6px rgba(0,0,0,0.1); cursor:pointer; text-align:center; width:auto;'>" +
                                            "Incident Closure</a></div>")
                                       .Trim('"');

                        // Prepare mail parameters
                        var sendMailParams = new SendMailParams
                        {
                            FacilityId = (int)incidentRCA.FacilityId,
                            ModuleId = incidentRCA.ModuleId,
                            MenuId = incidentRCA.MenuId,
                            TemplateId = notificationTemplates.TemplateId,
                            ToUser = toUserList,
                            CCMailId = ccMailIds.Any() ? ccMailIds : null,
                            MailSubject = notificationTemplates.MailSubject.Replace("{0}", reportIncident.IncidentNo),
                            HTMLTemplate = existingTemplate,
                            LoginUserId = (int)incidentRCA.LoginUserId,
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
                await _errorLogService.LogErrorAsync(incidentRCA.ModuleId, incidentRCA.MenuId, "IncidentClosureRequestMailTrigger - Repository", ex.Message, ex.StackTrace, incidentRCA.LoginUserId);
            }
        }
        #endregion

        #region View
        public async Task<IncidentRCAView> GetIncidentRCAViewData(long IncidentId, int ModuleId, int MenuId, long LoginUserId)
        {
            try
            {
                var query = _context.IncidentRCA.AsQueryable();
                //To check ListingTabNo to fetch Drafted List or To be Resubmitted List

                // Apply optional filters dynamically
                var filters = new List<Expression<Func<IncidentRCA, bool>>>
                {
                    c => c.IsDelete == false &&  c.RCAStatus == "Completed"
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
                                  join U in _context.UserMaster on R.ModifiedBy equals U.UserId
                                  join UD in _context.DepartmentMaster on U.DepartmentId equals UD.DepartmentId
                                  join UDG in _context.DesignationMaster on U.DesignationId equals UDG.DesignationId

                                  select new IncidentRCAView
                                  {
                                      RCAId = R.RCAId,
                                      IncidentNo = I.IncidentNo,
                                      FacilityId = R.FacilityId,
                                      Introduction = _incidentRCA_DefaultContentRepository.GetRCADefaultContent(ModuleId, MenuId, R.FacilityId, LoginUserId, "Introduction").Result,
                                      ActionPlan = _incidentRCA_DefaultContentRepository.GetRCADefaultContent(ModuleId, MenuId, R.FacilityId, LoginUserId, "Action Plan").Result,
                                      FishboneAutogenFileName = R.FishboneAutogenFileName,
                                      FishboneAutogenFilePath = R.FishboneAutogenFilePath,
                                      FishboneOriginalFileName = R.FishboneOriginalFileName,
                                      FishboneOriginalFilePath = R.FishboneOriginalFilePath,
                                      SubmittedBy = U.UserName,
                                      SubmittedDate = (DateTime)R.ModfiedDate,
                                      Department = UD.DepartmentName,
                                      Designation = UDG.DesignationName,
                                  };

                var resultList = await resultQuery.FirstOrDefaultAsync();

                if (resultList != null)
                {
                    resultList.teamMembersRCA = GetTeamMembersList(resultList.RCAId, ModuleId, MenuId, LoginUserId).Result;
                    resultList.RCAEventSequence = _incidentRCA_EventSequenceRepository.GetEventSequenceList(resultList.RCAId, ModuleId, MenuId, LoginUserId).Result;
                    resultList.rCAQuestionAnswers = _incidentRCA_QARepository.GetRCASavedQuestionAnswerList(resultList.RCAId, ModuleId, MenuId, LoginUserId).Result;
                    resultList.rcaActions = _incidentRCA_ActionsRepository.GetRCAActionsList(resultList.RCAId, ModuleId, MenuId, LoginUserId).Result;
                    resultList.mailToStaffs = GetMailToStaffList(resultList.RCAId, ModuleId, MenuId, LoginUserId).Result;
                    resultList.incidentRCA_Attachments = _incidentRCA_AttachmentRepository.GetRCAAttachmentList(resultList.RCAId, ModuleId, MenuId, LoginUserId).Result;
                }

                return resultList;

            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetIncidentRCAViewData - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }

        public async Task<PreviewIncidentRCAView> GetPreviewIncidentRCAViewData(long RCAId, int ModuleId, int MenuId, long LoginUserId)
        {
            try
            {
                var query = _context.IncidentRCA.AsQueryable();
                //To check ListingTabNo to fetch Drafted List or To be Resubmitted List

                // Apply optional filters dynamically
                var filters = new List<Expression<Func<IncidentRCA, bool>>>
                {
                    c => c.IsDelete == false &&  c.RCAStatus == "Draft"
                };

                // Apply all filters to the query
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }

                var resultQuery = from R in query
                                  where R.RCAId == RCAId
                                  join I in _context.ReportIncident on R.IncidentId equals I.IncidentId
                                  join IA in _context.IncidentApproval on I.IncidentId equals IA.IncidentId
                                  join U in _context.UserMaster on R.ModifiedBy equals U.UserId
                                  join UD in _context.DepartmentMaster on U.DepartmentId equals UD.DepartmentId
                                  join UDG in _context.DesignationMaster on U.DesignationId equals UDG.DesignationId

                                  select new PreviewIncidentRCAView
                                  {
                                      RCAId = R.RCAId,
                                      IncidentNo = I.IncidentNo,
                                      FacilityId = R.FacilityId,
                                      Introduction = _incidentRCA_DefaultContentRepository.GetRCADefaultContent(ModuleId, MenuId, R.FacilityId, LoginUserId, "Introduction").Result,
                                      ActionPlan = _incidentRCA_DefaultContentRepository.GetRCADefaultContent(ModuleId, MenuId, R.FacilityId, LoginUserId, "Action Plan").Result,
                                      FishboneAutogenFileName = R.FishboneAutogenFileName,
                                      FishboneAutogenFilePath = R.FishboneAutogenFilePath,
                                      FishboneOriginalFileName = R.FishboneOriginalFileName,
                                      FishboneOriginalFilePath = R.FishboneOriginalFilePath,
                                  };

                var resultList = await resultQuery.FirstOrDefaultAsync();

                if (resultList != null)
                {
                    resultList.teamMembersRCA = GetTeamMembersList(RCAId, ModuleId, MenuId, LoginUserId).Result;
                    resultList.RCAEventSequence = _incidentRCA_EventSequenceRepository.GetEventSequenceList(RCAId, ModuleId, MenuId, LoginUserId).Result;
                    resultList.rCAQuestionAnswers = _incidentRCA_QARepository.GetRCASavedQuestionAnswerList(RCAId, ModuleId, MenuId, LoginUserId).Result;
                    resultList.rcaActions = _incidentRCA_ActionsRepository.GetRCAActionsList(RCAId, ModuleId, MenuId, LoginUserId).Result;
                    resultList.mailToStaffs = GetMailToStaffList(RCAId, ModuleId, MenuId, LoginUserId).Result;
                    resultList.incidentRCA_Attachments = _incidentRCA_AttachmentRepository.GetRCAAttachmentList(RCAId, ModuleId, MenuId, LoginUserId).Result;
                }

                return resultList;

            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetPreviewIncidentRCAViewData - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }
        #endregion
    }
}
