using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIResult= WebAPI.Models.Common.Result;
using WebAPI.Models.Incident;
using WebAPI.Services.Implementation.MainMaster;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Models.MainMaster;
using Microsoft.AspNetCore.Http;

namespace WebAPI.Services.Contracts.Incident
{
    public interface IReportIncidentService
    {
        Task<APIResult> PageLoadData(int ModuleId, int MenuId, long LoginUserId, int HeaderFacilityId);
        Task<APIResult> BriefPageLoadData();
        Task<APIResult> BriefLoadDesignation(int DepartmentId);
        Task<APIResult> BriefLoadStaff(int FacilityId);
        Task<APIResult> GetSavedIncidents(ReportIncidentListParams reportIncidentListParams);
        Task<APIResult> CreateBriefIncident(BriefIncidentSave briefIncidentSave, List<IFormFile> attachments);
        Task<APIResult> CreateReportIncident(ReportIncidentSave reportIncidentSave, List<IFormFile> attachments);
        Task<APIResult> GetIncidentById(long IncidentId, long LoginUserId, int ModuleId, int MenuId, bool IsDeletedIncident);
        Task<APIResult> UpdateReportIncident(ReportIncidentSave reportIncidentSave, List<IFormFile> attachments);
        //Task<APIResult> UpdateApplicationRole(MM_ApplicationRole mM_ApplicationRole);
        Task<APIResult> DiscardIncident(long IncidentId, long LoginUserId, int MenuId);

        //Task<APIResult> DownloadData(RoleListParams roleListParams, string DownloadType);

    }
}
