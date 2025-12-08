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
    public interface ISearchIncidentService
    {
        Task<APIResult> PageLoadData(int ModuleId, int MenuId, long LoginUserId, int HeaderFacilityId);
        Task<APIResult> AllIncidentTabAccessRights(int ModuleId, int MenuId, long LoginUserId, int HeaderFacilityId);
        Task<APIResult> GetIncidentSubmitted(SubmittedByMeListParams submittedByMeListParams);
        Task<APIResult> GetAllIncident(AllIncidentListParams allIncidentListParams);
        Task<APIResult> GetDeletedIncident(DeletedIncidentListParams deletedIncidentListParams);
        Task<APIResult> GetIncidentNotificationHistory(int ModuleId, int MenuId, long LoginUserId, long IncidentId);
        Task<APIResult> DeleteIncident(DeletedIncidentParams deletedIncidentParams);
        Task<APIResult> DownloadDataIncidentSubmitted(SubmittedByMeListParams submittedByMeListParams, string DownloadType);
        Task<APIResult> DownloadDataAllIncident(AllIncidentListParams allIncidentListParams, string DownloadType);
        Task<APIResult> DownloadDataDeletedIncident(DeletedIncidentListParams deletedIncidentListParams, string DownloadType);
        Task<APIResult> GetDeletedIncidentLogById(DeletedIncidentLogViewParams deletedIncidentLogViewParams);
        Task<APIResult> SendReminderMail(SendReminderMailParams sendReminderMailParams);
    }
}
