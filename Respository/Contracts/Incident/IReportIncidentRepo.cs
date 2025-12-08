using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.Incident;
using WebAPI.Services.Implementation.Incident;
namespace WebAPI.Respository.Contracts.Incident
{
    public interface IReportIncidentRepo
    {
        Task<object> PageLoadData(int ModuleId, int MenuId, long LoginUserId, int HeaderFacilityId);
        Task<object> BriefPageLoadData();
        Task<object> BriefLoadDesignation(int DepartmentId);
        Task<object> BriefLoadStaff(int FacilityId);
        Task<object> SaveAttachmentsAsync(List<ReportIncidentAttachment> reportIncidentAttachment, long LoginUserId, int ModuleId, int MenuId);
        Task<PaginatedResponse<IncidentList>> GetSavedIncidents(ReportIncidentListParams reportIncidentListParams);
        public Task<BriefIncidentSave> CreateBriefIncident(BriefIncidentSave briefIncidentSave);
        public Task<ReportIncident> CreateReportIncident(ReportIncidentSave reportIncidentSave);
        public Task<ReportIncidentSave> GetIncidentById(long IncidentId, long LoginUserId, int ModuleId, int MenuId, bool IsDeletedIncident);
        public Task<ReportIncident> UpdateReportIncident(ReportIncidentSave reportIncidentSave);
        public Task<IncidentList> DiscardIncident(long IncidentId, long LoginUserId, int ModuleId, int MenuId);

        //public Task<MM_ApplicationRole> UpdateApplicationRole(MM_ApplicationRole mM_ApplicationRole);

        //public Task<MM_ApplicationRole> GetRoleById(int RoleId, long LoginUserId, int ModuleId, int MenuId);
        //public Task<List<object>> DownloadData(RoleListParams roleListParams);
        #region Incident Approval
        public Task<List<MergeIncidentList>> GetMergeIncidentList(int ModuleId, int MenuId, long LoginUserId);
        #endregion
    }
}
