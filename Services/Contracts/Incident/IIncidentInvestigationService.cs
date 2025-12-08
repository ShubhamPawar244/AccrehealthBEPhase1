using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIResult = WebAPI.Models.Common.Result;
using WebAPI.Models.Incident;
using WebAPI.Services.Implementation.MainMaster;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Models.MainMaster;
using Microsoft.AspNetCore.Http;
namespace WebAPI.Services.Contracts.Incident
{
    public interface IIncidentInvestigationService
    {
        Task<APIResult> PageLoadData(int ModuleId, int MenuId, long LoginUserId, int HeaderFacilityId);
        Task<APIResult> GetIncidentInvestigationPending(IncidentInvestigationListParams incidentInvestigationListParams);
        Task<APIResult> GetIncidentInvestigationCompleted(IncidentInvestigationListParams incidentInvestigationListParams);

        Task<APIResult> GetIncidentInvestigationRejected(IncidentInvestigationListParams incidentInvestigationListParams);
        Task<APIResult> DownloadDataInvestigationPending(IncidentInvestigationListParams incidentInvestigationListParams, string DownloadType);

        Task<APIResult> DownloadDataInvestigationComplete(IncidentInvestigationListParams incidentInvestigationListParams, string DownloadType);

        Task<APIResult> DownloadDataInvestigationReject(IncidentInvestigationListParams incidentInvestigationListParams, string DownloadType);

        Task<APIResult> GetIncidentInvestigationPendingById(long IncidentId, long LoginUserId, int ModuleId, int MenuId,bool IsDeletedIncident);

        Task<APIResult> GetIncidentInvestigationDetailsPendingById(long IncidentId, long LoginUserId, int ModuleId, int MenuId, bool IsDeletedIncident);

        Task<APIResult> GetIncidentInvestigationDetailsCompletedById(long IncidentId, long LoginUserId, int ModuleId, int MenuId, bool IsDeletedIncident);

        Task<APIResult> GetIncidentInvestigationDetailsRejectedById(long IncidentId, long LoginUserId, int ModuleId, int MenuId,bool IsDeletedIncident);

        Task<APIResult> GetIncidentApprovalPendingById(long IncidentId, long LoginUserId, int ModuleId, int MenuId,bool IsDeletedIncident);

        Task<APIResult> GetIncidentApprovalCompletedById(long IncidentId, long LoginUserId, int ModuleId, int MenuId,bool IsDeletedIncident);

        Task<APIResult> GetIncidentApprovalRejectedById(long IncidentId, long LoginUserId, int ModuleId, int MenuId, bool IsDeletedIncident);

        Task<APIResult> GetIncidentInvestigationRejectionById(long IncidentId, long LoginUserId, int ModuleId, int MenuId,bool IsDeletedIncident);

        Task<APIResult> UpdateIncidentInvestigation(InvestigationUpdate investigationUpdate, List<IFormFile> attachments);

        Task<APIResult> CreateRequestOpinion(IncidentOpinion incidentopinion);
        Task<APIResult> GetOpinionInvestigationById(long IncidentId, long LoginUserId, int ModuleId, int MenuId, bool IsDeletedIncident);

        Task<APIResult> CreateReassignOpinion(ReassignSave reassignSave);

        Task<APIResult> CreateInvestigationEvent(InvestigationEventSequence investigationEventSequence);

        Task<APIResult> DeleteInvestigationEvent(int EventSequenceId, long LoginUserId, int MenuId);
        Task<APIResult> GetAllEventSequence(EventSequenceListParams eventSequenceListParams);

        Task<APIResult> GetAllEventSequenceOrderBy(EventSequenceListParams eventSequenceListParams);

        Task<APIResult> GetEventSequenceById(int IncidentId, long LoginUserId, int ModuleId, int MenuId, bool IsDeletedIncident);

        Task<APIResult> UpdateRejectInvestigation(IncidentInvestigationMaster incidentInvestigationMaster);

        Task<APIResult> CreateIncidentInvestigation(InvestigationUpdate investigationUpdate, List<IFormFile> attachments);

        Task<APIResult> GetMainCategoryFormBuilderById(MainCategoryQuestionsParams mainCategoryQuestionsParams);

        Task<APIResult> GetSubCategoryFormBuilderById(SubCategoryQuestionsParams subCategoryQuestionsParams);

        Task<APIResult> GetIncidentDetailFormBuilderById(IncidentDetailQuestionsParams incidentDetailQuestionsParams);
    }
}
