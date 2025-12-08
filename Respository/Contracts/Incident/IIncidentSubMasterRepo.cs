using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.Incident;
using WebAPI.Models.MainMaster;

namespace WebAPI.Respository.Contracts.Incident
{
    public interface IIncidentSubMasterRepo
    {
        #region Reference Number
        public Task<object> PageLoadData(long LoginUserId, int ModuleId, int MenuId, int HeaderFacilityId);
        Task<PaginatedResponse<IM_IncidentReferenceNo>> GetAllIncidentReferenceNumber(IncidentRefNoParams incidentSubMasterParams);
        public Task<object> GetIncidentReferenceNumberById(int IncidentReferenceId, long LoginUserId, int moduleId, int menuId);
        public Task<List<IM_IncidentReferenceNo>> CreateIncidentReferenceNumber(IM_IncidentReferenceNo incidentReferenceNo);
        public Task<IM_IncidentReferenceNo> UpdateIncidentReferenceNumber(IM_IncidentReferenceNo incidentReferenceNo);
        public Task<IM_IncidentReferenceNo> DeleteIncidentReferenceNumber(int IncidentReferenceId, long LoginUserId, int moduleId, int MenuId);

        #endregion
        #region Incident Type
       // public Task<object> PageLoadData(long LoginUserId, int ModuleId, int MenuId, int HeaderFacilityId);
        Task<PaginatedResponse<IncidentType>> GetAllIncidentType(IncidentTypeParams incidentTypeParams);
        public Task<object> GetIncidentTypeById(int IncidentTypeId, long LoginUserId, int moduleId, int menuId);
        public Task<List<IncidentType>> CreateIncidentType(IncidentType incidentType);
        public Task<IncidentType> UpdateIncidentType(IncidentType incidentType);
        public Task<IncidentType> DeleteIncidentType(int IncidentTypeId, long LoginUserId, int moduleId, int MenuId);
        public Task<List<IncidentType>> ReorderIncidentType(List<IncidentType> incidentTypes);
        public Task<List<object>> DownloadData(IncidentTypeParams incidentTypeParams);
        #endregion
        #region Harm Level
        // public Task<object> PageLoadData(long LoginUserId, int ModuleId, int MenuId, int HeaderFacilityId);
        Task<PaginatedResponse<IM_IncidentHarmLevel>> GetAllHarmLevel(HarmLevelParams harmLevelParams);
        public Task<object> GetIncidentHarmLevelById(int IncidentHarmLevelId, long LoginUserId, int moduleId, int menuId);
        public Task<List<IM_IncidentHarmLevel>> CreateIncidentHarmLevel(IM_IncidentHarmLevel incidentHarmLevel);
        public Task<IM_IncidentHarmLevel> UpdateIncidentHarmLevel(IM_IncidentHarmLevel incidentHarmLevel);
        public Task<IM_IncidentHarmLevel> DeleteIncidentHarmLevel(int IncidentHarmLevelId, long LoginUserId, int moduleId, int MenuId);
        public Task<List<IM_IncidentHarmLevel>> ReorderIncidentHarmLevel(List<IM_IncidentHarmLevel> incidentHarmLevel);
        public Task<List<object>> HarmLevelDownloadData(HarmLevelParams harmLevelParams);
        #endregion

        #region Medication Harm Level
        // public Task<object> PageLoadData(long LoginUserId, int ModuleId, int MenuId, int HeaderFacilityId);
        Task<PaginatedResponse<IM_IncidentMedicationHarmLevel>> GetAllMedicationHarmLevel(MedicationHarmLevelParams harmLevelParams);
        public Task<object> GetIncidentMedicationHarmLevelById(int IncidentMedicationHarmId, long LoginUserId, int moduleId, int menuId);
        public Task<List<IM_IncidentMedicationHarmLevel>> CreateIncidentMedicationHarmLevel(IM_IncidentMedicationHarmLevel incidentMedicationHarmLevel);
        public Task<IM_IncidentMedicationHarmLevel> UpdateIncidentMedicationHarmLevel(IM_IncidentMedicationHarmLevel incidentMedicationHarmLevel);
        public Task<IM_IncidentMedicationHarmLevel> DeleteIncidentMedicationHarmLevel(int IncidentMedicationHarmId, long LoginUserId, int moduleId, int MenuId);
        public Task<List<IM_IncidentMedicationHarmLevel>> ReorderIncidentMedicationHarmLevel(List<IM_IncidentMedicationHarmLevel> incidentMedicationHarmLevels);
        public Task<List<object>> MedicationHarmlevelDownloadData(MedicationHarmLevelParams medicationHarmLevelParams);
        #endregion

        #region Contributing Main Factor
        // public Task<object> PageLoadData(long LoginUserId, int ModuleId, int MenuId, int HeaderFacilityId);
        Task<PaginatedResponse<IM_ContributingFactor>> GetAllContributingMainFactor(MainFactorParams mainFactorParams);
        Task<PaginatedResponse<IM_ContributingFactor>> GetAllMainFactor(MainFactorParams mainFactorParams);
        public Task<object> GetContributingMainFactorById(int MainFactorId, long LoginUserId, int moduleId, int menuId);
        public Task<List<IM_ContributingFactor>> CreateContributingMainFactor(IM_ContributingFactor contributingFactor);
        public Task<IM_ContributingFactor> UpdateContributingMainFactor(IM_ContributingFactor contributingFactor);
        public Task<IM_ContributingFactor> DeleteContributingMainFactor(int MainFactorId, long LoginUserId, int moduleId, int MenuId);
        public Task<List<IM_ContributingFactor>> ReorderContributingMainFactor(List<IM_ContributingFactor> contributingFactors);
        public Task<List<object>> MainFactorDownloadData(MainFactorParams mainFactorParams);
        #endregion

        #region Contributing Sub Factor
        // public Task<object> PageLoadData(long LoginUserId, int ModuleId, int MenuId, int HeaderFacilityId);
        Task<PaginatedResponse<IM_ContributingSubFactor>> GetAllContributingSubFactor(SubFactorParams subFactorParams);
        public Task<object> GetContributingSubFactorById(int SubFactorId, long LoginUserId, int moduleId, int menuId);
        public Task<List<IM_ContributingSubFactor>> CreateContributingSubFactor(IM_ContributingSubFactor contributingFactor);
        public Task<IM_ContributingSubFactor> UpdateContributingSubFactor(IM_ContributingSubFactor contributingFactor);
        public Task<IM_ContributingSubFactor> DeleteContributingSubFactor(int SubFactorId, long LoginUserId, int moduleId, int MenuId);
        public Task<List<IM_ContributingSubFactor>> ReorderContributingSubFactor(List<IM_ContributingSubFactor> contributingSubFactors);
        public Task<List<object>> SubFactorDownloadData(SubFactorParams subFactorParams);
        #endregion

        #region Staff Negligence Level
        // public Task<object> PageLoadData(long LoginUserId, int ModuleId, int MenuId, int HeaderFacilityId);
        Task<PaginatedResponse<StaffNegligence>> GetAllStaffNegligence(StaffNegligenceParams staffNegligenceParams);
        public Task<object> GetStaffNegligenceById(int StaffNegligenceId, long LoginUserId, int moduleId, int menuId);
        public Task<List<StaffNegligence>> CreateStaffNegligence(StaffNegligence staffNegligence);
        public Task<StaffNegligence> UpdateStaffNegligence(StaffNegligence staffNegligence);
        public Task<StaffNegligence> DeleteStaffNegligence(int StaffNegligenceId, long LoginUserId, int moduleId, int MenuId);
        public Task<List<StaffNegligence>> ReorderStaffNegligence(List<StaffNegligence> staffNegligences);
        public Task<List<object>> StaffNegligenceDownloadData(StaffNegligenceParams staffNegligenceParams);
        #endregion

        #region Report To External Body
        // public Task<object> PageLoadData(long LoginUserId, int ModuleId, int MenuId, int HeaderFacilityId);
        Task<PaginatedResponse<ReportToExternalBody>> GetAllReportToExternalBody(ReportToExternalBodyParams reportToExternalBodyParams);
        public Task<object> GetReportToExternalBodyById(int ExternalBodyId, long LoginUserId, int moduleId, int menuId);
        public Task<List<ReportToExternalBody>> CreateReportToExternalBody(ReportToExternalBody reportToExternalBody);
        public Task<ReportToExternalBody> UpdateReportToExternalBody(ReportToExternalBody reportToExternalBody);
        public Task<ReportToExternalBody> DeleteReportToExternalBody(int ExternalBodyId, long LoginUserId, int moduleId, int MenuId);
        public Task<List<ReportToExternalBody>> ReorderReportToExternalBody(List<ReportToExternalBody> reportToExternalBody);
        // public Task<List<object>> StaffNegligenceDownloadData(StaffNegligenceParams staffNegligenceParams);
        #endregion

        #region Common Setup Sub master
        Task<PaginatedResponse<CommonSetupSubMaster>> GetCommonSetupSubMaster(CommonSetupParams commonSetupParams);
        public Task<CommonSetupSubMaster> SubmitCommonSetupSubMaster(CommonSetupSubMaster commonSetupSubMaster);
        #endregion

        #region JAWDA Incident Level
        Task<PaginatedResponse<JAWDAIncidentLevel>> GetAllJAWDAIncidentLevel(JAWDAParams jAWDAParams);
        public Task<object> GetJAWDAIncidentLevelById(int JAWDALevelId, long LoginUserId, int moduleId, int menuId);
        public Task<List<JAWDAIncidentLevel>> CreateJAWDAIncidentLevel(JAWDAIncidentLevel jAWDAIncidentLevel);
        public Task<JAWDAIncidentLevel> UpdateJAWDAIncidentLevel(JAWDAIncidentLevel jAWDAIncidentLevel);
        public Task<JAWDAIncidentLevel> DeleteJAWDAIncidentLevel(int JAWDALevelId, long LoginUserId, int moduleId, int MenuId);
        public Task<List<JAWDAIncidentLevel>> ReorderJAWDAIncidentLevel(List<JAWDAIncidentLevel> jAWDAIncidentLevel);

        #endregion

        #region Clinical and non clinical
        Task<PaginatedResponse<IM_ClinicalNonClinicalDefinition>> GetClinicalNonClinicalDefinition(CNCParams cNCParams);
        public Task<IM_ClinicalNonClinicalDefinition> SubmitClinicalNonClinicalDefinition(IM_ClinicalNonClinicalDefinition clinicalNonClinicalDefinition);
        #endregion

        #region Report Customize   
        Task<PaginatedResponse<CommonListOfValues>> GetReportCustomize(CommonValuesParams commonValuesParams);
        Task<List<CommonListOfValues>> SubmitReportCustomize(string listGroupKey, List<CommonListOfValues> updatedValues, int loginUserId, int moduleId, int menuId);

        #endregion

        #region Detail Definition
        public Task<List<PopupData>> GetIncidentTypeDefinition(long LoginUserId, int moduleId, int menuId, long FacilityId);
        public Task<List<PopupData>> GetHarmLevelDefinition(long LoginUserId, int moduleId, int menuId, long FacilityId);
        public Task<List<SentinelDefinition>> GetSentinelDefinition(long LoginUserId, int moduleId, int menuId, long FacilityId);
        public Task<List<PopupData>> GetClinicalDefinition(long LoginUserId, int moduleId, int menuId, long FacilityId);
        #endregion

        Task<PaginatedResponse<SentinelEvent>> GetAllSentinelEvent(SentinelEventParams sentinelEventParams);

        #region Incident RCA Questions
        Task<PaginatedResponse<IncidentRCAQuestions>> GetAllIncidentRCAQuestions(IncidentRCAQuestionsParams incidentRCAQuestionsParams);
        public Task<object> GetIncidentRCAQuestionById(int RCAQuestionstId, long LoginUserId, int moduleId, int menuId);
        public Task<List<IncidentRCAQuestions>> CreateIncidentRCAQuestion(IncidentRCAQuestions incidentRCAQuestions);
        public Task<IncidentRCAQuestions> UpdateIncidentRCAQuestion(IncidentRCAQuestions incidentRCAQuestions);
        public Task<IncidentRCAQuestions> DeleteIncidentRCAQuestion(int RCAQuestionstId, long LoginUserId, int moduleId, int MenuId);
        public Task<List<IncidentRCAQuestions>> ReorderIncidentRCAQuestion(List<IncidentRCAQuestions> incidentRCAQuestions);
        #endregion

        #region incident Search data access
        Task<List<IncidentSearchDataAccess>> SubmitIncidentSearchDataAccess(List<IncidentSearchDataAccess> incidentSearchDataAccesses, int loginUserId, int moduleId, int menuId);
        #endregion

        #region  incident Closure TAT
        Task<List<IncidentClosureTAT>> SubmitIncidentClosureTAT(List<IncidentClosureTAT> incidentClosureTAT, int loginUserId, int moduleId, int menuId);
        #endregion
    }
}
