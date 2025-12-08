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
using WebAPI.Models.Common;
namespace WebAPI.Services.Contracts.Incident
{
    public interface IIncidentActionService
    {
        #region Listing

        Task<APIResult> PageLoadActionData(int ModuleId, int MenuId, long LoginUserId, int HeaderFacilityId);
        Task<APIResult> GetPendingActions(IncidentActionListParams incidentActionListParams);
        Task<APIResult> GetCompletedActions(IncidentActionListParams incidentActionListParams);
        Task<APIResult> GetApprovalPendingActions(IncidentActionListParams incidentActionListParams);
        Task<APIResult> DownloadDataPendingIncidentActions(IncidentActionListParams incidentActionListParams, string downloadType = "Excel");
        Task<APIResult> DownloadDataCompletedIncidentActions(IncidentActionListParams incidentActionListParams, string downloadType = "Excel");
        Task<APIResult> DownloadDataApprovalPendingActions(IncidentActionListParams incidentActionListParams, string downloadType = "Excel");
        #endregion

        #region Detail
        Task<Result> GetActionsById(long ActionId, long LoginUserId, int ModuleId, int MenuId);
        Task<APIResult> PrintIncidentActionsById(long HeaderFacilityId, long ActionId, long LoginUserId, int ModuleId, int MenuId,string DocumentType);
        Task<Result> GetIncidentActionsAttachmentById(long ActionId, long LoginUserId, int ModuleId, int MenuId);
        Task<Result> GetIncidentActionsRejectionHistoryById(long ActionId, long LoginUserId, int ModuleId, int MenuId);
        Task<Result> GetReAssignDetails(long HeaderFacilityId, long ActionId, long LoginUserId, int ModuleId, int MenuId);
        #endregion
        #region Save/Update
        Task<APIResult> CompleteActions(IncidentActionSave incidentActionSave, List<IFormFile> attachments);
        Task<APIResult> ReAssignActions(ReAssignIncidentActions reAssignIncidentActions);
        Task<APIResult> ApproveRejectActions(IncidentActionSave incidentActionSave, List<IFormFile> attachments);
        #endregion
    }
}
