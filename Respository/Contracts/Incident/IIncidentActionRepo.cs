using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.Incident;
using WebAPI.Models.MainMaster;
using WebAPI.Services.Implementation.Incident;
using APIResult = WebAPI.Models.Common.Result;
using static WebAPI.Models.Incident.IncidentInvestigationApproval;
namespace WebAPI.Respository.Contracts.Incident
{
    public interface IIncidentActionRepo
    {
        #region Listing
        Task<object> PageLoadActionData(int ModuleId, int MenuId, long LoginUserId, int HeaderFacilityId);
        public Task<PaginatedResponse<IncidentPendingActions>> GetPendingActions(IncidentActionListParams incidentActionListParams);
        public Task<PaginatedResponse<IncidentCompletedActions>> GetCompletedActions(IncidentActionListParams incidentActionListParams);
        public Task<PaginatedResponse<IncidentApprovalPendingActions>> GetApprovalPendingActions(IncidentActionListParams incidentActionListParams);
        public Task<List<IncidentActionsPendingDownload>> DownloadDataPendingIncidentActions(IncidentActionListParams incidentActionListParams);
        public Task<List<IncidentActionsCompletedDownload>> DownloadDataCompletedIncidentActions(IncidentActionListParams incidentActionListParams);
        public Task<List<IncidentActionsApprovalPendingDownload>> DownloadDataApprovalPendingActions(IncidentActionListParams incidentActionListParams);
        #endregion

        #region Detail
        Task<IncidentActionSave> GetActionsById(long ActionId, long LoginUserId, int ModuleId, int MenuId);
        Task<List<IncidentActionSave>> PrintActionsById(long ActionId, long LoginUserId, int ModuleId, int MenuId);
        Task<List<ActionAttachments>> GetIncidentActionsAttachmentById(long ActionId, long LoginUserId, int ModuleId, int MenuId);
        Task<List<RejectedActionsList>> GetIncidentActionsRejectionHistoryById(long ActionId, long LoginUserId, int ModuleId, int MenuId);
        Task<List<ReAssignedActionsList>> GetReAssignDetails(long HeaderFacilityId, long ActionId, long LoginUserId, int ModuleId, int MenuId);
        #endregion

        #region Save/Update
        Task<IncidentActionlList> CompleteActions(IncidentActionSave incidentActionSave);
        Task<IncidentActionlList> ReAssignActions(ReAssignIncidentActions reAssignIncidentActions);
        Task<IncidentActionlList> ApproveRejectActions(IncidentActionSave incidentActionSave);
        Task<object> SaveAttachmentsAsync(List<ActionAttachments> actionAttachments, long LoginUserId, int ModuleId, int MenuId);
        #endregion
    }
}
