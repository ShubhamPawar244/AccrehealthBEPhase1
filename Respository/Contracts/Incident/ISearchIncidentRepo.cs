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
    public interface ISearchIncidentRepo
    {
        Task<object> PageLoadData(int ModuleId, int MenuId, long LoginUserId, int HeaderFacilityId);
        Task<object> AllIncidentTabAccessRights(int ModuleId, int MenuId, long LoginUserId, int HeaderFacilityId);
        Task<PaginatedResponse<SubmittedIncidentView>> GetIncidentSubmitted(SubmittedByMeListParams submittedByMeListParams);
        Task<PaginatedResponse<AllIncidentView>> GetAllIncident(AllIncidentListParams allIncidentListParams);
        Task<PaginatedResponse<DeletedIncidentView>> GetDeletedIncident(DeletedIncidentListParams deletedIncidentListParams);
        Task<object> GetIncidentNotificationHistory(int ModuleId, int MenuId, long LoginUserId, long IncidentId);
        Task<DeleteTypeList> DeleteIncident(DeletedIncidentParams deletedIncidentParams);
        public Task<List<object>> DownloadDataIncidentSubmitted(SubmittedByMeListParams submittedByMeListParams);
        public Task<List<object>> DownloadDataAllIncident(AllIncidentListParams allIncidentListParams);
        public Task<List<object>> DownloadDataDeletedIncident(DeletedIncidentListParams deletedIncidentListParams);
        Task<DeletedIncidentLogView> GetDeletedIncidentLogById(DeletedIncidentLogViewParams deletedIncidentLogViewParams);
        Task<object> SendReminderMail(SendReminderMailParams sendReminderMailParams);
    }
}
