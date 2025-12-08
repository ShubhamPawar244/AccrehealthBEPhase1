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
    public interface IIncidentInvestigationApprovalService
    {
        Task<APIResult> PageLoadData(int ModuleId, int MenuId, long LoginUserId, int HeaderFacilityId);
        Task<APIResult> GetIncidentInvestigationApprovalPending(IncidentInvestigationApprovalListParams incidentInvestigationApprovalListParams);
        Task<APIResult> GetIncidentInvestigationApprovalCompleted(IncidentInvestigationApprovalListParams incidentInvestigationApprovalListParams);
        Task<APIResult> GetIncidentDetailsById(long IncidentId, long LoginUserId, int ModuleId, int MenuId);
        Task<APIResult> GetIncidentApprovalDetailsById(long IncidentId, long LoginUserId, int ModuleId, int MenuId);
        Task<APIResult> GetIncidentInvestigationDetailsById(long IncidentId, long LoginUserId, int ModuleId, int MenuId);
        Task<APIResult> UpdateIncidentInvestigationApprovalAsync(long incidentId, long loginUserId, int moduleId, int menuId, string approverStatus, string approverRemarks);
        Task<APIResult> DownloadInvestigationApprovalPending([FromBody] IncidentInvestigationApprovalListParams incidentInvestigationApprovalListParams, string DownloadType);
        Task<APIResult> DownloadInvestigationApprovalCompleted([FromBody] IncidentInvestigationApprovalListParams incidentInvestigationApprovalListParams, string DownloadType);
        Task<APIResult> GetIncidentInvestigationApprovalDetailsById(long IncidentId, long LoginUserId, int ModuleId, int MenuId);
    }
}
