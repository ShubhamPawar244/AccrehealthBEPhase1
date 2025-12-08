using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using WebAPI.Models.Incident;
using APIResult = WebAPI.Models.Common.Result;

namespace WebAPI.Services.Contracts.Incident
{
    public interface IIncidentApprovalService
    {
        #region Listing
        Task<APIResult> GetIncidentApprovalPageLoad(int ModuleId, int MenuId, long LoginUserId, long HeaderFacilityId);
        Task<APIResult> GetApprovalPending(IncidentApprovalListParams incidentApprovalListParams);
        Task<APIResult> GetApprovalCompleted(IncidentApprovalListParams incidentApprovalListParams);
        Task<APIResult> GetApprovalRejected(IncidentApprovalListParams incidentApprovalListParams);
        Task<APIResult> DownloadDataIncidentApprovalPending(IncidentApprovalListParams incidentApprovalListParams, string downloadType = "Excel");
        Task<APIResult> DownloadDataIncidentApprovalCompleted(IncidentApprovalListParams incidentApprovalListParams, string downloadType = "Excel");
        Task<APIResult> DownloadDataIncidentApprovalRejected(IncidentApprovalListParams incidentApprovalListParams, string downloadType = "Excel");
        #endregion

        #region Detail
        Task<APIResult> GetIncidentById(long IncidentId, long LoginUserId, int ModuleId, int MenuId);
        Task<APIResult> GetIncidentApprovalEntryData(long IncidentId, long LoginUserId, int ModuleId, int MenuId);
        Task<APIResult> GetIncidentCategoryList(IncidentCategoryParams incidentCategoryParams);
        #endregion

        #region Merge Incident
        Task<APIResult> MergeIncidentData(MergeIncidentSave mergeIncidentSave);
        #endregion

        #region Request More Information
        Task<APIResult> RequestMoreInformationIncident(RequestIncidentSave requestIncidentSave);
        #endregion

        #region Skip Investigation
        Task<APIResult> SkipInvestigation(SkipIncidentSave skipIncidentSave);
        #endregion

        #region Opinions
        Task<APIResult> CreateRequestOpinion(OpinionRequestSave opinionRequestSave);
        Task<APIResult> ReassignOpinions(ReassignOpinionSave reassignOpinionSave);
        #endregion

        #region Investigators
        Task<APIResult> AssignInvestigator(AssignInvestigatorSave assignInvestigatorSave);
        Task<APIResult> AdditionalInvestigators(AdditionalInvestigatorSave additionalInvestigatorSave);
        Task<APIResult> ReassignInvestigators(ReassignInvestigatorSave reassignInvestigatorSave);
        Task<APIResult> DeleteInvestigators(DeleteInvestigatorSave deleteInvestigatorSave);
        #endregion
        
        #region Approval Reject
        Task<APIResult> IncidentApprovalRejection(ApprovalRejectSave approvalRejectSave);
        #endregion

        #region Fill RCA
        Task<APIResult> FillRCA(FillRCASave fillRCASave);
        #endregion

        #region View
        Task<APIResult> GetIncidentApprovalViewData(long IncidentId, long LoginUserId, int ModuleId, int MenuId);
        #endregion
    }
}
