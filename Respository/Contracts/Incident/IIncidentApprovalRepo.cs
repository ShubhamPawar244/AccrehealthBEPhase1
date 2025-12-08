using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.Incident;

namespace WebAPI.Respository.Contracts.Incident
{
    public interface IIncidentApprovalRepo
    {
        #region Listing
        public Task<object> IncidentApprovalPageLoadData(int ModuleId, int MenuId, long LoginUserId, long HeaderFacilityId);
        public Task<PaginatedResponse<IncidentApprovalList>> GetApprovalPending(IncidentApprovalListParams incidentApprovalListParams);
        public Task<PaginatedResponse<IncidentApprovalList>> GetApprovalCompleted(IncidentApprovalListParams incidentApprovalListParams);
        public Task<PaginatedResponse<IncidentApprovalList>> GetApprovalRejected(IncidentApprovalListParams incidentApprovalListParams);
        public Task<List<IncidentApprovalPendingDownload>> DownloadDataIncidentApprovalPending(IncidentApprovalListParams incidentApprovalListParams);
        public Task<List<IncidentApprovalCompletedDownload>> DownloadDataIncidentApprovalCompleted(IncidentApprovalListParams incidentApprovalListParams);
        public Task<List<IncidentApprovalRejectedDownload>> DownloadDataIncidentApprovalRejected(IncidentApprovalListParams incidentApprovalListParams);
        #endregion

        #region Detail
        public Task<IncidentApprovalEntry> GetIncidentApprovalEntryData(long IncidentId, int ModuleId, int MenuId, long LoginUserId);
        public Task<PaginatedResponse<IncidentCategoryList>> GetIncidentCategoryList(IncidentCategoryParams incidentCategoryParams);
        #endregion

        #region Merge Incident
        public Task<IncidentApproval> MergeIncidentData(MergeIncidentSave mergeIncidentSave);
        #endregion

        #region Request More Information
        public Task<IncidentApproval> RequestMoreInformationIncident(RequestIncidentSave requestIncidentSave);
        #endregion

        #region Skip Investigation
        public Task<IncidentApproval> SkipInvestigation(SkipIncidentSave skipIncidentSave);
        #endregion

        #region Opinions
        public Task<List<IncidentOpinion>> CreateRequestOpinion(OpinionRequestSave opinionRequestSave);
        public Task<List<IncidentOpinion>> ReassignOpinions(ReassignOpinionSave reassignOpinionSave);
        #endregion

        #region Investigators
        public Task<List<IncidentApprovalInvestigators>> AssignInvestigator(AssignInvestigatorSave assignInvestigatorSave);
        public Task<List<IncidentApprovalInvestigators>> AdditionalInvestigators(AdditionalInvestigatorSave additionalInvestigatorSave);
        public Task<List<IncidentApprovalInvestigators>> ReassignInvestigators(ReassignInvestigatorSave reassignInvestigatorSave);
        public Task<List<IncidentApprovalInvestigators>> DeleteInvestigators(DeleteInvestigatorSave deleteInvestigatorSave);
        #endregion

        #region Approval Reject
        public Task<IncidentApproval> IncidentApprovalRejection(ApprovalRejectSave approvalRejectSave);
        #endregion

        #region Fill RCA
        public Task<IncidentApproval> FillRCA(FillRCASave fillRCASave);
        #endregion

        #region View
        public Task<IncidentApprovalAccordion> GetIncidentApprovalViewData(long IncidentId, int ModuleId, int MenuId, long LoginUserId);
        #endregion
    }
}
