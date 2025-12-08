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
    public interface IIncidentOpinionRepo
    {
        Task<object> PageLoadOpinionData(int ModuleId, int MenuId, long LoginUserId, int HeaderFacilityId);
        Task<PaginatedResponse<IncidentOpinion>> GetIncidentOpinionPending(IncidentOpinionListParams incidentOpinionListParams);

        Task<PaginatedResponse<IncidentOpinion>> GetIncidentOpinionComplete(IncidentOpinionListParams incidentOpinionListParams);

        public Task<List<object>> DownloadDataIncidentOpinionPending(IncidentOpinionListParams incidentOpinionListParams);

        public Task<List<object>> DownloadDataIncidentOpinionComplete(IncidentOpinionListParams incidentOpinionListParams);

        public Task<IncidentDetailView> GetIncidentOpinionpendingById(long IncidentId, long LoginUserId, int ModuleId, int MenuId);

        public Task<IncidentApprovalView> GetIncidentApprovalById(long IncidentId, long LoginUserId, int ModuleId, int MenuId);

        public Task<IncidentOpinion> GetIncidentOpinionCompletedById(long OpinionId, long LoginUserId, int ModuleId, int MenuId);

        public Task<IncidentOpinion> GetIncidentOpinionPendingtabById(long OpinionId, long LoginUserId, int ModuleId, int MenuId);

        public Task<IncidentOpinion> UpdateOpinionPending(IncidentOpinion incidentOpinion);

        #region Incident Approval
        public Task<List<IncidentApprovalOpinion>> GetIncidentApprovalOpinion(long IncidentId, long LoginUserId, int ModuleId, int MenuId);
        #endregion
    }
}
