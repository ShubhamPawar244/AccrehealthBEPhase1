using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.Incident;
using APIResult = WebAPI.Models.Common.Result;

namespace WebAPI.Services.Contracts.Incident
{
    public interface IIncidentRCAService
    {
        #region Listing
        Task<APIResult> GetIncidentRCAPageLoadData(int ModuleId, int MenuId, long LoginUserId, long HeaderFacilityId);
        Task<APIResult> GetRCAPending(IncidentRCAListParams incidentRCAListParams);
        Task<APIResult> GetRCACompleted(IncidentRCAListParams incidentRCAListParams);
        Task<APIResult> GetRCADrafted(IncidentRCAListParams incidentRCAListParams);
        Task<APIResult> DownloadDataIncidentRCAPending(IncidentRCAListParams incidentRCAListParams, string downloadType = "Excel");
        Task<APIResult> DownloadDataIncidentRCACompleted(IncidentRCAListParams incidentRCAListParams, string downloadType = "Excel");
        #endregion

        #region Detail
        Task<APIResult> GetIncidentRCAEntryData(long RCAId, long LoginUserId, int ModuleId, int MenuId);
        Task<APIResult> GetIncidentRCADraftData(long RCAId, long LoginUserId, int ModuleId, int MenuId);
        #endregion

        #region Save
        Task<APIResult> SaveRCA(RCASave rcaSave, List<IFormFile> attachments);
        Task<APIResult> PreviewSaveRCA(PreviewRCASave rcaSave, List<IFormFile> attachments);
        #endregion

        #region View
        Task<APIResult> GetIncidentRCAViewData(long IncidentId, long LoginUserId, int ModuleId, int MenuId);
        Task<APIResult> GetPreviewIncidentRCAViewData(long RCAId, long LoginUserId, int ModuleId, int MenuId);
        #endregion
    }
}
