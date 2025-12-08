using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.Incident;

namespace WebAPI.Respository.Contracts.Incident
{
    public interface IIncidentRCARepo
    {
        #region Listing
        public Task<object> IncidentRCAPageLoadData(int ModuleId, int MenuId, long LoginUserId, long HeaderFacilityId);
        public Task<PaginatedResponse<IncidentRCAList>> GetRCAPending(IncidentRCAListParams incidentRCAListParams);
        public Task<PaginatedResponse<IncidentRCAList>> GetRCACompleted(IncidentRCAListParams incidentRCAListParams);
        public Task<PaginatedResponse<IncidentRCAList>> GetRCADrafted(IncidentRCAListParams incidentRCAListParams);
        public Task<List<IncidentRCAPendingDownload>> DownloadDataIncidentRCAPending(IncidentRCAListParams incidentRCAListParams);
        public Task<List<IncidentRCACompletedDownload>> DownloadDataIncidentRCACompleted(IncidentRCAListParams incidentRCAListParams);
        #endregion

        #region Detail
        public Task<IncidentRCAEntry> GetIncidentRCAEntryData(long RCAId, int ModuleId, int MenuId, long LoginUserId);
        public Task<IncidentRCADraftEntry> GetIncidentRCADraftData(long RCAId, int ModuleId, int MenuId, long LoginUserId);
        #endregion

        #region Save
        public Task<RCASave> SaveRCA(RCASave rcaSave, List<IncidentRCA_Attachment> incidentRCA_Attachment);
        public Task<PreviewRCASave> PreviewSaveRCA(PreviewRCASave rcaSave, List<IncidentRCA_Attachment> incidentRCA_Attachment);
        #endregion

        #region View
        public Task<IncidentRCAView> GetIncidentRCAViewData(long IncidentId, int ModuleId, int MenuId, long LoginUserId);
        public Task<PreviewIncidentRCAView> GetPreviewIncidentRCAViewData(long RCAId, int ModuleId, int MenuId, long LoginUserId);
        #endregion
    }
}
