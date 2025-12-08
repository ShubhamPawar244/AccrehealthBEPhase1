using System.Threading.Tasks;
using System;
using System.Linq;
using WebAPI.Models.Common;
using WebAPI.Services.Contracts.Common;
using WebAPI.Respository.Contracts.Common;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq.Expressions;
using WebAPI.Models.MainMaster;
using DocumentFormat.OpenXml.InkML;

namespace WebAPI.Respository.Implementation.Common
{
    public class AuditLogRepo :IAuditLogRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;

        public AuditLogRepo(AppDbContext context, IErrorLogService errorLogService)
        {
            _context = context;
            _errorLogService = errorLogService;
        }
        public async Task<object> PageLoadData(long LoginUserId, int ModuleId, int MenuId, int HeaderFacilityId)
        {
            try
            {

                var menuList = await (from M in _context.Menu
                                      where M.IsDelete == false && M.IsDeployed == true
                                      && M.MenuLevel == 2
                                      select new
                                      {
                                          M.MenuId,
                                          M.MenuName,
                                          M.ArabicLabel
                                      }).OrderBy(f => f.MenuName).ToListAsync();


                var moduleList = await (from M in _context.ModuleList
                                        where M.IsDelete == false && M.IsDeployed == true
                                        select new
                                        {
                                            M.ModuleId,
                                            M.ModuleName,
                                            M.DisplayName
                                        }).OrderBy(f => f.ModuleName).ToListAsync();

                // Staff List and EmployeeID List
                var staffList = await (from user in _context.UserMaster
                                       where user.StaffCategoryId != 1 && user.IsDelete == false && user.ActiveStatus == "Active"
                                       && user.DefaultFacilityId==HeaderFacilityId
                                       select new
                                       {
                                           user.UserId,
                                           user.UserName,
                                           user.EmployeeID,
                                           user.MailId,
                                           user.DepartmentName,
                                           user.PrimaryDesignation,
                                           user.ADUserLogonName
                                       }).OrderBy(f => f.UserName).ToListAsync();

                var referenceNo = await (from R in _context.EventLog
                                         where R.ReferenceNo != null
                                         select new
                                         {
                                             R.ReferenceNo
                                         }).Distinct().ToListAsync();


                // Construct the final JSON response
                var response = new
                {
                    ModuleList = moduleList,
                    PageName = menuList,
                    StaffList = staffList,
                    ReferenceList = referenceNo
                };

                return response;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "PageLoadData - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);
                throw;
            }
        }

        public async Task<PaginatedResponse<object>> GetAllEventLog(EventLogListParams eventLogListParams)
        {
            try
            {
                var processedResults = await GetQueryExecution(eventLogListParams);
                var totalRecords = processedResults.Count;

                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<object>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<object>()
                    };
                }
                // Ensure PageSize is valid (greater than 0) to avoid division by zero
                if (eventLogListParams.PageSize <= 0)
                {
                    eventLogListParams.PageSize = 10; // Default to 10 if PageSize is invalid
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)eventLogListParams.PageSize);

                // Paginate the records
                var paginatedRecords = processedResults
                    .Skip((eventLogListParams.PageIndex - 1) * eventLogListParams.PageSize)
                    .Take(eventLogListParams.PageSize)
                    .ToList();

                return new PaginatedResponse<object>
                {
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    Records = paginatedRecords
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(eventLogListParams.ModuleId, eventLogListParams.MenuId, "GetAll Event and Audit Log - Repository", ex.Message, ex.StackTrace, eventLogListParams.LoginUserId);
                throw;
            }
        }

        public async Task<List<object>> GetQueryExecution(EventLogListParams eventLogListParams)
        {
            try
            {
                var query = _context.EventLog.OrderByDescending(a=> a.EventTimestamp).AsQueryable();

                var filters = new List<Expression<Func<EventLog, bool>>>
                {
                    //c => c.IsDelete == false
                };

                if (eventLogListParams.ModuleName > 0)
                {
                    filters.Add(c => c.ModuleId == eventLogListParams.ModuleName);
                }
                if (eventLogListParams.PageName > 0)
                {
                    filters.Add(c => c.MenuId == eventLogListParams.PageName);
                }

                if (eventLogListParams.From != null)
                {
                    var DateFrom = eventLogListParams.From.Value.Date; // Ensure date only
                    filters.Add(c => c.EventTimestamp >= DateFrom);
                }

                if (eventLogListParams.TO != null)
                {
                    var DateTo = eventLogListParams.TO.Value.Date.AddDays(1).AddTicks(-1); // Include the entire day
                    filters.Add(c => c.EventTimestamp <= DateTo);
                }

                if (eventLogListParams.StaffName > 0)
                {
                    filters.Add(c => c.PerformedBy == eventLogListParams.StaffName);
                }
                if (!string.IsNullOrEmpty(eventLogListParams.ReferenceNo))
                {
                    filters.Add(c => c.ReferenceNo == eventLogListParams.ReferenceNo);
                }
                if (!string.IsNullOrEmpty(eventLogListParams.FacilityId))
                {
                    var facilityIds = eventLogListParams.FacilityId
                                        .Split(',')
                                        .Select(id => int.Parse(id.Trim()))
                                        .ToList();

                    filters.Add(c => facilityIds.Contains((int)c.FacilityId));
                }
                else
                {
                    filters.Add(c => c.FacilityId == eventLogListParams.HeaderFacility);
                }
                // Apply all filters to the query
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }

                var resultQuery = from EL in query
                                  join CB in _context.UserMaster on EL.PerformedBy equals CB.UserId 
                                  join M in _context.ModuleList on EL.ModuleId equals M.ModuleId
                                  join Menu in _context.Menu on EL.MenuId equals Menu.MenuId
                                  join F in _context.Facility on EL.FacilityId equals F.FacilityId
                                  join C in _context.Company on F.CompanyId equals C.CompanyId
                                  join UM in _context.UserMaster on EL.PerformedBy equals UM.UserId
                                  //join AL in _context.AuditLog on EL.Id equals AL.EventId into auditgroup
                                  //from AL in auditgroup.DefaultIfEmpty()
                                  //where ML.IsDelete == false
                                  select new
                                  {
                                     Id = EL.Id,
                                     ModuleId= EL.ModuleId,
                                     ModuleName= M.ModuleName,
                                     PageId= EL.MenuId,
                                     PageName= Menu.MenuName,
                                     UserName = UM.UserName,
                                     EventName = EL.EventName,
                                     Activity = EL.EventDetails,
                                     DateTime= EL.EventTimestamp,
                                      Facility = C.CompanyName + " - " + F.FacilityName,
                                      ReferenceNo =EL.ReferenceNo
                                     //AuditData = AL != null ? new
                                     //{
                                     //    AL.Id,
                                     //    AL.EventId,
                                     //    AL.ModuleId,
                                     //    AL.MenuId,
                                     //    AL.EntityId,
                                     //    AL.FieldName,
                                     //    AL.OldValue,
                                     //    AL.NewValue,
                                     //    UserName = AL.ChangedAt,
                                     //    DateTime = AL.ChangedBy,
                                     //    AL.FacilityId,
                                     //    AL.ReferenceNo

                                     //}:null
                                  };

                var processedResults = await resultQuery.ToListAsync();

                return processedResults.Cast<object>().ToList();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(eventLogListParams.ModuleId, eventLogListParams.MenuId, "GetQueryExecution - Repository", ex.Message, ex.StackTrace, eventLogListParams.LoginUserId);
                throw;
            }
        }

        public async Task<object> GetAuditLogById(long EventId, long LoginUserId, int moduleId, int menuId)
        {
            try
            {
                //var wares = await _context.Facility.Where(u => u.FacilityId == FacilityId && u.IsDelete == false).FirstAsync();
                var facility = await (from A in _context.AuditLog
                                      join F in _context.Facility on A.FacilityId equals F.FacilityId
                                      join C in _context.Company on F.CompanyId equals C.CompanyId
                                      join CB in _context.UserMaster on A.ChangedBy equals CB.UserId
                                      join ML in _context.ModuleList on A.ModuleId equals ML.ModuleId
                                      join menu in _context.Menu on A.MenuId equals menu.MenuId
                                      where  A.EventId == EventId
                                      select new
                                      {
                                          A.Id,
                                          ML.ModuleName,
                                          menu.MenuName,
                                          A.FieldName,
                                          A.OldValue,
                                          A.NewValue,
                                          ChangedBy=CB.UserName,
                                          ChangedAt=A.ChangedAt,
                                          A.EventId,
                                          Facility= C.CompanyName +" - "+F.FacilityName,
                                          A.ReferenceNo
                                      }).ToListAsync();
                return facility;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, menuId, "GetAuditLogById", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }

        public async Task<List<object>> DownloadData(EventLogListParams eventLogListParams)
        {
            try
            {
                var query = _context.EventLog.AsQueryable();

                var filters = new List<Expression<Func<EventLog, bool>>>
                {
                    //c => c.IsDelete == false
                };

                if (eventLogListParams.ModuleName > 0)
                {
                    filters.Add(c => c.ModuleId == eventLogListParams.ModuleName);
                }
                if (eventLogListParams.PageName > 0)
                {
                    filters.Add(c => c.MenuId == eventLogListParams.PageName);
                }

                if (eventLogListParams.From != null)
                {
                    var DateFrom = eventLogListParams.From.Value.Date; // Ensure date only
                    filters.Add(c => c.EventTimestamp >= DateFrom);
                }

                if (eventLogListParams.TO != null)
                {
                    var DateTo = eventLogListParams.TO.Value.Date.AddDays(1).AddTicks(-1); // Include the entire day
                    filters.Add(c => c.EventTimestamp <= DateTo);
                }

                if (eventLogListParams.StaffName > 0)
                {
                    filters.Add(c => c.PerformedBy == eventLogListParams.StaffName);
                }
                if (!string.IsNullOrEmpty(eventLogListParams.ReferenceNo))
                {
                    filters.Add(c => c.ReferenceNo == eventLogListParams.ReferenceNo);
                }
                if (!string.IsNullOrEmpty(eventLogListParams.FacilityId))
                {
                    var facilityIds = eventLogListParams.FacilityId
                                        .Split(',')
                                        .Select(id => int.Parse(id.Trim()))
                                        .ToList();

                    filters.Add(c => facilityIds.Contains((int)c.FacilityId));
                }
                else
                {
                    filters.Add(c => c.FacilityId == eventLogListParams.HeaderFacility);
                }
                // Apply all filters to the query
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }

                var resultQuery = from EL in query
                                  join CB in _context.UserMaster on EL.PerformedBy equals CB.UserId
                                  join M in _context.ModuleList on EL.ModuleId equals M.ModuleId
                                  join Menu in _context.Menu on EL.MenuId equals Menu.MenuId
                                  join F in _context.Facility on EL.FacilityId equals F.FacilityId
                                  join C in _context.Company on F.CompanyId equals C.CompanyId
                                  join UM in _context.UserMaster on EL.PerformedBy equals UM.UserId
                                  //join AL in _context.AuditLog on EL.Id equals AL.EventId into auditgroup
                                  //from AL in auditgroup.DefaultIfEmpty()
                                  //where ML.IsDelete == false
                                  select new
                                  {
                                      Id = EL.Id,
                                      ModuleId = EL.ModuleId,
                                      ModuleName = M.ModuleName,
                                      PageId = EL.MenuId,
                                      PageName = Menu.MenuName,
                                      UserName = UM.UserName,
                                      EventName = EL.EventName,
                                      Activity = EL.EventDetails,
                                      DateTime = EL.EventTimestamp,
                                      Facility = C.CompanyName + " - " + F.FacilityName,
                                      ReferenceNo = EL.ReferenceNo
                                      //AuditData = AL != null ? new
                                      //{
                                      //    AL.Id,
                                      //    AL.EventId,
                                      //    AL.ModuleId,
                                      //    AL.MenuId,
                                      //    AL.EntityId,
                                      //    AL.FieldName,
                                      //    AL.OldValue,
                                      //    AL.NewValue,
                                      //    UserName = AL.ChangedAt,
                                      //    DateTime = AL.ChangedBy,
                                      //    AL.FacilityId,
                                      //    AL.ReferenceNo

                                      //}:null
                                  };

                var resultList = await resultQuery.OrderByDescending(m => m.DateTime).ToListAsync();
                // Process results and assign facilities to each user assignment
                var processedResults = resultList.Select(r =>
                {

                    return new AuditlogDownloadData
                    {
                        Facility = r.Facility,
                        DateTime = r.DateTime,
                        StaffName = r.UserName,
                        ModuleName = r.ModuleName,
                        PageName = r.PageName,
                        ReferenceNo = r.ReferenceNo,
                        Activity=r.Activity

                    };
                }).ToList();

                return processedResults.Cast<object>().ToList();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(eventLogListParams.ModuleId, eventLogListParams.MenuId, "AuditlogDownloadDate - Repository", ex.Message, ex.StackTrace, eventLogListParams.LoginUserId);
                throw;
            }
        }

        public async Task<object> GetUserSessionLog(UserSessionLogListParams userSessionLogListParams)
        {
            try
            {
                var processedResults = await GetUserQueryExecution(userSessionLogListParams);
                var totalRecords = processedResults.Count;
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<object>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<object>()
                    };
                }
                if (userSessionLogListParams.PageSize <= 0)
                {
                    userSessionLogListParams.PageSize = 10; // Default to 10 if PageSize is invalid
                }
                var totalPages = (int)Math.Ceiling(totalRecords / (double)userSessionLogListParams.PageSize);
                var paginatedRecords = processedResults
            .Skip((userSessionLogListParams.PageIndex - 1) * userSessionLogListParams.PageSize)
            .Take(userSessionLogListParams.PageSize)
            .ToList();

                return new PaginatedResponse<object>
                {
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    Records = paginatedRecords
                };

                
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(userSessionLogListParams.ModuleId, userSessionLogListParams.MenuId, "GetAll session Log - Repository", ex.Message, ex.StackTrace, userSessionLogListParams.LoginUserId);
                throw;
            }
        }

        public async Task<List<object>> GetUserQueryExecution(UserSessionLogListParams userSessionLogListParams)
        {
            try
            {
                // Preprocess FacilityId by splitting and converting it outside of the LINQ expression.
                List<int> facilityIds = null;
                if (!string.IsNullOrEmpty(userSessionLogListParams.FacilityId))
                {
                    facilityIds = userSessionLogListParams.FacilityId
                        .Split(',')
                        .Select(id => int.Parse(id.Trim()))
                        .ToList();
                }

                // Preprocess EmployeeId filter
                string employeeIdFilter = userSessionLogListParams.EmployeeId;

                // Start the query for EventLog
                var filters = new List<Expression<Func<EventLog, bool>>>();

                // Apply From and To Date filters for EventLog
                if (userSessionLogListParams.From != null)
                {
                    var DateFrom = userSessionLogListParams.From.Value.Date;
                    filters.Add(c => c.EventTimestamp >= DateFrom);
                }

                if (userSessionLogListParams.TO != null)
                {
                    var DateTo = userSessionLogListParams.TO.Value.Date.AddDays(1).AddTicks(-1);
                    filters.Add(c => c.EventTimestamp <= DateTo);
                }

                // Apply filters to EventLog query
                var eventLogQuery = _context.EventLog.AsQueryable();
                foreach (var filter in filters)
                {
                    eventLogQuery = eventLogQuery.Where(filter);
                }

                // Now, build the query for LoginLog, UserMaster, and Facility, including the same filters
                var resultQuery = from loginLog in _context.LoginLog
                                  join user in _context.UserMaster on loginLog.UserId equals user.UserId
                                  join facility in _context.Facility on user.DefaultFacilityId equals facility.FacilityId
                                  join company in _context.Company on facility.CompanyId equals company.CompanyId
                                  where
                                      // From and To Date filters for LoginLog
                                      (userSessionLogListParams.From == null || loginLog.LoginDateTime >= userSessionLogListParams.From.Value.Date) &&
                                      (userSessionLogListParams.TO == null || loginLog.LoginDateTime <= userSessionLogListParams.TO.Value.Date.AddDays(1).AddTicks(-1)) &&

                                      // EmployeeId filter (Handle outside the query)
                                      (string.IsNullOrEmpty(employeeIdFilter) || user.EmployeeID.Contains(employeeIdFilter)) &&

                                      // FacilityId filter for LoginLog (Facility filtering can be done via FacilityId from the query parameter or the logged facility)
                                      (facilityIds == null || !facilityIds.Any() || facilityIds.Contains((int)facility.FacilityId))
                                  orderby loginLog.LoginDateTime descending
                                  select new
                                  {
                                      loginLog.LoginId,
                                      loginLog.UserId,
                                      user.UserName,
                                      loginLog.LoginDateTime,
                                      loginLog.IpAddress,
                                      FacilityName = company.CompanyName +"-"+ facility.FacilityName
                                  };

                // Execute the query and get the results
                var processedResults = await resultQuery.ToListAsync();

                // Return the results
                return processedResults.Cast<object>().ToList();
            }
            catch (Exception ex)
            {                                
                throw;
            }
        }



    }
}
