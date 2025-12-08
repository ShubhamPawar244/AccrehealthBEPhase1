using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using WebAPI.Models.Incident;
using APIResult = WebAPI.Models.Common.Result;

namespace WebAPI.Services.Contracts.Incident
{
    public interface IIncidentDashboardService
    {
        #region Count
        Task<APIResult> PageLoadActionData(int ModuleId, int MenuId, long LoginUserId, int HeaderFacilityId);
        Task<APIResult> GenerateIncidentDashBoardFilterReport(IncidentDashboardReportParams IncidentDashboardReportParams);
        Task<APIResult> GetIncidentDetails(IncidentDashboardReportParams IncidentDashboardReportParams);
        Task<APIResult> DownloadDashboardFilterReports(IncidentDashboardReportParams incidentDashboardReportParams, string downloadType = "Excel");
        #endregion
    }
}
