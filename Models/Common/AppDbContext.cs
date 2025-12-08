using EfCore.Audit.Party.Domain;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Extensions.Logging;
using SQLitePCL;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Security;
using System.Security.AccessControl;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
// Add these using directives at the top
using WebAPI.Models.AuditModule;
using WebAPI.Models.Common;
using WebAPI.Models.Incident;
using WebAPI.Models.MainMaster;
using WebAPI.Repositories.AuditModule;
using WebAPI.Respository.Implementation.Incident;
using WebAPI.Services.Contracts.MainMaster;
using static WebAPI.Models.AuditModule.Category;
using static WebAPI.Models.Incident.CustomReportBuilder;
using static WebAPI.Models.Incident.CustomReportBuilderDetail;



using WebAPI.Models.AuditModule;



namespace WebAPI.Models.Common
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            
        }
        //------------ Common & Main Master Modal Db Set Start------------//
        public DbSet<AuditLog> AuditLog { get; set; }
        public DbSet<EventLog> EventLog { get; set; }
        public DbSet<LabelResource> LabelResource { get; set; } = null;
        public DbSet<UserMaster> UserMaster { get; set; } = null;
        public DbSet<StaffStaging> StaffStaging { get; set; } = null;
        public DbSet<UserMaster> StaffMaster { get; set; } = null;

        public DbSet<MM_StaffDemography> StaffDemography { get; set; } = null;
        public DbSet<MM_Tabs> StaffDemographyTab { get; set; } = null;
        public DbSet<MM_License> StaffDemographyLicense { get; set; } = null;
        public DbSet<MM_AdditionalTab> StaffDemographyAdditional { get; set; } = null;
        public DbSet<MM_VerificationStatus> StaffDemographyVerificationStatus { get; set; } = null;
        public DbSet<MM_VerificationByHR> StaffDemographyVerificationByHR { get; set; } = null;

        public DbSet<MM_Certification> StaffDemographyCertification { get; set; } = null;

        public DbSet<DepartmentMaster> DepartmentMaster { get; set; } = null;
        public DbSet<MM_LocationType> LocationType { get; set; } = null;
        public DbSet<Facility> Facility { get; set; } = null;
        public DbSet<Company> Company { get; set; } = null;
        public DbSet<Integartion> IntegrationHeader { get; set; } = null;
        public DbSet<IntegartionLine> IntegrationLine { get; set; } = null;
        public DbSet<MM_UserAssignment> UserAssignment { get; set; } = null;
        public DbSet<MM_ApplicationRole> ApplicationRole { get; set; } = null;
        public DbSet<MM_ApplicationRoleMenuMapping> ApplicationRoleMenuMapping { get; set; } = null;
        public DbSet<Menu> Menu { get; set; } = null;
        public DbSet<ModuleList> ModuleList { get; set; } = null;
        public DbSet<GroupConfig> GroupConfig { get; set; } = null;
        public DbSet<ErrorLog> ErrorLog { get; set; }
        public DbSet<PageUtility> PageUtility { get; set; }
        public DbSet<DesignationMaster> DesignationMaster { get; set; }
        public DbSet<StaffCategory> StaffCategory { get; set; }
        public DbSet<MM_EmploymentType> EmploymentType { get; set; }
        public DbSet<MM_EmployeeSubType> EmployeeSubType { get; set; }
        public DbSet<MM_PhysicianLevel> PhysicianLevel { get; set; }
        public DbSet<MM_ApplicatoinRoleCategoryMapping> ApplicatoinRoleCategoryMapping { get; set; }
        public DbSet<DepartmentGroup> DepartmentGroup { get; set; }
        public DbSet<PasswordPolicy> PasswordPolicy { get; set; }
        public DbSet<ChangePasswordLog> ChangePasswordLog { get; set; }
        public DbSet<MM_MailCredentials> MailCredentials { get; set; }
        public DbSet<NotificationTaskList> NotificationTaskList { get; set; }
        public DbSet<NotificationTaskVariable> NotificationTaskVariable { get; set; }
        public DbSet<NotificationTemplate> NotificationTemplate { get; set; }
        public DbSet<NotificationMailRecipient> NotificationMailRecipient { get; set; }
        public DbSet<MailLog> MailLog { get; set; }
        public DbSet<ADConfiguration> ADConfiguration { get; set; }
        public DbSet<AzureADConfiguration> AzureADConfiguration { get; set; }        
        public DbSet<ReportGenerator> ReportGenerator { get; set; }
        public DbSet<FormBuilderData> FormBuilderData { get; set; }
        public DbSet<DataSyncNotifiedStaffs> DataSyncNotifiedStaffs { get; set; }
        public DbSet<ClientAttributes> ClientAttributes { get; set; }
        public DbSet<GroupConfigMasterGrouping> GroupwiseMasterGrouping { get; set; }
        public DbSet<LoginLog> LoginLog { get; set; }
        public DbSet<DepartmentStaging> DepartmentStaging { get; set; } = null;
        public DbSet<DesignationStaging> DesignationStaging { get; set; } = null;
        public DbSet<MM_HomePageSetting_Organization> HomePageSetting_Organization { get; set; } = null;
        public DbSet<MM_HomePageSetting_User> HomePageSetting_User { get; set; } = null;
        public DbSet<RegionList> RegionList { get; set; } = null;
        public DbSet<MM_ResetPasswordLog> ResetPasswordLog { get; set; }
        public DbSet<UserMergeLog> UserMergeLog { get; set; }
        public DbSet<User_ADStaging> User_ADStaging { get; set; }

        //------------ Common & Main Master Modal Db Set End------------//

        //------------ Common & Incident Module Modal Db Set Start------------//

        public DbSet<IM_CategoryAffected> CategoryAffected { get; set; }
        public DbSet<IM_ClinicalNonClinicalDefinition> ClinicalNonClinicalDefinition { get; set; }
        public DbSet<CommonListOfValues> CommonListOfValues { get; set; }
        public DbSet<CommonSetupSubMaster> CommonSetupSubMaster { get; set; }
        public DbSet<IM_Consequence> Consequence { get; set; }
        public DbSet<IM_ConsequenceLevel> ConsequenceLevel { get; set; }
        public DbSet<IM_ContributingFactor> ContributingFactor { get; set; }
        public DbSet<IM_ContributingSubFactor> ContributingSubFactor { get; set; }
        public DbSet<IncidentOthersInvolved> IncidentOthersInvolved { get; set; }
        public DbSet<IncidentOutStaffInvolved> IncidentOutStaffInvolved { get; set; }
        public DbSet<IncidentPatientInvolved> IncidentPatientInvolved { get; set; }
        public DbSet<IncidentRelativeInvolved> IncidentRelativeInvolved { get; set; }
        public DbSet<IncidentStaffInvolved> IncidentStaffInvolved { get; set; }
        public DbSet<IncidentVisitorInvolved> IncidentVisitorInvolved { get; set; }
        public DbSet<IncidentWitnessedBy> IncidentWitnessedBy { get; set; }
        public DbSet<IncidentApproval> IncidentApproval { get; set; }
        public DbSet<IncidentApprovalInvestigators> IncidentApprovalInvestigators { get; set; }
        public DbSet<IM_IncidentDetail> IncidentDetail { get; set; }
        public DbSet<InvestigationReAssigned> InvestigationReAssigned { get; set; }
        public DbSet<IM_IncidentHarmLevel> IncidentHarmLevel { get; set; }
        public DbSet<IM_IncidentMedicationHarmLevel> IncidentMedicationHarmLevel { get; set; }
        public DbSet<IM_IncidentReferenceNo> IncidentReferenceNo { get; set; }
        public DbSet<IM_IncidentSubCategory> IncidentSubCategory { get; set; }
        public DbSet<IncidentActionTaken> IncidentActionTaken { get; set; }
        public DbSet<IncidentAdditionalNotifyStaff> IncidentAdditionalNotifyStaff { get; set; }
        public DbSet<JAWDAIncidentLevel> JAWDAIncidentLevel { get; set; }
        public DbSet<ReportToExternalBody> ReportToExternalBody { get; set; }
        public DbSet<StaffNegligence> StaffNegligence { get; set; }
        public DbSet<IncidentType> IncidentType { get; set; }
        public DbSet<IncidentInvestigationMaster> IncidentInvestigationMaster { get; set; }
        public DbSet<IncidentInvestigationApproval> IncidentInvestigationApproval { get; set; }
        public DbSet<IncidentClosureTAT> IncidentClosureTAT { get; set; }
        public DbSet<IM_Likelihood> Likelihood { get; set; }
        public DbSet<IncidentOpinion> IncidentOpinion { get; set; }
        public DbSet<InvestigationAttachment> InvestigationAttachment { get; set; }
        public DbSet<InvestigationEventSequence> InvestigationEventSequence { get; set; }
        public DbSet<InvestigationActionTaken> InvestigationActionTaken { get; set; }
        public DbSet<IM_IncidentRiskLevel> IncidentRiskLevel { get; set; }
        public DbSet<IM_IncidentRiskLevelCalculation> IncidentRiskLevelCalculation { get; set; }
        public DbSet<ReportIncidentAttachment> ReportIncidentAttachment { get; set; }
        public DbSet<ReportIncident> ReportIncident { get; set; }
        public DbSet<IM_IncidentStatus> IncidentStatus { get; set; }
        public DbSet<IM_MainCategory> MainCategory { get; set; }
        public DbSet<SentinelEvent> SentinelEvent { get; set; }
        public DbSet<IM_ReactionCode> ReactionCode { get; set; }
        public DbSet<IM_AffectedCategory> AffectedCategory { get; set; }        
        public DbSet<MainCategoryQuestions> MainCategoryQuestions { get; set; }
        public DbSet<CategoryStaticFormBuilder> CategoryStaticFormBuilder { get; set; }
        public DbSet<SubCategoryQuestions> SubCategoryQuestions { get; set; }
        public DbSet<IncidentDetailQuestions> IncidentDetailQuestions { get; set; }
        public DbSet<IncidentApproval_AdditionalNotifyStaff> IncidentApproval_AdditionalNotifyStaff { get; set; }
        public DbSet<IncidentApproval_RequestedLog> IncidentApproval_RequestedLog { get; set; }
        public DbSet<IncidentClosure> IncidentClosure { get; set; }
        public DbSet<IncidentApproval_ReoccurrenceLog> IncidentApproval_ReoccurrenceLog { get; set; }
        public DbSet<IncidentInvestigator_RejectedAndReAssigned> IncidentInvestigator_RejectedAndReAssigned { get; set; }
        public DbSet<IncidentApproval_ReAssignedOpinionLog> IncidentApproval_ReAssignedOpinionLog { get; set; }
        public DbSet<IncidentApproval_DeleteInvestigatorLog> IncidentApproval_DeleteInvestigatorLog { get; set; }

        public DbSet<Incidentinvestigationformbuilderdata> Incidentinvestigationformbuilderdata { get; set; }
        public DbSet<IncidentRCA> IncidentRCA { get; set; }
        public DbSet<SearchIncidentView> SearchIncidentView { get; set; }
        public DbSet<NotificationCustomMailRecipient> NotificationCustomMailRecipient { get; set; }
        public DbSet<Incident_FormBuilderData> Incident_FormBuilderData { get; set; }
        public DbSet<IncidentRCAQuestions> IncidentRCAQuestions { get; set; }
        public DbSet<IncidentSearchDataAccess> IncidentSearchDataAccess { get; set; }
        public DbSet<DeletedIncidentLog> DeletedIncidentLog { get; set; }
        public DbSet<DeletedIncidentTableView> DeletedIncidentTableView { get; set; }
        public DbSet<IncidentAction> IncidentAction { get; set; }
        public DbSet<IncidentRCA_DefaultContent> IncidentRCA_DefaultContent { get; set; }
        public DbSet<IncidentRCA_EventSequence> IncidentRCA_EventSequence { get; set; }
        public DbSet<IncidentRCA_QA> IncidentRCA_QA { get; set; }
        public DbSet<IncidentRCA_Actions> IncidentRCA_Actions { get; set; }
        public DbSet<IncidentRCA_Attachment> IncidentRCA_Attachment { get; set; }
        public DbSet<IncidentClosure_FormBuilderData> IncidentClosure_FormBuilderData { get; set; }
        public DbSet<IncidentClosure_ContributingFactor> IncidentClosure_ContributingFactor { get; set; }
        public DbSet<IncidentClosure_IncidentRiskLevel> IncidentClosure_IncidentRiskLevel { get; set; }
        public DbSet<IncidentClosure_ReoccurrenceLog> IncidentClosure_ReoccurrenceLog { get; set; }
        public DbSet<IncidentClosure_NegligenceStaff> IncidentClosure_NegligenceStaff { get; set; }
        public DbSet<IncidentClosure_Actions> IncidentClosure_Actions { get; set; }
        public DbSet<IncidentClosure_Attachment> IncidentClosure_Attachment { get; set; }
        public DbSet<Actions_ReAssignedActionsLog> Actions_ReAssignedActionsLog { get; set; }
        public DbSet<Actions_RejectedLog> Actions_RejectedLog { get; set; }
        public DbSet<Actions_Attachment> Actions_Attachment { get; set; }
        public DbSet<CustomReportBuilderDetail> CustomReportBuilderDetail { get; set; }
        public DbSet<CustomReportBuilder> CustomReportBuilder { get; set; }
        public DbSet<CustomDashboards> CustomDashboards { get; set; }
        public DbSet<CustomDashboardDetails> CustomDashboardDetails { get; set; }

        //------------ Common & Incident Module Modal Db Set End------------//

        //------------ AuditModule Db Set End------------//
        // ...existing code...
        public virtual DbSet<AM_Template> Templates { get; set; }
        public virtual DbSet<AM_Chapter> Chapters { get; set; }
        public virtual DbSet<AM_Standard> Standards { get; set; }
        public virtual DbSet<am_MeasurableElement> amMeasurableElement { get; set; }
       // public DbSet<Standard> MeasurableStandards { get; set; }
        public DbSet<MainCategory> AM_MainCategory { get; set; }
        public DbSet<SubCategory> am_SubCategory { get; set; }
       // public DbSet<AM_AuditSchedule> AuditSchedule { get; set; }
         public DbSet<AM_Section> Sections { get; set; }
         public DbSet<AM_Question> AM_Questions { get; set; }
        public DbSet<AM_Compliance> AM_ComplianceMappings { get; set; }

         public DbSet<AM_AuditSchedule> AuditSchedule { get; set; }
        
        public DbSet<AM_ScheduleAssignment> ScheduleAssignments { get; set; }
        public DbSet<AM_TemplateAttachment> TemplateAttachments { get; set; }
public DbSet<AM_Metric> Metrics { get; set; }

public DbSet<AM_ScheduleAttachment> ScheduleAttachments { get; set; }

public DbSet<AM_ReassignmentHistory> reassignmentHistory { get; set; }
public DbSet<AM_AuditAnswer> AuditAnswers { get; set; }
public DbSet<AM_AuditOccurrence> AuditScheduleOccurrences { get; set; }
        public DbSet<AM_AnswerAttachment> AnswerAttachments { get; set; }
public DbSet<AM_AssignedUser> AssignedUsers {get; set;}
public DbSet<AM_ReassignChapter> ReassignChapters { get; set; }

public DbSet<AM_Audit> Audits { get; set; }
public DbSet<AM_AuditResponseHeader> AuditExecution { get; set; }

        public DbSet<FileUploads> FileUploads { get; set; }
        public DbSet<Requirement> Requirements { get; set; }

        public DbSet<AM_AuditShift> AuditShifts { get; set; }
        public DbSet <AM_FormBuilder> formBuider {get; set;}

        //    public DbSet<AM_ScheduleAssignments> ScheduleAssignments { get; set; } 


        //------------ AuditModule Db Set End------------//


        //public void AddAuditLogs(long eventId, long username, Facility originalEntity, Facility updatedEntity)
        //{
        //    var auditLogs = new List<AuditLog>();

        //    var propertiesToIgnore = new List<string> { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" };


        //    // Compare properties between original and updated entities
        //    var originalProperties = originalEntity.GetType().GetProperties();
        //    var updatedProperties = updatedEntity.GetType().GetProperties();

        //    foreach (var originalProp in originalProperties)
        //    {
        //        if (propertiesToIgnore.Contains(originalProp.Name))
        //        {
        //            continue;
        //        }
        //        var notMappedAttribute = originalProp.GetCustomAttributes(typeof(NotMappedAttribute), false).FirstOrDefault();
        //        if (notMappedAttribute != null)
        //        {
        //            continue;
        //        }
        //        var updatedProp = updatedProperties.FirstOrDefault(p => p.Name == originalProp.Name);
        //        if (updatedProp != null)
        //        {
        //            var originalValue = originalProp.GetValue(originalEntity)?.ToString();
        //            var currentValue = updatedProp.GetValue(updatedEntity)?.ToString();

        //            // Add to audit logs if values differ
        //            if (originalValue != currentValue)
        //            {
        //                auditLogs.Add(new AuditLog
        //                {
        //                    EntityId = updatedEntity.FacilityId,
        //                    EventId = eventId,
        //                    FieldName = originalProp.Name,
        //                    OldValue = originalValue,
        //                    NewValue = currentValue,
        //                    ChangedBy = username,
        //                    ChangedAt = DateTime.Now
        //                });
        //            }
        //        }
        //    }

        //    // Save the audit logs if any differences are found
        //    if (auditLogs.Any())
        //    {
        //        this.Set<AuditLog>().AddRange(auditLogs);
        //    }
        //}

        public void AddAuditLogs<T>(long eventId,long facilityId,string referenceNo,int moduleId, int menuId, long username, T originalEntity, T updatedEntity) where T : class
        {
            var auditLogs = new List<AuditLog>();

            // Properties to ignore (if needed)
            var propertiesToIgnore = new List<string> { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" };

            // Get all foreign key relationships in the model (if any)
            var fkList = this.Model.GetEntityTypes()
             .SelectMany(t => t.GetForeignKeys())
             .Cast<IReadOnlyForeignKey>()
             .ToList();

            // Get the original and updated entity properties
            var originalProperties = originalEntity.GetType().GetProperties();
            var updatedProperties = updatedEntity.GetType().GetProperties();

            // Dynamically retrieve the primary key
            var entityType = this.Model.FindEntityType(typeof(T));
            var primaryKey = entityType.FindPrimaryKey().Properties.FirstOrDefault()?.Name;

            foreach (var originalProp in originalProperties)
            {
                // Skip properties to ignore
                if (propertiesToIgnore.Contains(originalProp.Name))
                {
                    continue;
                }

                var notMappedAttribute = originalProp.GetCustomAttributes(typeof(NotMappedAttribute), false).FirstOrDefault();
                if (notMappedAttribute != null)
                {
                    continue;
                }

                // Get the updated property
                var updatedProp = updatedProperties.FirstOrDefault(p => p.Name == originalProp.Name);
                if (updatedProp != null)
                {
                    var originalValue = originalProp.GetValue(originalEntity)?.ToString();
                    var currentValue = updatedProp.GetValue(updatedEntity)?.ToString();

                    // Handle foreign key display names if applicable
                   // GetPossibleForeignKeyValues(typeof(T).Name, originalProp.Name, ref originalValue, ref currentValue, fkList);

                    // Log the changes if values differ
                    if (originalValue != currentValue)
                    {
                        auditLogs.Add(new AuditLog
                        {
                            FacilityId=facilityId,
                            ReferenceNo=referenceNo,
                            ModuleId=moduleId,
                            MenuId=menuId,
                            EntityId = Convert.ToInt64(updatedEntity.GetType().GetProperty(primaryKey).GetValue(updatedEntity)), // Entity ID dynamically extracted
                            EventId = eventId,                   
                            FieldName = originalProp.Name,       
                            OldValue = originalValue,            
                            NewValue = currentValue,             
                            ChangedBy = username,                
                            ChangedAt = DateTime.Now             
                        });
                    }
                }
            }

            // Save the audit logs if any differences are found
            if (auditLogs.Any())
            {
                this.Set<AuditLog>().AddRange(auditLogs);
                this.SaveChanges(); // Save changes to the database
            }
        }

        // Helper method to check for foreign key values and get display names
        //private void GetPossibleForeignKeyValues(string entityName, string propertyName, ref string originalValue, ref string currentValue, List<IReadOnlyForeignKey> fkList)
        //{
        //    var foreignKey = fkList.FirstOrDefault(fk => fk.PrincipalEntityType.Name == entityName
        //                                       && fk.Properties.Any(p => p.Name.Equals(propertyName, StringComparison.OrdinalIgnoreCase)));

        //    if (foreignKey != null)
        //    {
        //        var relatedTableName = foreignKey.PrincipalEntityType.GetTableName(); // Get the related table name
        //        var relatedColumnName = GetNameColumn(relatedTableName); // Get the display column name dynamically

        //        // Get the display value for the foreign key for both original and current values
        //        originalValue = GetDisplayValueForForeignKey(originalValue, relatedTableName, relatedColumnName);
        //        currentValue = GetDisplayValueForForeignKey(currentValue, relatedTableName, relatedColumnName);
        //    }
        //}

        private string GetDisplayValueForForeignKey(string foreignKeyValue, string relatedTableName, string relatedColumnName)
        {
            if (string.IsNullOrEmpty(foreignKeyValue))
            {
                return null; // No foreign key value present
            }

            // Build the SQL command to fetch the display value from the related table
            string commandText = $"SELECT {relatedColumnName} FROM {relatedTableName} WHERE Id = @foreignKeyValue";

            // Execute the SQL command and get the display value
            var displayValue = this.Database.ExecuteSqlRaw(commandText, new SqlParameter("@foreignKeyValue", foreignKeyValue))
                                            .ToString();

            return displayValue ?? foreignKeyValue; // Return the display value, or fallback to the original foreign key value
        }
        // Helper method to build SQL command text
        private string BuildCommandText(string columnName, string lookUpTableName, string lookUpPropertyName)
        {
            StringBuilder builder = new StringBuilder();
            builder.Append("SELECT ").Append(columnName).Append(" FROM ")
                   .Append(lookUpTableName).Append(" WHERE ")
                   .Append(lookUpPropertyName).Append(" = @FKID");

            return builder.ToString();
        }


        private long LogEvent(string eventName, int moduleId, int menuId, string eventDetails, int performedBy)
        {
            var eventLog = new EventLog
            {
                EventName = eventName,
                ModuleId = moduleId,
                MenuId = menuId,
                EventDetails = eventDetails,
                EventTimestamp = DateTime.Now,
                PerformedBy = performedBy
            };

            this.Set<EventLog>().Add(eventLog);
            this.SaveChanges();

            return eventLog.Id;
        }

        private async Task<long> LogEventAsync(string eventName, int moduleId,int menuId, string eventDetails, int performedBy)
        {
            var eventLog = new EventLog
            {
                EventName = eventName,
                ModuleId = moduleId,
                MenuId = menuId,
                EventDetails = eventDetails,
                EventTimestamp = DateTime.Now,
                PerformedBy = performedBy
            };

            this.Set<EventLog>().Add(eventLog);
            await this.SaveChangesAsync(); 

            return eventLog.Id;
        }
        private async Task LogErrorAsync(int moduleId,int menuId, string action, string errorMessage, string stackTrace, int username)
        {
            var errorLog = new ErrorLog
            {
                ModuleId=moduleId,
                MenuId = menuId,
                Action = action,
                ErrorMessage = errorMessage,
                StackTrace = stackTrace,
                Username = username,
                LoggedAt = DateTime.Now
            };

            this.Set<ErrorLog>().Add(errorLog);
            await this.SaveChangesAsync(); 

            
        }


        public string CurrentEventName { get; set; }
        public string CurrentEventModule { get; set; }
        public string CurrentEventPage { get; set; }
        public string CurrentEventDetails { get; set; }
        public string CurrentPerformedBy { get; set; }

        // protected override void OnModelCreating(ModelBuilder modelBuilder)
        // {
        //     // ✅ Configure relationships, keys, table mappings, etc. here

        //     modelBuilder.Entity<am_MeasurableElement>()
        //         .HasOne(me => me.standard)          // navigation property
        //         .WithMany()                         // Standard can have many elements
        //         .HasForeignKey(me => me.Standard_Id); // FK column in am_MeasurableElement

        //     base.OnModelCreating(modelBuilder);
        // }

    }

}
