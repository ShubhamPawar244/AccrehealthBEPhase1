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
using WebAPI.Services.Contracts.Common;
using System.Linq.Expressions;
using WebAPI.Respository.Contracts.Incident;
using WebAPI.Models.MainMaster;
using WebAPI.Helpers.Common;
using DocumentFormat.OpenXml.Bibliography;
using Org.BouncyCastle.Asn1.X509;
using WebAPI.Services.Implementation.Common;
using System.Text;
using WebAPI.Helpers.Common.Contracts;
using System.Data;
using Microsoft.IdentityModel.Tokens;
using System.DirectoryServices.AccountManagement;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System.Reflection;
using static AHTSource.Models.Common.DOHAPIModel;


namespace WebAPI.Respository.Implementation.Incident
{
    public class ReportIncidentRepo : IReportIncidentRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IEventLogService _eventLogService;
        protected ISendNotification _sendNotification;
        protected IStoredProcedureHelper _storedProcedureHelper;
        private readonly IIncidentSubMasterRepo _incidentSubMasterRepository;
        private readonly IIncident_FormBuilderDataRepo _incident_FormBuilderDataRepository;
        public ReportIncidentRepo(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService, ISendNotification sendNotification, IStoredProcedureHelper storedProcedureHelper, IIncidentSubMasterRepo incidentSubMasterRepository, IIncident_FormBuilderDataRepo incident_FormBuilderDataRepository)
        {
            _context = context;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
            _sendNotification = sendNotification;
            _storedProcedureHelper = storedProcedureHelper;
            _incidentSubMasterRepository = incidentSubMasterRepository;
            _incident_FormBuilderDataRepository = incident_FormBuilderDataRepository;
        }


        public async Task<object> BriefPageLoadData()
        {
            try
            {


                var facilityList = await (from D in _context.Facility
                                           join C in _context.Company on D.CompanyId equals C.CompanyId
                                           where D.IsDelete == false && D.IsActive == true && C.IsActive == true
                                           select new
                                           {
                                               D.FacilityCode,
                                               D.FacilityId,
                                               FacilityName = C.CompanyName +'-'+ D.FacilityName
                                           }).ToListAsync();
                var departmentList = await (from D in _context.DepartmentMaster
                                            where D.IsDelete == false 
                                            select new
                                            {
                                                D.DepartmentId,
                                                D.DepartmentName,
                                                D.FacilityId
                                            }).ToListAsync();

                var isShowImmediateActionTextArea = await (from D in _context.PageUtility
                                                           where D.MenuId == 24 && D.PageUtilityId == 571
                                                           select new
                                                           {
                                                               D.IsShow
                                                           }).ToListAsync();


                // Construct the final JSON response
                var response = new
                {                   
                    FacilityList = facilityList,
                    DepartmentList = departmentList,
                    IsShowImmediateActionTextArea = isShowImmediateActionTextArea
                };

                return response;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(1, 1, "BriefIncident PageLoadData - Repository", ex.Message, ex.StackTrace, 2);
                throw;
            }
        }
        public async Task<object> BriefLoadDesignation(int DepartmentId)
        {
            try
            {

                var designationList = await (from D in _context.DesignationMaster
                                            where D.IsDelete == false && D.DepartmentId == DepartmentId
                                            select new
                                            {
                                                D.DepartmentId,
                                                D.DesignationName,
                                                D.DesignationId
                                            }).ToListAsync();

                if (designationList == null || !designationList.Any())
                {
                    return new
                    {
                        Message = Message.NoRecord
                    };
                }
                // Construct the final JSON response
                var response = new
                {
                   DesignationList = designationList
                };

                return response;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(1, 1, "Brief Incident LoadDesignation - Repository", ex.Message, ex.StackTrace, 2);
                throw;
            }
        }
        public async Task<object> BriefLoadStaff(int FacilityId)
        {
            try
            {

                var staffList = await (from U in _context.UserMaster 
                                             join D in _context.DepartmentMaster on U.DepartmentId equals D.DepartmentId
                                             join De in _context.DesignationMaster on U.DesignationId equals De.DesignationId
                                             join F in _context.Facility on U.DefaultFacilityId equals F.FacilityId
                                             where U.IsDelete == false && U.ActiveStatus == "Active" 
                                             && F.IsActive == true && F.IsDelete == false && U.DefaultFacilityId == FacilityId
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

                if (staffList == null || !staffList.Any())
                {
                    return new
                    {
                        Message = Message.NoRecord
                    };
                }
                // Construct the final JSON response
                var response = new
                {
                    StaffList = staffList
                };

                return response;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(1, 1, "Brief Incident LoadStaff - Repository", ex.Message, ex.StackTrace, 2);
                throw;
            }
        }

        public async Task<BriefIncidentSave> CreateBriefIncident(BriefIncidentSave briefIncidentSave)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    var incidentReferenceTable = await (from I in _context.IncidentReferenceNo
                                                        where I.FacilityId == briefIncidentSave.reportIncident.FacilityId
                                                        select new
                                                        {
                                                            I.DateFormat,
                                                            I.IncidentReferenceNo,
                                                            I.NumberSequence,
                                                            I.NumberReset
                                                        }).FirstOrDefaultAsync();
                    if (incidentReferenceTable == null)
                    {

                        throw new Exception("NoIncidentNumber");
                    }
                    var dateFormat = DateFormatHelper.GetCurrentDateTimeInFormat(incidentReferenceTable.DateFormat);
                    var incidentCount = await (from R in _context.ReportIncident
                                               where R.FacilityId == briefIncidentSave.reportIncident.FacilityId &&
                                                     (
                                                         incidentReferenceTable.NumberReset == "Day-Wise" && R.ReportingDateTime.Date == DateTime.Now.Date ||
                                                         incidentReferenceTable.NumberReset == "Month-Wise" && R.ReportingDateTime.Month == DateTime.Now.Month && R.ReportingDateTime.Year == DateTime.Now.Year ||
                                                         incidentReferenceTable.NumberReset == "Week-Wise" && EF.Functions.DateDiffDay(R.ReportingDateTime, DateTime.Now) <= 7 ||
                                                         incidentReferenceTable.NumberReset == "Year-Wise" && R.ReportingDateTime.Year == DateTime.Now.Year
                                                     )
                                               select R.IncidentId).CountAsync();
                    // Apply first logic: Increment the count by 1
                    var incrementedCount = incidentCount + 1;

                    // Apply second logic: Format the count into a number sequence
                    var formattedCount = incrementedCount.ToString(incrementedCount < 1000 ? "D3" : "D");
                    ReportIncident reportIncident = new ReportIncident();
                    reportIncident.IncidentNo = incidentReferenceTable.IncidentReferenceNo + "-" + dateFormat + "-" + formattedCount;
                    reportIncident.IncidentStatusId = 2; // 2 means submitted for incident approval
                    reportIncident.FacilityId = briefIncidentSave.reportIncident.FacilityId;
                    reportIncident.IncidentDateTime = briefIncidentSave.reportIncident.IncidentDateTime;
                    reportIncident.ReportingDateTime = System.DateTime.Now;
                    reportIncident.BriefDescriptionOfIncident = briefIncidentSave.reportIncident.BriefDescriptionOfIncident;
                    reportIncident.ActionTaken = briefIncidentSave.reportIncident.ActionTaken;
                    reportIncident.IsActionTakenTable = briefIncidentSave.reportIncident.IsActionTakenTable;
                    reportIncident.DepartmentId = briefIncidentSave.reportIncident.DepartmentId;
                    reportIncident.DepartmentName = briefIncidentSave.reportIncident.DepartmentName;
                    reportIncident.LocationDetails = briefIncidentSave.reportIncident.LocationDetails;
                    reportIncident.ReportingStaffName = briefIncidentSave.reportIncident.ReportingStaffName;
                    reportIncident.ReportingStaffFacilityId = briefIncidentSave.reportIncident.ReportingStaffFacilityId;
                    reportIncident.ReportingStaffDepartmentId = briefIncidentSave.reportIncident.ReportingStaffDepartmentId;
                    reportIncident.ReportingStaffDesignationId = briefIncidentSave.reportIncident.ReportingStaffDesignationId;
                    reportIncident.MailId = briefIncidentSave.reportIncident.MailId;
                    reportIncident.Anonymous = "No";
                    reportIncident.StaffInvolved = false;
                    reportIncident.PatientInvolved = false;
                    reportIncident.VisitorInvolved = false;
                    reportIncident.CompanionInvolved = false;
                    reportIncident.OutSourcedStaffInvolved = false;
                    reportIncident.OthersInvolved = false;
                    reportIncident.IsWitnessedBy = false;
                    reportIncident.IsBriefIncident = true;
                    reportIncident.IsSentinel = false;
                    reportIncident.CreatedBy = 2;
                    reportIncident.CreatedDate = System.DateTime.Now;
                    reportIncident.ModifiedBy = 2;
                    reportIncident.ModifiedDate = System.DateTime.Now;
                    reportIncident.IsDelete = false;
                    _context.ReportIncident.Add(reportIncident);
                    await _context.SaveChangesAsync();

                    long insertedIncidentId = reportIncident.IncidentId;

                    if (briefIncidentSave.reportIncident.IsActionTakenTable == true && briefIncidentSave.incidentActionTaken.Any())
                    {

                        foreach (var actionTaken in briefIncidentSave.incidentActionTaken)
                        {
                            var incidentActionTaken = new IncidentActionTaken
                            {
                                RowNo = actionTaken.RowNo,
                                IncidentId = insertedIncidentId,
                                ResponsibleStaffId = actionTaken.ResponsibleStaffId,
                                ImmediateActionTaken = actionTaken.ImmediateActionTaken,
                                IsDelete = false
                            };

                            // Add the instance to the DbContext
                            _context.IncidentActionTaken.Add(incidentActionTaken);
                        }


                        await _context.SaveChangesAsync();
                    }

                    // Commit the transaction if everything is successful
                    await transaction.CommitAsync();
                    briefIncidentSave.reportIncident.IncidentId = insertedIncidentId;
                    briefIncidentSave.reportIncident.IncidentNo = reportIncident.IncidentNo;
                    //Mail Sending logic below

                    var incidentMailSupportingFields = new IncidentMailSupportingFields();
                    var requiredData = await (from D in _context.DepartmentMaster
                                              join DE in _context.DesignationMaster on D.DepartmentId equals DE.DepartmentId
                                              where DE.DesignationId == briefIncidentSave.reportIncident.ReportingStaffDesignationId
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
                    //get website link
                    var websiteURL = await _context.Facility.Where(f => f.FacilityId == briefIncidentSave.reportIncident.FacilityId).Select(f => f.WebsiteURL).FirstOrDefaultAsync();
                    incidentMailSupportingFields.WebsiteURL = websiteURL;
                    // Call the mail trigger method
                    await BriefIncidentCreationMailTrigger(briefIncidentSave, incidentMailSupportingFields);
                    await BriefIncidentApproveMailTrigger(briefIncidentSave, incidentMailSupportingFields);
                    return briefIncidentSave;
                }
                catch (DbUpdateException ex)
                {
                    // Rollback the transaction in case of an error
                    await transaction.RollbackAsync();

                    // Log the error
                    await _errorLogService.LogErrorAsync(briefIncidentSave.reportIncident.ModuleId, briefIncidentSave.reportIncident.MenuId, "Create Brief Incident - Repository", ex.Message, ex.StackTrace, briefIncidentSave.reportIncident.LoginUserId);

                    throw;
                }
                catch (Exception ex)
                {
                    // Handle any other non-DbUpdateException errors
                    await transaction.RollbackAsync();

                    // Log the error
                    await _errorLogService.LogErrorAsync(briefIncidentSave.reportIncident.ModuleId, briefIncidentSave.reportIncident.MenuId, "Create Brief Incident - Repository", ex.Message, ex.StackTrace, briefIncidentSave.reportIncident.LoginUserId);

                    throw;
                }
            }
        }
        public async Task<object> SaveAttachmentsAsync(List<ReportIncidentAttachment> reportIncidentAttachment, long LoginUserId, int ModuleId, int MenuId)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    int counter = 1;
                        foreach (var incidentAttachment in reportIncidentAttachment)
                        {
                        var attachment = new ReportIncidentAttachment
                        {
                            RowNo = counter,
                            AutogenFilePath = incidentAttachment.AutogenFilePath,
                            IncidentId = incidentAttachment.IncidentId,
                            AutogenFileName = incidentAttachment.AutogenFileName,
                            OriginalFileName = incidentAttachment.OriginalFileName,
                            OriginalFilePath = incidentAttachment.OriginalFilePath,
                            IsDelete = false
                        };
                        _context.ReportIncidentAttachment.Add(attachment);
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
                    await _errorLogService.LogErrorAsync(ModuleId, MenuId, "Create Brief/Report Incident Attachment - Repository", ex.Message, ex.StackTrace, LoginUserId);

                    throw;
                }
                catch (Exception ex)
                {
                    // Handle any other non-DbUpdateException errors
                    await transaction.RollbackAsync();

                    // Log the error
                    await _errorLogService.LogErrorAsync(ModuleId, MenuId, "Create Brief/Report Incident Attachment - Repository", ex.Message, ex.StackTrace, LoginUserId);

                    throw;
                }
            }
        }


        private async Task BriefIncidentCreationMailTrigger(BriefIncidentSave briefIncidentSave, IncidentMailSupportingFields incidentMailSupportingFields)
        {
            try
            {
                // Passing MailTaskId 
                var MailTaskId = 7;
                var notificationTemplates = (dynamic)await _sendNotification.GetNotificationTemplateAsync(MailTaskId);
                var notificationDetails = await _sendNotification.GetNotificationMailRecipientsDetails(MailTaskId, (int)briefIncidentSave.reportIncident.FacilityId, briefIncidentSave.reportIncident.ModuleId, briefIncidentSave.reportIncident.MenuId, briefIncidentSave.reportIncident.LoginUserId);
                if (notificationTemplates != null)
                {

                    // Define the parameters
                    var parameters = new Dictionary<string, object>
                    {
                        { "@IncidentId", briefIncidentSave.reportIncident.IncidentId },
                        { "@MailTaskId", MailTaskId },
                        { "@FacilityId", briefIncidentSave.reportIncident.FacilityId }
                    };

                    var dataSet = await _storedProcedureHelper.ExecuteStoredProcedureAsync("GetCustomMailUsers_BriefIncidentCreate", parameters);
                    var mailSendUsersList = new List<MailSendUsersList>();
                    if (dataSet.Tables.Count > 0)
                    {
                        // First result set
                        var table1 = dataSet.Tables[0];
                        var uniqueUserIds = new HashSet<long>();
                        foreach (DataRow row in table1.Rows)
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

                    // Step 1: Initialize combinedList to handle null or empty inputs
                    var combinedList = (notificationDetails ?? new List<MailSendUsersList>())
                        .Concat(mailSendUsersList ?? new List<MailSendUsersList>())
                        .GroupBy(user => user.UserId) // Group by UserId to remove duplicates
                        .Select(group => group.First()) // Take the first unique UserId entry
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
                    if (!briefIncidentSave.reportIncident.MailId.IsNullOrEmpty())
                    {
                        toUserList.Add(new ToUserList
                        {
                            ToUserId = 0,
                            ToMailId = briefIncidentSave.reportIncident.MailId
                        });
                    }
                    string ccMailIdString = string.Join(",", ccMailIds);

                    if (toUserList.Any())
                    {
                        var existingTemplate = !string.IsNullOrEmpty(notificationTemplates.CustomTemplate) ? notificationTemplates.CustomTemplate : notificationTemplates.DefaultTemplate;
                        //Template relavant data fetch
                        var tableImmediateAction = "";
                        if (briefIncidentSave.reportIncident.IsActionTakenTable == true && existingTemplate.Contains("{{Table-ImmediateAction}}"))
                        {
                            var actionTakenTable = await (from A in _context.IncidentActionTaken
                                                          join U in _context.UserMaster on A.ResponsibleStaffId equals U.UserId
                                                          join DE in _context.DesignationMaster on U.DesignationId equals DE.DesignationId
                                                          join D in _context.DepartmentMaster on DE.DepartmentId equals D.DepartmentId
                                                          where A.IncidentId == briefIncidentSave.reportIncident.IncidentId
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

                        existingTemplate = existingTemplate.Replace("{{IncidentNo}}", briefIncidentSave.reportIncident.IncidentNo)
                                       .Replace("{{BriefDescription}}", briefIncidentSave.reportIncident.BriefDescriptionOfIncident)
                                       .Replace("{{Text-ImmediateAction}}", briefIncidentSave.reportIncident.ActionTaken)
                                       .Replace("{{IncidentDate}}", briefIncidentSave.reportIncident.IncidentDateTime.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{ReportedDate}}", briefIncidentSave.reportIncident.ReportingDateTime.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{IncidentDepartment}}", briefIncidentSave.reportIncident.DepartmentName)
                                       .Replace("{{LocationDetails}}", briefIncidentSave.reportIncident.LocationDetails)
                                       .Replace("{{SubmittedOn}}", briefIncidentSave.reportIncident.ReportingDateTime.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{ReportedBy}}", briefIncidentSave.reportIncident.ReportingStaffName)
                                       .Replace("{{ReportedByDepartment}}", incidentMailSupportingFields.ReportingDepartmentName)
                                       .Replace("{{ReportedByDesignation}}", incidentMailSupportingFields.ReportingDesignationName)
                                       .Replace("{{Table-ImmediateAction}}", tableImmediateAction)
                                       .Replace("{{SystemDate}}", System.DateTime.Now.ToString("dd-MMM-yyyy HH:mm"))
                                       .Trim('"');
                        // Prepare mail parameters
                        var sendMailParams = new SendMailParams
                        {
                            FacilityId = (int)briefIncidentSave.reportIncident.FacilityId,
                            ModuleId = briefIncidentSave.reportIncident.ModuleId,
                            MenuId = briefIncidentSave.reportIncident.MenuId,
                            TemplateId = notificationTemplates.TemplateId,
                            ToUser = toUserList,
                            CCMailId = ccMailIds.Any() ? ccMailIds : null,
                            MailSubject = notificationTemplates.MailSubject.Replace("{0}", briefIncidentSave.reportIncident.IncidentNo),
                            HTMLTemplate = existingTemplate,
                            LoginUserId = (int)briefIncidentSave.reportIncident.LoginUserId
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
                await _errorLogService.LogErrorAsync(briefIncidentSave.reportIncident.ModuleId, briefIncidentSave.reportIncident.MenuId, "BriefIncidentCreationMailTrigger - Repository", ex.Message, ex.StackTrace, briefIncidentSave.reportIncident.LoginUserId);
                //throw new InvalidOperationException("Mail not Triggerd");
                // throw new Exception("Mail Issue", ex);
            }
        }

        private async Task BriefIncidentApproveMailTrigger(BriefIncidentSave briefIncidentSave, IncidentMailSupportingFields incidentMailSupportingFields)
        {
            try
            {
                // Passing MailTaskId 
                var MailTaskId = 8;
                var notificationTemplates = (dynamic)await _sendNotification.GetNotificationTemplateAsync(MailTaskId);
                var notificationDetails = await _sendNotification.GetNotificationMailRecipientsDetails(MailTaskId, (int)briefIncidentSave.reportIncident.FacilityId, briefIncidentSave.reportIncident.ModuleId, briefIncidentSave.reportIncident.MenuId, briefIncidentSave.reportIncident.LoginUserId);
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
                        { "@FacilityId", briefIncidentSave.reportIncident.FacilityId }
                    };

                    var dataSet = await _storedProcedureHelper.ExecuteStoredProcedureAsync("GetMailSendQualityUsers_Role", parameters);
                    var mailSendUsersList = new List<MailSendUsersList>();
                    if (dataSet.Tables.Count > 0)
                    {
                        // First result set
                        var table1 = dataSet.Tables[0];
                        var uniqueUserIds = new HashSet<long>();
                        foreach (DataRow row in table1.Rows)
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

                    // Step 1: Initialize combinedList to handle null or empty inputs
                    var combinedList = (notificationDetails ?? new List<MailSendUsersList>())
                        .Concat(mailSendUsersList ?? new List<MailSendUsersList>())
                        .GroupBy(user => user.UserId) // Group by UserId to remove duplicates
                        .Select(group => group.First()) // Take the first unique UserId entry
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
                    if (!briefIncidentSave.reportIncident.MailId.IsNullOrEmpty())
                    {
                        toUserList.Add(new ToUserList
                        {
                            ToUserId = 0,
                            ToMailId = briefIncidentSave.reportIncident.MailId
                        });
                    }
                    string ccMailIdString = string.Join(",", ccMailIds);

                    if (toUserList.Any())
                    {
                        var existingTemplate = !string.IsNullOrEmpty(notificationTemplates.CustomTemplate) ? notificationTemplates.CustomTemplate : notificationTemplates.DefaultTemplate;
                        //Template relavant data fetch
                        var tableImmediateAction = "";
                        if (briefIncidentSave.reportIncident.IsActionTakenTable == true && existingTemplate.Contains("{{Table-ImmediateAction}}"))
                        {
                            var actionTakenTable = await (from A in _context.IncidentActionTaken
                                                          join U in _context.UserMaster on A.ResponsibleStaffId equals U.UserId
                                                          join DE in _context.DesignationMaster on U.DesignationId equals DE.DesignationId
                                                          join D in _context.DepartmentMaster on DE.DepartmentId equals D.DepartmentId
                                                          where A.IncidentId == briefIncidentSave.reportIncident.IncidentId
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
                        existingTemplate = existingTemplate.Replace("{{IncidentNo}}", briefIncidentSave.reportIncident.IncidentNo)
                                       .Replace("{{BriefDescription}}", briefIncidentSave.reportIncident.BriefDescriptionOfIncident)
                                       .Replace("{{Text-ImmediateAction}}", briefIncidentSave.reportIncident.ActionTaken)
                                       .Replace("{{IncidentDate}}", briefIncidentSave.reportIncident.IncidentDateTime.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{ReportedDate}}", briefIncidentSave.reportIncident.ReportingDateTime.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{IncidentDepartment}}", briefIncidentSave.reportIncident.DepartmentName)
                                       .Replace("{{LocationDetails}}", briefIncidentSave.reportIncident.LocationDetails)
                                       .Replace("{{SubmittedOn}}", briefIncidentSave.reportIncident.ReportingDateTime.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{ReportedBy}}", briefIncidentSave.reportIncident.ReportingStaffName)
                                       .Replace("{{ReportedByDepartment}}", incidentMailSupportingFields.ReportingDepartmentName)
                                       .Replace("{{ReportedByDesignation}}", incidentMailSupportingFields.ReportingDesignationName)
                                       .Replace("{{Table-ImmediateAction}}", tableImmediateAction)
                                       .Replace("{{SystemDate}}", System.DateTime.Now.ToString("dd-MMM-yyyy HH:mm"))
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
                            FacilityId = (int)briefIncidentSave.reportIncident.FacilityId,
                            ModuleId = briefIncidentSave.reportIncident.ModuleId,
                            MenuId = briefIncidentSave.reportIncident.MenuId,
                            TemplateId = notificationTemplates.TemplateId,
                            ToUser = toUserList,
                            CCMailId = null,
                            MailSubject = notificationTemplates.MailSubject.Replace("{0}", briefIncidentSave.reportIncident.IncidentNo),
                            HTMLTemplate = existingTemplate,
                            LoginUserId = (int)briefIncidentSave.reportIncident.LoginUserId
                            // Add additional parameters as needed
                        };
                        var sendMailParamsCCUser = new SendMailParams
                        {
                            FacilityId = (int)briefIncidentSave.reportIncident.FacilityId,
                            ModuleId = briefIncidentSave.reportIncident.ModuleId,
                            MenuId = briefIncidentSave.reportIncident.MenuId,
                            TemplateId = notificationTemplates.TemplateId,
                            ToUser = null,
                            CCMailId = ccMailIds.Any() ? ccMailIds : null,
                            MailSubject = notificationTemplates.MailSubject.Replace("{0}", briefIncidentSave.reportIncident.IncidentNo),
                            HTMLTemplate = ccExistingTemplate,
                            LoginUserId = (int)briefIncidentSave.reportIncident.LoginUserId
                            // Add additional parameters as needed
                        };

                        //// Send the mail asynchronously
                        Task.Run(() => _sendNotification.SendMailNotification(sendMailParamsToUser));
                        Task.Run(() => _sendNotification.SendMailNotification(sendMailParamsCCUser));
                        //await _sendNotification.SendMailNotification(sendMailParams);
                    }
                }
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(briefIncidentSave.reportIncident.ModuleId, briefIncidentSave.reportIncident.MenuId, "BriefIncidentApproveMailTrigger - Repository", ex.Message, ex.StackTrace, briefIncidentSave.reportIncident.LoginUserId);
                //throw new InvalidOperationException("Mail not Triggerd");
                // throw new Exception("Mail Issue", ex);
            }
        }


        //-----------------------------Report Incident--------------------------//
        public async Task<object> PageLoadData(int ModuleId, int MenuId, long LoginUserId, int HeaderFacilityId)
        {
            try
            {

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
                                              }).ToListAsync();

                //-------------DOH part Start--------------//
                
                var affectedcategoryList = await (from F in _context.AffectedCategory
                                                  where F.IsDelete == false && F.FacilityId == HeaderFacilityId
                                                  orderby F.AffectedCategory
                                                  select new
                                              {
                                                  F.FacilityId,
                                                  F.AffectedCategoryId,
                                                  F.AffectedCategory,
                                                  F.AffectedCategoryCode,
                                              }).ToListAsync();

                //-------------DOH part End--------------//
                var incidentCategoryList = await (from M in _context.MainCategory
                                                  join S in _context.IncidentSubCategory on M.MainCategoryId equals S.MainCategoryId
                                                  join I in _context.IncidentDetail on S.SubCategoryId equals I.SubCategoryId into details
                                                  from detail in details.DefaultIfEmpty() // Left join for IncidentDetail
                                                  where M.IsDelete == false && M.FacilityId == HeaderFacilityId
                                                  && S.IsDelete == false orderby M.MainCategory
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
                                                  }).ToListAsync();



                var harmLevelList = await (from D in _context.IncidentHarmLevel
                                           where D.IsDelete == false && D.FacilityId == HeaderFacilityId
                                           orderby D.OrderSequence ascending
                                           select new
                                           {
                                               D.IncidentHarmLevelId,
                                               D.IncidentHarmLevel,
                                               D.HarmLevelDefinition,
                                               D.NotifyStaffId,
                                               D.OrderSequence
                                           }).ToListAsync();
                var departmentList = await (from D in _context.DepartmentMaster
                                            where D.IsDelete == false && D.FacilityId == HeaderFacilityId
                                            orderby D.DepartmentName ascending
                                            select new
                                            {
                                                D.DepartmentId,
                                                D.DepartmentName
                                            }).ToListAsync();

                // Gender Section (Hardcoded values)
                var genderList = new List<object>
                    {
                        new { Gender = "Male" },
                        new { Gender = "Female" },
                        new { Gender = "Do not wish to specify" }
                    };

                // Status Section (Hardcoded values)
                var statusList = new List<object>
                    {
                        new { Status = "Draft" },
                        new { Status = "Submit" }
                    };

                var isPhysicianNotifiedList = new List<object>
                    {
                        new { Status = "Yes" },
                        new { Status = "No" }
                    };

                // Physician List
                var physicianList = await (from user in _context.UserMaster
                                           join C in _context.StaffCategory on user.StaffCategoryId equals C.StaffCategoryId
                                           where user.StaffCategoryId != 1 && C.IsPhysician == true && user.IsDelete == false && user.ActiveStatus == "Active"
                                          && user.DefaultFacilityId == HeaderFacilityId
                                          orderby user.UserName
                                           select new
                                           {
                                               user.UserId,
                                               user.UserName,
                                               user.EmployeeID,
                                           }).ToListAsync();

                //-------------DOH part Start--------------//
                var sentinelList = await (from S in _context.SentinelEvent
                                           where S.IsDelete == false 
                                          // && S.FacilityId == HeaderFacilityId
                                          orderby S.SentinelDefinition
                                           select new
                                           {
                                               S.SentinelEventId,
                                               S.SentinelDefinition,
                                               S.Inclusion,
                                               S.Exclusion
                                           }).ToListAsync();
                var reactionCodeList = await (from S in _context.ReactionCode
                                          where S.IsDelete == false
                                          orderby S.ReactionName
                                          select new
                                          {
                                              S.ReactionId,
                                              S.ReactionCode,
                                              S.ReactionName
                                          }).ToListAsync();

                //-------------DOH part End--------------//

                // Construct the final JSON response
                var response = new
                {
                    IncidentTypeList = incidentTypeList,
                    AffectedcategoryList = affectedcategoryList,
                    IncidentCategoryList = incidentCategoryList,
                    GenderList = genderList,
                    StatusList = statusList,
                    IsPhysicianNotifiedList = isPhysicianNotifiedList,
                    HarmLevelList = harmLevelList,
                    DepartmentList = departmentList,
                    PhysicianList = physicianList,
                    SentinelList = sentinelList,
                    ReactionCodeList = reactionCodeList
                };

                return response;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "PageLoadData - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);
                throw;
            }
        }

        public async Task<PaginatedResponse<IncidentList>> GetSavedIncidents(ReportIncidentListParams reportIncidentListParams)
        {
            try
            {
                var query = _context.ReportIncident.AsQueryable();
                //To check ListingTabNo to fetch Drafted List or To be Resubmitted List
                int incidentStatusId = 0;
                if (reportIncidentListParams.ListingTabNo > 0)
                    incidentStatusId = reportIncidentListParams.ListingTabNo == 1 ? 1 : 10;
                
                // Apply optional filters dynamically
                var filters = new List<Expression<Func<ReportIncident, bool>>>
                {
                    c => c.IsDelete == false &&  c.IncidentStatusId == incidentStatusId
                    && c.ReportedUserId == reportIncidentListParams.LoginUserId
                };

                if (!string.IsNullOrEmpty(reportIncidentListParams.FacilityId))
                {
                    var facilityIds = reportIncidentListParams.FacilityId
                                        .Split(',')
                                        .Select(id => int.Parse(id.Trim()))
                                        .ToList();

                    filters.Add(c => facilityIds.Contains((int)c.FacilityId));
                }
                else
                {
                    filters.Add(c => c.FacilityId == reportIncidentListParams.HeaderFacility);
                }
                // Apply all filters to the query
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }

                var resultQuery = from I in query
                                  join MB in _context.UserMaster on I.ModifiedBy equals MB.UserId
                                  join D in _context.DepartmentMaster on I.DepartmentId equals D.DepartmentId
                                  join F in _context.Facility on I.FacilityId equals F.FacilityId
                                  join C in _context.Company on F.CompanyId equals C.CompanyId
                                  join MC in _context.MainCategory on I.MainCategoryId equals (int?)MC.MainCategoryId
                                  join SC in _context.IncidentSubCategory on I.SubCategoryId equals (int?)SC.SubCategoryId
                                  join ID in _context.IncidentDetail on I.IncidentDetailId equals (int?)ID.IncidentDetailId into detailsGroup
                                  from incidentDetail in detailsGroup.DefaultIfEmpty() // Left join for IncidentDetail
                                  join AC in _context.AffectedCategory on I.AffectedCategoryId equals (int?)AC.AffectedCategoryId into AffectedCategoryGroup
                                  from affectedCategory in AffectedCategoryGroup.DefaultIfEmpty() // Left join for Affected Category
                                  select new IncidentList
                                  {
                                      IncidentId = I.IncidentId,
                                      FacilityName = C.CompanyName + " - " + F.FacilityName,
                                      IncidentNo = I.IncidentNo,
                                      IncidentDateTime = I.IncidentDateTime,
                                      IsSentinel = I.IsSentinel == true? "Yes": "No",
                                      AffectedCategory = I.AffectedCategory,
                                      AffectedCategoryCode = affectedCategory.AffectedCategoryCode,
                                      MainCategory = I.MainCategory,
                                      MainCategoryCode = MC.MainCategoryCode,
                                      SubCategory = I.SubCategory,
                                      SubCategoryCode = SC.SubCategoryCode,
                                      IncidentDetail = I.IncidentDetailId == 0 ? I.SubCategory : I.IncidentDetail,
                                      IncidentDetailCode = I.IncidentDetailId == 0 ? SC.SubCategoryCode : incidentDetail.IncidentDetailCode,
                                      BriefDescriptionOfIncident = I.BriefDescriptionOfIncident,
                                      IncidentType = I.IncidentType,
                                      DepartmentName = D.DepartmentName,
                                      Added_EditedBy = MB.UserName,
                                      Added_EditedDate = I.ModifiedDate
                                  };


                var resultList = await resultQuery.OrderByDescending(r => r.Added_EditedDate).ToListAsync();

                var totalRecords = await resultQuery.CountAsync();

                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<IncidentList>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<IncidentList>()
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)reportIncidentListParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = await resultQuery
                    .Skip((reportIncidentListParams.PageIndex - 1) * reportIncidentListParams.PageSize)
                    .Take(reportIncidentListParams.PageSize)
                    .ToListAsync();

                return new PaginatedResponse<IncidentList>
                {
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    Records = paginatedRecords
                };

            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(reportIncidentListParams.ModuleId, reportIncidentListParams.MenuId, "GetSavedIncidents - Repository", ex.Message, ex.StackTrace, reportIncidentListParams.LoginUserId);
                throw;
            }
        }

        public async Task<ReportIncident> CreateReportIncident(ReportIncidentSave reportIncidentSave)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    var incidentReferenceTable = await (from I in _context.IncidentReferenceNo
                                                        where I.FacilityId == reportIncidentSave.reportIncident.FacilityId
                                                        select new
                                                        {
                                                            I.DateFormat,
                                                            I.IncidentReferenceNo,
                                                            I.NumberSequence,
                                                            I.NumberReset
                                                        }).FirstOrDefaultAsync();
                    if (incidentReferenceTable == null)
                    {

                        throw new Exception("NoIncidentNumber");
                    }
                    string incidentAutoNo = "";
                    if (reportIncidentSave.reportIncident.IncidentStatusId == 1)
                    {
                        var incidentCount = await (from R in _context.ReportIncident
                                                   where R.FacilityId == reportIncidentSave.reportIncident.FacilityId &&
                                                   R.IncidentStatusId == 1
                                                   select R.IncidentId).CountAsync();
                        // Apply first logic: Increment the count by 1
                        var incrementedCount = incidentCount + 1;
                        incidentAutoNo = incrementedCount.ToString();
                    }
                    else
                    {
                        var dateFormat = DateFormatHelper.GetCurrentDateTimeInFormat(incidentReferenceTable.DateFormat);
                        var incidentCount = await (from R in _context.ReportIncident
                                                   where R.FacilityId == reportIncidentSave.reportIncident.FacilityId && R.IncidentStatusId != 1 &&
                                                         (
                                                             incidentReferenceTable.NumberReset == "Day-Wise" && R.ReportingDateTime.Date == DateTime.Now.Date ||
                                                             incidentReferenceTable.NumberReset == "Month-Wise" && R.ReportingDateTime.Month == DateTime.Now.Month && R.ReportingDateTime.Year == DateTime.Now.Year ||
                                                             incidentReferenceTable.NumberReset == "Week-Wise" && EF.Functions.DateDiffDay(R.ReportingDateTime, DateTime.Now) <= 7 ||
                                                             incidentReferenceTable.NumberReset == "Year-Wise" && R.ReportingDateTime.Year == DateTime.Now.Year
                                                         )
                                                   select R.IncidentId).CountAsync();
                        // Apply first logic: Increment the count by 1
                        var incrementedCount = incidentCount + 1;

                        // Apply second logic: Format the count into a number sequence
                        var formattedCount = incrementedCount.ToString(incrementedCount < 1000 ? "D3" : "D");
                        incidentAutoNo = incidentReferenceTable.IncidentReferenceNo + "-" + dateFormat + "-" + formattedCount;
                    }
                    ReportIncident reportIncident = new ReportIncident();
                    reportIncident.IncidentNo = incidentAutoNo;
                    reportIncident.IncidentStatusId = reportIncidentSave.reportIncident.IncidentStatusId;
                    reportIncident.FacilityId = reportIncidentSave.reportIncident.FacilityId;
                    reportIncident.IncidentDateTime = reportIncidentSave.reportIncident.IncidentDateTime;
                    reportIncident.ReportingDateTime = System.DateTime.Now;
                    reportIncident.ReportedUserId = reportIncidentSave.reportIncident.ReportedUserId;
                    reportIncident.ClinicalType = reportIncidentSave.reportIncident.ClinicalType;
                    reportIncident.IncidentType = reportIncidentSave.reportIncident.IncidentType;
                    reportIncident.IncidentTypeId = reportIncidentSave.reportIncident.IncidentTypeId;
                    reportIncident.MainCategoryId = reportIncidentSave.reportIncident.MainCategoryId;
                    reportIncident.MainCategory = reportIncidentSave.reportIncident.MainCategory;
                    reportIncident.SubCategoryId = reportIncidentSave.reportIncident.SubCategoryId;
                    reportIncident.SubCategory = reportIncidentSave.reportIncident.SubCategory;
                    reportIncident.IncidentDetailId = reportIncidentSave.reportIncident.IncidentDetailId;
                    reportIncident.IncidentDetail = reportIncidentSave.reportIncident.IncidentDetail;
                    reportIncident.OthersName = reportIncidentSave.reportIncident.OthersName;
                    reportIncident.BriefDescriptionOfIncident = reportIncidentSave.reportIncident.BriefDescriptionOfIncident;
                    reportIncident.ActionTaken = reportIncidentSave.reportIncident.ActionTaken;
                    reportIncident.IsActionTakenTable = reportIncidentSave.reportIncident.IsActionTakenTable;
                    reportIncident.DepartmentId = reportIncidentSave.reportIncident.DepartmentId;
                    reportIncident.DepartmentName = reportIncidentSave.reportIncident.DepartmentName;
                    reportIncident.IncidentHarmLevelId = reportIncidentSave.reportIncident.IncidentHarmLevelId;
                    reportIncident.IncidentHarmLevel = reportIncidentSave.reportIncident.IncidentHarmLevel;
                    reportIncident.Remarks = reportIncidentSave.reportIncident.Remarks;
                    reportIncident.IncidentDescription = reportIncidentSave.reportIncident.IncidentDescription;
                    reportIncident.LocationDetails = reportIncidentSave.reportIncident.LocationDetails;
                    reportIncident.ReportingToNotify = reportIncidentSave.reportIncident.ReportingToNotify;
                    reportIncident.AdditionalStaffNotify = reportIncidentSave.reportIncident.AdditionalStaffNotify;
                    reportIncident.ReportingStaffName = reportIncidentSave.reportIncident.ReportingStaffName;
                    reportIncident.ReportingStaffFacilityId = reportIncidentSave.reportIncident.ReportingStaffFacilityId;
                    reportIncident.ReportingStaffDepartmentId = reportIncidentSave.reportIncident.ReportingStaffDepartmentId;
                    reportIncident.ReportingStaffDesignationId = reportIncidentSave.reportIncident.ReportingStaffDesignationId;
                    reportIncident.Anonymous = reportIncidentSave.reportIncident.Anonymous;
                    reportIncident.StaffInvolved = reportIncidentSave.reportIncident.StaffInvolved;
                    reportIncident.PatientInvolved = reportIncidentSave.reportIncident.PatientInvolved;
                    reportIncident.VisitorInvolved = reportIncidentSave.reportIncident.VisitorInvolved;
                    reportIncident.CompanionInvolved = reportIncidentSave.reportIncident.CompanionInvolved;
                    reportIncident.OutSourcedStaffInvolved = reportIncidentSave.reportIncident.OutSourcedStaffInvolved;
                    reportIncident.OthersInvolved = reportIncidentSave.reportIncident.OthersInvolved;
                    reportIncident.IsWitnessedBy = reportIncidentSave.reportIncident.IsWitnessedBy;
                    reportIncident.IsBriefIncident = false;
                    reportIncident.CreatedBy = reportIncidentSave.reportIncident.LoginUserId;
                    reportIncident.CreatedDate = System.DateTime.Now;
                    reportIncident.ModifiedBy = reportIncidentSave.reportIncident.LoginUserId;
                    reportIncident.ModifiedDate = System.DateTime.Now;
                    reportIncident.IsDelete = false;
                    //-------DOH related inputs started here---------//
                    reportIncident.AffectedCategory = reportIncidentSave.reportIncident.AffectedCategory;
                    reportIncident.AffectedCategoryId = reportIncidentSave.reportIncident.AffectedCategoryId;
                    reportIncident.IsSentinel = reportIncidentSave.reportIncident.IsSentinel;
                    reportIncident.MedicationBrandNameInvolvedIfApplicable = reportIncidentSave.reportIncident.MedicationBrandNameInvolvedIfApplicable;
                    reportIncident.MedicationGenricNameInvolvedIfApplicable = reportIncidentSave.reportIncident.MedicationGenricNameInvolvedIfApplicable;
                    reportIncident.MedicationRoute = reportIncidentSave.reportIncident.MedicationRoute;
                    reportIncident.MedicationDose = reportIncidentSave.reportIncident.MedicationDose;
                    reportIncident.MedicationForm = reportIncidentSave.reportIncident.MedicationForm;
                    reportIncident.ReactionCode = reportIncidentSave.reportIncident.ReactionCode;
                    reportIncident.ReactionName = reportIncidentSave.reportIncident.ReactionName;
                    reportIncident.MedicationInvolvedGeneric = reportIncidentSave.reportIncident.MedicationInvolvedGeneric;
                    reportIncident.MedicationInvolvedBrand = reportIncidentSave.reportIncident.MedicationInvolvedBrand;
                    reportIncident.ConsentSinged = reportIncidentSave.reportIncident.ConsentSinged;
                    //-------DOH related inputs ended here---------//
                    _context.ReportIncident.Add(reportIncident);
                    await _context.SaveChangesAsync();

                    long insertedIncidentId = reportIncident.IncidentId;
                    reportIncident.ModuleId = reportIncidentSave.reportIncident.ModuleId;
                    reportIncident.MenuId = reportIncidentSave.reportIncident.MenuId;
                    reportIncident.CreatedBy = reportIncidentSave.reportIncident.LoginUserId;
                    reportIncident.LoginUserId = reportIncidentSave.reportIncident.LoginUserId;

                    // Immediate Action Taken
                    if (reportIncidentSave.reportIncident.IsActionTakenTable == true && reportIncidentSave.incidentActionTaken?.Any() == true)
                    {

                        foreach (var actionTaken in reportIncidentSave.incidentActionTaken)
                        {
                            var incidentActionTaken = new IncidentActionTaken
                            {
                                RowNo = actionTaken.RowNo,
                                IncidentId = insertedIncidentId,
                                ResponsibleStaffId = actionTaken.ResponsibleStaffId,
                                ImmediateActionTaken = actionTaken.ImmediateActionTaken,
                                IsDelete = false
                            };

                            // Add the instance to the DbContext
                            _context.IncidentActionTaken.Add(incidentActionTaken);
                        }


                        await _context.SaveChangesAsync();
                    }

                    // Staff Involved
                    if (reportIncidentSave.reportIncident.StaffInvolved == true && reportIncidentSave.incidentStaffInvolved?.Any() == true)
                    {

                        foreach (var actionTaken in reportIncidentSave.incidentStaffInvolved)
                        {
                            var incidentActionTaken = new IncidentStaffInvolved
                            {
                                StaffId = actionTaken.StaffId,
                                IncidentId = insertedIncidentId,
                                IsDelete = false
                            };

                            // Add the instance to the DbContext
                            _context.IncidentStaffInvolved.Add(incidentActionTaken);
                        }


                        await _context.SaveChangesAsync();
                    }

                    // Patient Involved
                    if (reportIncidentSave.reportIncident.PatientInvolved == true && reportIncidentSave.incidentPatientInvolved?.Any() == true)
                    {

                        foreach (var actionTaken in reportIncidentSave.incidentPatientInvolved)
                        {
                            var incidentActionTaken = new IncidentPatientInvolved
                            {
                                PatientId = actionTaken.PatientId,
                                IncidentId = insertedIncidentId,
                                PatientName = actionTaken.PatientName,
                                RowNo = actionTaken.RowNo,
                                Age = actionTaken.Age,
                                Gender = actionTaken.Gender,
                                DepartmentId = actionTaken.DepartmentId,
                                RoomNo = actionTaken.RoomNo,
                                PhysicianUserId = actionTaken.PhysicianUserId,
                                Diagnosis = actionTaken.Diagnosis,
                                VisitId = actionTaken.VisitId,
                                IsPhysicianNotified = actionTaken.IsPhysicianNotified,
                                NotifiedPhysicianUserId = actionTaken.NotifiedPhysicianUserId,
                                IsDelete = false
                            };

                            // Add the instance to the DbContext
                            _context.IncidentPatientInvolved.Add(incidentActionTaken);
                        }


                        await _context.SaveChangesAsync();
                    }

                    // Vistor Involved
                    if (reportIncidentSave.reportIncident.VisitorInvolved == true && reportIncidentSave.incidentVisitorInvolved?.Any() == true)
                    {

                        foreach (var actionTaken in reportIncidentSave.incidentVisitorInvolved)
                        {
                            var incidentActionTaken = new IncidentVisitorInvolved
                            {
                                VisitorName = actionTaken.VisitorName,
                                IncidentId = insertedIncidentId,
                                VisitorAge = actionTaken.VisitorAge,
                                RowNo = actionTaken.RowNo,
                                VisitorGender = actionTaken.VisitorGender,
                                ReasonforVisit = actionTaken.ReasonforVisit,
                                DepartmentId = actionTaken.DepartmentId,
                                IsDelete = false
                            };

                            // Add the instance to the DbContext
                            _context.IncidentVisitorInvolved.Add(incidentActionTaken);
                        }


                        await _context.SaveChangesAsync();
                    }

                    // Relative Involved
                    if (reportIncidentSave.reportIncident.CompanionInvolved == true && reportIncidentSave.incidentRelativeInvolved?.Any() == true)
                    {

                        foreach (var actionTaken in reportIncidentSave.incidentRelativeInvolved)
                        {
                            var incidentActionTaken = new IncidentRelativeInvolved
                            {
                                PatientId = actionTaken.PatientId,
                                IncidentId = insertedIncidentId,
                                PatientName = actionTaken.PatientName,
                                RowNo = actionTaken.RowNo,
                                RelativeName = actionTaken.RelativeName,
                                RelativeAge = actionTaken.RelativeAge,
                                RelativeGender = actionTaken.RelativeGender,
                                RoomNo = actionTaken.RoomNo,
                                Relationship = actionTaken.Relationship,
                                DepartmentId = actionTaken.DepartmentId,
                                IsDelete = false
                            };

                            // Add the instance to the DbContext
                            _context.IncidentRelativeInvolved.Add(incidentActionTaken);
                        }


                        await _context.SaveChangesAsync();
                    }

                    // Out Staff Involved
                    if (reportIncidentSave.reportIncident.OutSourcedStaffInvolved == true && reportIncidentSave.incidentOutStaffInvolved?.Any() == true)
                    {

                        foreach (var actionTaken in reportIncidentSave.incidentOutStaffInvolved)
                        {
                            var incidentActionTaken = new IncidentOutStaffInvolved
                            {
                                OutStaffId = actionTaken.OutStaffId,
                                IncidentId = insertedIncidentId,
                                OutStaffName = actionTaken.OutStaffName,
                                RowNo = actionTaken.RowNo,
                                OutStaffAge = actionTaken.OutStaffAge,
                                OutStaffGender = actionTaken.OutStaffGender,
                                CompanyName = actionTaken.CompanyName,
                                DepartmentId = actionTaken.DepartmentId,
                                IsDelete = false
                            };

                            // Add the instance to the DbContext
                            _context.IncidentOutStaffInvolved.Add(incidentActionTaken);
                        }


                        await _context.SaveChangesAsync();
                    }

                    // Others Involved
                    if (reportIncidentSave.reportIncident.OthersInvolved == true && reportIncidentSave.incidentOthersInvolved?.Any() == true)
                    {

                        foreach (var actionTaken in reportIncidentSave.incidentOthersInvolved)
                        {
                            var incidentActionTaken = new IncidentOthersInvolved
                            {
                                Name = actionTaken.Name,
                                IncidentId = insertedIncidentId,
                                Age = actionTaken.Age,
                                RowNo = actionTaken.RowNo,
                                Gender = actionTaken.Gender,
                                Details = actionTaken.Details,
                                IsDelete = false
                            };

                            // Add the instance to the DbContext
                            _context.IncidentOthersInvolved.Add(incidentActionTaken);
                        }


                        await _context.SaveChangesAsync();
                    }

                    // Incident Witnessed By
                    if (reportIncidentSave.reportIncident.IsWitnessedBy == true && reportIncidentSave.incidentWitnessedBy?.Any() == true)
                    {

                        foreach (var actionTaken in reportIncidentSave.incidentWitnessedBy)
                        {
                            var incidentActionTaken = new IncidentWitnessedBy
                            {
                                StaffId = actionTaken.StaffId,
                                RowNo = actionTaken.RowNo,
                                IncidentId = insertedIncidentId,
                                IsDelete = false
                            };

                            // Add the instance to the DbContext
                            _context.IncidentWitnessedBy.Add(incidentActionTaken);
                        }


                        await _context.SaveChangesAsync();
                    }

                    // Additional Staff Notify
                    if (reportIncidentSave.reportIncident.AdditionalStaffNotify == "Yes" && reportIncidentSave.incidentAdditionalNotifyStaff?.Any() == true)
                    {

                        foreach (var actionTaken in reportIncidentSave.incidentAdditionalNotifyStaff)
                        {
                            var incidentActionTaken = new IncidentAdditionalNotifyStaff
                            {
                                StaffId = actionTaken.StaffId,
                                RowNo = actionTaken.RowNo,
                                IncidentId = insertedIncidentId,
                                IsDelete = false
                            };

                            // Add the instance to the DbContext
                            _context.IncidentAdditionalNotifyStaff.Add(incidentActionTaken);
                        }

                        await _context.SaveChangesAsync();
                    }

                    // Form Builder - Questions Data         

                    if (reportIncidentSave.incidentFormBuilderData != null)
                    {
                        Incident_FormBuilderData newData = new Incident_FormBuilderData();
                        if (reportIncidentSave.incidentFormBuilderData.mainCategoryMetaData.Count > 0)
                        {
                            newData.MainCategoryFormData = JsonConvert.SerializeObject(reportIncidentSave.incidentFormBuilderData.mainCategoryMetaData);
                        }

                        if (reportIncidentSave.incidentFormBuilderData.mainCategoryFormValue.Count > 0)
                        {
                            newData.MainCategoryFormValue = JsonConvert.SerializeObject(reportIncidentSave.incidentFormBuilderData.mainCategoryFormValue);
                        }

                        if (reportIncidentSave.incidentFormBuilderData.subCategoryMetaData.Count > 0)
                        {
                            newData.SubCategoryFormData = JsonConvert.SerializeObject(reportIncidentSave.incidentFormBuilderData.subCategoryMetaData);
                        }

                        if (reportIncidentSave.incidentFormBuilderData.subCategoryFormValue.Count > 0)
                        {
                            newData.SubCategoryFormValue = JsonConvert.SerializeObject(reportIncidentSave.incidentFormBuilderData.subCategoryFormValue);
                        }

                        if (reportIncidentSave.incidentFormBuilderData.incidentDetailMetaData.Count > 0)
                        {
                            newData.IncidentDetailFormData = JsonConvert.SerializeObject(reportIncidentSave.incidentFormBuilderData.incidentDetailMetaData);
                        }

                        if (reportIncidentSave.incidentFormBuilderData.incidentDetailFormValue.Count > 0)
                        {
                            newData.IncidentDetailFormValue = JsonConvert.SerializeObject(reportIncidentSave.incidentFormBuilderData.incidentDetailFormValue);
                        }

                        newData.IncidentId = insertedIncidentId;
                        _context.Incident_FormBuilderData.Add(newData);
                        await _context.SaveChangesAsync();
                    }

                    // Commit the transaction if everything is successful
                    await transaction.CommitAsync();
                    reportIncident.IncidentId = insertedIncidentId;
                    reportIncident.IncidentNo = reportIncident.IncidentNo;

                    if (reportIncident.IncidentStatusId == 2)
                    {
                        //Mail Sending logic below

                        var incidentMailSupportingFields = new IncidentMailSupportingFields();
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
                        //get website link
                        var websiteURL = await _context.Facility.Where(f => f.FacilityId == reportIncident.FacilityId).Select(f => f.WebsiteURL).FirstOrDefaultAsync();
                        incidentMailSupportingFields.WebsiteURL = websiteURL;
                        //get Person Involved details
                        var personInvolved = "";
                        if (reportIncidentSave.reportIncident.StaffInvolved == true)
                        {
                            personInvolved = "Staff";
                        }
                        if (reportIncidentSave.reportIncident.PatientInvolved == true)
                        {
                            personInvolved = personInvolved == "" ? "Patient" : personInvolved + ", Patient";
                        }
                        if (reportIncidentSave.reportIncident.CompanionInvolved == true)
                        {
                            personInvolved = personInvolved == "" ? "Companion" : personInvolved + ", Companion";
                        }
                        if (reportIncidentSave.reportIncident.VisitorInvolved == true)
                        {
                            personInvolved = personInvolved == "" ? "Visitor" : personInvolved + ", Visitor";
                        }
                        if (reportIncidentSave.reportIncident.OutSourcedStaffInvolved == true)
                        {
                            personInvolved = personInvolved == "" ? "Outsourced Staff" : personInvolved + ", Outsourced Staff";
                        }
                        if (reportIncidentSave.reportIncident.OthersInvolved == true)
                        {
                            personInvolved = personInvolved == "" ? "Others" : personInvolved + ", Others";
                        }
                        incidentMailSupportingFields.PersonInvolved = personInvolved;

                        // Call the mail trigger method
                        await ReportIncidentCreationMailTrigger(reportIncident, incidentMailSupportingFields);
                        await ReportIncidentApproveMailTrigger(reportIncident, incidentMailSupportingFields);
                    }

                    return reportIncident;
                }
                catch (DbUpdateException ex)
                {
                    // Rollback the transaction in case of an error
                    await transaction.RollbackAsync();

                    // Log the error
                    await _errorLogService.LogErrorAsync(reportIncidentSave.reportIncident.ModuleId, reportIncidentSave.reportIncident.MenuId, "Create Report Incident - Repository", ex.Message, ex.StackTrace, reportIncidentSave.reportIncident.LoginUserId);

                    throw;
                }
                catch (Exception ex)
                {
                    // Handle any other non-DbUpdateException errors
                    await transaction.RollbackAsync();

                    // Log the error
                    await _errorLogService.LogErrorAsync(reportIncidentSave.reportIncident.ModuleId, reportIncidentSave.reportIncident.MenuId, "Create Report Incident - Repository", ex.Message, ex.StackTrace, reportIncidentSave.reportIncident.LoginUserId);

                    throw;
                }
            }
        }

        private async Task ReportIncidentCreationMailTrigger(ReportIncident reportIncident, IncidentMailSupportingFields incidentMailSupportingFields)
        {
            try
            {
                // Passing MailTaskId 
                var MailTaskId = 9;
                var notificationTemplates = (dynamic)await _sendNotification.GetNotificationTemplateAsync(MailTaskId);
                var notificationDetails = await _sendNotification.GetNotificationMailRecipientsDetails(MailTaskId, (int)reportIncident.FacilityId, reportIncident.ModuleId, reportIncident.MenuId, reportIncident.LoginUserId);
                if (notificationTemplates != null)
                {

                    // Define the parameters
                    var parameters = new Dictionary<string, object>
                    {
                        { "@IncidentId", reportIncident.IncidentId },
                        { "@MailTaskId", MailTaskId },
                        { "@FacilityId", reportIncident.FacilityId }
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

                        existingTemplate = existingTemplate.Replace("{{IncidentNo}}", reportIncident.IncidentNo)
                                       .Replace("{{BriefDescription}}", reportIncident.BriefDescriptionOfIncident)
                                       .Replace("{{Text-ImmediateAction}}", reportIncident.ActionTaken)
                                       .Replace("{{IncidentDate}}", reportIncident.IncidentDateTime.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{ReportedDate}}", reportIncident.ReportingDateTime.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{IncidentDepartment}}", reportIncident.DepartmentName)
                                       .Replace("{{LocationDetails}}", reportIncident.LocationDetails)
                                       .Replace("{{SubmittedOn}}", reportIncident.ReportingDateTime.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{ReportedBy}}", reportIncident.ReportingStaffName)
                                       .Replace("{{ReportedByDepartment}}", incidentMailSupportingFields.ReportingDepartmentName)
                                       .Replace("{{ReportedByDesignation}}", incidentMailSupportingFields.ReportingDesignationName)
                                       .Replace("{{Table-ImmediateAction}}", tableImmediateAction)
                                       .Replace("{{SystemDate}}", System.DateTime.Now.ToString("dd-MMM-yyyy HH:mm"))
                                       .Replace("{{IncidentType}}", reportIncident.IncidentType)
                                       .Replace("{{PersonInvolved}}", incidentMailSupportingFields.PersonInvolved)
                                       .Replace("{{HarmLevel}}", reportIncident.IncidentHarmLevel)
                                       .Trim('"');
                        // Prepare mail parameters
                        var sendMailParams = new SendMailParams
                        {
                            FacilityId = (int)reportIncident.FacilityId,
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
                        //await _sendNotification.SendMailNotification(sendMailParams);
                    }
                }
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(reportIncident.ModuleId, reportIncident.MenuId, "ReportIncidentCreationMailTrigger - Repository", ex.Message, ex.StackTrace, reportIncident.LoginUserId);
                //throw new InvalidOperationException("Mail not Triggerd");
                // throw new Exception("Mail Issue", ex);
            }
        }

        private async Task ReportIncidentApproveMailTrigger(ReportIncident reportIncident, IncidentMailSupportingFields incidentMailSupportingFields)
        {
            try
            {
                // Passing MailTaskId 
                var MailTaskId = 10;
                var notificationTemplates = (dynamic)await _sendNotification.GetNotificationTemplateAsync(MailTaskId);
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
                        if(toUserList.Any())
                        Task.Run(() => _sendNotification.SendMailNotification(sendMailParamsToUser));
                        if(ccMailIds.Any())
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

        public async Task<ReportIncidentSave> GetIncidentById(long IncidentId, long LoginUserId, int ModuleId, int MenuId, bool IsDeletedIncident)
        {
            try
            {
                
                var reportIncident = await (from AR in _context.ReportIncident
                                            join F in _context.Facility on AR.FacilityId equals F.FacilityId
                                            join C in _context.Company on F.CompanyId equals C.CompanyId
                                            join DP in _context.DepartmentMaster on AR.ReportingStaffDepartmentId equals DP.DepartmentId into DeptJoin
                                            from DP in DeptJoin.DefaultIfEmpty()
                                            join DE in _context.DesignationMaster on AR.ReportingStaffDesignationId equals DE.DesignationId into DesgJoin
                                            from DE in DesgJoin.DefaultIfEmpty()
                                            join UM in _context.UserMaster on AR.ReportedUserId equals UM.UserId into UserJoin
                                            from UM in UserJoin.DefaultIfEmpty()
                                            join SC in _context.StaffCategory on UM.StaffCategoryId equals SC.StaffCategoryId into CategoryJoin
                                            from SC in CategoryJoin.DefaultIfEmpty()
                                            where AR.IncidentId == IncidentId &&
                                             ((IsDeletedIncident && AR.IsDelete == true) || (!IsDeletedIncident && AR.IsDelete != true))
                                            select new ReportIncident
                                             {
                IncidentNo = AR.IncidentNo,
                IncidentId = AR.IncidentId,
                IncidentStatusId = AR.IncidentStatusId,
                FacilityId = AR.FacilityId,
                FacilityName = $"{C.CompanyName}-{F.FacilityName}",
                IncidentDateTime = AR.IncidentDateTime,
                ReportingDateTime = AR.IncidentDateTime,
                ReportedUserId = AR.ReportedUserId,
                ClinicalType = AR.ClinicalType,
                IncidentType = AR.IncidentType,
                IncidentTypeId = AR.IncidentTypeId,
                MainCategoryId = AR.MainCategoryId,
                MainCategory = AR.MainCategory,
                SubCategoryId = AR.SubCategoryId,
                SubCategory = AR.SubCategory,
                IncidentDetailId = AR.IncidentDetailId,
                IncidentDetail = AR.IncidentDetail,
                OthersName = AR.OthersName,
                BriefDescriptionOfIncident = AR.BriefDescriptionOfIncident,
                ActionTaken = AR.ActionTaken,
                IsActionTakenTable = AR.IsActionTakenTable,
                DepartmentId = AR.DepartmentId,
                DepartmentName = AR.DepartmentName,
                IncidentHarmLevelId = AR.IncidentHarmLevelId,
                IncidentHarmLevel = AR.IncidentHarmLevel,
                Remarks = AR.Remarks,
                IncidentDescription = AR.IncidentDescription,
                LocationDetails = AR.LocationDetails,
                ReportingToNotify = AR.ReportingToNotify,
                AdditionalStaffNotify = AR.AdditionalStaffNotify,
                ReportingStaffName = !string.IsNullOrEmpty(AR.ReportingStaffName) && AR.IsBriefIncident == true
                ? AR.ReportingStaffName : (AR.Anonymous == "No" ? AR.ReportingStaffName : "Not Applicable"),
                ReportingStaffFacilityId = AR.ReportingStaffFacilityId,
                ReportingStaffDepartmentId = AR.ReportingStaffDepartmentId,
                ReportingStaffDesignationId = AR.ReportingStaffDesignationId,
                DesignationName = !string.IsNullOrEmpty(AR.ReportingStaffName) && AR.IsBriefIncident == true
                ? DE.DesignationName : (AR.Anonymous == "No" ? DE.DesignationName : "Not Applicable"),
                ReportingEmployeeDepartmentName = !string.IsNullOrEmpty(AR.ReportingStaffName) && AR.IsBriefIncident == true
                ? DP.DepartmentName : (AR.Anonymous == "No" ? DP.DepartmentName : "Not Applicable"),
                ReportingEmployeeStaffCategory = !string.IsNullOrEmpty(AR.ReportingStaffName) && AR.IsBriefIncident == true
                ? "Not Applicable" : (AR.Anonymous == "No" ? SC.StaffCategoryName : "Not Applicable"),
                Anonymous = AR.Anonymous,
                StaffInvolved = AR.StaffInvolved,
                PatientInvolved = AR.PatientInvolved,
                VisitorInvolved = AR.VisitorInvolved,
                CompanionInvolved = AR.CompanionInvolved,
                OutSourcedStaffInvolved = AR.OutSourcedStaffInvolved,
                OthersInvolved = AR.OthersInvolved,
                IsWitnessedBy = AR.IsWitnessedBy,
                //---DOH fields started----//
                IsSentinel = AR.IsSentinel,
                MedicationBrandNameInvolvedIfApplicable = AR.MedicationBrandNameInvolvedIfApplicable,
                MedicationGenricNameInvolvedIfApplicable = AR.MedicationGenricNameInvolvedIfApplicable,
                MedicationRoute = AR.MedicationRoute,
                MedicationDose = AR.MedicationDose,
                MedicationForm = AR.MedicationForm,
                ReactionCode = AR.ReactionCode,
                ReactionName = AR.ReactionName,
                MedicationInvolvedGeneric = AR.MedicationInvolvedGeneric,
                MedicationInvolvedBrand = AR.MedicationInvolvedBrand,
                ConsentSinged = AR.ConsentSinged,
                AffectedCategoryId = AR.AffectedCategoryId,
                AffectedCategory  = AR.AffectedCategory
                //---DOH fields ended----//
                 }).FirstOrDefaultAsync();
                var immediateActionTaken = new List<IncidentActionTaken>();
                var incidentStaffInvolved = new List<IncidentStaffInvolved>();
                var incidentPatientInvolved = new List<IncidentPatientInvolved>();
                var incidentVisitorInvolved = new List<IncidentVisitorInvolved>();
                var incidentRelativeInvolved = new List<IncidentRelativeInvolved>();
                var incidentOutStaffInvolved = new List<IncidentOutStaffInvolved>();
                var incidentOthersInvolved = new List<IncidentOthersInvolved>();
                var incidentWitnessedBy = new List<IncidentWitnessedBy>();
                var incidentAdditionalNotifyStaff = new List<IncidentAdditionalNotifyStaff>();

                if (reportIncident.IsActionTakenTable == true)
                {
                      immediateActionTaken = (from armm in _context.IncidentActionTaken
                                                join U in _context.UserMaster on armm.ResponsibleStaffId equals U.UserId
                                                join D in _context.DepartmentMaster on U.DepartmentId equals D.DepartmentId
                                                join DE in _context.DesignationMaster on U.DesignationId equals DE.DesignationId
                                              where armm.IncidentId == IncidentId &&
                                              ((IsDeletedIncident && armm.IsDelete == true) || (!IsDeletedIncident && armm.IsDelete != true))
                                              select new IncidentActionTaken
                                                {
                                                    ImmediateActionId = armm.ImmediateActionId,
                                                    RowNo = armm.RowNo,
                                                    IncidentId = armm.IncidentId,
                                                    ResponsibleStaffId = armm.ResponsibleStaffId,
                                                    ImmediateActionTaken = armm.ImmediateActionTaken,
                                                    ResponsibleStaffName = U.UserName,
                                                    DepartmentName = D.DepartmentName,
                                                    DesignationName = DE.DesignationName
                                                }).ToList();

                }

                if (reportIncident.StaffInvolved == true)
                {
                     incidentStaffInvolved = (from armm in _context.IncidentStaffInvolved
                                                 join U in _context.UserMaster on armm.StaffId equals U.UserId
                                                 join D in _context.DepartmentMaster on U.DepartmentId equals D.DepartmentId
                                                 join DE in _context.DesignationMaster on U.DesignationId equals DE.DesignationId
                                                 join C in _context.StaffCategory on U.StaffCategoryId equals C.StaffCategoryId
                                                 where armm.IncidentId == IncidentId &&
                                                 ((IsDeletedIncident && armm.IsDelete == true) || (!IsDeletedIncident && armm.IsDelete != true))
                                              select new IncidentStaffInvolved
                                                 {
                                                     StaffInvolvedId = armm.StaffInvolvedId,
                                                     StaffId = armm.StaffId,
                                                     StaffName = U.UserName,
                                                     IncidentId = armm.IncidentId,
                                                     DepartmentName = D.DepartmentName,
                                                     DesignationName = DE.DesignationName,
                                                     StaffCategoryName = C.StaffCategoryName
                                                 }).ToList();

                }

                if (reportIncident.PatientInvolved == true)
                {
                    incidentPatientInvolved = await (
                    from armm in _context.IncidentPatientInvolved
                    join U in _context.UserMaster on armm.PhysicianUserId equals U.UserId
                    join D in _context.DepartmentMaster on U.DepartmentId equals D.DepartmentId
                    join DE in _context.DesignationMaster on U.DesignationId equals DE.DesignationId
                    join ID in _context.DepartmentMaster on armm.DepartmentId equals ID.DepartmentId
                    // LEFT JOIN for NotifiedPhysicianUser
                    from NotifyUser in _context.UserMaster.Where(NU => NU.UserId == armm.NotifiedPhysicianUserId).DefaultIfEmpty()
                    from NotifyUserDepartment in _context.DepartmentMaster.Where(ND => ND.DepartmentId == NotifyUser.DepartmentId).DefaultIfEmpty()
                    from NotifyUserDesignation in _context.DesignationMaster.Where(NDE => NDE.DesignationId == NotifyUser.DesignationId).DefaultIfEmpty()
                    where armm.IncidentId == IncidentId &&
                          ((IsDeletedIncident && armm.IsDelete == true) || (!IsDeletedIncident && armm.IsDelete != true))
                    select new IncidentPatientInvolved
                    {
                        PatientInvolvedId = armm.PatientInvolvedId,
                        PatientId = armm.PatientId,
                        IncidentId = armm.IncidentId,
                        PatientName = armm.PatientName,
                        RowNo = armm.RowNo,
                        Age = armm.Age,
                        Gender = armm.Gender,
                        DepartmentId = armm.DepartmentId,
                        PatientDepartment = ID.DepartmentName,
                        RoomNo = armm.RoomNo,
                        PhysicianUserId = armm.PhysicianUserId,
                        PhysicianName = U.UserName,
                        PhysicianDepartment = D.DepartmentName,
                        PhysicianDesignation = DE.DesignationName,
                        Diagnosis = armm.Diagnosis,
                        VisitId = armm.VisitId,
                        IsPhysicianNotified = armm.IsPhysicianNotified,
                        NotifiedPhysicianUserId = armm.NotifiedPhysicianUserId,
                        NotifiedPhysicianName = NotifyUser != null ? NotifyUser.UserName : string.Empty,
                        NotifiedPhysicianDepartment = NotifyUserDepartment != null ? NotifyUserDepartment.DepartmentName : string.Empty,
                        NotifiedPhysicianDesignation = NotifyUserDesignation != null ? NotifyUserDesignation.DesignationName : string.Empty
                    }).Distinct().ToListAsync();

                }

                if (reportIncident.VisitorInvolved == true)
                {
                    incidentVisitorInvolved = (from armm in _context.IncidentVisitorInvolved
                                             join D in _context.DepartmentMaster on armm.DepartmentId equals D.DepartmentId
                                             where armm.IncidentId == IncidentId &&
                                             ((IsDeletedIncident && armm.IsDelete == true) || (!IsDeletedIncident && armm.IsDelete != true))
                                               select new IncidentVisitorInvolved
                                             {
                                                 VisitorInvolvedId = armm.VisitorInvolvedId,
                                                 VisitorName = armm.VisitorName,
                                                 IncidentId = armm.IncidentId,
                                                 VisitorAge = armm.VisitorAge,
                                                 RowNo = armm.RowNo,
                                                 VisitorGender = armm.VisitorGender,
                                                 ReasonforVisit = armm.ReasonforVisit,
                                                 DepartmentId = armm.DepartmentId,
                                                 DepartmentName = D.DepartmentName
                                             }).ToList();
                }

                if (reportIncident.CompanionInvolved == true)
                {
                    incidentRelativeInvolved = (from armm in _context.IncidentRelativeInvolved
                                                join D in _context.DepartmentMaster on armm.DepartmentId equals D.DepartmentId
                                               where armm.IncidentId == IncidentId &&
                                               ((IsDeletedIncident && armm.IsDelete == true) || (!IsDeletedIncident && armm.IsDelete != true))
                                                select new IncidentRelativeInvolved
                                               {
                                                   RelativeInvolvedId = armm.RelativeInvolvedId,
                                                   PatientId = armm.PatientId,
                                                   IncidentId = armm.IncidentId,
                                                   PatientName = armm.PatientName,
                                                   RowNo = armm.RowNo,
                                                   RelativeName = armm.RelativeName,
                                                   RelativeAge = armm.RelativeAge,
                                                   RelativeGender = armm.RelativeGender,
                                                   RoomNo = armm.RoomNo,
                                                   Relationship = armm.Relationship,
                                                   DepartmentId = armm.DepartmentId,
                                                   DepartmentName = D.DepartmentName
                                               }).ToList();
                }

                if (reportIncident.OutSourcedStaffInvolved == true)
                {

                     incidentOutStaffInvolved = (from armm in _context.IncidentOutStaffInvolved
                                                    join D in _context.DepartmentMaster on armm.DepartmentId equals D.DepartmentId
                                                    where armm.IncidentId == IncidentId &&
                                                    ((IsDeletedIncident && armm.IsDelete == true) || (!IsDeletedIncident && armm.IsDelete != true))
                                                 select new IncidentOutStaffInvolved
                                                    {
                                                        OutStaffInvolvedId = armm.OutStaffInvolvedId,
                                                        OutStaffId = armm.OutStaffId,
                                                        IncidentId = armm.IncidentId,
                                                        OutStaffName = armm.OutStaffName,
                                                        RowNo = armm.RowNo,
                                                        OutStaffAge = armm.OutStaffAge,
                                                        OutStaffGender = armm.OutStaffGender,
                                                        CompanyName = armm.CompanyName,
                                                        DepartmentId = armm.DepartmentId,
                                                        DepartmentName = D.DepartmentName                                                    }).ToList();

                }

                if (reportIncident.OthersInvolved == true)
                {
                    incidentOthersInvolved = _context.IncidentOthersInvolved
                                  .Where(armm => armm.IncidentId == IncidentId &&
                                  ((IsDeletedIncident && armm.IsDelete == true) || (!IsDeletedIncident && armm.IsDelete != true)))
                                  .Select(armm => new IncidentOthersInvolved
                                  {
                                      OthersInvolvedId = armm.OthersInvolvedId,
                                      Name = armm.Name,
                                      IncidentId = armm.IncidentId,
                                      Age = armm.Age,
                                      RowNo = armm.RowNo,
                                      Gender = armm.Gender,
                                      Details = armm.Details
                                  }).ToList();
                }

                if (reportIncident.IsWitnessedBy == true)
                {
                     incidentWitnessedBy = (from armm in _context.IncidentWitnessedBy
                                               join U in _context.UserMaster on armm.StaffId equals U.UserId
                                               join D in _context.DepartmentMaster on U.DepartmentId equals D.DepartmentId
                                               join DE in _context.DesignationMaster on U.DesignationId equals DE.DesignationId
                                               where armm.IncidentId == IncidentId &&
                                               ((IsDeletedIncident && armm.IsDelete == true) || (!IsDeletedIncident && armm.IsDelete != true))
                                            select new IncidentWitnessedBy
                                               {
                                                   WitnessedById = armm.WitnessedById,
                                                   StaffId = armm.StaffId,
                                                   RowNo = armm.RowNo,
                                                   IncidentId = armm.IncidentId,
                                                   DepartmentName = D.DepartmentName,
                                                   DesignationName = DE.DesignationName
                                               }).ToList();

                }

                if (reportIncident.AdditionalStaffNotify == "Yes")
                {
                     incidentAdditionalNotifyStaff = (from armm in _context.IncidentAdditionalNotifyStaff
                                                         join U in _context.UserMaster on armm.StaffId equals U.UserId
                                                         join D in _context.DepartmentMaster on U.DepartmentId equals D.DepartmentId
                                                         join DE in _context.DesignationMaster on U.DesignationId equals DE.DesignationId
                                                         where armm.IncidentId == IncidentId &&
                                                         ((IsDeletedIncident && armm.IsDelete == true) || (!IsDeletedIncident && armm.IsDelete != true))
                                                      select new IncidentAdditionalNotifyStaff
                                                         {
                                                             AdditionalNotifyId = armm.AdditionalNotifyId,
                                                             StaffId = armm.StaffId,
                                                             RowNo = armm.RowNo,
                                                             IncidentId = armm.IncidentId,
                                                             DepartmentName = D.DepartmentName,
                                                             DesignationName = DE.DesignationName
                                                         }).ToList();

                }

                var reportIncidentAttachment = _context.ReportIncidentAttachment
                                  .Where(armm => armm.IncidentId == IncidentId &&
                                  ((IsDeletedIncident && armm.IsDelete == true) || (!IsDeletedIncident && armm.IsDelete != true)))
                                  .Select(armm => new ReportIncidentAttachment
                                  {
                                      AutogenFileName = armm.AutogenFileName,
                                      OriginalFileName = armm.OriginalFileName,
                                      AutogenFilePath = armm.AutogenFilePath,
                                      RowNo = armm.RowNo,
                                      IncidentId = armm.IncidentId
                                  }).ToList();

                var getReportIncident = new ReportIncidentSave();
                getReportIncident.reportIncident = reportIncident;
                getReportIncident.incidentActionTaken = immediateActionTaken;
                getReportIncident.incidentPatientInvolved = incidentPatientInvolved;
                getReportIncident.incidentStaffInvolved = incidentStaffInvolved;
                getReportIncident.incidentVisitorInvolved = incidentVisitorInvolved;
                getReportIncident.incidentRelativeInvolved = incidentRelativeInvolved;
                getReportIncident.incidentOutStaffInvolved = incidentOutStaffInvolved;
                getReportIncident.incidentOthersInvolved = incidentOthersInvolved;
                getReportIncident.incidentWitnessedBy = incidentWitnessedBy;
                getReportIncident.incidentAdditionalNotifyStaff = incidentAdditionalNotifyStaff;
                getReportIncident.reportIncidentAttachment = reportIncidentAttachment;

                getReportIncident.incidentTypeDefinition = _incidentSubMasterRepository.GetIncidentTypeDefinition(LoginUserId, ModuleId, MenuId, (long)getReportIncident.reportIncident.FacilityId).Result.ToList();
                getReportIncident.harmLevelDefinition = _incidentSubMasterRepository.GetHarmLevelDefinition(LoginUserId, ModuleId, MenuId, (long)getReportIncident.reportIncident.FacilityId).Result.ToList();
                getReportIncident.sentinelDefinition = _incidentSubMasterRepository.GetSentinelDefinition(LoginUserId, ModuleId, MenuId, (long)getReportIncident.reportIncident.FacilityId).Result.ToList();
                getReportIncident.clinicalDefinition = _incidentSubMasterRepository.GetClinicalDefinition(LoginUserId, ModuleId, MenuId, (long)getReportIncident.reportIncident.FacilityId).Result.ToList();
                getReportIncident.incidentFormBuilderData = _incident_FormBuilderDataRepository.GetReportIncidentFormData(ModuleId, MenuId, LoginUserId, IncidentId).Result;

                return getReportIncident;
            }
            catch (Exception ex)
            {
                // Log error and rethrow if necessary
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetIncidentById - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);
                throw;
            }
        }

        public async Task<ReportIncident> UpdateReportIncident(ReportIncidentSave reportIncidentSave)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    var existingReportIncident = await _context.ReportIncident
                                                .FirstOrDefaultAsync(i => i.IncidentId == reportIncidentSave.reportIncident.IncidentId);
                    if (existingReportIncident == null)
                    {
                        throw new Exception("NoRecord");
                    }
                    var oldData = existingReportIncident.Clone();
                    var incidentReferenceTable = await (from I in _context.IncidentReferenceNo
                                                        where I.FacilityId == reportIncidentSave.reportIncident.FacilityId
                                                        select new
                                                        {
                                                            I.DateFormat,
                                                            I.IncidentReferenceNo,
                                                            I.NumberSequence,
                                                            I.NumberReset
                                                        }).FirstOrDefaultAsync();
                    if (incidentReferenceTable == null)
                    {

                        throw new Exception("NoIncidentNumber");
                    }

                    string incidentAutoNo = "";
                    if (reportIncidentSave.reportIncident.IncidentStatusId == 1)
                    {
                        var incidentCount = await (from R in _context.ReportIncident
                                                   where R.FacilityId == reportIncidentSave.reportIncident.FacilityId &&
                                                   R.IncidentStatusId == 1
                                                   select R.IncidentId).CountAsync();
                        // Apply first logic: Increment the count by 1
                        var incrementedCount = incidentCount + 1;
                        incidentAutoNo = incrementedCount.ToString();
                    }
                    if (reportIncidentSave.reportIncident.IncidentStatusId == 2 && existingReportIncident.IncidentStatusId == 1)
                    {
                        existingReportIncident.ReportingDateTime = System.DateTime.Now;
                        _context.ReportIncident.Update(existingReportIncident);
                        await _context.SaveChangesAsync();
                        var dateFormat = DateFormatHelper.GetCurrentDateTimeInFormat(incidentReferenceTable.DateFormat);
                        var incidentCount = await (from R in _context.ReportIncident
                                                   where R.FacilityId == reportIncidentSave.reportIncident.FacilityId && R.IncidentStatusId != 1 &&
                                                         (
                                                             incidentReferenceTable.NumberReset == "Day-Wise" && R.ReportingDateTime.Date == DateTime.Now.Date ||
                                                             incidentReferenceTable.NumberReset == "Month-Wise" && R.ReportingDateTime.Month == DateTime.Now.Month && R.ReportingDateTime.Year == DateTime.Now.Year ||
                                                             incidentReferenceTable.NumberReset == "Week-Wise" && EF.Functions.DateDiffDay(R.ReportingDateTime, DateTime.Now) <= 7 ||
                                                             incidentReferenceTable.NumberReset == "Year-Wise" && R.ReportingDateTime.Year == DateTime.Now.Year
                                                         )
                                                   select R.IncidentId).CountAsync();
                        // Apply first logic: Increment the count by 1
                        var incrementedCount = incidentCount + 1;

                        // Apply second logic: Format the count into a number sequence
                        var formattedCount = incrementedCount.ToString(incrementedCount < 1000 ? "D3" : "D");
                        incidentAutoNo = incidentReferenceTable.IncidentReferenceNo + "-" + dateFormat + "-" + formattedCount;
                    }
                    else
                    {
                        incidentAutoNo = existingReportIncident.IncidentNo;
                    }
                    existingReportIncident.IncidentNo = incidentAutoNo;
                    existingReportIncident.IncidentStatusId = reportIncidentSave.reportIncident.IncidentStatusId;
                   // existingReportIncident.FacilityId = reportIncidentSave.reportIncident.FacilityId;
                    existingReportIncident.IncidentDateTime = reportIncidentSave.reportIncident.IncidentDateTime;
                    existingReportIncident.ClinicalType = reportIncidentSave.reportIncident.ClinicalType;
                    existingReportIncident.IncidentType = reportIncidentSave.reportIncident.IncidentType;
                    existingReportIncident.IncidentTypeId = reportIncidentSave.reportIncident.IncidentTypeId;
                    existingReportIncident.MainCategoryId = reportIncidentSave.reportIncident.MainCategoryId;
                    existingReportIncident.MainCategory = reportIncidentSave.reportIncident.MainCategory;
                    existingReportIncident.SubCategoryId = reportIncidentSave.reportIncident.SubCategoryId;
                    existingReportIncident.SubCategory = reportIncidentSave.reportIncident.SubCategory;
                    existingReportIncident.IncidentDetailId = reportIncidentSave.reportIncident.IncidentDetailId;
                    existingReportIncident.IncidentDetail = reportIncidentSave.reportIncident.IncidentDetail;
                    existingReportIncident.OthersName = reportIncidentSave.reportIncident.OthersName;
                    existingReportIncident.BriefDescriptionOfIncident = reportIncidentSave.reportIncident.BriefDescriptionOfIncident;
                    existingReportIncident.ActionTaken = reportIncidentSave.reportIncident.ActionTaken;
                    existingReportIncident.IsActionTakenTable = reportIncidentSave.reportIncident.IsActionTakenTable;
                    existingReportIncident.DepartmentId = reportIncidentSave.reportIncident.DepartmentId;
                    existingReportIncident.DepartmentName = reportIncidentSave.reportIncident.DepartmentName;
                    existingReportIncident.IncidentHarmLevelId = reportIncidentSave.reportIncident.IncidentHarmLevelId;
                    existingReportIncident.IncidentHarmLevel = reportIncidentSave.reportIncident.IncidentHarmLevel;
                    existingReportIncident.Remarks = reportIncidentSave.reportIncident.Remarks;
                    existingReportIncident.IncidentDescription = reportIncidentSave.reportIncident.IncidentDescription;
                    existingReportIncident.LocationDetails = reportIncidentSave.reportIncident.LocationDetails;
                    existingReportIncident.ReportingToNotify = reportIncidentSave.reportIncident.ReportingToNotify;
                    existingReportIncident.AdditionalStaffNotify = reportIncidentSave.reportIncident.AdditionalStaffNotify;
                    existingReportIncident.Anonymous = reportIncidentSave.reportIncident.Anonymous;
                    existingReportIncident.StaffInvolved = reportIncidentSave.reportIncident.StaffInvolved;
                    existingReportIncident.PatientInvolved = reportIncidentSave.reportIncident.PatientInvolved;
                    existingReportIncident.VisitorInvolved = reportIncidentSave.reportIncident.VisitorInvolved;
                    existingReportIncident.CompanionInvolved = reportIncidentSave.reportIncident.CompanionInvolved;
                    existingReportIncident.OutSourcedStaffInvolved = reportIncidentSave.reportIncident.OutSourcedStaffInvolved;
                    existingReportIncident.OthersInvolved = reportIncidentSave.reportIncident.OthersInvolved;
                    existingReportIncident.IsWitnessedBy = reportIncidentSave.reportIncident.IsWitnessedBy;
                    //---------------DOH fields update started------------//
                    existingReportIncident.IsSentinel = reportIncidentSave.reportIncident.IsSentinel;
                    existingReportIncident.MedicationBrandNameInvolvedIfApplicable = reportIncidentSave.reportIncident.MedicationBrandNameInvolvedIfApplicable;
                    existingReportIncident.MedicationGenricNameInvolvedIfApplicable = reportIncidentSave.reportIncident.MedicationGenricNameInvolvedIfApplicable;
                    existingReportIncident.MedicationRoute = reportIncidentSave.reportIncident.MedicationRoute;
                    existingReportIncident.MedicationDose = reportIncidentSave.reportIncident.MedicationDose;
                    existingReportIncident.MedicationForm = reportIncidentSave.reportIncident.MedicationForm;
                    existingReportIncident.ReactionCode = reportIncidentSave.reportIncident.ReactionCode;
                    existingReportIncident.ReactionName = reportIncidentSave.reportIncident.ReactionName;
                    existingReportIncident.MedicationInvolvedGeneric = reportIncidentSave.reportIncident.MedicationInvolvedGeneric;
                    existingReportIncident.MedicationInvolvedBrand = reportIncidentSave.reportIncident.MedicationInvolvedBrand;
                    existingReportIncident.ConsentSinged = reportIncidentSave.reportIncident.ConsentSinged;
                    //---------DOH fields update ended-------//

                    existingReportIncident.ModifiedBy = reportIncidentSave.reportIncident.LoginUserId;
                    existingReportIncident.ModifiedDate = System.DateTime.Now;                  
                    _context.ReportIncident.Update(existingReportIncident);
                    await _context.SaveChangesAsync();

                    long insertedIncidentId = existingReportIncident.IncidentId;
                    existingReportIncident.ModuleId = reportIncidentSave.reportIncident.ModuleId;
                    existingReportIncident.MenuId = reportIncidentSave.reportIncident.MenuId;
                    existingReportIncident.CreatedBy = reportIncidentSave.reportIncident.LoginUserId;
                    existingReportIncident.LoginUserId = reportIncidentSave.reportIncident.LoginUserId;

                    // Immediate Action Taken
                    if (reportIncidentSave.reportIncident.IsActionTakenTable == true && reportIncidentSave.incidentActionTaken?.Any() == true)
                    {
                        //  Delete existing records
                        //var existingMappings = _context.IncidentActionTaken.Where(m => m.IncidentId == insertedIncidentId);
                        //_context.IncidentActionTaken.RemoveRange(existingMappings);
                        //await _context.SaveChangesAsync();

                        foreach (var actionTaken in reportIncidentSave.incidentActionTaken)
                        {
                            if (actionTaken.ImmediateActionId > 0)
                            {
                                //Update logic
                                var incidentActionTaken = new IncidentActionTaken
                                {
                                    ImmediateActionId = actionTaken.ImmediateActionId,
                                    RowNo = actionTaken.RowNo,
                                    IncidentId = insertedIncidentId,
                                    ResponsibleStaffId = actionTaken.ResponsibleStaffId,
                                    ImmediateActionTaken = actionTaken.ImmediateActionTaken,
                                    IsDelete = actionTaken.IsDelete
                                };
                                // Add the instance to the DbContext
                                _context.IncidentActionTaken.Update(incidentActionTaken);
                            }
                            else
                            {
                                // Insert logic
                                var incidentActionTaken = new IncidentActionTaken
                                {
                                    ImmediateActionId = actionTaken.ImmediateActionId,
                                    RowNo = actionTaken.RowNo,
                                    IncidentId = insertedIncidentId,
                                    ResponsibleStaffId = actionTaken.ResponsibleStaffId,
                                    ImmediateActionTaken = actionTaken.ImmediateActionTaken,
                                    IsDelete = false
                                };

                                // Add the instance to the DbContext
                                _context.IncidentActionTaken.Add(incidentActionTaken);
                            }

                        }


                        await _context.SaveChangesAsync();
                    }

                    // Staff Involved
                    if (reportIncidentSave.reportIncident.StaffInvolved == true && reportIncidentSave.incidentStaffInvolved?.Any() == true)
                    {

                        foreach (var actionTaken in reportIncidentSave.incidentStaffInvolved)
                        {
                            if (actionTaken.StaffInvolvedId > 0)
                            {
                                var incidentActionTaken = new IncidentStaffInvolved
                                {
                                    StaffInvolvedId  = actionTaken.StaffInvolvedId,
                                    StaffId = actionTaken.StaffId,
                                    IncidentId = insertedIncidentId,
                                    IsDelete = actionTaken.IsDelete
                                };

                                // Add the instance to the DbContext
                                _context.IncidentStaffInvolved.Update(incidentActionTaken);
                            }
                            else
                            {
                                var incidentActionTaken = new IncidentStaffInvolved
                                {
                                    StaffInvolvedId = actionTaken.StaffInvolvedId,
                                    StaffId = actionTaken.StaffId,
                                    IncidentId = insertedIncidentId,
                                    IsDelete = false
                                };

                                // Add the instance to the DbContext
                                _context.IncidentStaffInvolved.Add(incidentActionTaken);
                            }
                        }


                        await _context.SaveChangesAsync();
                    }

                    // Patient Involved
                    if (reportIncidentSave.reportIncident.PatientInvolved == true && reportIncidentSave.incidentPatientInvolved?.Any() == true)
                    {

                        foreach (var actionTaken in reportIncidentSave.incidentPatientInvolved)
                        {
                            if (actionTaken.PatientInvolvedId > 0)
                            {
                                var incidentActionTaken = new IncidentPatientInvolved
                                {
                                    PatientInvolvedId = actionTaken.PatientInvolvedId,
                                    PatientId = actionTaken.PatientId,
                                    IncidentId = insertedIncidentId,
                                    PatientName = actionTaken.PatientName,
                                    RowNo = actionTaken.RowNo,
                                    Age = actionTaken.Age,
                                    Gender = actionTaken.Gender,
                                    DepartmentId = actionTaken.DepartmentId,
                                    RoomNo = actionTaken.RoomNo,
                                    PhysicianUserId = actionTaken.PhysicianUserId,
                                    Diagnosis = actionTaken.Diagnosis,
                                    VisitId = actionTaken.VisitId,
                                    IsPhysicianNotified = actionTaken.IsPhysicianNotified,
                                    NotifiedPhysicianUserId = actionTaken.NotifiedPhysicianUserId,
                                    IsDelete = actionTaken.IsDelete
                                };

                                // Update the instance to the DbContext
                                _context.IncidentPatientInvolved.Update(incidentActionTaken);
                            }
                            else
                            {
                                var incidentActionTaken = new IncidentPatientInvolved
                                {
                                    PatientInvolvedId = actionTaken.PatientInvolvedId,
                                    PatientId = actionTaken.PatientId,
                                    IncidentId = insertedIncidentId,
                                    PatientName = actionTaken.PatientName,
                                    RowNo = actionTaken.RowNo,
                                    Age = actionTaken.Age,
                                    Gender = actionTaken.Gender,
                                    DepartmentId = actionTaken.DepartmentId,
                                    RoomNo = actionTaken.RoomNo,
                                    PhysicianUserId = actionTaken.PhysicianUserId,
                                    Diagnosis = actionTaken.Diagnosis,
                                    VisitId = actionTaken.VisitId,
                                    IsPhysicianNotified = actionTaken.IsPhysicianNotified,
                                    NotifiedPhysicianUserId = actionTaken.NotifiedPhysicianUserId,
                                    IsDelete = false
                                };

                                // Update the instance to the DbContext
                                _context.IncidentPatientInvolved.Add(incidentActionTaken);
                            }

                        }


                        await _context.SaveChangesAsync();
                    }

                    // Vistor Involved
                    if (reportIncidentSave.reportIncident.VisitorInvolved == true && reportIncidentSave.incidentVisitorInvolved?.Any() == true)
                    {

                        foreach (var actionTaken in reportIncidentSave.incidentVisitorInvolved)
                        {
                            if (actionTaken.VisitorInvolvedId > 0)
                            {
                                var incidentActionTaken = new IncidentVisitorInvolved
                                {
                                    VisitorInvolvedId = actionTaken.VisitorInvolvedId,
                                    VisitorName = actionTaken.VisitorName,
                                    IncidentId = insertedIncidentId,
                                    VisitorAge = actionTaken.VisitorAge,
                                    RowNo = actionTaken.RowNo,
                                    VisitorGender = actionTaken.VisitorGender,
                                    ReasonforVisit = actionTaken.ReasonforVisit,
                                    DepartmentId = actionTaken.DepartmentId,
                                    IsDelete = actionTaken.IsDelete
                                };

                                // Add the instance to the DbContext
                                _context.IncidentVisitorInvolved.Update(incidentActionTaken);
                            }
                            else
                            { 
                            var incidentActionTaken = new IncidentVisitorInvolved
                            {
                                VisitorName = actionTaken.VisitorName,
                                IncidentId = insertedIncidentId,
                                VisitorAge = actionTaken.VisitorAge,
                                RowNo = actionTaken.RowNo,
                                VisitorGender = actionTaken.VisitorGender,
                                ReasonforVisit = actionTaken.ReasonforVisit,
                                DepartmentId = actionTaken.DepartmentId,
                                IsDelete = false
                            };

                            // Add the instance to the DbContext
                            _context.IncidentVisitorInvolved.Add(incidentActionTaken);
                            }
                        }


                        await _context.SaveChangesAsync();
                    }

                    // Relative Involved
                    if (reportIncidentSave.reportIncident.CompanionInvolved == true && reportIncidentSave.incidentRelativeInvolved?.Any() == true)
                    {

                        foreach (var actionTaken in reportIncidentSave.incidentRelativeInvolved)
                        {
                            if (actionTaken.RelativeInvolvedId > 0)
                            {
                                var incidentActionTaken = new IncidentRelativeInvolved
                                {
                                    RelativeInvolvedId = actionTaken.RelativeInvolvedId,
                                    PatientId = actionTaken.PatientId,
                                    IncidentId = insertedIncidentId,
                                    PatientName = actionTaken.PatientName,
                                    RowNo = actionTaken.RowNo,
                                    RelativeName = actionTaken.RelativeName,
                                    RelativeAge = actionTaken.RelativeAge,
                                    RelativeGender = actionTaken.RelativeGender,
                                    RoomNo = actionTaken.RoomNo,
                                    Relationship = actionTaken.Relationship,
                                    DepartmentId = actionTaken.DepartmentId,
                                    IsDelete = actionTaken.IsDelete
                                };

                                // Add the instance to the DbContext
                                _context.IncidentRelativeInvolved.Update(incidentActionTaken);
                            }
                            else
                            {
                                var incidentActionTaken = new IncidentRelativeInvolved
                                {
                                    PatientId = actionTaken.PatientId,
                                    IncidentId = insertedIncidentId,
                                    PatientName = actionTaken.PatientName,
                                    RowNo = actionTaken.RowNo,
                                    RelativeName = actionTaken.RelativeName,
                                    RelativeAge = actionTaken.RelativeAge,
                                    RelativeGender = actionTaken.RelativeGender,
                                    RoomNo = actionTaken.RoomNo,
                                    Relationship = actionTaken.Relationship,
                                    DepartmentId = actionTaken.DepartmentId,
                                    IsDelete = false
                                };

                                // Add the instance to the DbContext
                                _context.IncidentRelativeInvolved.Add(incidentActionTaken);
                            }
                        }


                        await _context.SaveChangesAsync();
                    }

                    // Out Staff Involved
                    if (reportIncidentSave.reportIncident.OutSourcedStaffInvolved == true && reportIncidentSave.incidentOutStaffInvolved?.Any() == true)
                    {

                        foreach (var actionTaken in reportIncidentSave.incidentOutStaffInvolved)
                        {
                            if (actionTaken.OutStaffInvolvedId > 0)
                            {
                                var incidentActionTaken = new IncidentOutStaffInvolved
                                {
                                    OutStaffInvolvedId = actionTaken.OutStaffInvolvedId,
                                    OutStaffId = actionTaken.OutStaffId,
                                    IncidentId = insertedIncidentId,
                                    OutStaffName = actionTaken.OutStaffName,
                                    RowNo = actionTaken.RowNo,
                                    OutStaffAge = actionTaken.OutStaffAge,
                                    OutStaffGender = actionTaken.OutStaffGender,
                                    CompanyName = actionTaken.CompanyName,
                                    DepartmentId = actionTaken.DepartmentId,
                                    IsDelete = actionTaken.IsDelete
                                };

                                // Add the instance to the DbContext
                                _context.IncidentOutStaffInvolved.Update(incidentActionTaken);
                            }
                            else
                            {
                                var incidentActionTaken = new IncidentOutStaffInvolved
                                {
                                    OutStaffId = actionTaken.OutStaffId,
                                    IncidentId = insertedIncidentId,
                                    OutStaffName = actionTaken.OutStaffName,
                                    RowNo = actionTaken.RowNo,
                                    OutStaffAge = actionTaken.OutStaffAge,
                                    OutStaffGender = actionTaken.OutStaffGender,
                                    CompanyName = actionTaken.CompanyName,
                                    DepartmentId = actionTaken.DepartmentId,
                                    IsDelete = false
                                };

                                // Add the instance to the DbContext
                                _context.IncidentOutStaffInvolved.Add(incidentActionTaken);
                            }
                        }


                        await _context.SaveChangesAsync();
                    }

                    // Others Involved
                    if (reportIncidentSave.reportIncident.OthersInvolved == true && reportIncidentSave.incidentOthersInvolved?.Any() == true)
                    {

                        foreach (var actionTaken in reportIncidentSave.incidentOthersInvolved)
                        {
                            if (actionTaken.OthersInvolvedId > 0)
                            {
                                var incidentActionTaken = new IncidentOthersInvolved
                                {
                                    OthersInvolvedId = actionTaken.OthersInvolvedId,
                                    Name = actionTaken.Name,
                                    IncidentId = insertedIncidentId,
                                    Age = actionTaken.Age,
                                    RowNo = actionTaken.RowNo,
                                    Gender = actionTaken.Gender,
                                    Details = actionTaken.Details,
                                    IsDelete = actionTaken.IsDelete
                                };

                                // Add the instance to the DbContext
                                _context.IncidentOthersInvolved.Update(incidentActionTaken);
                            }
                            else
                            {
                                var incidentActionTaken = new IncidentOthersInvolved
                                {
                                    Name = actionTaken.Name,
                                    IncidentId = insertedIncidentId,
                                    Age = actionTaken.Age,
                                    RowNo = actionTaken.RowNo,
                                    Gender = actionTaken.Gender,
                                    Details = actionTaken.Details,
                                    IsDelete = false
                                };

                                // Add the instance to the DbContext
                                _context.IncidentOthersInvolved.Add(incidentActionTaken);
                            }
                        }


                        await _context.SaveChangesAsync();
                    }

                    // Incident Witnessed By
                    if (reportIncidentSave.reportIncident.IsWitnessedBy == true && reportIncidentSave.incidentWitnessedBy?.Any() == true)
                    {

                        foreach (var actionTaken in reportIncidentSave.incidentWitnessedBy)
                        {
                            if (actionTaken.WitnessedById > 0)
                            {
                                var incidentActionTaken = new IncidentWitnessedBy
                                {
                                    WitnessedById = actionTaken.WitnessedById,
                                    StaffId = actionTaken.StaffId,
                                    RowNo = actionTaken.RowNo,
                                    IncidentId = insertedIncidentId,
                                    IsDelete = actionTaken.IsDelete
                                };

                                // Add the instance to the DbContext
                                _context.IncidentWitnessedBy.Update(incidentActionTaken);
                            }
                            else
                            {
                                var incidentActionTaken = new IncidentWitnessedBy
                                {
                                    StaffId = actionTaken.StaffId,
                                    RowNo = actionTaken.RowNo,
                                    IncidentId = insertedIncidentId,
                                    IsDelete = false
                                };

                                // Add the instance to the DbContext
                                _context.IncidentWitnessedBy.Add(incidentActionTaken);
                            }
                        }


                        await _context.SaveChangesAsync();
                    }

                    // Additional Staff Notify
                    if (reportIncidentSave.reportIncident.AdditionalStaffNotify == "Yes" && reportIncidentSave.incidentAdditionalNotifyStaff?.Any() == true)
                    {

                        foreach (var actionTaken in reportIncidentSave.incidentAdditionalNotifyStaff)
                        {
                            if (actionTaken.AdditionalNotifyId > 0)
                            {
                                var incidentActionTaken = new IncidentAdditionalNotifyStaff
                                {
                                    AdditionalNotifyId = actionTaken.AdditionalNotifyId,
                                    StaffId = actionTaken.StaffId,
                                    RowNo = actionTaken.RowNo,
                                    IncidentId = insertedIncidentId,
                                    IsDelete = actionTaken.IsDelete
                                };

                                // Add the instance to the DbContext
                                _context.IncidentAdditionalNotifyStaff.Update(incidentActionTaken);
                            }
                            else
                            {
                                var incidentActionTaken = new IncidentAdditionalNotifyStaff
                                {
                                    StaffId = actionTaken.StaffId,
                                    RowNo = actionTaken.RowNo,
                                    IncidentId = insertedIncidentId,
                                    IsDelete = false
                                };

                                // Add the instance to the DbContext
                                _context.IncidentAdditionalNotifyStaff.Add(incidentActionTaken);
                            }
                        }

                        await _context.SaveChangesAsync();
                    }
                    // Incident attachment update only for deletion
                    if (reportIncidentSave.reportIncidentAttachment?.Any() == true)
                    {

                        foreach (var actionTaken in reportIncidentSave.reportIncidentAttachment)
                        {
                            if (actionTaken.IncidentAttachmentId > 0 && actionTaken.IsDelete == true)
                            {
                                var incidentActionTaken = new ReportIncidentAttachment
                                {
                                    IncidentAttachmentId = actionTaken.IncidentAttachmentId,
                                    AutogenFilePath = actionTaken.AutogenFilePath,
                                    RowNo = actionTaken.RowNo,
                                    IncidentId = insertedIncidentId,
                                    AutogenFileName = actionTaken.AutogenFileName,
                                    OriginalFileName = actionTaken.OriginalFileName,
                                    IsDelete = actionTaken.IsDelete
                                };

                                // Add the instance to the DbContext
                                _context.ReportIncidentAttachment.Update(incidentActionTaken);
                            }
                        }


                        await _context.SaveChangesAsync();
                    }

                    //Update Form Builder - Questions Data
                    var oldDataFBD = _context.Incident_FormBuilderData.Where(x => x.IncidentId == insertedIncidentId).FirstOrDefault();
                    if (oldDataFBD != null)
                    {
                        if (reportIncidentSave.incidentFormBuilderData != null)
                        {
                            if (reportIncidentSave.incidentFormBuilderData.mainCategoryMetaData.Count > 0)
                            {
                                oldDataFBD.MainCategoryFormData = JsonConvert.SerializeObject(reportIncidentSave.incidentFormBuilderData.mainCategoryMetaData);
                            }
                            else
                            {
                                oldDataFBD.MainCategoryFormData = null;
                            }

                            if (reportIncidentSave.incidentFormBuilderData.mainCategoryFormValue.Count > 0)
                            {
                                oldDataFBD.MainCategoryFormValue = JsonConvert.SerializeObject(reportIncidentSave.incidentFormBuilderData.mainCategoryFormValue);
                            }
                            else
                            {
                                oldDataFBD.MainCategoryFormValue = null;
                            }

                            if (reportIncidentSave.incidentFormBuilderData.subCategoryMetaData.Count > 0)
                            {
                                oldDataFBD.SubCategoryFormData = JsonConvert.SerializeObject(reportIncidentSave.incidentFormBuilderData.subCategoryMetaData);
                            }
                            else
                            {
                                oldDataFBD.SubCategoryFormData = null;
                            }

                            if (reportIncidentSave.incidentFormBuilderData.subCategoryFormValue.Count > 0)
                            {
                                oldDataFBD.SubCategoryFormValue = JsonConvert.SerializeObject(reportIncidentSave.incidentFormBuilderData.subCategoryFormValue);
                            }
                            else
                            {
                                oldDataFBD.SubCategoryFormValue = null;
                            }

                            if (reportIncidentSave.incidentFormBuilderData.incidentDetailMetaData.Count > 0)
                            {
                                oldDataFBD.IncidentDetailFormData = JsonConvert.SerializeObject(reportIncidentSave.incidentFormBuilderData.incidentDetailMetaData);
                            }
                            else
                            {
                                oldDataFBD.IncidentDetailFormData = null;
                            }

                            if (reportIncidentSave.incidentFormBuilderData.incidentDetailFormValue.Count > 0)
                            {
                                oldDataFBD.IncidentDetailFormValue = JsonConvert.SerializeObject(reportIncidentSave.incidentFormBuilderData.incidentDetailFormValue);
                            }
                            else
                            {
                                oldDataFBD.IncidentDetailFormValue = null;
                            }

                            _context.Incident_FormBuilderData.Update(oldDataFBD);
                            await _context.SaveChangesAsync();
                        }
                        else
                        {
                            _context.Incident_FormBuilderData.Remove(oldDataFBD);
                            await _context.SaveChangesAsync();
                        }
                    }
                    else 
                    { 
                    if (reportIncidentSave.incidentFormBuilderData != null)
                    {
                        Incident_FormBuilderData newData = new Incident_FormBuilderData();
                        if (reportIncidentSave.incidentFormBuilderData.mainCategoryMetaData.Count > 0)
                        {
                            newData.MainCategoryFormData = JsonConvert.SerializeObject(reportIncidentSave.incidentFormBuilderData.mainCategoryMetaData);
                        }

                        if (reportIncidentSave.incidentFormBuilderData.mainCategoryFormValue.Count > 0)
                        {
                            newData.MainCategoryFormValue = JsonConvert.SerializeObject(reportIncidentSave.incidentFormBuilderData.mainCategoryFormValue);
                        }

                        if (reportIncidentSave.incidentFormBuilderData.subCategoryMetaData.Count > 0)
                        {
                            newData.SubCategoryFormData = JsonConvert.SerializeObject(reportIncidentSave.incidentFormBuilderData.subCategoryMetaData);
                        }

                        if (reportIncidentSave.incidentFormBuilderData.subCategoryFormValue.Count > 0)
                        {
                            newData.SubCategoryFormValue = JsonConvert.SerializeObject(reportIncidentSave.incidentFormBuilderData.subCategoryFormValue);
                        }

                        if (reportIncidentSave.incidentFormBuilderData.incidentDetailMetaData.Count > 0)
                        {
                            newData.IncidentDetailFormData = JsonConvert.SerializeObject(reportIncidentSave.incidentFormBuilderData.incidentDetailMetaData);
                        }

                        if (reportIncidentSave.incidentFormBuilderData.incidentDetailFormValue.Count > 0)
                        {
                            newData.IncidentDetailFormValue = JsonConvert.SerializeObject(reportIncidentSave.incidentFormBuilderData.incidentDetailFormValue);
                        }

                        newData.IncidentId = insertedIncidentId;
                        _context.Incident_FormBuilderData.Add(newData);
                        await _context.SaveChangesAsync();
                    }
                    }
                    // Commit the transaction if everything is successful
                    await transaction.CommitAsync();
                    long eventId = _eventLogService.LogEvent((long)reportIncidentSave.reportIncident.FacilityId, existingReportIncident.IncidentNo, reportIncidentSave.reportIncident.ModuleId, reportIncidentSave.reportIncident.MenuId, "Update", $"Updated Report Incident : {reportIncidentSave.reportIncident.IncidentNo}", reportIncidentSave.reportIncident.LoginUserId);
                    _context.AddAuditLogs(eventId, (long)reportIncidentSave.reportIncident.FacilityId, existingReportIncident.IncidentNo, reportIncidentSave.reportIncident.ModuleId, reportIncidentSave.reportIncident.MenuId, reportIncidentSave.reportIncident.LoginUserId, oldData, reportIncidentSave.reportIncident);
                    if (existingReportIncident.IncidentStatusId == 2)
                    {
                        //Mail Sending logic below

                        var incidentMailSupportingFields = new IncidentMailSupportingFields();
                        var requiredData = await (from D in _context.DepartmentMaster
                                                  join DE in _context.DesignationMaster on D.DepartmentId equals DE.DepartmentId
                                                  where DE.DesignationId == existingReportIncident.ReportingStaffDesignationId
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
                        //get website link
                        var websiteURL = await _context.Facility.Where(f => f.FacilityId == existingReportIncident.FacilityId).Select(f => f.WebsiteURL).FirstOrDefaultAsync();
                        incidentMailSupportingFields.WebsiteURL = websiteURL;
                        //get Person Involved details
                        var personInvolved = "";
                        if (reportIncidentSave.reportIncident.StaffInvolved == true)
                        {
                            personInvolved = "Staff";
                        }
                        if (reportIncidentSave.reportIncident.PatientInvolved == true)
                        {
                            personInvolved = personInvolved == "" ? "Patient" : personInvolved + ", Patient";
                        }
                        if (reportIncidentSave.reportIncident.CompanionInvolved == true)
                        {
                            personInvolved = personInvolved == "" ? "Companion" : personInvolved + ", Companion";
                        }
                        if (reportIncidentSave.reportIncident.VisitorInvolved == true)
                        {
                            personInvolved = personInvolved == "" ? "Visitor" : personInvolved + ", Visitor";
                        }
                        if (reportIncidentSave.reportIncident.OutSourcedStaffInvolved == true)
                        {
                            personInvolved = personInvolved == "" ? "Outsourced Staff" : personInvolved + ", Outsourced Staff";
                        }
                        if (reportIncidentSave.reportIncident.OthersInvolved == true)
                        {
                            personInvolved = personInvolved == "" ? "Others" : personInvolved + ", Others";
                        }
                        incidentMailSupportingFields.PersonInvolved = personInvolved;

                        // Call the mail trigger method
                        await ReportIncidentCreationMailTrigger(existingReportIncident, incidentMailSupportingFields);
                        await ReportIncidentApproveMailTrigger(existingReportIncident, incidentMailSupportingFields);
                    }

                    return existingReportIncident;
                }
                catch (DbUpdateException ex)
                {
                    // Rollback the transaction in case of an error
                    await transaction.RollbackAsync();

                    // Log the error
                    await _errorLogService.LogErrorAsync(reportIncidentSave.reportIncident.ModuleId, reportIncidentSave.reportIncident.MenuId, "Create Report Incident - Repository", ex.Message, ex.StackTrace, reportIncidentSave.reportIncident.LoginUserId);

                    throw;
                }
                catch (Exception ex)
                {
                    // Handle any other non-DbUpdateException errors
                    await transaction.RollbackAsync();

                    // Log the error
                    await _errorLogService.LogErrorAsync(reportIncidentSave.reportIncident.ModuleId, reportIncidentSave.reportIncident.MenuId, "Create Report Incident - Repository", ex.Message, ex.StackTrace, reportIncidentSave.reportIncident.LoginUserId);

                    throw;
                }
            }
        }

        //public async Task<MM_ApplicationRole> UpdateApplicationRole(MM_ApplicationRole mM_ApplicationRole)
        //{
        //    try
        //    {
        //        // Step 1: Update ApplicationRole table
        //        var existingRole = await _context.ApplicationRole.FindAsync(mM_ApplicationRole.RoleId);
        //        if (existingRole == null)
        //        {
        //            throw new Exception("Role not found.");
        //        }

        //        existingRole.ApplicationRole = mM_ApplicationRole.ApplicationRole;
        //        existingRole.ModifiedBy = mM_ApplicationRole.LoginUserId;
        //        existingRole.ModifiedDate = System.DateTime.Now;

        //        _context.ApplicationRole.Update(existingRole);
        //        await _context.SaveChangesAsync();

        //        // Step 2: Delete existing records in ApplicationRoleMenuMapping for the given RoleId
        //        var existingMappings = _context.ApplicationRoleMenuMapping.Where(m => m.RoleId == mM_ApplicationRole.RoleId);
        //        _context.ApplicationRoleMenuMapping.RemoveRange(existingMappings);
        //        await _context.SaveChangesAsync();

        //        // Step 3: Insert new records into ApplicationRoleMenuMapping
        //        if (mM_ApplicationRole.ApplicationRoleMenuMapping != null && mM_ApplicationRole.ApplicationRoleMenuMapping.Any())
        //        {
        //            foreach (var menuMapping in mM_ApplicationRole.ApplicationRoleMenuMapping)
        //            {
        //                menuMapping.CreatedBy = mM_ApplicationRole.LoginUserId;
        //                menuMapping.CreatedDate = System.DateTime.Now;
        //                menuMapping.ModifiedBy = mM_ApplicationRole.LoginUserId;
        //                menuMapping.ModifiedDate = System.DateTime.Now;
        //                menuMapping.IsView = menuMapping.IsView ?? false;
        //                menuMapping.IsAdd = menuMapping.IsAdd ?? false;
        //                menuMapping.IsEdit = menuMapping.IsEdit ?? false;
        //                menuMapping.IsDelete = menuMapping.IsDelete ?? false;
        //                menuMapping.IsPrint = menuMapping.IsPrint ?? false;
        //                // menuMapping.IsDelete = false;
        //                menuMapping.RoleId = mM_ApplicationRole.RoleId; // Ensure RoleId is set
        //                _context.ApplicationRoleMenuMapping.Add(menuMapping);
        //            }

        //            await _context.SaveChangesAsync();
        //        }

        //        return mM_ApplicationRole;
        //    }
        //    catch (DbUpdateException ex)
        //    {
        //        // Log the error
        //        await _errorLogService.LogErrorAsync(mM_ApplicationRole.ModuleId, mM_ApplicationRole.MenuId, "UpdateApplicationRole - Repository", ex.Message, ex.StackTrace, mM_ApplicationRole.LoginUserId);
        //        throw;
        //    }
        //    catch (Exception ex)
        //    {
        //        // Log the error for non-DbUpdateException errors
        //        await _errorLogService.LogErrorAsync(mM_ApplicationRole.ModuleId, mM_ApplicationRole.MenuId, "UpdateApplicationRole - Repository", ex.Message, ex.StackTrace, mM_ApplicationRole.LoginUserId);
        //        throw;
        //    }
        //}

        public async Task<IncidentList> DiscardIncident(long IncidentId, long LoginUserId, int ModuleId, int MenuId)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {

                    var existingRecord = await _context.ReportIncident.FindAsync(IncidentId);

                    // Update the necessary fields
                    existingRecord.IsDelete = true;
                    existingRecord.ModifiedBy = LoginUserId;
                    existingRecord.ModifiedDate = System.DateTime.Now;

                    _context.ReportIncident.Update(existingRecord);
                    await _context.SaveChangesAsync();

                    // Commit the transaction if everything is successful
                    await transaction.CommitAsync();
                    var incidentList = new IncidentList();
                    incidentList.IncidentId = existingRecord.IncidentId;
                    incidentList.IncidentNo = existingRecord.IncidentNo;
                    return incidentList;
                }
                catch (DbUpdateException ex)
                {
                    // Rollback the transaction in case of an error
                    await transaction.RollbackAsync();

                    // Log the error
                    await _errorLogService.LogErrorAsync(ModuleId, MenuId, "DiscardIncident - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);
                    throw;
                }
                catch (Exception ex)
                {
                    // Rollback the transaction for non-DbUpdateException errors
                    await transaction.RollbackAsync();

                    // Log the error
                    await _errorLogService.LogErrorAsync(ModuleId, MenuId, "DiscardIncident - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);

                    throw;
                }
            }
        }

        //public async Task<List<object>> DownloadData(RoleListParams roleListParams)
        //{
        //    try
        //    {
        //        var query = _context.ApplicationRole.AsQueryable();
        //        var filters = new List<Expression<Func<MM_ApplicationRole, bool>>>
        //        {
        //            c => c.IsDelete == false &&  c.IsRoleHide == false
        //        };

        //        if (roleListParams.RoleId > 0)
        //        {
        //            filters.Add(c => c.RoleId == roleListParams.RoleId);
        //        }
        //        // Apply all filters to the query
        //        foreach (var filter in filters)
        //        {
        //            query = query.Where(filter);
        //        }


        //        var resultQuery = query
        //                           .AsEnumerable()
        //                           .Select((role, index) => new RoleDataDownload
        //                           {
        //                               SNo = index + 1,
        //                               ApplicationRole = role.ApplicationRole,
        //                           });

        //        var resultList = resultQuery.ToList(); 

        //        var processedResults = resultList.Select(r =>
        //        {
        //            return new
        //            {
        //                r.SNo,
        //                r.ApplicationRole
        //            };
        //        }).ToList();

        //        return processedResults.Cast<object>().ToList();
        //    }
        //    catch (Exception ex)
        //    {
        //        await _errorLogService.LogErrorAsync(roleListParams.ModuleId, roleListParams.MenuId, "ExportAllRoles - Repository", ex.Message, ex.StackTrace, roleListParams.LoginUserId);
        //        throw;
        //    }
        //}

        public async Task<List<MergeIncidentList>> GetMergeIncidentList(int ModuleId, int MenuId, long LoginUserId)
        {
            try
            {
                var query = _context.ReportIncident.AsQueryable();

                // Apply optional filters dynamically
                var filters = new List<Expression<Func<ReportIncident, bool>>>
                {
                    c => c.IsDelete == false &&  c.IncidentStatusId > 2  && c.IncidentStatusId != 10 && c.IncidentStatusId != 11
                };

                // Apply all filters to the query
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }

                var resultQuery = from I in query
                                  join MC in _context.MainCategory on I.MainCategoryId equals (int?)MC.MainCategoryId
                                  join SC in _context.IncidentSubCategory on I.SubCategoryId equals (int?)SC.SubCategoryId
                                  join ID in _context.IncidentDetail on I.IncidentDetailId equals (int?)ID.IncidentDetailId into detailsGroup
                                  from incidentDetail in detailsGroup.DefaultIfEmpty() // Left join for IncidentDetail
                                  join AC in _context.AffectedCategory on I.AffectedCategoryId equals (int?)AC.AffectedCategoryId into AffectedCategoryGroup
                                  from affectedCategory in AffectedCategoryGroup.DefaultIfEmpty() // Left join for Affected Category
                                  select new MergeIncidentList
                                  {
                                      IncidentId = I.IncidentId,
                                      IncidentNo = I.IncidentNo,
                                      IncidentDateTime = I.IncidentDateTime,
                                      AffectedCategory = I.AffectedCategory,
                                      AffectedCategoryCode = affectedCategory.AffectedCategoryCode,
                                      MainCategory = I.MainCategory,
                                      MainCategoryCode = MC.MainCategoryCode,
                                      CategoryDetail = I.IncidentDetailId == 0 ? I.SubCategory : I.SubCategory + "-" + I.IncidentDetail,
                                      CategoryDetailCode = I.IncidentDetailId == 0 ? SC.SubCategoryCode : SC.SubCategoryCode + "-" + incidentDetail.IncidentDetailCode,
                                      FacilityId = I.FacilityId
                                  };


                var resultList = await resultQuery.ToListAsync();

                return resultList;

            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetMergeIncidentList - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }

        public Task<ReportIncidentSave> GetIncidentById(long IncidentId, long LoginUserId, int ModuleId, int MenuId)
        {
            throw new NotImplementedException();
        }

        #region DOH API
        public async Task<string> ReportingDOHAPI(ReportIncident reportIncident)
        {
            string returnMessage = "";
            try
            {
                IncidentAPI incidentAPI = new IncidentAPI();


            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(reportIncident.ModuleId, reportIncident.MenuId, "ReportingDOHAPI - Repository", ex.Message, ex.StackTrace, reportIncident.LoginUserId);
            }
            return returnMessage;
        }
        #endregion
    }
}
