using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebAPI.Models.Common;
using WebAPI.Respository.Contracts.Common;
using System.Text;
using WebAPI.Models.MainMaster;
using DocumentFormat.OpenXml.Spreadsheet;
using WebAPI.Services.Contracts.Common;
using Microsoft.VisualBasic;
using System.Linq.Expressions;
using WebAPI.Models.MainMaster.DTO;

namespace WebAPI.Respository.Implementation.Common
{
    public class NotificationRepo : INotificationRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;

        public NotificationRepo(AppDbContext context, IErrorLogService errorLogService)
        {
            _context = context;
            _errorLogService = errorLogService;
        }

        public async Task<object> PageLoadData(int MenuId, int ModuleId, long LoginUserId)
        {
            try
            {
                //Menu List
                var menuList = await (from M in _context.Menu
                                      join ML in _context.ModuleList on M.ModuleId equals ML.ModuleId
                                      where M.IsDeployed == true
                                          && M.IsDelete == false
                                          && ML.IsDelete == false
                                          && ML.IsDeployed == true && M.ModuleId == ModuleId

                                      select new UserMenu
                                      {
                                          MenuId = M.MenuId,
                                          MenuName = M.MenuName,
                                          MenuLink = M.MenuLink,
                                          ParentMenuId = M.ParentMenuId,
                                          MenuOrder = M.MenuOrder,
                                      }).OrderBy(f => f.MenuName).ToListAsync();

                // Task List
                var taskList = await (from NT in _context.NotificationTaskList
                                      join M in _context.Menu on NT.MenuId equals M.MenuId
                                      where NT.IsDelete == false && NT.MailType == "Application"
                                      && M.ModuleId == ModuleId
                                      select new
                                      {
                                          MailTaskId = NT.MailTaskId,
                                          MenuId = NT.MenuId,
                                          MailTask = NT.MailTask,
                                          ModuleId = NT.ModuleId,
                                          MailType = NT.MailType
                                      }).OrderBy(f => f.MailTask).ToListAsync();

                // Task Variable List
                var variableList = await (from VL in _context.NotificationTaskVariable
                                          join T in _context.NotificationTaskList on VL.MailTaskId equals T.MailTaskId
                                          join M in _context.Menu on T.MenuId equals M.MenuId
                                          where VL.IsDelete == false && T.MailType == "Application" && T.IsDelete == false
                                          && M.ModuleId == ModuleId && M.IsDelete == false
                                          select new
                                          {
                                              VL.VariableFieldsId,
                                              VL.VariableName,
                                              VL.MailTaskId,
                                              VL.ButtonLink,
                                              VL.OrderNo
                                          }).OrderBy(VL => VL.MailTaskId)
                                                .ThenBy(VL => VL.OrderNo)
                                                .ToListAsync();

                // Construct the final JSON response
                var response = new
                {
                    MenuList = menuList,
                    TaskList = taskList,
                    VariableList = variableList,
                };

                return response;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "PageLoadData - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);
                throw;
            }
        }

        public async Task<object> GetTemplateByTask(int MenuId, int ModuleId, long LoginUserId, int MailTaskId)
        {
            try
            {
                //Template List
                var templateDetail = await (from M in _context.NotificationTemplate
                                            where M.MailTaskId == MailTaskId
                                                && M.IsDelete == false
                                            select new NotificationTemplate
                                            {
                                                TemplateId = M.TemplateId,
                                                MailTaskId = M.MailTaskId,
                                                MailSubject = M.MailSubject,
                                                DefaultTemplate = M.DefaultTemplate,
                                                CustomTemplate = M.CustomTemplate
                                            }).FirstOrDefaultAsync();

                // Recipient Detail
                var recipientDetail = await (from NT in _context.NotificationMailRecipient
                                             join R in _context.ApplicationRole on NT.RoleId equals R.RoleId into roleGroup
                                             from R in roleGroup.DefaultIfEmpty() // This ensures left join for RoleId
                                             join U in _context.UserMaster on NT.UserId equals U.UserId into userGroup
                                             from U in userGroup.DefaultIfEmpty() // This ensures left join for UserId
                                             join D in _context.DepartmentMaster on U.DepartmentId equals D.DepartmentId into DeptGroup
                                             from D in DeptGroup.DefaultIfEmpty() // This ensures left join for DepartmentId
                                             join DE in _context.DesignationMaster on NT.DesignationId equals DE.DesignationId into DesigGroup
                                             from DE in DesigGroup.DefaultIfEmpty() // Designation Join
                                             join DD in _context.DepartmentMaster on DE.DepartmentId equals DD.DepartmentId into DeptDesigGroup
                                             from DD in DeptDesigGroup.DefaultIfEmpty() // This ensures left join for DepartmentId
                                             join DF in _context.Facility on DE.FacilityId equals DF.FacilityId into FacilityDesigGroup
                                             from DF in FacilityDesigGroup.DefaultIfEmpty()
                                             join DFC in _context.Company on DF.CompanyId   equals DFC.CompanyId into FacilityCompanyGroup
                                             from DFC in FacilityCompanyGroup.DefaultIfEmpty()
                                             join SF in _context.Facility on U.DefaultFacilityId equals SF.FacilityId into StaffFacilityGroup
                                             from SF in StaffFacilityGroup.DefaultIfEmpty()
                                             join SC in _context.Company on SF != null ? SF.CompanyId : (int?)null equals SC.CompanyId into StaffCompanyGroup
                                             from SC in StaffCompanyGroup.DefaultIfEmpty() // Left join with Company
                                             where NT.IsDelete == false && NT.MailTaskId == MailTaskId
                                             select new
                                             {
                                                 NT.MailTaskId,
                                                 NT.MailRecipientId,
                                                 NT.UserType,
                                                 NT.SenderType,
                                                 NT.RoleId,
                                                 RoleName = R != null ? R.ApplicationRole : null, // Handle null values for RoleName
                                                 DesignationName = DE != null ? DE.DesignationName : null,
                                                 DesignationId = DE != null ? DE.DesignationId : (int?)null,
                                                 DepartmentDesignation = DD != null ? DD.DepartmentName : null,
                                                 DesignationFacilityId = DD != null ? NT.DesignationFacilityId : (long?)null,
                                                 DesignationFacility = DF != null ? DFC.CompanyName +" - "+ DF.FacilityName : null,
                                                // StaffFacilityId = SF != null ? NT.StaffFacilityId : (long?)null,
                                                 //StaffFacility = SF != null ? SF.FacilityName : null,
                                                 NT.UserId,
                                                 StaffName = U != null ? U.UserName : null, // Handle null values for StaffName
                                                 StaffFacilityName = U != null ? SC.CompanyName +'-'+ SF.FacilityName : null,
                                                 StaffFacilityId = U != null ? U.DefaultFacilityId : null,
                                                 Department = U != null ? D.DepartmentName : null
                                             }).ToListAsync();



                // Construct the final JSON response
                var response = new
                {
                    TemplateDetail = templateDetail,
                    RecipientDetail = recipientDetail
                };

                return response;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetTemplateByTask - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);
                throw;
            }
        }

        public async Task<PaginatedResponse<NotificationTemplateDto>> GetAllTemplates(NotificationListParams notificationListParams)
        {
            try
            {
                // Start with a query that joins NotificationTemplate and NotificationTaskList
                var query = (from T in _context.NotificationTemplate
                             join N in _context.NotificationTaskList on T.MailTaskId equals N.MailTaskId
                             join M in _context.Menu on N.MenuId equals M.MenuId
                             join U in _context.UserMaster on T.ModifiedBy equals U.UserId
                             where T.IsDelete == false && N.IsDelete == false && N.ModuleId == notificationListParams.ModuleId
                             && N.MailType == "Application"
                             select new NotificationTemplateDto
                             {
                                 // Select columns from NotificationTemplate
                                 TemplateId = T.TemplateId,
                                 MailTaskId = T.MailTaskId,
                                 MenuId = N.MenuId,
                                 MailTask = N.MailTask,
                                 PageName = M.MenuName,
                                 Added_EditedBy = U.UserName,
                                 Added_EditedDate = T.ModifiedDate,
                                 Role = string.Join(",",
                                (from R in _context.ApplicationRole
                                 join NM in _context.NotificationMailRecipient on R.RoleId equals NM.RoleId
                                 where NM.MailTaskId == N.MailTaskId && NM.UserType == "Role"
                                 select R.ApplicationRole)),
                                 Staff = string.Join(",",
                                (from R in _context.UserMaster
                                 join NM in _context.NotificationMailRecipient on R.UserId equals NM.UserId
                                 where NM.MailTaskId == N.MailTaskId && NM.UserType == "Staff"
                                 select R.UserName)),
                                 Designation = string.Join(",",
                                 (from D in _context.NotificationMailRecipient
                                  where D.MailTaskId == N.MailTaskId && D.UserType =="Designation"
                                  select D.DesignationName))
                             }).AsQueryable();

                // Apply dynamic filters based on the parameters in NotificationListParams
                if (notificationListParams.MailTaskId > 0)
                {
                    query = query.Where(c => c.MailTaskId == notificationListParams.MailTaskId);
                }

                if (notificationListParams.PageMenuId > 0)
                {
                    query = query.Where(c => c.MenuId == notificationListParams.PageMenuId);
                }

                // Calculate total records before applying pagination
                var totalRecords = await query.CountAsync();

                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<NotificationTemplateDto>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<NotificationTemplateDto>()
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)notificationListParams.PageSize);

                // Apply pagination (Skip and Take) to the query
                var paginatedRecords = await query
                    .Skip((notificationListParams.PageIndex - 1) * notificationListParams.PageSize)
                    .Take(notificationListParams.PageSize)
                    .ToListAsync();

                // Return paginated response
                return new PaginatedResponse<NotificationTemplateDto>
                {
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    Records = paginatedRecords
                };
            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(notificationListParams.ModuleId, notificationListParams.MenuId, "GetAllTemplates - Repository", ex.Message, ex.StackTrace, notificationListParams.LoginUserId);
                throw;
            }
        }


    }
}
