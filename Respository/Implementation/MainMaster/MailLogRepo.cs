using System.Threading.Tasks;
using System.Linq;
using System;
using WebAPI.Models.Common;
using WebAPI.Services.Contracts.Common;
using WebAPI.Models.MainMaster;
using Microsoft.EntityFrameworkCore;
using WebAPI.Respository.Contracts.MainMaster;
using System.Collections.Generic;
using System.Linq.Expressions;
using Microsoft.IdentityModel.Tokens;

namespace WebAPI.Respository.Implementation.MainMaster
{
    public class MailLogRepo : IMailLogRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;

        public MailLogRepo(AppDbContext context, IErrorLogService errorLogService)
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
                                        && M.MenuLevel==2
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
                // Facility List
                var facilityList = await (from F in _context.Facility
                                          join C in _context.Company on F.CompanyId equals C.CompanyId
                                          where F.IsDelete == false && F.FacilityId != 1
                                          select new
                                          {
                                              F.FacilityId,
                                              FacilityName = C.CompanyName+"-"+F.FacilityName,
                                              F.FacilityCode
                                          }).OrderBy(f => f.FacilityId).ToListAsync();

                var referenceNo = await (from R in _context.MailLog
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
                    FacilityList = facilityList,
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

        public async Task<PaginatedResponse<object>> GetAllMailLog(MailLogListParams mailLogListParams)
        {
            try
            {
                var processedResults = await GetQueryExecution(mailLogListParams);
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
                if (mailLogListParams.PageSize <= 0)
                {
                    mailLogListParams.PageSize = 10; // Default to 10 if PageSize is invalid
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)mailLogListParams.PageSize);

                // Paginate the records
                var paginatedRecords = processedResults
                    .Skip((mailLogListParams.PageIndex - 1) * mailLogListParams.PageSize)
                    .Take(mailLogListParams.PageSize)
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
                await _errorLogService.LogErrorAsync(mailLogListParams.ModuleId, mailLogListParams.MenuId, "GetAllUserAssignment - Repository", ex.Message, ex.StackTrace, mailLogListParams.LoginUserId);
                throw;
            }
          }

        public async Task<List<object>> GetQueryExecution(MailLogListParams mailLogListParams)
        {
            try
            {
                var query = _context.MailLog.AsQueryable();

                var filters = new List<Expression<Func<MailLog, bool>>>
                {
                    c => c.IsDelete == false
                };

                if (mailLogListParams.ModuleName > 0)
                {
                    filters.Add(c => c.ModuleId == mailLogListParams.ModuleName);
                }
                if (mailLogListParams.PageName > 0)
                {
                    filters.Add(c => c.MenuId == mailLogListParams.PageName);
                }

                if (mailLogListParams.SendDateFrom != null)
                {
                    var sendDateFrom = mailLogListParams.SendDateFrom.Value.Date; 
                    filters.Add(c => c.CreatedDate >= sendDateFrom);
                }

                if (mailLogListParams.SendDateTO != null)
                {
                    var sendDateTo = mailLogListParams.SendDateTO.Value.Date.AddDays(1).AddTicks(-1); // Include the entire day
                    filters.Add(c => c.CreatedDate <= sendDateTo);
                }


                if (!string.IsNullOrEmpty(mailLogListParams.ToUserId))
                {
                    filters.Add(c => c.ToUserId == mailLogListParams.ToUserId);
                }
                if (!string.IsNullOrEmpty(mailLogListParams.ReferenceNo))
                {
                    filters.Add(c => c.ReferenceNo == mailLogListParams.ReferenceNo);
                }
                if (!string.IsNullOrEmpty(mailLogListParams.FacilityId))
                {
                    var facilityIds = mailLogListParams.FacilityId
                                        .Split(',')
                                        .Select(id => int.Parse(id.Trim()))
                                        .ToList();

                    filters.Add(c => facilityIds.Contains((int)c.FacilityId));
                }
                else
                {
                    filters.Add(c => c.FacilityId == mailLogListParams.HeaderFacility);
                }
                // Apply all filters to the query
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }
               
                var resultQuery = from ML in query
                                  join F in _context.Facility on ML.FacilityId equals F.FacilityId
                                  join C in _context.Company on F.CompanyId equals C.CompanyId
                                  join CB in _context.UserMaster on ML.CreatedBy equals CB.UserId
                                  join TMU in _context.UserMaster on ML.ToUserId equals TMU.UserId.ToString()
                                  join M in _context.ModuleList on ML.ModuleId equals M.ModuleId
                                  join Menu in _context.Menu on ML.MenuId equals Menu.MenuId
                                  where ML.IsDelete == false
                                  select new
                                  {
                                      ML.MailLogId,
                                      Facility = C.CompanyName + " - " + F.FacilityName,
                                      ML.ModuleId,
                                      M.ModuleName,
                                      ML.MenuId,
                                      Menu.MenuName,
                                      ML.TemplateId,
                                      ML.MailSubject,
                                      ML.FromMailId,
                                      ML.ToMailId,
                                      ML.CCMailId,
                                      ML.LogType,
                                      ML.ToUserId,
                                      ToMailStaffName=TMU.UserName,
                                      ML.ReferenceNo,
                                      ML.ReminderRemarks,
                                      ML.HTMLTemplate,
                                      ML.MailStatus,
                                      ML.MailError,
                                      ML.CreatedDate,
                                      ML.CreatedBy,
                                      CB.UserName,
                                      ML.IsDelete
                                  };

                var processedResults = await resultQuery.OrderByDescending(m=> m.CreatedDate).ToListAsync();

                return processedResults.Cast<object>().ToList();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(mailLogListParams.ModuleId, mailLogListParams.MenuId, "GetQueryExecution - Repository", ex.Message, ex.StackTrace, mailLogListParams.LoginUserId);
                throw;
            }
        }

        public async Task<List<object>> DownloadData(MailLogListParams mailLogListParams)
        {
            try
            {
                var query = _context.MailLog.AsQueryable();

                var filters = new List<Expression<Func<MailLog, bool>>>
                {
                    c => c.IsDelete == false
                };

                if (mailLogListParams.ModuleName > 0)
                {
                    filters.Add(c => c.ModuleId == mailLogListParams.ModuleName);
                }
                if (mailLogListParams.PageName > 0)
                {
                    filters.Add(c => c.MenuId == mailLogListParams.PageName);
                }

                if (mailLogListParams.SendDateFrom != null)
                {
                    var sendDateFrom = mailLogListParams.SendDateFrom.Value.Date;
                    filters.Add(c => c.CreatedDate >= sendDateFrom);
                }

                if (mailLogListParams.SendDateTO != null)
                {
                    var sendDateTo = mailLogListParams.SendDateTO.Value.Date.AddDays(1).AddTicks(-1); // Include the entire day
                    filters.Add(c => c.CreatedDate <= sendDateTo);
                }


                if (!string.IsNullOrEmpty(mailLogListParams.ToUserId))
                {
                    filters.Add(c => c.ToUserId == mailLogListParams.ToUserId);
                }
                if (!string.IsNullOrEmpty(mailLogListParams.ReferenceNo))
                {
                    filters.Add(c => c.ReferenceNo == mailLogListParams.ReferenceNo);
                }
                if (!string.IsNullOrEmpty(mailLogListParams.FacilityId))
                {
                    var facilityIds = mailLogListParams.FacilityId
                                        .Split(',')
                                        .Select(id => int.Parse(id.Trim()))
                                        .ToList();

                    filters.Add(c => facilityIds.Contains((int)c.FacilityId));
                }
                else
                {
                    filters.Add(c => c.FacilityId == mailLogListParams.HeaderFacility);
                }
                // Apply all filters to the query
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }

                var resultQuery = from ML in query
                                  join F in _context.Facility on ML.FacilityId equals F.FacilityId
                                  join C in _context.Company on F.CompanyId equals C.CompanyId
                                  join CB in _context.UserMaster on ML.CreatedBy equals CB.UserId
                                  join TMU in _context.UserMaster on ML.ToUserId equals TMU.UserId.ToString()
                                  join M in _context.ModuleList on ML.ModuleId equals M.ModuleId
                                  join Menu in _context.Menu on ML.MenuId equals Menu.MenuId
                                  where ML.IsDelete == false
                                  select new
                                  {
                                      ML.MailLogId,
                                      Facility = C.CompanyName + " - " + F.FacilityName,
                                      ML.ModuleId,
                                      M.ModuleName,
                                      ML.MenuId,
                                      Menu.MenuName,
                                      ML.TemplateId,
                                      ML.MailSubject,
                                      ML.FromMailId,
                                      ML.ToMailId,
                                      ML.CCMailId,
                                      ML.LogType,
                                      ML.ToUserId,
                                      ToMailStaffName = TMU.UserName,
                                      ML.ReferenceNo,
                                      ML.ReminderRemarks,
                                      ML.HTMLTemplate,
                                      ML.MailStatus,
                                      ML.MailError,
                                      ML.CreatedDate,
                                      ML.CreatedBy,
                                      CB.UserName,
                                      ML.IsDelete
                                  };

                var resultList = await resultQuery.OrderByDescending(m => m.CreatedDate).ToListAsync();

                // Process results and assign facilities to each user assignment
                var processedResults = resultList.Select(r =>
                {
                    

                    return new MailDownloadData
                    {
                        Facility = r.Facility,
                        ModuleName=r.ModuleName,
                        PageName=r.MenuName,
                        MailSubject=r.MailSubject,
                        FromMailId=r.FromMailId,
                        ToMailId=r.ToMailId,
                        ReferenceNo=r.ReferenceNo,
                        ToMailStaffName=r.ToMailStaffName,
                        SubmittedBy=r.UserName,
                        SendDateTime=r.CreatedDate
                    };
                }).ToList();

                return processedResults.Cast<object>().ToList();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(mailLogListParams.ModuleId, mailLogListParams.MenuId, "DownloadDate - Repository", ex.Message, ex.StackTrace, mailLogListParams.LoginUserId);
                throw;
            }
        }
    }
}
