using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.Incident;
using WebAPI.Models.MainMaster;
using WebAPI.Services.Implementation.Incident;
using static WebAPI.Models.Incident.IncidentInvestigationApproval;
namespace WebAPI.Respository.Contracts.Incident
{
    public interface IIncidentInvestigationRepo
    {
        Task<object> PageLoadData(int ModuleId, int MenuId, long LoginUserId, int HeaderFacilityId);
        Task<PaginatedResponse<IncidentInvestigationMasterPending>> GetIncidentInvestigation(IncidentInvestigationListParams incidentInvestigationListParams);
        Task<PaginatedResponse<IncidentInvestigationMasterComplete>> GetIncidentInvestigationcomplete(IncidentInvestigationListParams incidentInvestigationListParams);
        Task<PaginatedResponse<IncidentInvestigationMasterReject>> GetIncidentInvestigationreject(IncidentInvestigationListParams incidentInvestigationListParams);

        public Task<List<object>> DownloadDataInvestigationPending(IncidentInvestigationListParams incidentInvestigationListParams);

        public Task<List<object>> DownloadDataInvestigationComplete(IncidentInvestigationListParams incidentInvestigationListParams);

        public Task<List<object>> DownloadFullPageRecords(IncidentInvestigationListParams incidentInvestigationListParams);

        public Task<List<object>> DownloadDataInvestigationReject(IncidentInvestigationListParams incidentInvestigationListParams);

        public Task<IncidentDetailView> GetIncidentDetailspendingById(long IncidentId, long LoginUserId, int ModuleId, int MenuId,bool IsDeletedIncident);

        public Task<IncidentDetailView> GetIncidentInvestigationcompletedById(long IncidentId, long LoginUserId, int ModuleId, int MenuId, bool IsDeletedIncident);

        public Task<IncidentDetailView> GetIncidentInvestigationrejectedById(long IncidentId, long LoginUserId, int ModuleId, int MenuId,bool IsDeletedIncident);

        public Task<IncidentApprovalView> GetIncidentApprovalById(long IncidentId, long LoginUserId, int ModuleId, int MenuId, bool IsDeletedIncident);
        public Task<IncidentApprovalView> GetIncidentApprovalCompletedById(long IncidentId, long LoginUserId, int ModuleId, int MenuId, bool IsDeletedIncident);

        public Task<IncidentApprovalView> GetIncidentApprovalrejectedById(long IncidentId, long LoginUserId, int ModuleId, int MenuId, bool IsDeletedIncident);

        public Task<IncidentInvestigationMasterView> GetIncidentInvestigationpendingById(long IncidentId, long LoginUserId, int ModuleId, int MenuId,bool IsDeletedIncident);

        Task<object> SaveAttachmentsAsync(List<InvestigationAttachment> investigationAttachments, long LoginUserId, int ModuleId, int MenuId);
        public Task<IncidentInvestigationMaster> UpdateIncidentInvestigation(InvestigationUpdate investigationUpdate);

        public Task<IncidentOpinion> CreateRequestOpinion(IncidentOpinion incidentopinion);

        public Task<List<InvestigationReAssigned>> CreateReAssigntOpinion(ReassignSave reassignSave);
        public Task<InvestigationReAssigned> GetOpinionInvestigationById(long IncidentId, long LoginUserId, int ModuleId, int MenuId, bool IsDeletedIncident);

        public Task<List<RejectionData>> GetincidentInvestigationRejectionHistoryById(long IncidentId, long LoginUserId, int ModuleId, int MenuId, bool IsDeletedIncident);

        public Task<InvestigationEventSequence> CreateInvestigationEvent(InvestigationEventSequence investigationEventSequence);

        public Task<InvestigationEventSequence> DeleteInvestigationEvent(int EventSequenceId, long LoginUserId, int moduleId, int menuId);

        Task<PaginatedResponse<object>> GetAllEventSequence(EventSequenceListParams eventSequenceListParams);

        Task<PaginatedResponse<object>> GetAllEventSequenceOrderBy(EventSequenceListParams eventSequenceListParams);

        public Task<object> GetEventSequencebyID(int IncidentId, long LoginUserId, int moduleId, int menuId, bool IsDeletedIncident);

        public Task<IncidentInvestigationMaster> UpdateRejectInvestigation(IncidentInvestigationMaster incidentInvestigationMaster);

        public Task<IncidentInvestigationMaster> CreateIncidentInvestigation(InvestigationUpdate investigationUpdate);
        public Task<List<AssignedInvestigatorList>> GetInvestigationHistory(long IncidentApprovalId, long LoginUserId, int ModuleId, int MenuId);
    }
}
