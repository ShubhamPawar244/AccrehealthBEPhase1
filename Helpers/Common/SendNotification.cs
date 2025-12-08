using DocumentFormat.OpenXml.Office2010.ExcelAc;
using System;
using System.Collections.Generic;
using WebAPI.Models.MainMaster;
using WebAPI.Models.Common;
using System.Reflection;
using WebAPI.Services.Implementation.Common;
using WebAPI.Services.Contracts.Common;
using SQLitePCL;
using System.Threading.Tasks;
using WebAPI.Services.Contracts.MainMaster;
using WebAPI.Services.Implementation.MainMaster;
using System.Linq;
using WebAPI.Respository.Contracts.Common;
using WebAPI.Respository.Contracts.MainMaster;
using System.Net.Mail;
using System.Text;
using System.Net;
using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json.Linq;
using System.Net.Http.Headers;
using System.Net.Http;
using Microsoft.Identity.Client;
using Microsoft.EntityFrameworkCore;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.DirectoryServices.AccountManagement;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.IO;
using WebAPI.Services.AuditModule;
using Newtonsoft.Json;


namespace WebAPI.Helpers.Common
{
    public class SendNotification : ISendNotification
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IConfiguration _configuration;
        private readonly DbContextOptions<AppDbContext> _contextOptions;
        private readonly IServiceScopeFactory _serviceScopeFactory;

        public SendNotification(AppDbContext context, IErrorLogService errorLogService, IConfiguration configuration, DbContextOptions<AppDbContext> contextOptions, IServiceScopeFactory serviceScopeFactory)
        {
            _context = context;
            _errorLogService = errorLogService;
            _configuration = configuration;
            _contextOptions = contextOptions;
            _serviceScopeFactory = serviceScopeFactory;
        }

        public async Task SendMailNotification(SendMailParams sendMail)
        {

            
            MailLog mailLog = new MailLog(); bool isMailFunctionStart = false;
            try
            {
               
                if (!sendMail.ReferenceNo.IsNullOrEmpty())
                {
                    mailLog.ReferenceNo = sendMail.ReferenceNo;
                }
       
                using (var scope = _serviceScopeFactory.CreateScope())
                {



                    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                  
                    
                    var mailCredential = await context.MailCredentials
                        .Where(x => x.FacilityId == sendMail.FacilityId && x.ModuleId == sendMail.ModuleId)
                        .FirstOrDefaultAsync();
                    if(mailCredential!=null) Console.WriteLine("Not null mailCredential"); else if(mailCredential!=null) Console.WriteLine(" null mailCredential");
                    var groupConfiguration = await context.GroupConfig.FirstOrDefaultAsync();
                    var facility = await context.Facility
                        .Where(x => x.FacilityId == sendMail.FacilityId)
                        .FirstOrDefaultAsync();

                        if(groupConfiguration!=null) Console.WriteLine("Not null groupConfiguration");
                        if(facility!=null) Console.WriteLine("Not null facility"); 
                    if (mailCredential != null && groupConfiguration != null && facility != null)
                    {

                         
                        string mailPortAddress = "", clientId = "", tenantId = "", clientSecret = "", mailType = ""; int? mailPortNumber = 0; bool? ssl = false, tls = false;

                        if (groupConfiguration.IsGroupwiseMailConfig == true)
                        {
                            mailPortAddress = groupConfiguration.MailHost; mailPortNumber = groupConfiguration.MailPortNumber; ssl = groupConfiguration.EnableSSL;
                            tls = groupConfiguration.EnableTLS; clientId = groupConfiguration.ClientID;
                            tenantId = groupConfiguration.TenantID; clientSecret = groupConfiguration.ClientSecret; mailType = groupConfiguration.MailType;
                        }
                        else
                        {
                            mailPortAddress = facility.MailHost; mailPortNumber = facility.MailPortNumber; ssl = facility.EnableSSL;
                            tls = facility.EnableTLS; clientId = facility.ClientID;
                            tenantId = facility.TenantID; clientSecret = facility.ClientSecret; mailType = facility.MailType;
                        }

                        isMailFunctionStart = true;

                        mailLog.FacilityId = sendMail.FacilityId; mailLog.ModuleId = sendMail.ModuleId; mailLog.MenuId = sendMail.MenuId; mailLog.TemplateId = sendMail.TemplateId;
                        mailLog.MailSubject = sendMail.MailSubject; mailLog.FromMailId = mailCredential.MailId; mailLog.LogType = "Application"; mailLog.ReferenceNo = sendMail.ReferenceNo;
                        mailLog.ReminderRemarks = sendMail.ReminderRemarks; mailLog.HTMLTemplate = sendMail.HTMLTemplate; mailLog.MailStatus = 0; mailLog.CreatedBy = sendMail.LoginUserId;
                        mailLog.TemplateId = sendMail.TemplateId;
                        if (sendMail.ToUser != null)
                            sendMail.ToUser = sendMail.ToUser.Where(x => new EmailAddressAttribute().IsValid(x.ToMailId) == true).ToList();
                        if (!sendMail.CCMailId.IsNullOrEmpty())
                            sendMail.CCMailId = sendMail.CCMailId.Where(x => new EmailAddressAttribute().IsValid(x) == true).ToList();

                        if (mailType.Contains("SMTP"))
                        {
                            MailMessage mail = new MailMessage();
                            string toMailUserRecord = "";
                            if (sendMail.ToUser != null)
                            {
                                foreach (var toUser in sendMail.ToUser)
                                {
                                    mail.To.Add(toUser.ToMailId);
                                    if (string.IsNullOrEmpty(mailLog.ToMailId)) { mailLog.ToMailId = toUser.ToMailId; mailLog.ToUserId = toUser.ToUserId.ToString(); }
                                    else { mailLog.ToMailId += ',' + toUser.ToMailId; mailLog.ToUserId += ',' + toUser.ToUserId; }
                                    toMailUserRecord += toMailUserRecord.IsNullOrEmpty() ? toUser.ToUserId.ToString() : ',' + toUser.ToUserId.ToString();
                                }
                                mailLog.ToUserId = toMailUserRecord;
                            }
                            if (!sendMail.CCMailId.IsNullOrEmpty())
                            {
                                foreach (var ccMail in sendMail.CCMailId)
                                {
                                    mail.CC.Add(ccMail);
                                }

                                mailLog.CCMailId = string.Join(",", sendMail.CCMailId);
                            }
                            mail.From = new MailAddress(mailCredential.MailId, mailCredential.MailHeader);
                            //----
                                if (sendMail.CalendarAttachment != null &&
    sendMail.CalendarAttachment.Content != null &&
    sendMail.CalendarAttachment.Content.Length > 0)
{
    

    try
    {
        
        var icsString = Encoding.UTF8.GetString(sendMail.CalendarAttachment.Content);
      

        var calendarView = AlternateView.CreateAlternateViewFromString(
            icsString,
            Encoding.UTF8,
            "text/calendar"
        );

        // 👉 Only add method — DO NOT add charset (framework already adds charset)
        if (!calendarView.ContentType.Parameters.ContainsKey("method"))
            calendarView.ContentType.Parameters.Add("method", "REQUEST");

        calendarView.TransferEncoding = System.Net.Mime.TransferEncoding.SevenBit;

        mail.AlternateViews.Add(calendarView);
       

        var stream = new MemoryStream(sendMail.CalendarAttachment.Content);
        var attachment = new Attachment(
            stream,
            sendMail.CalendarAttachment.FileName ?? "invite.ics",
            "text/calendar; method=REQUEST"
        );

        attachment.ContentDisposition.Inline = false;
        mail.Attachments.Add(attachment);

       
        mail.Headers.Add("Content-Class", "urn:content-classes:calendarmessage");
      
    }
    catch (Exception ex)
    {
        Console.WriteLine("❌ [ICS ERROR] Failed while processing ICS attachment.");
        Console.WriteLine($"❌ Error Message: {ex.Message}");
        Console.WriteLine($"❌ Stack Trace: {ex.StackTrace}");
        throw;
    }
}
else
{
    Console.WriteLine("⚠ [ICS] No CalendarAttachment found. Skipping calendar logic.");
}


                            //----
                            AlternateView htmlView = default(AlternateView);
                            htmlView = AlternateView.CreateAlternateViewFromString("<html><p>" + sendMail.HTMLTemplate + "</p></html>", null, "text/html");
                            mail.AlternateViews.Add(htmlView);
                            mail.BodyEncoding = Encoding.UTF8;
                            mail.IsBodyHtml = true;
                            mail.Priority = MailPriority.High;
                            mail.Subject = sendMail.MailSubject;
                            mail.DeliveryNotificationOptions = DeliveryNotificationOptions.OnSuccess;
                            SmtpClient smtp = new SmtpClient();
                            smtp.Host = mailPortAddress;
                            smtp.Port = (int)mailPortNumber;
                            smtp.UseDefaultCredentials = false;
                            smtp.Credentials = new NetworkCredential(mailCredential.MailId, mailCredential.Password);
                            smtp.EnableSsl = ssl ?? false;
                        //     //----------
                        //     if (sendMail.calendarEvent != null &&
                        //    sendMail.calendarEvent.Start != default &&
                        //    sendMail.calendarEvent.End != default)
                        //     {
                        //         var ical = new CalendarService().Build(sendMail.calendarEvent);
                        //         var calView = AlternateView.CreateAlternateViewFromString(
                        //             ical, Encoding.UTF8, "text/calendar; method=REQUEST");
                        //         mail.AlternateViews.Add(calView);
                        //     }
                        //     //----------
                            if (tls ?? false)
                            {
                                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                            }
                            smtp.Send(mail);

                            mailLog.MailStatus = 2; mailLog.CreatedDate = DateTime.Now;
                        }
                        else
                        {
                            string authority = "https://login.microsoftonline.com/" + tenantId, graphEndpoint = "https://graph.microsoft.com/v1.0";
                            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                            string token = GetAccessToken(authority, clientId, clientSecret);

                            using (var client = new HttpClient())
                            {
                                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                                var toRecipients = sendMail.ToUser != null && sendMail.ToUser.Any(x => !string.IsNullOrWhiteSpace(x.ToMailId))
                                    ? sendMail.ToUser
                                        .Where(x => !string.IsNullOrWhiteSpace(x.ToMailId)) // Filter out null or empty ToMailId
                                        .Select(x => new
                                        {
                                            emailAddress = new
                                            {
                                                address = x.ToMailId
                                            }
                                        })
                                        .ToArray()
                                    : null; // Assign null if no valid ToMailId is present

                                // Populate ccRecipients
                                var ccRecipients = !sendMail.CCMailId.IsNullOrEmpty() ? sendMail.CCMailId.Select(email => new
                                {
                                    emailAddress = new
                                    {
                                        address = email
                                    }
                                }).ToArray() : null;
                                var emailDetails = new
                                {
                                    message = new
                                    {
                                        sendMail.MailSubject,
                                        body = new
                                        {
                                            contentType = "HTML",
                                            content = "<html><p>" + sendMail.HTMLTemplate + "</p></html>"
                                        },
                                        toRecipients,
                                        ccRecipients, // Add CC recipients here
                                        from = new
                                        {
                                            emailAddress = new
                                            {
                                                address = mailCredential.MailId,
                                                name = mailCredential.MailHeader // Add the sender's name here
                                            }
                                        }
                                    },
                                    saveToSentItems = "true"
                                };

                                var content = new StringContent(JObject.FromObject(emailDetails).ToString());
                                content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

                                var response = client.PostAsync($"{graphEndpoint}/users/{mailCredential.MailId}/sendMail", content).Result;

                                if (response.IsSuccessStatusCode)
                                {
                                    mailLog.MailStatus = 2; mailLog.CreatedDate = DateTime.Now;
                                }
                                else
                                {
                                    var errorContent = response.Content.ReadAsStringAsync().Result;
                                    mailLog.MailError = errorContent; mailLog.MailStatus = 1;
                                }
                            }
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                mailLog.MailError = ex.Message; mailLog.MailStatus = 1;
                _errorLogService.LogErrorAsync(sendMail.ModuleId, sendMail.MenuId, "SendMailNotification - SendNotification Helper", ex.Message, ex.StackTrace, sendMail.LoginUserId);
            }
            if (isMailFunctionStart)
            {
                try
                {
                    using (var scope = _serviceScopeFactory.CreateScope())
                    {
                        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                        context.MailLog.Add(mailLog);
                        await context.SaveChangesAsync();
                    }
                }
                catch (Exception ex)
                {
                    _errorLogService.LogErrorAsync(sendMail.ModuleId, sendMail.MenuId, "SendMailNotification - SendNotification Helper", ex.Message, ex.StackTrace, sendMail.LoginUserId);
                    throw new Exception(ex.Message, ex);
                }
            }
        }

        public async Task<List<MailSendUsersList>> GetNotificationMailRecipientsDetails(int MailTaskId, int FacilityId, int ModuleId, int MenuId, long LoginUserId)
        {
            try
            {
                //Template List
                var mailSendUsersList = new List<MailSendUsersList>();

                // Retrieve Notification Template
                // var notificationTemplate = await GetNotificationTemplateAsync(MailTaskId);

                // Retrieve Recipient Details
                var notificationMailRecipients = await GetNotificationMailRecipientsAsync(MailTaskId);

                // Get Staff-wise User Details
                mailSendUsersList.AddRange(await GetStaffUsersAsync(notificationMailRecipients, FacilityId));

                // Get Role wise User Details
                var roleUsersList = await GetRoleUsersAsync(notificationMailRecipients, FacilityId);
                mailSendUsersList.AddRange(roleUsersList);

                // Get Designation wise User Details
                // Get unique designation names along with SenderType
                //var designationMappings = notificationMailRecipients
                //    .Where(n => n.UserType == "Designation" && !n.DesignationId.HasValue && n.DesignationFacilityId== FacilityId)
                //    .Select(n => new { n.DesignationId, n.SenderType })
                //    .Distinct()
                //    .ToList();
                // Call to the new method
                var designationUsersList = await GetDesignationDetailsAsync(notificationMailRecipients, FacilityId);
                mailSendUsersList.AddRange(designationUsersList);

                // Filter out duplicate MailIds
                mailSendUsersList = mailSendUsersList
                    .GroupBy(user => user.MailId)
                    .Select(group => group.First())
                    .ToList();

                return mailSendUsersList;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "getNotificationTemplateDetails - SendNotification Helper", ex.Message, ex.StackTrace, LoginUserId);
                return null;
            }
        }

        public async Task<object> GetNotificationTemplateAsync(int mailTaskId)
        {
            try
            {
                return await _context.NotificationTemplate
                    .Where(m => m.MailTaskId == mailTaskId && !m.IsDelete)
                    .Select(m => new
                    {
                        TemplateId = m.TemplateId,
                        MailTaskId = m.MailTaskId,
                        MailSubject = m.MailSubject,
                        DefaultTemplate = m.DefaultTemplate,
                        CustomTemplate = m.CustomTemplate
                    })
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        private async Task<List<NotificationMailRecipient>> GetNotificationMailRecipientsAsync(int mailTaskId)
        {
            try
            {
                return await _context.NotificationMailRecipient
                    .Where(nt => (bool)!nt.IsDelete && nt.MailTaskId == mailTaskId)
                    .Select(nt => new NotificationMailRecipient
                    {
                        MailTaskId = nt.MailTaskId,
                        MailRecipientId = nt.MailRecipientId,
                        UserType = nt.UserType,
                        SenderType = nt.SenderType,
                        RoleId = nt.RoleId,
                        DesignationName = nt.DesignationName,
                        DesignationId = nt.DesignationId,
                        DesignationFacilityId = nt.DesignationFacilityId,
                        UserId = nt.UserId
                    })
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        private async Task<List<MailSendUsersList>> GetStaffUsersAsync(List<NotificationMailRecipient> recipients, int facilityId)
        {
            try
            {
                var mailSendUsersList = new List<MailSendUsersList>();
                var staffUserIds = recipients
                    .Where(n => n.UserType == "Staff" && n.UserId.HasValue)
                    .Select(n => n.UserId.Value)
                    .Distinct()
                    .ToList();

                if (staffUserIds.Any())
                {
                    // Separate the creation of a new DbContext for this operation
                    using (var context = new AppDbContext(_contextOptions)) // _contextOptions should be injected in the constructor
                    {
                        var recipientInfo = recipients
                            .Where(nt => staffUserIds.Contains(nt.UserId ?? 0) && nt.UserType == "Staff")
                            .Select(nt => new { nt.UserId, nt.SenderType })
                            .ToList();

                        var staffUsers = await context.UserMaster
                            .Where(user => staffUserIds.Contains(user.UserId) && !user.IsDelete && user.ActiveStatus == "Active")
                            .ToListAsync();

                        mailSendUsersList = staffUsers.Select(user => new MailSendUsersList
                        {
                            UserName = user.UserName,
                            MailId = user.MailId,
                            SenderType = recipientInfo.FirstOrDefault(nt => nt.UserId == user.UserId)?.SenderType,
                            UserId = user.UserId
                        }).ToList();
                    }
                }

                return mailSendUsersList;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
                return null;
            }
        }

        private async Task<List<MailSendUsersList>> GetRoleUsersAsync(List<NotificationMailRecipient> recipients, int facilityId)
        {
            var mailSendUsersListRole = new List<MailSendUsersList>();

            // Get Role mappings from the notificationMailRecipients
            var roleMappings = recipients
                .Where(n => n.UserType == "Role" && n.RoleId.HasValue)
                .Select(n => new { n.RoleId, n.SenderType })
                .Distinct()
                .ToList();

            // Create a DataTable to hold Role IDs and Sender Types
            var roleSenderTypesTable = new DataTable();
            roleSenderTypesTable.Columns.Add("RoleId", typeof(int));
            roleSenderTypesTable.Columns.Add("SenderType", typeof(string));

            foreach (var mapping in roleMappings)
            {
                roleSenderTypesTable.Rows.Add(mapping.RoleId, mapping.SenderType);
            }

            // Execute the stored procedure if there are role mappings
            if (roleMappings.Any())
            {
                string connectionString = _configuration.GetConnectionString("DefaultConnection");
                using (var connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    using (var command = new SqlCommand("GetMailSendUsers_Role", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        // Add the table-valued parameter
                        var tableParameter = command.Parameters.AddWithValue("@RoleSenderTypes", roleSenderTypesTable);
                        tableParameter.SqlDbType = SqlDbType.Structured;
                        tableParameter.TypeName = "dbo.RoleInfoTableType";

                        // Add the FacilityId parameter
                        command.Parameters.AddWithValue("@FacilityId", facilityId);

                        try
                        {
                            using (var reader = await command.ExecuteReaderAsync())
                            {
                                while (await reader.ReadAsync())
                                {
                                    mailSendUsersListRole.Add(new MailSendUsersList
                                    {
                                        UserName = reader.GetString("UserName"),
                                        MailId = reader.GetString("MailId"),
                                        SenderType = reader.GetString("SenderType"),
                                        UserId = reader.GetInt64("UserId")
                                    });
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            // Log or handle the exception as needed
                            throw new Exception(ex.Message, ex);
                        }
                    }
                }
            }

            return mailSendUsersListRole;
        }


        private async Task<List<MailSendUsersList>> GetDesignationDetailsAsync(List<NotificationMailRecipient> recipients, int facilityId)
        {
            try
            {
                List<DesignationInfo> designationInfos = new List<DesignationInfo>();
                var mailSendUsersListDesignation = new List<MailSendUsersList>();

                // Filter designationMappings from recipients within this method
                var designationMappings = recipients
                    .Where(n => n.UserType == "Designation" && n.DesignationId.HasValue)
                    .Select(n => new { n.DesignationId, n.SenderType })
                    .Distinct()
                    .ToList();

                if (designationMappings.Any())
                {
                    //var designationNames = designationMappings.Select(dm => dm.DesignationName).Distinct().ToList();

                    //using (var context = new AppDbContext(_contextOptions))
                    //{
                    //    var designationMasterRecords = await context.DesignationMaster
                    //        .Where(dm => designationNames.Contains(dm.DesignationName) && (bool)!dm.IsDelete)
                    //        .ToListAsync();

                    //    designationInfos = (from dm in designationMasterRecords
                    //                        join dMap in designationMappings on dm.DesignationName equals dMap.DesignationName
                    //                        select new DesignationInfo
                    //                        {
                    //                            DesignationId = dm.DesignationId,
                    //                            SenderType = dMap.SenderType
                    //                        }).ToList();
                    //}

                    DataTable designationSenderTypesTable = new DataTable();
                    designationSenderTypesTable.Columns.Add("DesignationId", typeof(int));
                    designationSenderTypesTable.Columns.Add("SenderType", typeof(string));

                    foreach (var item in designationMappings)
                    {
                        designationSenderTypesTable.Rows.Add(item.DesignationId, item.SenderType);
                    }

                    string connectionString = _configuration.GetConnectionString("DefaultConnection");
                    using (var connection = new SqlConnection(connectionString))
                    {
                        await connection.OpenAsync();

                        using (var command = new SqlCommand("GetMailSendUsers_Designation", connection))
                        {
                            command.CommandType = CommandType.StoredProcedure;

                            var tableParameter = command.Parameters.AddWithValue("@DesignationSenderTypes", designationSenderTypesTable);
                            tableParameter.SqlDbType = SqlDbType.Structured;
                            tableParameter.TypeName = "dbo.DesignationInfoTableType";

                            command.Parameters.AddWithValue("@FacilityId", facilityId);

                            using (var reader = await command.ExecuteReaderAsync())
                            {
                                while (await reader.ReadAsync())
                                {
                                    mailSendUsersListDesignation.Add(new MailSendUsersList
                                    {
                                        UserName = reader.GetString("UserName"),
                                        MailId = reader.GetString("MailId"),
                                        SenderType = reader.GetString("SenderType"),
                                        UserId = reader.GetInt64("UserId")
                                    });
                                }
                            }
                        }
                    }
                }

                return mailSendUsersListDesignation;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }

        }

        public string GetAccessToken(string authority, string clientId, string clientSecret)
        {
            try
            {
                var app = ConfidentialClientApplicationBuilder.Create(clientId).WithClientSecret(clientSecret).WithAuthority(new Uri(authority)).Build();

                string[] scopes = new[] { "https://graph.microsoft.com/.default" };

                var result = app.AcquireTokenForClient(scopes).ExecuteAsync().Result;
                return result.AccessToken;
            }
            catch (Exception e)
            {
                return "";
            }

        }

        public class DesignationInfo
        {
            public int DesignationId { get; set; }
            public string SenderType { get; set; }
        }
    }
}
