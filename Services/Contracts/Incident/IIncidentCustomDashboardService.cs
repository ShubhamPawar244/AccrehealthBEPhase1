using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.Incident;
using APIResult = WebAPI.Models.Common.Result;

namespace WebAPI.Services.Contracts.Incident
{
    public interface IIncidentCustomDashboardService
    {
        #region Count
        Task<APIResult> PageLoadActionData(int ModuleId, int MenuId, long LoginUserId, int HeaderFacilityId);
        Task<APIResult> GetCustomDashboardReports(CustomDashboardFilterParams customDashboardFilterParams);
        Task<APIResult> CreateCustomDashboard(CustomDashboardParams customDashboardParams); 
        Task<APIResult> SaveCustomDashboardDetails(CustomDashboardParams customDashboardParams);
        Task<APIResult> GetCustomDashboard(CustomDashboardFilterParams customDashboardFilterParams);
        Task<APIResult> DeleteCustomDashboardDetailsById(int CustomDashboardDetailsId, long LoginUserId, int MenuId);
        Task<APIResult> DeleteCustomDashboards(int CustomDashboardId, long LoginUserId, int MenuId);
        #endregion
    }
}
