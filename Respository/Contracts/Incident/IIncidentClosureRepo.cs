using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.Incident;

namespace WebAPI.Respository.Contracts.Incident
{
    public interface IIncidentClosureRepo
    {
        #region Listing
        public Task<object> IncidentClosurePageLoadData(int ModuleId, int MenuId, long LoginUserId, long HeaderFacilityId);
        public Task<PaginatedResponse<IncidentClosurePendingList>> GetClosurePending(IncidentClosureListParams incidentClosureListParams);
        public Task<PaginatedResponse<IncidentClosureCompletedList>> GetClosureCompleted(IncidentClosureListParams incidentClosureListParams);
        public Task<PaginatedResponse<IncidentClosureCompletedList>> GetClosureDrafted(IncidentClosureListParams incidentClosureListParams);
        public Task<List<IncidentClosurePendingDownload>> DownloadDataIncidentClosurePending(IncidentClosureListParams incidentClosureListParams);
        public Task<List<IncidentClosureCompletedDownload>> DownloadDataIncidentClosureCompleted(IncidentClosureListParams incidentClosureListParams);
        #endregion

        #region Detail
        public Task<IncidentClosureEntry> GetIncidentClosureEntryData(long IncidentClosureId, int ModuleId, int MenuId, long LoginUserId);
        public Task<IncidentClosureDraft> GetIncidentClosureDraftData(long IncidentClosureId, int ModuleId, int MenuId, long LoginUserId);
        public Task<IncidentRiskLevelData> GetIncidentRiskLevel(IncidentRiskLevelClosureParams incidentRiskLevelClosureParams);
        #endregion

        #region Save
        public Task<ClosureSave> SaveClosure(ClosureSave closureSave, List<IncidentClosure_Attachment> incidentClosure_Attachment);
        public Task<FillRCAClosureSave> FillRCA(FillRCAClosureSave fillRCASave, List<IncidentClosure_Attachment> incidentClosure_Attachment);
        public Task<EditClosureSave> EditClosure(EditClosureSave editClosure, List<IncidentClosure_Attachment> incidentClosure_Attachment);
        #endregion

        #region View
        public Task<IncidentClosureView> GetIncidentClosureViewData(long IncidentId, int ModuleId, int MenuId, long LoginUserId);
        #endregion
    }
}
