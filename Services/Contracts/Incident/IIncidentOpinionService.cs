
using System.Threading.Tasks;
using APIResult = WebAPI.Models.Common.Result;
using WebAPI.Models.Incident;
using WebAPI.Services.Implementation.MainMaster;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Models.MainMaster;
using Microsoft.AspNetCore.Http;
namespace WebAPI.Services.Contracts.Incident
{
    public interface IIncidentOpinionService
    {
        Task<APIResult> PageLoadOpinionData(int ModuleId, int MenuId, long LoginUserId, int HeaderFacilityId);
        Task<APIResult> GetIncidentOpinionPending(IncidentOpinionListParams incidentOpinionListParams);

        Task<APIResult> GetIncidentOpinionComplete(IncidentOpinionListParams incidentOpinionListParams);

        Task<APIResult> DownloadDataIncidentOpinionPending(IncidentOpinionListParams incidentOpinionListParams, string DownloadType);

        Task<APIResult> DownloadDataIncidentOpinionComplete(IncidentOpinionListParams incidentOpinionListParams, string DownloadType);

        Task<APIResult> GetIncidentOpinionDetailsPendingById(long IncidentId, long LoginUserId, int ModuleId, int MenuId);

        Task<APIResult> GetIncidentApprovalPendingById(long IncidentId, long LoginUserId, int ModuleId, int MenuId);

        Task<APIResult> GetIncidentOpinionCompletedById(long OpinionId, long LoginUserId, int ModuleId, int MenuId);

        Task<APIResult> GetIncidentOpinionPendingtabById(long OpinionId, long LoginUserId, int ModuleId, int MenuId);

        Task<APIResult> UpdateOpinionPending(IncidentOpinion incidentOpinion);


    }
}
