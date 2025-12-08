using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.Incident;

namespace WebAPI.Respository.Contracts.Incident
{
    public interface IIncidentCustomDashboardRepo
    {
        #region Count
        Task<object> PageLoadActionData(int ModuleId, int MenuId, long LoginUserId, int HeaderFacilityId);
        Task<object> GetCustomDashboardReports(CustomDashboardFilterParams customDashboardFilterParams);
        Task <List<CustomDashboards>> GetCustomDashboard(CustomDashboardFilterParams customDashboardFilterParams);
        Task<CustomDashboardParams> CreateCustomDashboard(CustomDashboardParams customDashboardParams);        
        Task<CustomDashboardParams> SaveCustomDashboardDetails(CustomDashboardParams customDashboardParams);
        Task<CustomDashboardDetails> DeleteCustomDashboardDetailsById(int CustomDashboardDetailsId, long LoginUserId, int moduleId, int MenuId);
        Task<CustomDashboards> DeleteCustomDashboards(int CustomDashboardId, long LoginUserId, int moduleId, int MenuId);
        #endregion
    }
}
