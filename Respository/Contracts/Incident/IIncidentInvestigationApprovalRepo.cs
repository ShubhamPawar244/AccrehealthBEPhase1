using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.Incident;
using WebAPI.Models.MainMaster;
using WebAPI.Services.Implementation.Incident;

namespace WebAPI.Respository.Contracts.Incident
{
    public interface IIncidentInvestigationApprovalRepo
    {
        public Task<object> PageLoadData(int ModuleId, int MenuId, long LoginUserId, int HeaderFacilityId);
        public Task<PaginatedResponse<IncidentInvestigationApproval>> GetIncidentInvestigationApprovalPending(IncidentInvestigationApprovalListParams incidentInvestigationApprovalListParams);
        public Task<PaginatedResponse<IncidentInvestigationApproval>> GetIncidentInvestigationApprovalCompleted(IncidentInvestigationApprovalListParams incidentInvestigationApprovalListParams);
        public Task<IncidentDetailView> GetIncidentDetailsById(long IncidentId, long LoginUserId, int ModuleId, int MenuId);
        public Task<IncidentApprovalView> GetIncidentApprovalDetailsById(long IncidentId, long LoginUserId, int ModuleId, int MenuId);
        public Task<IncidentInvestigationView> GetIncidentInvestigationDetailsById(long IncidentId, long LoginUserId, int ModuleId, int MenuId);
        public Task<bool> UpdateIncidentInvestigationApprovalAsync(long incidentId, long loginUserId, int moduleId, int menuId, string approverStatus, string approverRemarks);
        public Task<List<object>> DownloadInvestigationApprovalPending(IncidentInvestigationApprovalListParams incidentInvestigationApprovalListParams);
        public Task<List<object>> DownloadInvestigationApprovalCompleted(IncidentInvestigationApprovalListParams incidentInvestigationApprovalListParams);
        public Task<IncidentInvestigationApproval> GetIncidentInvestigationApprovalDetailsById(long IncidentId, long LoginUserId, int ModuleId, int MenuId);
    }
}
