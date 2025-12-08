using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.Incident;
using APIResult = WebAPI.Models.Common.Result;

namespace WebAPI.Services.Contracts.Incident
{
    public interface IIncidentClosureService
    {
        #region Listing
        Task<APIResult> GetIncidentClosurePageLoadData(int ModuleId, int MenuId, long LoginUserId, long HeaderFacilityId);
        Task<APIResult> GetClosurePending(IncidentClosureListParams incidentClosureListParams);
        Task<APIResult> GetClosureCompleted(IncidentClosureListParams incidentClosureListParams);
        Task<APIResult> GetClosureDrafted(IncidentClosureListParams incidentClosureListParams);
        Task<APIResult> DownloadDataIncidentClosurePending(IncidentClosureListParams incidentClosureListParams, string downloadType = "Excel");
        Task<APIResult> DownloadDataIncidentClosureCompleted(IncidentClosureListParams incidentClosureListParams, string downloadType = "Excel");
        #endregion

        #region Detail
        Task<APIResult> GetIncidentClosureEntryData(long IncidentClosureId, long LoginUserId, int ModuleId, int MenuId);
        Task<APIResult> GetIncidentClosureDraftData(long IncidentClosureId, long LoginUserId, int ModuleId, int MenuId);
        Task<APIResult> GetIncidentRiskLevel(IncidentRiskLevelClosureParams incidentRiskLevelClosureParams);
        #endregion

        #region Save
        Task<APIResult> SaveClosure(ClosureSave closureSave, List<IFormFile> attachments);
        Task<APIResult> FillRCA(FillRCAClosureSave fillRCAClosureSave, List<IFormFile> attachments);
        Task<APIResult> EditClosure(EditClosureSave editClosure, List<IFormFile> attachments);
        #endregion

        #region View
        Task<APIResult> GetIncidentClosureViewData(long IncidentId, long LoginUserId, int ModuleId, int MenuId);
        #endregion
    }
}
