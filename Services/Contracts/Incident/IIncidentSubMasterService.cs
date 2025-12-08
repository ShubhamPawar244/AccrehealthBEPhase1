using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.Incident;
using WebAPI.Models.MainMaster;
using APIResult = WebAPI.Models.Common.Result;

namespace WebAPI.Services.Contracts.Incident
{
    public interface IIncidentSubMasterService
    {

        #region Reference Number

        Task<APIResult> PageLoadData(long MenuId, long LoginUserId, int HeaderFacilityId);
        Task<APIResult> GetAllIncidentReferenceNumber(IncidentRefNoParams incidentSubMasterParams);
        Task<APIResult> GetIncidentReferenceNumberById(int IncidentReferenceId, long LoginUserId, int MenuId);
        Task<APIResult> CreateIncidentReferenceNumber(IM_IncidentReferenceNo incidentReferenceNo);
        Task<APIResult> UpdateIncidentReferenceNumber(IM_IncidentReferenceNo incidentReferenceNo);
        Task<APIResult> DeleteIncidentReferenceNumber(int IncidentReferenceId, long LoginUserId, int MenuId);

        #endregion

        #region Incident Type

       // Task<APIResult> PageLoadData(long MenuId, long LoginUserId, int HeaderFacilityId);
        Task<APIResult> GetAllIncidentType(IncidentTypeParams incidentTypeParams);
        Task<APIResult> GetIncidentTypeById(int IncidentTypeId, long LoginUserId, int MenuId);
        Task<APIResult> CreateIncidentType(IncidentType incidentType);
        Task<APIResult> UpdateIncidentType(IncidentType incidentType);
        Task<APIResult> DeleteIncidentType(int IncidentTypeId, long LoginUserId, int MenuId);
        Task<APIResult> ReorderIncidentType(List<IncidentType> incidentTypes);
        Task<APIResult> DownloadData(IncidentTypeParams incidentTypeParams, string DownloadType);
        #endregion

        #region Harm Level
        Task<APIResult> GetAllHarmLevel(HarmLevelParams harmLevelParams);
        Task<APIResult> GetIncidentHarmLevelById(int IncidentHarmLevelId, long LoginUserId, int MenuId);
        Task<APIResult> CreateIncidentHarmLevel(IM_IncidentHarmLevel incidentHarmLevel);
        Task<APIResult> UpdateIncidentHarmLevel(IM_IncidentHarmLevel incidentHarmLevel);
        Task<APIResult> DeleteIncidentHarmLevel(int IncidentHarmLevelId, long LoginUserId, int MenuId);
        Task<APIResult> ReorderIncidentHarmLevel(List<IM_IncidentHarmLevel> incidentHarmLevel);
        Task<APIResult> HarmLevelDownloadData(HarmLevelParams harmLevelParams, string DownloadType);
        #endregion

        #region Medication Harm Level
        Task<APIResult> GetAllMedicationHarmLevel(MedicationHarmLevelParams harmLevelParams);
        Task<APIResult> GetIncidentMedicationHarmLevelById(int IncidentMedicationHarmId, long LoginUserId, int MenuId);
        Task<APIResult> CreateIncidentMedicationHarmLevel(IM_IncidentMedicationHarmLevel incidentMedicationHarmLevel);
        Task<APIResult> UpdateIncidentMedicationHarmLevel(IM_IncidentMedicationHarmLevel incidentMedicationHarmLevel);
        Task<APIResult> DeleteIncidentMedicationHarmLevel(int IncidentMedicationHarmId, long LoginUserId, int MenuId);
        Task<APIResult> ReorderIncidentMedicationHarmLevel(List<IM_IncidentMedicationHarmLevel> incidentMedicationHarmLevels);
        Task<APIResult> MedicationHarmlevelDownloadData(MedicationHarmLevelParams medicationHarmLevelParams, string DownloadType);
        #endregion

        #region Contributing Main Factor
        Task<APIResult> GetAllContributingMainFactor(MainFactorParams mainFactorParams);
        Task<APIResult> GetAllMainFactor(MainFactorParams mainFactorParams);
        Task<APIResult> GetContributingMainFactorById(int MainFactorId, long LoginUserId, int MenuId);
        Task<APIResult> CreateContributingMainFactor(IM_ContributingFactor contributingFactor);
        Task<APIResult> UpdateContributingMainFactor(IM_ContributingFactor contributingFactor);
        Task<APIResult> DeleteContributingMainFactor(int MainFactorId, long LoginUserId, int MenuId);
        //Task<APIResult> ReorderMainFactor(List<IM_ContributingFactor> contributingFactor);
        Task<APIResult> MainFactorDownloadData(MainFactorParams mainFactorParams, string DownloadType);
        Task<APIResult> ReorderContributingMainFactor(List<IM_ContributingFactor> contributingFactors);
        #endregion

        #region Contributing Sub Factor
        Task<APIResult> GetAllContributingSubFactor(SubFactorParams subFactorParams);
        Task<APIResult> GetContributingSubFactorById(int SubFactorId, long LoginUserId, int MenuId);
        Task<APIResult> CreateContributingSubFactor(IM_ContributingSubFactor contributingSubFactor);
        Task<APIResult> UpdateContributingSubFactor(IM_ContributingSubFactor contributingSubFactor);
        Task<APIResult> DeleteContributingSubFactor(int SubFactorId, long LoginUserId, int MenuId);
        Task<APIResult> ReorderContributingSubFactor(List<IM_ContributingSubFactor> contributingSubFactor);
        Task<APIResult> SubFactorDownloadData(SubFactorParams subFactorParams, string DownloadType);
        #endregion

        #region Level of Staff Negligence
        Task<APIResult> GetAllStaffNegligence(StaffNegligenceParams staffNegligenceParams);
        Task<APIResult> GetStaffNegligenceById(int StaffNegligenceId, long LoginUserId, int MenuId);
        Task<APIResult> CreateStaffNegligence(StaffNegligence staffNegligence);
        Task<APIResult> UpdateStaffNegligence(StaffNegligence staffNegligence);
        Task<APIResult> DeleteStaffNegligence(int StaffNegligenceId, long LoginUserId, int MenuId);
        Task<APIResult> ReorderStaffNegligence(List<StaffNegligence> staffNegligences);
        Task<APIResult> StaffNegligenceDownloadData(StaffNegligenceParams staffNegligenceParams, string DownloadType);
        #endregion

        #region Report To External Body
        Task<APIResult> GetAllReportToExternalBody(ReportToExternalBodyParams reportToExternalBodyParams);
        Task<APIResult> GetReportToExternalBodyById(int ExternalBodyId, long LoginUserId, int MenuId);
        Task<APIResult> CreateReportToExternalBody(ReportToExternalBody reportToExternalBody);
        Task<APIResult> UpdateReportToExternalBody(ReportToExternalBody reportToExternalBody);
        Task<APIResult> DeleteReportToExternalBody(int ExternalBodyId, long LoginUserId, int MenuId);
        Task<APIResult> ReorderReportToExternalBody(List<ReportToExternalBody> reportToExternalBody);
        // Task<APIResult> StaffNegligenceDownloadData(StaffNegligenceParams staffNegligenceParams, string DownloadType);
        #endregion

        #region Common Setup
        Task<APIResult> GetCommonSetupSubMaster(CommonSetupParams commonSetupParams);
         Task<APIResult> SubmitCommonSetupSubMaster(CommonSetupSubMaster commonSetupSubMaster);
        #endregion

        #region JAWDA Incident Level
        Task<APIResult> GetAllJAWDAIncidentLevel(JAWDAParams jAWDAParams);
        Task<APIResult> GetJAWDAIncidentLevelById(int JAWDALevelId, long LoginUserId, int MenuId);
        Task<APIResult> CreateJAWDAIncidentLevel(JAWDAIncidentLevel jAWDAIncidentLevel);
        Task<APIResult> UpdateJAWDAIncidentLevel(JAWDAIncidentLevel jAWDAIncidentLevel);
        Task<APIResult> DeleteJAWDAIncidentLevel(int JAWDALevelId, long LoginUserId, int MenuId);
        Task<APIResult> ReorderJAWDAIncidentLevel(List<JAWDAIncidentLevel> jAWDAIncidentLevel);
        #endregion

        #region Clinical Non Clinical
        Task<APIResult> GetClinicalNonClinicalDefinition(CNCParams cNCParams);
        Task<APIResult> SubmitClinicalNonClinicalDefinition(IM_ClinicalNonClinicalDefinition clinicalNonClinicalDefinition);
        #endregion

        #region Report Customize
        Task<APIResult> GetReportCustomize(CommonValuesParams commonValuesParams);
        Task<Result> SubmitReportCustomize(string listGroupKey, List<CommonListOfValues> commonListOfValues);
        #endregion

        Task<APIResult> GetAllSentinelEvent(SentinelEventParams sentinelEventParams);

        #region Incident RCA Questions
        Task<APIResult> GetAllIncidentRCAQuestions(IncidentRCAQuestionsParams incidentRCAQuestionsParams);
        Task<APIResult> GetIncidentRCAQuestionById(int RCAQuestionstId, long LoginUserId, int MenuId);
        Task<APIResult> CreateIncidentRCAQuestion(IncidentRCAQuestions incidentRCAQuestions);
        Task<APIResult> UpdateIncidentRCAQuestion(IncidentRCAQuestions incidentRCAQuestions);
        Task<APIResult> DeleteIncidentRCAQuestion(int RCAQuestionstId, long LoginUserId, int MenuId);
        Task<APIResult> ReorderIncidentRCAQuestion(List<IncidentRCAQuestions> incidentRCAQuestions);
        #endregion

        #region incident Search data access
        Task<Result> SubmitIncidentSearchDataAccess(List<IncidentSearchDataAccess> incidentSearchDataAccesses);
        #endregion
         #region incident Closure TAT
        Task<Result> SubmitIncidentClosureTAT(List<IncidentClosureTAT> incidentClosureTAT);
        #endregion

    }
}
