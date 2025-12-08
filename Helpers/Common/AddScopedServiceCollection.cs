using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Helpers.Common.Contracts;
using WebAPI.Models;
using WebAPI.Models.Incident;
using WebAPI.Models.MainMaster;
using WebAPI.Respository.Contracts.AuditModule;
using WebAPI.Repositories.AuditModule;
using WebAPI.Respository;
using WebAPI.Respository.Contracts.Common;
using WebAPI.Respository.Contracts.Incident;
using WebAPI.Respository.Contracts.MainMaster;
using WebAPI.Respository.Implementation.AuditModule;
using WebAPI.Respository.Implementation.Common;
using WebAPI.Respository.Implementation.Incident;
using WebAPI.Respository.Implementation.MainMaster;
using WebAPI.Services.AuditModule; // Add this line at the top// For IAMTemplateRepository interface
using WebAPI.Services.Contracts.AuditModule;
using WebAPI.Services.Contracts.Common;
using WebAPI.Services.Contracts.Incident;
using WebAPI.Services.Contracts.MainMaster;
using WebAPI.Services.Implementation.AuditModule;
using WebAPI.Services.Implementation.Common; 
using WebAPI.Services.Implementation.Incident;
using WebAPI.Services.Implementation.MainMaster;
using WebAPI.Repository.Implementation.FileModule;
using WebAPI.Repositories.AuditModule;

namespace WebAPI.Helpers.Common
{
    public class AddScopedServiceCollection
    {
        public static void RegisterServices(IServiceCollection services)
        {
            RegisterMainMasterServices(services);
            RegisterMainMasterRepositories(services);
            RegisterIncidentServices(services);
            RegisterIncidentRepositories(services);
            RegisterAuditModuleServices(services);
            RegisterAuditModuleRepositories(services);

            // Add more service registration methods for other parts of our application.
        }
        private static void RegisterMainMasterServices(IServiceCollection services)
        {

            services.AddScoped<LoginService>();
            services.AddScoped<IDepartmentService, DepartmentService>();
            services.AddScoped<ILocationTypeService, LocationTypeService>();
            services.AddScoped<IFacilityService, FacilityService>();
            services.AddScoped<IErrorLogService, ErrorLogService>();
            // services.AddScoped<IAuditLogService, AuditLogService>();
            services.AddScoped<IEventLogService, EventLogService>();
            services.AddScoped<IStaffService, StaffService>();
            services.AddScoped<IApplicationRoleService, ApplicationRoleService>();
            services.AddScoped<IUserAssignmentService, UserAssignmentService>();
            services.AddScoped<ICompanyService, CompanyService>();
            services.AddScoped<LabelAccessService>();
            services.AddScoped<IDesignationService, DesignationService>();
            services.AddScoped<IPageUtilitiesService, PageUtilitiesService>();
            services.AddScoped<IPasswordManagementService, PasswordManagementService>();
            services.AddScoped<IMailCredentialsService, MailCredentialsService>();
            services.AddScoped<INotificationService, NotificationService>();
            services.AddScoped<IMailLogService, MailLogService>();
            services.AddScoped<IAuditLogService, AuditLogService>();
            services.AddScoped<IReportGeneratorService, ReportGeneratorService>();
            services.AddScoped<IFormBuilderDataService, FormBuilderDataService>();
            services.AddScoped<IADConfigurationService, ADConfigurationService>();
            services.AddScoped<IGroupConfigService, GroupConfigService>();
            services.AddScoped<IStaffDemographyService, StaffDemographyService>();
            services.AddScoped<IStaffDemographyVerificationService, StaffDemographyVerificationService>();
            services.AddScoped<IHomePageSettingsService, HomePageSettingsService>();
            services.AddScoped<IDashboardService, DashboardService>();
            services.AddScoped<IV1V2IntegrationService, V1V2IntegrationService>();
        }

        private static void RegisterMainMasterRepositories(IServiceCollection services)
        {
            services.AddScoped<ILoginRepo, LoginRepo>();
            services.AddScoped<IDepartmentRepo, DepartmentRepo>();
            services.AddScoped<ILocationTypeRepo, LocationTypeRepo>();
            services.AddScoped<IFacilityRepo, FacilityRepo>();
            services.AddScoped<IStaffRepo, StaffRepo>();
            services.AddScoped<ILabelAccessRepo, LabelAccessRepo>();
            services.AddScoped<IApplicationRoleRepo, ApplicationRoleRepo>();
            services.AddScoped<IUserAssignmentRepo, UserAssignmentRepo>();
            services.AddScoped<ICompanyRepo, CompanyRepo>();
            services.AddScoped<IDesignationRepo, DesignationRepo>();
            services.AddScoped<IDepartmentGroupRepo, DepartmentGroupRepo>();
            services.AddScoped<IEmploymentTypeRepo, EmploymentTypeRepo>();
            services.AddScoped<IStaffCategoryRepo, StaffCategoryRepo>();
            services.AddScoped<IPhysicianLevelRepo, PhysicianLevelRepo>();
            services.AddScoped<IEmployeeSubTypeRepo, EmployeeSubTypeRepo>();
            services.AddScoped<IModuleListRepo, ModuleListRepo>();
            services.AddScoped<IMenuRepo, MenuRepo>();
            services.AddScoped<IPageUtilitiesRepo, PageUtilitiesRepo>();
            services.AddScoped<ILabelAccessRepo, LabelAccessRepo>();
            services.AddScoped<IPasswordPolicyRepo, PasswordPolicyRepo>();
            services.AddScoped<IChangePasswordLogRepo, ChangePasswordLogRepo>();
            services.AddScoped<IMailCredentialsRepo, MailCredentialsRepo>();
            services.AddScoped<INotificationRepo, NotificationRepo>();
            services.AddScoped<IMailLogRepo, MailLogRepo>();
            services.AddScoped<IAuditLogRepo, AuditLogRepo>();
            services.AddScoped<ISendNotification, SendNotification>();
            services.AddScoped<IStoredProcedureHelper, StoredProcedureHelper>();
            services.AddScoped<IADConfigurationRepo, ADConfigurationRepo>();
            services.AddScoped<IReportGeneratorRepo, ReportGeneratorRepo>();
            services.AddScoped<IFormBuilderDataRepo, FormBuilderDataRepo>();
            services.AddScoped<IADConfigurationRepo, ADConfigurationRepo>();
            services.AddScoped<IDataSyncNotifiedStaffsRepo, DataSyncNotifiedStaffsRepo>();
            services.AddScoped<IClientAttributesRepo, ClientAttributesRepo>();
            services.AddScoped<IAzureADConfigurationRepo, AzureADConfigurationRepo>();
            services.AddScoped<IGroupConfigRepo, GroupConfigRepo>();
            services.AddScoped<IStaffDemographyRepo, StaffDemographyRepo>();
            services.AddScoped<IStaffDemographyVerificationRepo, StaffDemographyVerificationRepo>();

            services.AddScoped<IHomePageSettingsRepo, HomePageSettingsRepo>();
            services.AddScoped<IDashboardRepo, DashboardRepo>();
            services.AddScoped<IV1V2IntegrationRepo, V1V2IntegrationRepo>();
        }

        private static void RegisterIncidentServices(IServiceCollection services)
        {
            services.AddScoped<IReportIncidentService, ReportIncidentService>();
            services.AddScoped<IRiskLevelCalculationService, RiskLevelCalculationService>();
            services.AddScoped<IIncidentSubMasterService, IncidentSubMasterService>();
            services.AddScoped<IIncidentInvestigationService, IncidentInvestigationService>();
            services.AddScoped<IIncidentCategoryService, IncidentCategoryService>();
            services.AddScoped<IIncidentInvestigationApprovalService, IncidentInvestigationApprovalService>();
            services.AddScoped<IIncidentApprovalService, IncidentApprovalService>();
            services.AddScoped<IIncidentOpinionService, IncidentOpinionService>();
            services.AddScoped<ISearchIncidentService, SearchIncidentService>();
            services.AddScoped<IIncidentActionService, IncidentActionService>();
            services.AddScoped<IIncidentRCAService, IncidentRCAService>();
            services.AddScoped<IIncidentClosureService, IncidentClosureService>();
            services.AddScoped<IIncidentDashboardService, IncidentDashboardService>();
            services.AddScoped<IIncidentCustomReportService, IncidentCustomReportService>();
            services.AddScoped<IIncidentCustomDashboardService, IncidentCustomDashboardService>();
        }

        private static void RegisterIncidentRepositories(IServiceCollection services)
        {
            services.AddScoped<IReportIncidentRepo, ReportIncidentRepo>();
            services.AddScoped<IRiskLevelCalculationRepo, RiskLevelCalculationRepo>();
            services.AddScoped<IIncidentSubMasterRepo, IncidentSubMasterRepo>();
            services.AddScoped<IAffectedCategoryRepo, AffectedCategoryRepo>();
            services.AddScoped<IMainCategoryRepo, MainCategoryRepo>();
            services.AddScoped<IIncidentInvestigationRepo, IncidentInvestigationRepo>();
            services.AddScoped<IMainCategoryQuestionsRepo, MainCategoryQuestionsRepo>();
            services.AddScoped<ISubCategoryRepo, SubCategoryRepo>();
            services.AddScoped<ISubCategoryQuestionsRepo, SubCategoryQuestionsRepo>();
            services.AddScoped<IIncidentDetailRepo, IncidentDetailRepo>();
            services.AddScoped<IIncidentDetailQuestionsRepo, IncidentDetailQuestionsRepo>();
            services.AddScoped<IIncidentInvestigationApprovalRepo, IncidentInvestigationApprovalRepo>();
            services.AddScoped<IIncidentApprovalRepo, IncidentApprovalRepo>();
            services.AddScoped<IIncidentOpinionRepo, IncidentOpinionRepo>();
            services.AddScoped<ISearchIncidentRepo, SearchIncidentRepo>();
            services.AddScoped<IIncidentApproval_AdditionalNotifyStaffRepo, IncidentApproval_AdditionalNotifyStaffRepo>();
            services.AddScoped<IIncidentApproval_ReoccurrenceLogRepo, IncidentApproval_ReoccurrenceLogRepo>();
            services.AddScoped<IIncidentInvestigator_RejectedAndReAssignedRepo, IncidentInvestigator_RejectedAndReAssignedRepo>();
            services.AddScoped<IIncidentApproval_ReAssignedOpinionLogRepo, IncidentApproval_ReAssignedOpinionLogRepo>();
            services.AddScoped<IIncidentApproval_RequestedLogRepo, IncidentApproval_RequestedLogRepo>();
            services.AddScoped<IIncident_FormBuilderDataRepo, Incident_FormBuilderDataRepo>();
            services.AddScoped<INotificationCustomMailRecipientRepo, NotificationCustomMailRecipientRepo>();
            services.AddScoped<IIncidentActionRepo, IncidentActionRepo>();
            services.AddScoped<IIncidentRCARepo, IncidentRCARepo>();
            services.AddScoped<IIncidentRCAQuestionsRepo, IncidentRCAQuestionsRepo>();
            services.AddScoped<IIncidentRCA_DefaultContentRepo, IncidentRCA_DefaultContentRepo>();
            services.AddScoped<IIncidentRCAQuestionsRepo, IncidentRCAQuestionsRepo>();
            services.AddScoped<IIncidentRCA_QARepo, IncidentRCA_QARepo>();
            services.AddScoped<IIncidentRCA_EventSequenceRepo, IncidentRCA_EventSequenceRepo>();
            services.AddScoped<IIncidentRCA_ActionsRepo, IncidentRCA_ActionsRepo>();
            services.AddScoped<IIncidentRCA_AttachmentRepo, IncidentRCA_AttachmentRepo>();
            services.AddScoped<IIncidentClosureRepo, IncidentClosureRepo>();
            services.AddScoped<IIncidentClosure_FormBuilderDataRepo, IncidentClosure_FormBuilderDataRepo>();
            services.AddScoped<IIncidentClosure_ContributingFactorRepo, IncidentClosure_ContributingFactorRepo>();
            services.AddScoped<IIncidentClosure_NegligenceStaffRepo, IncidentClosure_NegligenceStaffRepo>();
            services.AddScoped<IIncidentClosure_ReoccurrenceLogRepo, IncidentClosure_ReoccurrenceLogRepo>();
            services.AddScoped<IIncidentClosure_ActionsRepo, IncidentClosure_ActionsRepo>();
            services.AddScoped<IIncidentClosure_AttachmentRepo, IncidentClosure_AttachmentRepo>();
            services.AddScoped<IIncidentClosure_IncidentRiskLevelRepo, IncidentClosure_IncidentRiskLevelRepo>();
            services.AddScoped<IIncidentDashboardRepo, IncidentDashboardRepo>();
            services.AddScoped<IIncidentCustomReportRepo, IncidentCustomReportRepo>();
            services.AddScoped<IIncidentCustomDashboardRepo, IncidentCustomDashboardRepo>();
        }

        private static void RegisterAuditModuleServices(IServiceCollection services)
        {
            services.AddScoped<ITemplateService, TemplateService>();
            services.AddScoped<IChapterService, ChapterService>();
            services.AddScoped<IStandardService, StandardService>();
            services.AddScoped<IErrorLogService, ErrorLogService>();
           // services.AddScoped<IAMSeedDataService, AMSeedDataService>();
            services.AddScoped<IMeasurableElementService  , MeasurableElementService  >();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<ICalendarService, CalendarService>();
            // Add these services
            services.AddScoped<IAuditScheduleService,AuditScheduleService>();
            services.AddScoped<IQuestionService, QuestionService>();
            
            services.AddScoped<IComplianceService, ComplianceService>();
            services.AddScoped<ISectionService,SectionService>();
            services.AddScoped<IMetricService, MetricService>();
            services.AddScoped<IAttachmentService,AttachmentService >();
            services.AddScoped<IAnswerAttachmentService, AnswerAttachmentService>();
            services.AddScoped<IReassignChapterService, ReassignChapterService>();
            // services.AddScoped<IAuditService, AuditService>();
            // services.AddScoped<IAuditAnswerService, AuditAnswerService>();
            services.AddScoped<IFileService, FileService>();
            services.AddScoped<IRequirementService, RequirementService>();
            services.AddScoped<IAuditExecutionService, AuditExecutionService>();

services.AddScoped<ICalendarService, CalendarService>();
            // Add other service registrations here
        }

        private static void RegisterAuditModuleRepositories(IServiceCollection services)
        {
            services.AddScoped<WebAPI.Repositories.AuditModule.IAMTemplateRepository,
                              WebAPI.Repositories.AuditModule.AMTemplateRepository>();
            services.AddScoped<IAMChapterRepository, AMChapterRepository>();
            services.AddScoped<IAMStandardRepository, AMStandardRepository>();
            services.AddScoped<IMeasurableElementRepository, MeasurableElementRepository>();
            services.AddScoped<ICategoryRepo, CategoryRepo>();

            services.AddScoped<IAMQuestionRepository, AMQuestionRepository>();
            services.AddScoped<IAMComplianceRepository, AMComplianceRepository>();

            services.AddScoped<IAMMetricRepository, AMMetricRepository>();
            services.AddScoped<IAuditScheduleRepository, AuditScheduleRepository>();
            services.AddScoped<IAMSectionRepository, AMSectionRepository>();
             services.AddScoped<IAttachmentRepository,AttachmentRepository>();
           
            services.AddScoped<IAnswerAttachmentRepository, AnswerAttachmentRepository>();
            services.AddScoped<IAMReassignChapterRepository, AMReassignChapterRepository>();
            // services.AddScoped<IAMAuditRepository, AMAuditRepository>();
            // services.AddScoped<IAuditAnswerRepository, AuditAnswerRepository>();


            
        
             services.AddScoped<IAMAuditExecutionRepository, AMAuditExecutionRepository>();
            services.AddScoped<IFileRepository, FileRepository>();
            services.AddScoped<IRequirementRepository, RequirementRepository>();
            
        }


    }
}



